using System.Collections.Generic;
using UnityEngine;

// Real lights under the nearest ceiling strips: pools of light with dark gaps between fixtures.
public class CeilingLights : MonoBehaviour
{
    public const int Slots = 4;

    [SerializeField] private int ahead = 3;
    [SerializeField] private int behind = 1;
    [SerializeField] private float range = 13f;
    [SerializeField] private float intensity = 1.6f;
    [SerializeField] private float below = 0.4f;      // under the fixture, so the strip isn't inside its own light
    [SerializeField] private float fadeSpeed = 8f;    // how fast a light comes up or goes out
    [SerializeField] private float pickInterval = 0.1f;
    private const float ShaftHeight = 2.6f;

    private sealed class Slot
    {
        public Light Light;
        public Transform Strip;
        public TrackPiece Owner;
        public float Level;
        public float Dark;      // 0 lit .. 1 beyond the light front, for this strip
        public bool Released;   // no longer picked: fading out before the slot is given up
        public Transform Cone;  // the lit air under the strip
        public Material Air;
        public Renderer StripBody;
    }

    private readonly Slot[] slots = new Slot[Slots];
    private readonly List<Transform> strips = new();
    private readonly List<TrackPiece> owners = new();
    private readonly List<float> along = new();
    private readonly List<int> picked = new();
    private ProceduralTrackGenerator track;
    private float nextPick;
    private float scaled = 1f;
    private bool reducedNow;
    private int pixelLights = -1;
    private string lastMark;
    private Mesh coneMesh;
    private Shader coneShader;
    private int shaftsSeen;
    private float shaftAlphaSeen;
    private string lastShaftMark;

    private void Awake()
    {
        for (var i = 0; i < Slots; i++)
        {
            var go = new GameObject("CeilingLight" + i);
            go.transform.SetParent(transform, false);
            var light = go.AddComponent<Light>();
            light.type = LightType.Point;
            light.shadows = LightShadows.None;
            light.renderMode = LightRenderMode.ForcePixel;
            light.range = range;
            light.intensity = 0f;
            light.enabled = false;
            slots[i] = new Slot { Light = light };
            MakeCone(slots[i], i);
        }

        // The directional key counts as a pixel light too; put back when the lights go.
        pixelLights = QualitySettings.pixelLightCount;
        QualitySettings.pixelLightCount = Mathf.Max(pixelLights, Slots + 1);
    }

    // A frustum open at both ends, wider at the floor and clear there: the air the strip lights.
    private void MakeCone(Slot slot, int i)
    {
        coneShader ??= Resources.Load<Shader>("Shaft");
        if (coneShader == null || !coneShader.isSupported)
        {
            return;
        }

        coneMesh ??= BuildCone();
        var go = new GameObject("Shaft" + i);
        go.transform.SetParent(transform, false);
        go.AddComponent<MeshFilter>().sharedMesh = coneMesh;
        var body = go.AddComponent<MeshRenderer>();
        slot.Air = new Material(coneShader) { hideFlags = HideFlags.HideAndDontSave };
        body.sharedMaterial = slot.Air;
        body.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        body.receiveShadows = false;
        go.SetActive(false);
        slot.Cone = go.transform;
    }

    private static Mesh BuildCone()
    {
        const float spread = 1.7f;
        var top = 0.5f;
        var bottom = top * spread;
        var corners = new[] { new Vector2(-1, -1), new Vector2(1, -1), new Vector2(1, 1), new Vector2(-1, 1) };
        var vertices = new Vector3[8];
        var colours = new Color[8];
        for (var k = 0; k < 4; k++)
        {
            vertices[k] = new Vector3(corners[k].x * top, 0f, corners[k].y * top);
            vertices[k + 4] = new Vector3(corners[k].x * bottom, -1f, corners[k].y * bottom);
            colours[k] = Color.white;
            colours[k + 4] = new Color(1f, 1f, 1f, 0f);
        }

        var triangles = new int[24];
        for (var k = 0; k < 4; k++)
        {
            var n = (k + 1) % 4;
            var t = k * 6;
            triangles[t] = k;
            triangles[t + 1] = n;
            triangles[t + 2] = n + 4;
            triangles[t + 3] = k;
            triangles[t + 4] = n + 4;
            triangles[t + 5] = k + 4;
        }

        return new Mesh { name = "ShaftCone", vertices = vertices, colors = colours, triangles = triangles, hideFlags = HideFlags.HideAndDontSave };
    }

    private void OnDestroy()
    {
        if (pixelLights >= 0)
        {
            QualitySettings.pixelLightCount = pixelLights;
        }

        foreach (var slot in slots)
        {
            if (slot?.Air != null)
            {
                Destroy(slot.Air);
            }
        }

        if (coneMesh != null)
        {
            Destroy(coneMesh);
        }
    }

    // `frontAt` is how far the light front has got, negative when the place has none.
    public void Step(float dt, Color colour, float scale, float frontAt, LightFront.Settings front, bool reduced)
    {
        track = ProceduralTrackGenerator.Current;

        // Chased like the key, or a dropout steps all four lights at once.
        scaled = Mathf.Lerp(scaled, scale, 9f * dt);
        reducedNow = reduced;

        var cam = Camera.main;
        if (track == null || cam == null)
        {
            Fade(dt, colour, 0f);
            return;
        }

        var forward = Vector3.ProjectOnPlane(cam.transform.forward, Vector3.up).normalized;
        if (forward.sqrMagnitude < 0.5f)
        {
            forward = Vector3.forward;
        }

        if (Time.time >= nextPick)
        {
            nextPick = Time.time + pickInterval;
            Pick(cam.transform.position, forward);
        }

        var travelled = PlayerTrackMovement.DistanceCovered;
        for (var i = 0; i < Slots; i++)
        {
            var slot = slots[i];
            if (slot.Strip == null)
            {
                continue;
            }

            // A strip past the light front is dark, as the corridor is.
            var z = Vector3.Dot(slot.Strip.position - cam.transform.position, forward);
            slot.Dark = frontAt < 0f ? 0f : LightFront.Darkness(travelled + z, frontAt, front);
        }

        Fade(dt, colour, 1f);
        Mark(cam.transform.position);
    }

    private void Pick(Vector3 from, Vector3 forward)
    {
        strips.Clear();
        owners.Clear();
        along.Clear();

        var pieces = track.ActivePieces;
        for (var p = 0; p < pieces.Count; p++)
        {
            var scenery = pieces[p].Scenery;
            if (scenery == null)
            {
                continue;
            }

            var before = strips.Count;
            scenery.AddStrips(strips);
            for (var s = before; s < strips.Count; s++)
            {
                owners.Add(pieces[p]);
                along.Add(Vector3.Dot(strips[s].position - from, forward));
            }
        }

        LightPool.Pick(along, 0f, ahead, behind, Slots, picked);

        // A slot keeps its strip while it is still wanted, and gives it up by fading out first.
        for (var i = 0; i < Slots; i++)
        {
            var slot = slots[i];
            var wanted = false;
            for (var k = 0; k < picked.Count && !wanted; k++)
            {
                wanted = strips[picked[k]] == slot.Strip;
            }

            slot.Released = slot.Strip != null && !wanted;
            if (slot.Released && slot.Level < 0.02f)
            {
                slot.Strip = null;
                slot.Owner = null;
                slot.Released = false;
            }
        }

        for (var k = 0; k < picked.Count; k++)
        {
            var strip = strips[picked[k]];
            if (SlotFor(strip) != null)
            {
                continue;
            }

            for (var i = 0; i < Slots; i++)
            {
                if (slots[i].Strip == null)
                {
                    slots[i].Strip = strip;
                    slots[i].StripBody = strip.GetComponentInChildren<Renderer>();
                    slots[i].Owner = owners[picked[k]];
                    slots[i].Level = 0f;
                    slots[i].Released = false;
                    slots[i].Light.enabled = true;
                    break;
                }
            }
        }
    }

    private Slot SlotFor(Transform strip)
    {
        for (var i = 0; i < Slots; i++)
        {
            if (slots[i].Strip == strip)
            {
                return slots[i];
            }
        }

        return null;
    }

    private void Fade(float dt, Color colour, float live)
    {
        for (var i = 0; i < Slots; i++)
        {
            var slot = slots[i];
            var wanted = live > 0f && slot.Strip != null && slot.Strip.gameObject.activeInHierarchy && slot.Dark < 1f && !slot.Released;
            slot.Level = Mathf.MoveTowards(slot.Level, wanted ? 1f - slot.Dark : 0f, fadeSpeed * dt);

            slot.Light.enabled = slot.Strip != null || slot.Level > 0f;
            if (!slot.Light.enabled)
            {
                if (slot.Cone != null && slot.Cone.gameObject.activeSelf)
                {
                    slot.Cone.gameObject.SetActive(false);
                }

                continue;
            }

            if (slot.Strip != null)
            {
                slot.Light.transform.position = slot.Strip.position + Vector3.down * below;
            }

            // A strip that turns wrong behind the player glows, but its light stays plain, or the colour
            // would spill onto the corridor ahead.
            var wrong = slot.Owner != null && !slot.Owner.Passed && slot.Owner.Scenery != null && slot.Owner.Scenery.StripsAreWrong;
            slot.Light.color = wrong ? slot.Owner.Scenery.WrongColour : colour;
            slot.Light.intensity = intensity * slot.Level * scaled;
            Air(slot, slot.Light.color);
        }
    }

    // The lit air shows while its light does, and goes with a dropout like the light.
    private void Air(Slot slot, Color tint)
    {
        if (slot.Cone == null)
        {
            return;
        }

        var mood = MoodLighting.Instance;
        var alpha = Shaft.Alpha(slot.Level * scaled, mood != null ? mood.Darkness : 0f, reducedNow);
        var body = slot.StripBody;
        var show = alpha > 0.001f && slot.Strip != null && body != null;
        if (slot.Cone.gameObject.activeSelf != show)
        {
            slot.Cone.gameObject.SetActive(show);
        }

        if (!show)
        {
            return;
        }

        // Turned with the strip, since a piece can be yawed off the axes.
        var box = body.bounds;
        var size = Vector3.Scale(body.localBounds.size, body.transform.lossyScale);
        slot.Cone.SetPositionAndRotation(new Vector3(box.center.x, box.min.y - 0.01f, box.center.z),
            Quaternion.Euler(0f, body.transform.eulerAngles.y, 0f));
        slot.Cone.localScale = new Vector3(size.x, ShaftHeight, size.z);
        slot.Air.SetColor("_Tint", tint);
        slot.Air.SetFloat("_Alpha", alpha);
    }

    // Under the test pilot only.
    private void Mark(Vector3 from)
    {
        if (!Pilot.On)
        {
            return;
        }

        var active = 0;
        var nearest = float.MaxValue;
        var farthest = 0f;
        for (var i = 0; i < Slots; i++)
        {
            var slot = slots[i];
            if (slot.Strip == null || slot.Level < 0.05f)
            {
                continue;
            }

            active++;
            var d = (slot.Strip.position - from).magnitude;
            nearest = Mathf.Min(nearest, d);
            farthest = Mathf.Max(farthest, d);
        }

        MarkShafts();

        var mark = active == 0 ? "0:0:0" : $"{active}:{nearest:0}:{farthest:0}";
        if (mark != lastMark)
        {
            lastMark = mark;
            PageReady.Lights(mark);
        }
    }

    // Shafts showing now, the most at once and the strongest alpha, so the page can tell a cone drawn from none.
    private void MarkShafts()
    {
        var showing = 0;
        for (var i = 0; i < Slots; i++)
        {
            var slot = slots[i];
            if (slot.Cone != null && slot.Cone.gameObject.activeSelf)
            {
                showing++;
                shaftAlphaSeen = Mathf.Max(shaftAlphaSeen, slot.Air.GetFloat("_Alpha"));
            }
        }

        shaftsSeen = Mathf.Max(shaftsSeen, showing);
        var mark = $"{showing}:{shaftsSeen}:{shaftAlphaSeen.ToString("0.000", System.Globalization.CultureInfo.InvariantCulture)}";
        if (mark != lastShaftMark)
        {
            lastShaftMark = mark;
            PageReady.Shafts(mark);
        }
    }
}
