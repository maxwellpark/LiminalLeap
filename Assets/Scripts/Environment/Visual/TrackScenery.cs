using TMPro;
using UnityEngine;

// Props built into the piece and varied per spawn, so pooling covers them.
public class TrackScenery : MonoBehaviour
{
    public const string PillarHolder = "Pillars";
    public const string LightHolder = "Lights";

    [SerializeField, Range(0f, 1f)] private float pillarChance = 0.55f;
    [SerializeField, Range(0f, 1f)] private float lightChance = 0.8f;
    [SerializeField] private float heightVariation = 2.5f;

    [Header("Anomalies")]
    [SerializeField] private Color wrongLight = new(1f, 0.32f, 0.18f);
    [SerializeField] private float hangGap = 2f;       // floor to the bottom of a hanging pillar
    [SerializeField] private float lowLightHeight = 3.2f;

    // Made on first use: a property block can't be built while the type loads.
    private static MaterialPropertyBlock tint;
    private static MaterialPropertyBlock plain;

    private Transform[] pillars;
    private Transform[] lights;
    private Renderer[] lightRenderers;
    private Vector3[] pillarRest;
    private Vector3[] pillarRestPosition;
    private Vector3[] lightRestPosition;
    private bool captured;
    private bool wrong;
    private AnomalyKind wrongKind;

    // One on each wall so either lane sees it past the pillars, in the gap at the piece's middle.
    private const float WallFace = 8.35f;
    private const float PieceMiddle = 5f;
    private readonly GameObject[] doors = new GameObject[2];
    private readonly GameObject[] notices = new GameObject[2];
    private readonly TextMeshPro[] noticeText = new TextMeshPro[2];
    private readonly TextMeshPro[] noticeMirrorText = new TextMeshPro[2];
    private static readonly string[] DoorNames = { "AnomalyDoorLeft", "AnomalyDoorRight" };
    private static readonly string[] NoticeNames = { "AnomalyNoticeLeft", "AnomalyNoticeRight" };
    private static Material doorMaterial;
    private static Material noticeMaterial;

    public void AddStrips(System.Collections.Generic.List<Transform> into)
    {
        Capture();
        for (var i = 0; i < lights.Length; i++)
        {
            if (lights[i] != null && lights[i].gameObject.activeSelf)
            {
                into.Add(lights[i]);
            }
        }
    }

    public bool StripsAreWrong => wrong && wrongKind == AnomalyKind.WrongLight;
    public Color WrongColour => wrongLight;

    // Seeded by piece ordinal, so the same seed gives the same corridor.
    public void Vary(int seed)
    {
        Capture();
        Restore();

        for (var i = 0; i < pillars.Length; i++)
        {
            VaryPillar(i, seed);
        }

        for (var i = 0; i < lights.Length; i++)
        {
            if (lights[i] != null)
            {
                lights[i].gameObject.SetActive(Hash01(seed, i * 11 + 3) < lightChance);
            }
        }
    }

    // The pillars on one side (-1 left, 1 right) as `seed` stood them, the rest left alone.
    public void Echo(int seed, int side)
    {
        Capture();

        for (var i = 0; i < pillars.Length; i++)
        {
            if (System.Math.Sign(pillarRestPosition[i].x) == side)
            {
                VaryPillar(i, seed);
            }
        }
    }

    private void VaryPillar(int i, int seed)
    {
        var pillar = pillars[i];
        if (pillar == null)
        {
            return;
        }

        var on = Hash01(seed, i * 7 + 1) < pillarChance;
        pillar.gameObject.SetActive(on);

        if (!on)
        {
            return;
        }

        // Varying height makes it read as a different building.
        var rest = pillarRest[i];
        var tall = rest.y + (Hash01(seed, i * 7 + 2) - 0.5f) * heightVariation;
        pillar.localScale = new Vector3(rest.x, Mathf.Max(2f, tall), rest.z);
    }

    public bool IsWrong => wrong;

    // Against a baseline Vary never produces, or it isn't wrong, just varied.
    public void MakeWrong(AnomalyKind kind)
    {
        Capture();

        switch (kind)
        {
            case AnomalyKind.WrongLight:
                tint ??= new MaterialPropertyBlock();
                tint.SetColor("_Color", wrongLight);
                tint.SetColor("_EmissionColor", wrongLight * 1.6f);
                for (var i = 0; i < lights.Length; i++)
                {
                    lights[i].gameObject.SetActive(true);
                    if (lightRenderers[i] != null)
                    {
                        lightRenderers[i].SetPropertyBlock(tint);
                    }
                }

                break;

            case AnomalyKind.HangingPillars:
                for (var i = 0; i < pillars.Length; i++)
                {
                    var pillar = pillars[i];
                    pillar.gameObject.SetActive(true);
                    var rest = pillarRestPosition[i];
                    pillar.localPosition = new Vector3(rest.x, hangGap + pillar.localScale.y * 0.5f, rest.z);
                }

                break;

            case AnomalyKind.LowLights:
                for (var i = 0; i < lights.Length; i++)
                {
                    lights[i].gameObject.SetActive(true);
                    var rest = lightRestPosition[i];
                    lights[i].localPosition = new Vector3(rest.x, lowLightHeight, rest.z);
                }

                break;

            case AnomalyKind.DeadStrip:
                for (var i = 0; i < lights.Length; i++)
                {
                    lights[i].gameObject.SetActive(false);
                }

                break;

            case AnomalyKind.WallDoor:
            case AnomalyKind.WallNotice:
                BuildWall(kind);
                var built = kind == AnomalyKind.WallDoor ? doors : notices;
                built[0].SetActive(true);
                built[1].SetActive(true);
                if (kind == AnomalyKind.WallNotice)
                {
                    WriteNotice();
                }

                break;

            default:
                return;
        }

        wrong = true;
        wrongKind = kind;
    }

    // Builds a behind anomaly's parts as the piece is laid, so passing it doesn't make them mid-run.
    public void Prepare(AnomalyKind kind)
    {
        if (kind == AnomalyKind.WallDoor || kind == AnomalyKind.WallNotice)
        {
            BuildWall(kind);
        }
    }

    // A door is pale against the dark blockwork; a notice is a bright sheet that reads as paper from
    // down the corridor. Both are built off and switched on.
    private void BuildWall(AnomalyKind kind)
    {
        var door = kind == AnomalyKind.WallDoor;
        var parts = door ? doors : notices;
        for (var side = 0; side < 2; side++)
        {
            if (parts[side] != null)
            {
                continue;
            }

            var at = new Vector3(side == 0 ? -WallFace : WallFace, door ? 2.1f : 2.7f, PieceMiddle);
            parts[side] = door
                ? WallPart(DoorNames[side], at, new Vector3(0.14f, 4.2f, 2.6f), ref doorMaterial, new Color(0.78f, 0.74f, 0.62f))
                : WallPart(NoticeNames[side], at, new Vector3(0.06f, 1.6f, 2.2f), ref noticeMaterial, new Color(0.92f, 0.9f, 0.82f));
            parts[side].SetActive(false);

            if (!door)
            {
                noticeText[side] = NoticeFace(side, at, false);
                noticeMirrorText[side] = NoticeFace(side, at, true);
            }
        }
    }

    // Beside the sheet, off by default and facing the corridor. The mirror panel flips its picture, so
    // the mirror gets its own pre-flipped copy, as the floor signs do.
    private TextMeshPro NoticeFace(int side, Vector3 at, bool forMirror)
    {
        const float SheetThickness = 0.06f;
        var inward = side == 0 ? 1f : -1f;
        var go = new GameObject(NoticeNames[side] + "Text");
        go.transform.SetParent(notices[side].transform.parent, false);
        go.transform.localPosition = new Vector3(at.x + inward * (SheetThickness / 2f + 0.01f), at.y, at.z);
        go.transform.localRotation = Quaternion.Euler(0f, side == 0 ? -90f : 90f, 0f);
        go.transform.localScale = new Vector3(forMirror ? -1f : 1f, 1f, 1f);

        var layer = forMirror ? Presentation.MirrorOnlyLayer : Presentation.ForwardOnlyLayer;
        if (layer >= 0)
        {
            go.layer = layer;
        }

        var label = go.AddComponent<TextMeshPro>();
        label.font = Typeface.Sign;
        label.color = new Color(0.1f, 0.1f, 0.09f);
        label.alignment = TextAlignmentOptions.Center;
        label.enableAutoSizing = true;
        label.fontSizeMin = 0.4f;
        label.fontSizeMax = 3f;
        label.enableWordWrapping = false;
        label.rectTransform.sizeDelta = new Vector2(2f, 1.4f);
        go.SetActive(false);
        return label;
    }

    private void WriteNotice()
    {
        var text = NoticeText.For(SaveStore.Data.Visits, Places.ForRun()?.Id);
        for (var side = 0; side < 2; side++)
        {
            foreach (var label in new[] { noticeText[side], noticeMirrorText[side] })
            {
                if (label != null)
                {
                    label.gameObject.SetActive(true);
                    label.text = text;
                }
            }
        }

        PageReady.Notice(text.Replace('\n', '/'));
    }

    private GameObject WallPart(string name, Vector3 at, Vector3 size, ref Material material, Color colour)
    {
        if (material == null)
        {
            // Glowing, so it carries down a dim corridor the way the exit sign does.
            material = new Material(Shader.Find("Standard")) { color = colour };
            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor", colour * 0.9f);
            material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
        }

        var part = GameObject.CreatePrimitive(PrimitiveType.Cube);
        part.name = name;
        part.transform.SetParent(transform, false);
        part.transform.localPosition = at;
        part.transform.localScale = size;
        part.GetComponent<Renderer>().sharedMaterial = material;
        Destroy(part.GetComponent<Collider>());
        return part;
    }

    // How many of the wrong parts this piece carries stand in a camera's view and within fog range,
    // for a check that the mirror sees an anomaly and the view ahead doesn't.
    public int WrongInView(Plane[] planes, Vector3 from, float range)
    {
        if (!wrong)
        {
            return 0;
        }

        if (wrongKind == AnomalyKind.DeadStrip)
        {
            return DeadInView(planes, from, range);
        }

        var parts = wrongKind switch
        {
            AnomalyKind.HangingPillars => pillars,
            AnomalyKind.WallDoor => new[] { doors[0].transform, doors[1].transform },
            AnomalyKind.WallNotice => new[] { notices[0].transform, notices[1].transform },
            _ => lights,
        };
        var seen = 0;
        for (var i = 0; i < parts.Length; i++)
        {
            if (parts[i] == null || !parts[i].gameObject.activeInHierarchy)
            {
                continue;
            }

            var part = parts[i].GetComponentInChildren<Renderer>();
            if (part != null && (part.bounds.center - from).sqrMagnitude < range * range
                && GeometryUtility.TestPlanesAABB(planes, part.bounds))
            {
                seen++;
            }
        }

        return seen;
    }

    // A dead strip is off, so what the camera sees is the gap: each strip's box where it hangs.
    private int DeadInView(Plane[] planes, Vector3 from, float range)
    {
        var seen = 0;
        for (var i = 0; i < lights.Length; i++)
        {
            var box = new Bounds(lights[i].position, lights[i].lossyScale);
            if ((box.center - from).sqrMagnitude < range * range && GeometryUtility.TestPlanesAABB(planes, box))
            {
                seen++;
            }
        }

        return seen;
    }

    // Pooled pieces come back carrying whatever was wrong with them last time.
    private void Restore()
    {
        if (!wrong)
        {
            return;
        }

        wrong = false;
        plain ??= new MaterialPropertyBlock();

        for (var side = 0; side < 2; side++)
        {
            if (doors[side] != null)
            {
                doors[side].SetActive(false);
            }

            if (notices[side] != null)
            {
                notices[side].SetActive(false);
                noticeText[side].gameObject.SetActive(false);
                noticeMirrorText[side].gameObject.SetActive(false);
            }
        }

        for (var i = 0; i < pillars.Length; i++)
        {
            pillars[i].localPosition = pillarRestPosition[i];
        }

        for (var i = 0; i < lights.Length; i++)
        {
            lights[i].localPosition = lightRestPosition[i];
            if (lightRenderers[i] != null)
            {
                lightRenderers[i].SetPropertyBlock(plain);
            }
        }
    }

    // Named holders, so the prefab builder doesn't wire arrays.
    private void Capture()
    {
        if (captured)
        {
            return;
        }

        captured = true;
        pillars = Collect(transform.Find(PillarHolder));
        lights = Collect(transform.Find(LightHolder));

        pillarRest = new Vector3[pillars.Length];
        pillarRestPosition = new Vector3[pillars.Length];
        for (var i = 0; i < pillars.Length; i++)
        {
            pillarRest[i] = pillars[i].localScale;
            pillarRestPosition[i] = pillars[i].localPosition;
        }

        lightRenderers = new Renderer[lights.Length];
        lightRestPosition = new Vector3[lights.Length];
        for (var i = 0; i < lights.Length; i++)
        {
            lightRenderers[i] = lights[i].GetComponentInChildren<Renderer>(true);
            lightRestPosition[i] = lights[i].localPosition;
        }
    }

    private static Transform[] Collect(Transform holder)
    {
        if (holder == null)
        {
            return System.Array.Empty<Transform>();
        }

        var found = new Transform[holder.childCount];
        for (var i = 0; i < holder.childCount; i++)
        {
            found[i] = holder.GetChild(i);
        }

        return found;
    }

    // Deterministic and allocation free, unlike a System.Random per spawn.
    private static float Hash01(int seed, int salt)
    {
        unchecked
        {
            var h = (uint)(seed * 73856093) ^ (uint)(salt * 19349663);
            h ^= h >> 13;
            h *= 0x85ebca6b;
            h ^= h >> 16;
            return (h & 0xFFFFFF) / (float)0x1000000;
        }
    }
}
