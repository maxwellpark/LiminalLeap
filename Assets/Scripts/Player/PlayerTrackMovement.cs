using Events;
using UnityEngine;

// On-rails runner. Kinematic along the track so movement and the jump arc can't fight.
[RequireComponent(typeof(Rigidbody))]
public class PlayerTrackMovement : MonoBehaviour
{
    [Header("Speed")]
    [SerializeField] private float startingSpeed = 8f;
    [SerializeField] private float minSpeed = 4f;
    [SerializeField] private float maxSpeed = 32f;
    [SerializeField] private float acceleration = 1.4f;   // ramp toward maxSpeed, units/s^2
    [SerializeField] private float turnResponse = 6f;     // heading ease rate, higher is snappier

    [Header("Calm")]
    [SerializeField] private float calmSpeed = 7f;   // below minSpeed on purpose: the floor drops
    [SerializeField] private float calmEase = 5f;

    [Header("Strafe")]
    [SerializeField] private float strafeSpeed = 8f;
    [SerializeField] private float strafeAccel = 60f;     // units/s^2, ramp in and out
    [SerializeField] private float strafeLimit = 3f;      // half the usable track width
    [SerializeField] private float strafeTiltDegrees = 8f;

    [Header("Jump")]
    [SerializeField] private float jumpHeight = 2.2f;
    [SerializeField] private float jumpUpTime = 0.32f;    // time to apex on a full jump
    [SerializeField] private float jumpBuffer = 0.15f;    // press slightly early, still fires on land
    [SerializeField, Range(0.1f, 1f)] private float shortHopCut = 0.45f; // release early = shorter hop

    [Header("Feel")]
    [SerializeField] private float baseFov = 60f;
    [SerializeField] private float maxFovBoost = 24f;

    [Header("Score")]
    [SerializeField] private float speedMultiplierBonus = 1.5f; // extra multiplier at full speed
    [SerializeField] private float nearMissDecayPerSecond = 0.25f;
    [SerializeField] private float maxNearMissBonus = 3f;

    [Header("Restart")]
    [SerializeField] private float restartHold = 0.6f;    // held, because R sits next to E

    [Header("Juice")]
    [SerializeField] private float pickupFovKick = 7f;
    [SerializeField] private float fovKickDecay = 4f;
    [SerializeField] private CameraShakeSettings deathShake = new() { Amplitude = 0.35f, Duration = 0.5f };
    [SerializeField] private float deathTimeScale = 0.25f;
    [SerializeField] private float deathPause = 0.75f;
    [SerializeField] private float completePause = 1.3f;  // long enough for the sting to land
    [SerializeField] private float abandonPause = 0.35f;  // a restart is a cut, not a beat
    [SerializeField] private float lapFade = 0.35f;       // through an exit to the next lap
    [SerializeField] private float bobHeight = 0.07f;
    [SerializeField] private float bobStridesPerSecond = 3.4f; // at full speed
    [SerializeField] private float bobRollDegrees = 0.9f;
    [SerializeField] private float landingDip = 0.12f;

    public static float CurrentSpeed { get; private set; }
    public static float DistanceCovered { get; private set; }
    public static Vector3 Position { get; private set; }

    // Centreline position, before strafe, jump and bob. Lane is measured from here.
    public static Vector3 TrackCentre { get; private set; }

    // False between runs and while paused.
    public static bool Running => live && !PauseMenu.Paused;
    private static bool live;

    // 0 at starting speed, 1 at the cap. Saves everything else hardcoding maxSpeed.
    public static float SpeedFraction { get; private set; }

    public static float Score { get; private set; }

    // Read by the summary after the run ends, so it's only cleared when the next one starts.
    public static RunStrip Strip { get; } = new();

    // What the HUD shows of the distance; the true one still scores.
    public static DistanceReadout Readout { get; } = new();
    public static float Multiplier { get; private set; } = 1f;

    // Where you sit across the track, so the pursuer can aim at a lane without a reference.
    public static float Lane { get; private set; }

    // Read by the pursuer and the lighting too.
    public static bool InCalm { get; private set; }

    private readonly GhostRecorder ghostRecorder = new();
    private float runTime;
    private int exitsInside;
    private float nearMissBonus;

    private static TrackManager trackManager;
    private Rigidbody rb;
    private Camera camComponent;
    private Vector3 startingPosition;
    private Vector3 basePos;         // position on the track centre, before offsets
    private Quaternion trackRot;     // clean heading, kept separate from the display bank

    private float strafeOffset;
    private float strafeVel;
    private float tilt;
    // Linoleum until the first piece is read, so a run starts on the feel the game was tuned on.
    private FloorFeel footing = FloorFeel.For(Floor.Linoleum);
    private float bobPhase;
    [SerializeField] private float stepsAtStart = 3.2f;  // a jog's cadence at the start speed
    [SerializeField] private float stepsPerSecond = 4.5f; // a sprint's, at full speed
    private Stride stride;
    private int footfalls;
    private float bobOffset;
    private float bobRoll;
    private float dip;
    private float travelledThisFrame;
    private float fovBase;
    private float fovKick;
    private bool dying;
    private bool hadPiece;
    private float jumpOffset;
    private float jumpVy;
    private bool airborne;
    private float bufferedJumpAt = -999f;
    private float restartHeldFor;
    private bool restartArmed = true;

    private float Gravity => (2f * jumpHeight) / (jumpUpTime * jumpUpTime);
    private float InitialJumpVy => Gravity * jumpUpTime;
    private float SpeedT => Mathf.InverseLerp(startingSpeed, maxSpeed, CurrentSpeed);

    private void Start()
    {
        PageReady.Mark();
        if (Pilot.On && !(InputRouter.Source is PilotInput))
        {
            InputRouter.Source = new PilotInput(InputRouter.Source);
        }

        Places.Apply(Places.RulesForRun());
        MarkRun();

        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true; // we drive the transform; keep triggers, drop the physics fight
        trackManager = TrackManager.GetInstance();
        startingPosition = transform.position;
        basePos = transform.position;
        trackRot = transform.rotation;
        CurrentSpeed = startingSpeed;
        DistanceCovered = 0f;
        Score = 0f;
        Multiplier = 1f;
        SpeedFraction = 0f;
        Lane = 0f;
        InCalm = false;
        runTime = 0f;
        ghostRecorder.Reset();
        Strip.Reset();
        Readout.Reset();
        TrackCentre = basePos;
        live = true;

        if (Camera.main != null)
        {
            camComponent = Camera.main;
            fovBase = camComponent.fieldOfView;
        }

        // Spawned now, so their canvases exist before the first death.
        AudioManager.GetInstance();
        ToastManager.GetInstance();
        ScreenFade.GetInstance();
        ScreenGrain.GetInstance();
        PostPass.GetInstance();
        PhotoCapture.GetInstance();
        SpeedVignette.GetInstance();
        MoodLighting.GetInstance();
        DebugOverlay.GetInstance();
        RearView.GetInstance();
        Pursuer.GetInstance();
        UnobservedShifter.GetInstance();
        AttackPrompt.GetInstance();
        RunSummary.GetInstance();
        Onboarding.GetInstance();
        PauseMenu.GetInstance();
        PlaceCard.GetInstance().Show(Places.ForRun());
    }

    private void Update()
    {
        // Input still arrives while paused.
        if (dying || PauseMenu.Paused)
        {
            // Release can't be seen while paused, so drop the hold.
            if (PauseMenu.Paused)
            {
                restartHeldFor = 0f;
            }

            return;
        }

        var dt = Time.deltaTime;

        HandleJump(dt);
        AdvanceAlongTrack(dt);
        HandleStrafe(dt);

        HandleBob(dt);

        transform.SetPositionAndRotation(
            basePos + (trackRot * Vector3.right) * strafeOffset + Vector3.up * (jumpOffset + bobOffset - dip),
            trackRot * Quaternion.Euler(0f, 0f, -tilt + bobRoll));

        ApplyFeel(dt);

        Position = transform.position;
        TrackCentre = basePos;
        SpeedFraction = SpeedT;
        Lane = strafeOffset;

        runTime += dt;
        ghostRecorder.Sample(runTime, DistanceCovered);

        var mirror = RearView.Instance;
        if (mirror != null && mirror.IsRaised)
        {
            Strip.Mark(DistanceCovered, StretchMark.LookedBack);
        }

        if (exitsInside > 0 && InputRouter.Source.BankPressed)
        {
            TakeExit();
            return;
        }

        HandleRestart(dt);
    }

    // In a place with laps an exit is a call, and only the last right one gets you out.
    private void TakeExit()
    {
        var laps = StoryLaps.Current;
        if (laps == null || laps.Call(tookExit: true) == LapCall.Leave)
        {
            FinishRun(RunOutcome.Banked);
            return;
        }

        StartLap();
    }

    // Back to the start of the place for the next lap. Not a death, so nothing records it.
    public void StartLap()
    {
        if (!dying)
        {
            StartCoroutine(LapSequence());
        }
    }

    private System.Collections.IEnumerator LapSequence()
    {
        dying = true;
        live = false;

        ScreenFade.GetInstance().To(1f, lapFade);
        yield return new WaitForSecondsRealtime(lapFade);

        ResetRun(lap: true);
        ScreenFade.GetInstance().To(0f, lapFade);
        dying = false;
        live = true;
    }

    // Held, since R is next to E. Has to be let go between restarts.
    private void HandleRestart(float dt)
    {
        if (!InputRouter.Source.RestartHeld)
        {
            restartHeldFor = 0f;
            restartArmed = true;
            return;
        }

        if (!restartArmed)
        {
            return;
        }

        if (restartHeldFor <= 0f)
        {
            ToastManager.GetInstance().Show($"HOLD {Controls.Restart} TO START OVER");
        }

        restartHeldFor += dt;
        if (restartHeldFor < restartHold)
        {
            return;
        }

        restartArmed = false;
        restartHeldFor = 0f;
        FinishRun(RunOutcome.Abandoned);
    }

    private void HandleJump(float dt)
    {
        if (InputRouter.Source.JumpPressed)
        {
            bufferedJumpAt = Time.time;
        }

        if (!airborne && Time.time - bufferedJumpAt <= jumpBuffer)
        {
            airborne = true;
            jumpVy = InitialJumpVy;
            bufferedJumpAt = -999f;
            AudioManager.GetInstance().Play(Sound.Jump);
        }

        if (InputRouter.Source.JumpReleased && airborne && jumpVy > 0f)
        {
            jumpVy *= shortHopCut;
        }

        if (airborne)
        {
            jumpVy -= Gravity * dt;
            jumpOffset += jumpVy * dt;
            if (jumpOffset <= 0f)
            {
                jumpOffset = 0f;
                jumpVy = 0f;
                airborne = false;
                dip = landingDip;
                AudioManager.GetInstance().PlayLand(footing.LandPitch, footing.LandVolume);
                Stride().Landed(Time.time);
            }
        }
    }

    private void AdvanceAlongTrack(float dt)
    {
        // nothing to run along, so don't ramp speed or bank distance either
        travelledThisFrame = 0f;

        var piece = trackManager.GetClosestPiece(basePos);
        if (piece == null)
        {
            // Running out of track ends the run rather than stalling.
            if (hadPiece)
            {
                FinishRun(RunOutcome.Completed);
            }

            return;
        }

        hadPiece = true;
        footing = FloorFeel.For(piece.Floor);

        InCalm = Features.On(Feature.CalmSections) && piece.Calm;

        // Bypasses minSpeed, or the pace couldn't drop.
        CurrentSpeed = InCalm
            ? Mathf.MoveTowards(CurrentSpeed, calmSpeed, calmEase * dt)
            : Mathf.Clamp(Mathf.MoveTowards(CurrentSpeed, maxSpeed, acceleration * dt), minSpeed, maxSpeed);

        // Spill the remainder into the next piece, or boundaries stutter.
        var remaining = CurrentSpeed * dt;
        var guard = 0;

        while (remaining > 0f && piece != null && guard++ < 8)
        {
            var target = piece.GetEndPosition();
            var toEnd = Vector3.Distance(basePos, target);
            var step = Mathf.Min(remaining, toEnd);

            basePos = Vector3.MoveTowards(basePos, target, step);
            travelledThisFrame += step;
            remaining -= step;

            if (toEnd - step > 0.0001f)
            {
                break;
            }

            piece.Passed = true;
            piece.ShowBehind();
            Pilot.Passed(piece);
            MarkMap(piece);
            piece = trackManager.GetClosestPiece(basePos);
        }

        // Once per frame, not per piece crossed.
        if (piece != null)
        {
            // Exponential ease: no snap, and framerate independent.
            var blend = 1f - Mathf.Exp(-turnResponse * dt);
            trackRot = Quaternion.Slerp(trackRot, piece.transform.rotation, blend);
        }

        DistanceCovered += travelledThisFrame;
        Readout.Advance(DistanceCovered);

        // Pushing pace and skimming hazards both pay, so risk is worth taking.
        nearMissBonus = Mathf.Max(0f, nearMissBonus - nearMissDecayPerSecond * dt);
        Multiplier = 1f + speedMultiplierBonus * SpeedT + nearMissBonus;
        Score += travelledThisFrame * Multiplier;
    }

    private void HandleStrafe(float dt)
    {
        var input = InputRouter.Source.Horizontal; // A/D + arrows, decoupled from look
        strafeVel = Mathf.MoveTowards(strafeVel, input * strafeSpeed, strafeAccel * footing.Grip * dt);
        strafeOffset = Mathf.Clamp(strafeOffset + strafeVel * dt, -strafeLimit, strafeLimit);

        // stop the velocity winding up while pinned against a rail
        if (Mathf.Abs(strafeOffset) >= strafeLimit)
        {
            strafeVel = 0f;
        }

        // bank off actual movement, not raw input, so it eases with the strafe
        var lean = strafeSpeed > 0f ? strafeVel / strafeSpeed : 0f;
        tilt = Mathf.Lerp(tilt, lean * strafeTiltDegrees, 10f * dt);
    }

    private Stride Stride()
    {
        return stride ??= new Stride(stepsAtStart, stepsPerSecond);
    }

    // Driven off distance travelled, not time, so it stays in step with the speed.
    private void HandleBob(float dt)
    {
        if (airborne)
        {
            bobOffset = Mathf.Lerp(bobOffset, 0f, 12f * dt);
            bobRoll = Mathf.Lerp(bobRoll, 0f, 12f * dt);
        }
        else
        {
            var before = bobPhase;
            bobPhase += travelledThisFrame * bobStridesPerSecond;
            if (Stride().Step(before, bobPhase, Time.time, SpeedT))
            {
                footfalls++;
                AudioManager.GetInstance().PlayStep(footing.LandPitch, footing.LandVolume, (footfalls & 1) == 0);
            }
            bobOffset = -Mathf.Abs(Mathf.Sin(bobPhase)) * bobHeight * footing.Bob * SpeedT;
            bobRoll = Mathf.Cos(bobPhase * 0.5f) * bobRollDegrees * footing.Bob * SpeedT;
        }

        dip = Mathf.Lerp(dip, 0f, 8f * dt);
    }

    private void ApplyFeel(float dt)
    {
        if (camComponent == null)
        {
            return;
        }

        // Separate, or the lerp eats the kick.
        fovBase = Mathf.Lerp(fovBase, baseFov + maxFovBoost * SpeedT, 5f * dt);
        fovKick = Mathf.Lerp(fovKick, 0f, fovKickDecay * dt);
        camComponent.fieldOfView = fovBase + fovKick;
    }

    private void OnTriggerEnter(Collider other)
    {
        // Only an offer. Banking needs a press, since the exit sits in a dodge lane.
        if (other.GetComponent<ExitDoor>() != null)
        {
            exitsInside++;
            ToastManager.GetInstance().Show(Presentation.Arcade
                ? $"{Controls.Leave}   LEAVE WITH {Score:N0}"
                : $"{Controls.Leave}   EXIT");
            return;
        }

        if (other.CompareTag("KillFloor"))
        {
            KillPlayer(DeathCause.Floor);
            return;
        }

        if (other.GetComponent<Hazard>() != null)
        {
            KillPlayer(DeathCause.Hazard);
            return;
        }

        if (other.TryGetComponent<ITriggerable>(out var triggerable))
        {
            var result = triggerable.Trigger();
            if (triggerable is SpeedTriggerable)
            {
                CurrentSpeed = Mathf.Clamp(CurrentSpeed + result, minSpeed, maxSpeed);
                fovKick = pickupFovKick;
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.GetComponent<ExitDoor>() != null)
        {
            exitsInside = Mathf.Max(0, exitsInside - 1);
        }
    }

    // The pursuer reaching you ends the run the same way a hazard does.
    public static void Caught()
    {
        var player = FindFirstObjectByType<PlayerTrackMovement>();
        if (player != null)
        {
            player.KillPlayer(DeathCause.Pursuer);
        }
    }

    public void RegisterNearMiss(float reward)
    {
        nearMissBonus = Mathf.Min(nearMissBonus + reward, maxNearMissBonus);
        Strip.Mark(DistanceCovered, StretchMark.NearMiss);
        ToastManager.GetInstance().ShowArcade($"NEAR MISS   \u00D7{Multiplier:F1}");
    }

    public void KillPlayer(DeathCause cause)
    {
        // The test pilot plays on through anything, so a check can reach the laps behind it.
        if (Pilot.On)
        {
            return;
        }

        FinishRun(RunOutcome.Died, cause);
    }

    private void FinishRun(RunOutcome outcome, DeathCause cause = DeathCause.Hazard)
    {
        if (!dying)
        {
            StartCoroutine(EndSequence(outcome, cause));
        }
    }

    // Reset behind the wipe, so the respawn isn't a teleport.
    private System.Collections.IEnumerator EndSequence(RunOutcome outcome, DeathCause cause)
    {
        dying = true;
        live = false;

        // Written before the dispatch, so whoever saves on death writes this run's ghost.
        // Not for restarts, nor the story, whose laps would chase arcade runs as the ghost.
        if (outcome != RunOutcome.Abandoned && !RunMode.Story)
        {
            SaveStore.Data.Ghost = GhostTrace.Best(SaveStore.Data.Ghost, ghostRecorder.Build());
        }

        // Filed before the dispatch, so the summary and the save both see this visit.
        if (RunMode.Story && outcome != RunOutcome.Abandoned)
        {
            VisitLog.End(SaveStore.Data, outcome, cause, DistanceCovered);
        }

        GameManager.EventService.Dispatch(new OnDeathEvent(DistanceCovered, outcome, cause));

        // The outcome is reported by RunSummary, so no toast for it here.
        if (outcome == RunOutcome.Died)
        {
            CameraManager.GetInstance().Shake(deathShake);
            Time.timeScale = deathTimeScale; // slow motion is a death beat, not a win
        }

        var pause = outcome switch
        {
            RunOutcome.Died => deathPause,
            RunOutcome.Abandoned => abandonPause,
            _ => completePause,
        };
        ScreenFade.GetInstance().To(1f, pause * 0.8f);

        // Realtime, or the pause would stretch by however much we slowed the game.
        yield return new WaitForSecondsRealtime(pause);

        Time.timeScale = 1f;

        // Wait on the summary, so going again is a choice.
        var summary = RunSummary.GetInstance();
        while (summary != null && summary.WaitingForInput)
        {
            yield return null;
        }

        // Out of a place moves the story on, and out of the last one ends it.
        if (outcome == RunOutcome.Banked && RunMode.Story)
        {
            var finished = Places.Advance(SaveStore.Data);
            SaveStore.Save();

            if (finished)
            {
                Time.timeScale = 1f;
                PauseMenu.LoadTitle();
                yield break;
            }
        }

        ResetRun();
        ScreenFade.GetInstance().To(0f, 0.35f);
        PlaceCard.GetInstance().Show(Places.ForRun());
        dying = false;
        live = true;
    }

    private void OnEnable()
    {
        GameManager.EventService.Add<OnAttackDodgedEvent>(OnDodged);
    }

    // Nothing should be able to leave the game in slow motion.
    private void OnDisable()
    {
        GameManager.EventService.Remove<OnAttackDodgedEvent>(OnDodged);
        live = false;

        if (dying)
        {
            Time.timeScale = 1f;
            dying = false;
        }
    }

    // Score hangs off the dodge, never off raising the mirror.
    private void OnDodged(OnAttackDodgedEvent evt)
    {
        var pursuer = Pursuer.Instance;
        var reward = pursuer != null ? pursuer.AttackConfig.ScoreRewardOnDodge : 0f;

        Score += reward * Multiplier;
        Strip.Mark(DistanceCovered, StretchMark.Dodged);
        fovKick = pickupFovKick;
        ToastManager.GetInstance().ShowArcade($"AVOIDED   +{reward * Multiplier:F0}");
    }

    // Saved with the run, at its end, not per piece.
    private static void MarkMap(TrackPiece piece)
    {
        var place = RunMode.Story ? Places.ForRun() : null;
        if (place == null || !piece.InFixedLap)
        {
            return;
        }

        var map = SaveStore.Data.Map(place.Id);
        if (MapMarker.Passed(map, piece.Ordinal, piece.Floor, piece.Landmark, piece.Anomaly, piece.IsFork) > 0)
        {
            PageReady.MapMarks(map.Marks.Count);
        }
    }

    private void ResetRun(bool lap = false)
    {
        Places.Apply(Places.RulesForRun());
        if (lap)
        {
            PageReady.Lap();
        }
        else
        {
            MarkRun();
        }

        trackManager.ResetRun();
        basePos = startingPosition;
        TrackCentre = basePos;
        trackRot = Quaternion.identity;
        strafeOffset = 0f;
        jumpOffset = 0f;
        jumpVy = 0f;
        airborne = false;
        hadPiece = false;
        footing = FloorFeel.For(Floor.Linoleum);
        DistanceCovered = 0f;
        Score = 0f;
        nearMissBonus = 0f;
        Multiplier = 1f;
        Lane = 0f;
        InCalm = false;
        runTime = 0f;
        exitsInside = 0;
        restartHeldFor = 0f;
        restartArmed = false; // R also dismisses the summary, so it must come up before it counts
        ghostRecorder.Reset();
        Strip.Reset();
        Readout.Reset();
        CurrentSpeed = startingSpeed;
        transform.SetPositionAndRotation(startingPosition, Quaternion.identity);
    }

    private static void MarkRun()
    {
        var mode = RunMode.Story ? "story" : RunMode.Daily ? "daily" : "free";
        var place = Places.ForRun();
        PageReady.Run(mode, place != null ? place.Id : "none");
    }
}
