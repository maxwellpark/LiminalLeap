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

    private sealed class Slot
    {
        public Light Light;
        public Transform Strip;
        public TrackPiece Owner;
        public float Level;
        public float Dark;      // 0 lit .. 1 beyond the light front, for this strip
        public bool Released;   // no longer picked: fading out before the slot is given up
    }

    private readonly Slot[] slots = new Slot[Slots];
    private readonly List<Transform> strips = new();
    private readonly List<TrackPiece> owners = new();
    private readonly List<float> along = new();
    private readonly List<int> picked = new();
    private ProceduralTrackGenerator track;
    private float nextPick;
    private float scaled = 1f;
    private int pixelLights = -1;
    private string lastMark;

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
        }

        // The directional key counts as a pixel light too; put back when the lights go.
        pixelLights = QualitySettings.pixelLightCount;
        QualitySettings.pixelLightCount = Mathf.Max(pixelLights, Slots + 1);
    }

    private void OnDestroy()
    {
        if (pixelLights >= 0)
        {
            QualitySettings.pixelLightCount = pixelLights;
        }
    }

    // `frontAt` is how far the light front has got, negative when the place has none.
    public void Step(float dt, Color colour, float scale, float frontAt, LightFront.Settings front)
    {
        track = ProceduralTrackGenerator.Current;

        // Chased like the key, or a dropout steps all four lights at once.
        scaled = Mathf.Lerp(scaled, scale, 9f * dt);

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
        }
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

        var mark = active == 0 ? "0:0:0" : $"{active}:{nearest:0}:{farthest:0}";
        if (mark != lastMark)
        {
            lastMark = mark;
            PageReady.Lights(mark);
        }
    }
}
