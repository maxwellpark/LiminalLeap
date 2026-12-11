using System.Collections.Generic;
using UnityEngine;

// A few real lights under the nearest ceiling strips, so the floor has pools of light with dark
// gaps between fixtures. The strips themselves only glow; these are what they light.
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
        public TrackScenery Owner;
        public float Level;
        public float Dark;      // 0 lit .. 1 beyond the light front, for this strip
        public bool Released;   // no longer picked: fading out before the slot is given up
    }

    private readonly Slot[] slots = new Slot[Slots];
    private readonly List<Transform> strips = new();
    private readonly List<TrackScenery> owners = new();
    private readonly List<float> along = new();
    private ProceduralTrackGenerator track;
    private float nextPick;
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

        // The directional key counts as a pixel light too.
        QualitySettings.pixelLightCount = Mathf.Max(QualitySettings.pixelLightCount, Slots + 1);
    }

    // Called each frame by MoodLighting. `frontAt` is how far the light front has got, or a negative
    // number when the place has no light front. `scale` is the key light's own dimming and dropouts.
    public void Step(float dt, Color colour, float scale, float frontAt, LightFront.Settings front)
    {
        if (track == null)
        {
            track = FindFirstObjectByType<ProceduralTrackGenerator>();
        }

        var cam = Camera.main;
        if (track == null || cam == null)
        {
            Fade(dt, colour, scale, 0f);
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

        Fade(dt, colour, scale, 1f);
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
                owners.Add(scenery);
                along.Add(Vector3.Dot(strips[s].position - from, forward));
            }
        }

        var picked = LightPool.Pick(along, 0f, ahead, behind, Slots);

        // A slot keeps its strip while it is still wanted, and gives it up by fading out first.
        for (var i = 0; i < Slots; i++)
        {
            var slot = slots[i];
            var wanted = false;
            for (var k = 0; k < picked.Length && !wanted; k++)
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

        for (var k = 0; k < picked.Length; k++)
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

    private void Fade(float dt, Color colour, float scale, float live)
    {
        for (var i = 0; i < Slots; i++)
        {
            var slot = slots[i];
            var wanted = live > 0f && slot.Strip != null && slot.Strip.gameObject.activeInHierarchy && slot.Dark < 1f && !slot.Released;
            slot.Level = Mathf.MoveTowards(slot.Level, wanted ? 1f - slot.Dark : 0f, fadeSpeed * dt);

            if (slot.Strip == null && slot.Level <= 0f)
            {
                slot.Light.enabled = false;
                continue;
            }

            if (slot.Strip != null)
            {
                slot.Light.transform.position = slot.Strip.position + Vector3.down * below;
            }

            var tint = slot.Owner != null && slot.Owner.StripsAreWrong ? slot.Owner.WrongColour : colour;
            slot.Light.color = tint;
            slot.Light.intensity = intensity * slot.Level * scale;
        }
    }

    // Development builds under the test pilot only: how many lights are lit and how far they are.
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
