using System.Collections;
using Events;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class StoryTests
{
    private RunFixture fixture;
    private RunOutcome? outcome;
    private int savedPlace;

    [SetUp]
    public void SetUp()
    {
        RunFixture.IsolateFlags();
        Features.Override(Feature.ExitDoors, true);

        savedPlace = SaveStore.Data.StoryPlace;
        SaveStore.Data.StoryPlace = 0;
        RunMode.ChooseStory();

        outcome = null;
        GameManager.EventService.Add<OnDeathEvent>(OnEnded);

        fixture = new RunFixture();
        fixture.Build();
    }

    [TearDown]
    public void TearDown()
    {
        GameManager.EventService.Remove<OnDeathEvent>(OnEnded);
        fixture.Teardown();

        SaveStore.Data.StoryPlace = savedPlace;
        SaveStore.Save();
        RunMode.ChooseFree();
        Features.ClearOverrides();
        Features.ClearPlace();
    }

    private void OnEnded(OnDeathEvent evt)
    {
        outcome = evt.Outcome;
    }

    [UnityTest]
    public IEnumerator ARunTakesOnItsPlace()
    {
        yield return null;
        yield return null;

        var office = Places.Story[0];
        Assert.AreEqual(office.Fog, RenderSettings.fogColor, "the office's fog was not applied");
        Assert.IsFalse(Features.On(Feature.LightAsResource), "the office has no light rule");
    }

    [UnityTest]
    public IEnumerator TakingTheExitMovesOnToTheNextPlace()
    {
        fixture.AddExit(2.8f, 3);
        var best = SaveStore.Data.HighScore;
        var furthest = SaveStore.Data.FurthestDistance;

        var guard = 0f;
        while (outcome == null && guard < 8f)
        {
            fixture.Input.Horizontal = 1f;
            fixture.Input.PressBank();
            fixture.Input.Tick();
            guard += Time.deltaTime;
            yield return null;
        }

        Assert.AreEqual(RunOutcome.Banked, outcome, "never got out of the office");
        Assert.AreEqual(best, SaveStore.Data.HighScore, "a hidden story score reached the arcade's best");
        Assert.AreEqual(furthest, SaveStore.Data.FurthestDistance, "a story run reached the arcade's records");
        fixture.Input.Horizontal = 0f;

        var deadline = Time.realtimeSinceStartup + 4f;
        while (PlayerTrackMovement.DistanceCovered > 1f && Time.realtimeSinceStartup < deadline)
        {
            RunSummary.GetInstance().Dismiss();
            fixture.Input.Tick();
            yield return null;
        }

        var school = Places.Story[1];
        Assert.AreEqual(1, SaveStore.Data.StoryPlace, "the story did not move on");
        Assert.IsTrue(Features.On(Feature.LightAsResource), "the school's rule did not apply");
        Assert.AreEqual(school.Fog, RenderSettings.fogColor, "the school's fog did not apply");
    }

    [UnityTest]
    public IEnumerator TheStoryHidesTheArcadeHud()
    {
        var hud = new GameObject("Hud").AddComponent<UIManager>();
        yield return null;
        yield return null;

        Assert.IsFalse(hud.HudVisible, "score and speed should be hidden in the story");
    }

    [UnityTest]
    public IEnumerator DyingInTheStoryFilesTheVisitThenGoesBackIn()
    {
        yield return null;
        fixture.AddHazardAhead();

        var sawCard = false;
        var died = false;
        var deadline = Time.realtimeSinceStartup + 6f;
        while (Time.realtimeSinceStartup < deadline)
        {
            died |= outcome == RunOutcome.Died;
            var summary = RunSummary.GetInstance();
            if (summary.WaitingForInput)
            {
                sawCard = true;
                summary.Dismiss();
            }

            if (died && sawCard && PlayerTrackMovement.DistanceCovered < 1f)
            {
                break;
            }

            fixture.Input.Tick();
            yield return null;
        }

        Assert.IsTrue(died, "never hit the hazard");
        Assert.IsTrue(sawCard, "the story showed no card for the visit");
        Assert.AreEqual(1, SaveStore.Data.Visits, "the visit was not filed once");
        StringAssert.StartsWith("STRUCK AT", SaveStore.Data.VisitNotes[0]);
        Assert.Less(PlayerTrackMovement.DistanceCovered, 1f, "the office did not restart");
        Assert.AreEqual(0, SaveStore.Data.StoryPlace, "dying should not move the story");
    }

    [UnityTest]
    public IEnumerator TheStoryExitDoesNotTalkAboutScore()
    {
        fixture.AddExit(2.8f, 3);

        var guard = 0f;
        var toasts = ToastManager.GetInstance();
        while (!AtTheDoor(toasts.LastMessage) && guard < 8f)
        {
            fixture.Input.Horizontal = 1f;
            fixture.Input.Tick();
            guard += Time.deltaTime;
            yield return null;
        }

        Assert.IsTrue(AtTheDoor(toasts.LastMessage), "never reached the exit");
        StringAssert.Contains("open", toasts.LastMessage);
        StringAssert.DoesNotContain("leave with", toasts.LastMessage);
    }

    // Other toasts, like the mirror hint, can arrive first.
    private static bool AtTheDoor(string message)
    {
        return message != null && (message.Contains("open") || message.Contains("leave"));
    }

    [UnityTest]
    public IEnumerator ArcadeToastsStayQuietInTheStory()
    {
        yield return null;
        var toasts = ToastManager.GetInstance();

        toasts.ShowArcade("Near miss   x1.5");

        Assert.AreNotEqual("Near miss   x1.5", toasts.LastMessage);
    }
}
