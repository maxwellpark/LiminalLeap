using UnityEngine;

// Fog, ambient and a flickering key light. Self-provisioning like the other managers.
public class MoodLighting : Singleton<MoodLighting>, IRunResettable
{
    [SerializeField] private Color fogColour = new(0.08f, 0.09f, 0.11f);
    [SerializeField] private float fogDensity = 0.018f;
    [SerializeField] private Color ambient = new(0.16f, 0.16f, 0.2f);
    [SerializeField] private Color keyColour = new(0.85f, 0.82f, 0.7f);
    [SerializeField] private float keyIntensity = 0.9f;

    [Header("Flicker")]
    [SerializeField] private bool reducedFlashing;          // accessibility: drift only, no dips
    [SerializeField] private float flickerDepth = 0.12f;
    [SerializeField] private float flickerSpeed = 3f;
    [SerializeField] private float responsiveness = 9f;     // how fast intensity chases its target

    [Header("Light as a resource")]
    [SerializeField] private LightFront.Settings lightFront = new();

    // A test pilot with the lights stalled, so the dark can be checked without outrunning them.
    private static readonly LightFront.Settings StalledFront = new() { Speed = 0f, HeadStart = 0f, FadeRange = 45f, Recovery = 1f };

    private LightFront.Settings FrontSettings => Pilot.Dark ? StalledFront : lightFront;
    [SerializeField, Range(0f, 1f)] private float darkFloor = 0.12f;   // key light left in the dark
    [SerializeField] private float darkFog = 2.6f;                     // fog multiplier when fully dark

    [Header("Calm")]
    [SerializeField] private float calmLift = 1.5f;      // brighter through a breath
    [SerializeField] private float calmSettle = 1.2f;    // how fast it eases either way

    [Header("Dropouts")]
    [SerializeField] private float dropoutsPerSecond = 0.08f; // roughly one every 12s
    [SerializeField] private float dropoutSeconds = 0.12f;
    [SerializeField, Range(0f, 1f)] private float dropoutFloor = 0.45f;
    [SerializeField] private float dropoutCooldown = 4f;      // never two in quick succession

    private Light key;
    private CeilingLights ceiling;
    private float dropout = 1f;
    private float front;
    private float calm;
    private float dropoutRemaining;
    private float nextDropoutAllowed;
    private float noiseSeed;

    // Read by the vignette and the pursuer too.
    public float Darkness { get; private set; }

    // 1 lit, lower through a dropout, and how far into a calm breath; read by the hum.
    public float Dropout => dropout;
    public float Calm => calm;

    // How many dropouts have begun, for the page to check against the hum.
    public int Dropouts { get; private set; }

    public void ResetForNewRun()
    {
        front = LightFront.Start(FrontSettings);
        Darkness = 0f;

        var place = Places.ForRun();
        if (place != null)
        {
            fogColour = place.Fog;
            fogDensity = place.FogDensity;
            ambient = place.Ambient;
            keyColour = place.Light;
        }

        // Init applies these itself once the key light exists.
        if (key == null)
        {
            return;
        }

        RenderSettings.fogColor = fogColour;
        RenderSettings.fogDensity = fogDensity;
        RenderSettings.ambientLight = ambient;
        key.color = keyColour;

        var cam = Camera.main;
        if (cam != null)
        {
            cam.backgroundColor = fogColour;
        }
    }

    public override void Init()
    {
        ResetForNewRun();

        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogColor = fogColour;
        RenderSettings.fogDensity = fogDensity;
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = ambient;
        FloorSheen.Install();

        key = FindFirstObjectByType<Light>();
        if (key == null)
        {
            var go = new GameObject("KeyLight");
            key = go.AddComponent<Light>();
        }

        key.type = LightType.Directional;
        key.color = keyColour;
        key.intensity = keyIntensity;
        key.transform.rotation = Quaternion.Euler(48f, -28f, 0f);

        noiseSeed = 13.7f;

        // Camera has to clear to the fog colour or the horizon reads as a hard edge.
        var cam = Camera.main;
        if (cam != null)
        {
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = fogColour;
        }
    }

    private void Update()
    {
        var dt = Time.deltaTime;

        // Before the key check, since the pursuer and vignette read Darkness too.
        StepLight(dt);

        if (key == null)
        {
            return;
        }

        // Perlin, not Random: drift reads as dread, strobing as a bug.
        var wanted = PlayerTrackMovement.InCalm ? 1f : 0f;
        calm = Mathf.MoveTowards(calm, wanted, calmSettle * dt);

        var wobble = Mathf.PerlinNoise(noiseSeed, Time.time * flickerSpeed) - 0.5f;

        // Either the scene or the player can turn it on.
        var reduced = reducedFlashing || PlayerOptions.ReducedFlashing;

        // Steadier as well as brighter through a calm stretch.
        var depth = (reduced ? flickerDepth * 0.4f : flickerDepth) * Mathf.Lerp(1f, 0.25f, calm);
        var target = keyIntensity
            * Mathf.Lerp(1f, calmLift, calm)
            * Mathf.Lerp(1f, darkFloor, Darkness)
            * (1f + wobble * depth * 2f);

        // No dropouts mid breath, for the same reason.
        if (!reduced && calm < 0.5f)
        {
            dropout = DropoutMultiplier(dt);
            target *= dropout;
        }
        else
        {
            dropout = 1f;
        }

        // Chased, not assigned, or it strobes.
        key.intensity = Mathf.Lerp(key.intensity, target, responsiveness * dt);

        // The strips' own lights flicker and drop out with the key, and follow its calm lift.
        ceiling ??= new GameObject("CeilingLights").AddComponent<CeilingLights>();
        ceiling.Step(dt, keyColour, Mathf.Lerp(1f, calmLift, calm) * dropout,
            Features.On(Feature.LightAsResource) ? front : -1f, FrontSettings, reduced);
    }

    private void StepLight(float dt)
    {
        if (!Features.On(Feature.LightAsResource))
        {
            Darkness = 0f;
            RenderSettings.fogDensity = fogDensity;
            return;
        }

        var travelled = PlayerTrackMovement.DistanceCovered;

        if (front <= 0f)
        {
            front = LightFront.Start(FrontSettings);
        }

        front = LightFront.Advance(front, dt, travelled, FrontSettings);
        Darkness = LightFront.Darkness(travelled, front, FrontSettings);

        // Fog closes in too, so you lose the corridor, not just brightness.
        RenderSettings.fogDensity = Mathf.Lerp(fogDensity, fogDensity * darkFog, Darkness);
    }

    private float DropoutMultiplier(float dt)
    {
        if (dropoutRemaining > 0f)
        {
            dropoutRemaining -= dt;
            return dropoutFloor;
        }

        if (Time.time < nextDropoutAllowed)
        {
            return 1f;
        }

        // Per second, not per frame, or the flicker rate depends on the framerate.
        // The test pilot gets more of them, so a short lap shows one.
        var rate = Pilot.On ? dropoutsPerSecond * 5f : dropoutsPerSecond;
        if (Random.value < rate * dt)
        {
            Dropouts++;
            dropoutRemaining = dropoutSeconds;
            nextDropoutAllowed = Time.time + dropoutCooldown;
            return dropoutFloor;
        }

        return 1f;
    }
}
