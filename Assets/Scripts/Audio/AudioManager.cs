using Events;
using UnityEngine;
using EventType = Events.EventType;

// Spawns itself if the scene has none. Leave authored empty to stay procedural.
public class AudioManager : Singleton<AudioManager>
{
    protected override EventType[] EventTypes => new[] { EventType.Death };

    [SerializeField] private AuthoredAudioLibrary authored;
    [SerializeField, Range(0f, 1f)] private float sfxVolume = 0.7f;
    [SerializeField, Range(0f, 1f)] private float windVolume = 0.14f;
    [SerializeField, Range(0f, 1f)] private float windFloor = 0.25f; // audible when stood still
    [SerializeField] private float windPitchAtSpeed = 0.35f;
    [SerializeField, Range(0f, 1f)] private float stepVolume = 0.3f;    // relative to the landing thud
    [SerializeField, Range(0f, 0.2f)] private float stepPitchSpread = 0.04f; // left foot lower

    [Header("Dread")]
    [SerializeField, Range(0f, 1f)] private float dreadVolume = 0.5f;
    [SerializeField] private float dreadPitchAtContact = 0.45f;
    [SerializeField, Range(0f, 1f)] private float windDuckedByDread = 0.75f;

    [Header("Pickup combo")]
    [SerializeField] private float comboWindow = 1.6f;  // gap that resets the run of pickups
    [SerializeField] private int comboSteps = 8;        // pitch stops climbing after this
    [SerializeField] private float semitonesPerStep = 1f;

    private IAudioLibrary library;
    private AudioSource sfx;
    private AudioSource cues;     // the pursuer's cues, panned to the lane it leans into
    private AudioSource pickup;   // its own source: PlayOneShot uses the source pitch
    private AudioSource landing;  // likewise, pitched by the floor
    private AudioSource steps;    // and again: a step can land while a landing still rings
    private AudioSource wind;
    private AudioSource dread;
    private AudioSource hum;
    private float humRunning;
    private float humLow = 1f;
    private float humHigh;
    private float pitchLow = 9f;
    private float pitchHigh;
    private string humMarked;
    private Pursuer pursuer;
    private int combo;
    private float lastPickupAt = -999f;

    public override void Init()
    {
        library = authored != null ? authored : new ProceduralAudioLibrary();
        PlayerOptions.ApplyVolume();

        EnsureListener();

        sfx = gameObject.AddComponent<AudioSource>();
        sfx.playOnAwake = false;

        cues = gameObject.AddComponent<AudioSource>();
        cues.playOnAwake = false;

        pickup = gameObject.AddComponent<AudioSource>();
        pickup.playOnAwake = false;

        landing = gameObject.AddComponent<AudioSource>();
        landing.playOnAwake = false;

        steps = gameObject.AddComponent<AudioSource>();
        steps.playOnAwake = false;

        dread = gameObject.AddComponent<AudioSource>();
        dread.clip = library.Get(Sound.Dread);
        dread.loop = true;
        dread.volume = 0f;
        dread.Play();

        hum = gameObject.AddComponent<AudioSource>();
        hum.clip = library.Get(Sound.Hum);
        hum.loop = true;
        hum.volume = 0f;
        hum.Play();

        wind = gameObject.AddComponent<AudioSource>();
        wind.clip = library.Get(Sound.Wind);
        wind.loop = true;
        wind.volume = 0f;
        wind.Play();
    }

    public void Play(Sound sound)
    {
        if (sfx != null)
        {
            sfx.PlayOneShot(library.Get(sound), sfxVolume);
        }
    }

    // The pan comes from the lane; the page mark is kept when muted.
    public void PlayCue(Sound sound, AttackPhase phase, AttackLane lane)
    {
        var pan = AttackPan.For(phase, lane);
        PageReady.Pan($"{phase}:{lane}:{pan.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture)}");

        if (cues != null)
        {
            cues.panStereo = pan;
            cues.PlayOneShot(library.Get(sound), sfxVolume);
        }
    }

    public void PlayLand(float pitch, float volume)
    {
        if (landing != null)
        {
            landing.pitch = pitch;
            landing.PlayOneShot(library.Get(Sound.Land), sfxVolume * volume);
        }
    }

    public void PlayStep(float pitch, float volume, bool leftFoot)
    {
        if (steps != null)
        {
            steps.pitch = pitch * (leftFoot ? 1f - stepPitchSpread : 1f + stepPitchSpread);
            steps.PlayOneShot(library.Get(Sound.Step), sfxVolume * stepVolume * volume);
        }
    }

    // Returns how many pickups deep the run is, so the toast can say so too.
    public int PlayPickup()
    {
        combo = Time.time - lastPickupAt > comboWindow ? 1 : Mathf.Min(combo + 1, comboSteps);
        lastPickupAt = Time.time;

        if (pickup != null)
        {
            pickup.pitch = Mathf.Pow(2f, (combo - 1) * semitonesPerStep / 12f);
            pickup.PlayOneShot(library.Get(Sound.Pickup), sfxVolume);
        }

        return combo;
    }

    protected override void OnDeath(OnDeathEvent evt)
    {
        combo = 0;
        lastPickupAt = -999f;

        if (evt.Outcome == RunOutcome.Abandoned)
        {
            return;
        }

        Play(evt.Outcome switch
        {
            RunOutcome.Banked => Sound.Bank,
            RunOutcome.Completed => Sound.Success,
            _ => Sound.Death,
        });
    }

    private void Update()
    {
        if (wind == null)
        {
            return;
        }

        var t = PlayerTrackMovement.SpeedFraction;
        var target = windVolume * Mathf.Lerp(windFloor, 1f, t);

        // Quieter as it closes, rather than louder.
        target *= 1f - windDuckedByDread * Dread();

        wind.volume = Mathf.Lerp(wind.volume, target, 2f * Time.deltaTime);
        wind.pitch = 1f + windPitchAtSpeed * t;

        DriveDread();
        DriveHum();
    }

    // Quick to follow, or a 0.12 s dropout would pass unheard. Off between runs, like the dread.
    private void DriveHum()
    {
        if (hum == null)
        {
            return;
        }

        var mood = MoodLighting.Instance;
        var wanted = PlayerTrackMovement.Running && mood != null
            ? HumModel.For(mood.Darkness, mood.Dropout, mood.Calm)
            : HumModel.For(0f, 0f, 0f);

        hum.volume = Mathf.Lerp(hum.volume, wanted.Volume, 14f * Time.deltaTime);
        hum.pitch = Mathf.Lerp(hum.pitch, wanted.Pitch, 14f * Time.deltaTime);

        // What the page checks: the range the hum covers once a run is under way, so a
        // dropout shows as the low end sitting well under the high end.
        if (!Pilot.On)
        {
            return;
        }

        humRunning = PlayerTrackMovement.Running ? humRunning + Time.deltaTime : 0f;
        if (humRunning < 3f)
        {
            humLow = 1f;
            humHigh = 0f;
            pitchLow = 9f;
            pitchHigh = 0f;
            return;
        }

        humLow = Mathf.Min(humLow, hum.volume);
        humHigh = Mathf.Max(humHigh, hum.volume);
        pitchLow = Mathf.Min(pitchLow, hum.pitch);
        pitchHigh = Mathf.Max(pitchHigh, hum.pitch);

        var mark = $"{humLow:0.00}:{humHigh:0.00}:{pitchLow:0.00}:{pitchHigh:0.00}";
        if (mark != humMarked)
        {
            humMarked = mark;
            PageReady.Hum(mark);
        }
    }

    // Hearing it approach makes raising the mirror a decision.
    private void DriveDread()
    {
        if (dread == null)
        {
            return;
        }

        var near = Dread();

        // Squared, so it stays almost silent at distance and swells late.
        dread.volume = Mathf.Lerp(dread.volume, dreadVolume * near * near, 2.5f * Time.deltaTime);
        dread.pitch = 1f + dreadPitchAtContact * near;
    }

    // Off between runs, or it hangs over the summary.
    private float Dread()
    {
        if (!PlayerTrackMovement.Running)
        {
            return 0f;
        }

        pursuer = pursuer != null ? pursuer : Pursuer.Instance;
        return pursuer != null ? pursuer.Proximity : 0f;
    }

    // Nothing is audible without one, and the scene currently has none.
    private static void EnsureListener()
    {
        if (FindFirstObjectByType<AudioListener>() != null)
        {
            return;
        }

        var cam = Camera.main;
        if (cam != null)
        {
            cam.gameObject.AddComponent<AudioListener>();
        }
    }
}
