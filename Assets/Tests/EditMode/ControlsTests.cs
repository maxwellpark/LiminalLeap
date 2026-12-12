using NUnit.Framework;

public class ControlsTests
{
    [Test]
    public void TheTitleNamesEveryKeyARunUses()
    {
        // Each key beside its action, so a key moved to the wrong action fails too.
        foreach (var pair in new[]
        {
            "A D  STEER", "SPACE  JUMP", "SHIFT OR Q  LOOK BEHIND", "E  EXIT", "HOLD R  START OVER", "P  PAUSE", "K  PHOTO",
        })
        {
            StringAssert.Contains(pair, Controls.Summary, pair);
        }
    }

    [Test]
    public void TheTitleWarnsOfFlashingAndSaysHowToTurnItDown()
    {
        StringAssert.Contains("FLICKER", Controls.Flashing(false, false));
        StringAssert.Contains(Controls.ReducedFlashing + "  REDUCED FLASHING  OFF", Controls.Flashing(false, false));
        StringAssert.Contains(Controls.ReducedFlashing + "  REDUCED FLASHING  ON", Controls.Flashing(true, false));
        StringAssert.Contains(Controls.Mute + "  SOUND  ON", Controls.Flashing(false, false));
        StringAssert.Contains(Controls.Mute + "  SOUND  OFF", Controls.Flashing(false, true));
    }

    [Test]
    public void TheTitleSaysHowToTurnTheColourGradeOff()
    {
        StringAssert.Contains(Controls.Grade + "  COLOUR GRADE  ON", Controls.Flashing(false, false));
        StringAssert.Contains(Controls.Grade + "  COLOUR GRADE  ON", Controls.Flashing(false, false, true));
        StringAssert.Contains(Controls.Grade + "  COLOUR GRADE  OFF", Controls.Flashing(false, false, false));
    }

    [Test]
    public void EveryKeyIsDistinct()
    {
        var keys = new[]
        {
            Controls.Jump, Controls.LookBack, Controls.LookBackAlso, Controls.Leave, Controls.Restart,
            Controls.Pause, Controls.Daily, Controls.ReducedFlashing, Controls.ToTitle, Controls.Mute, Controls.Grade,
        };
        CollectionAssert.AllItemsAreUnique(keys);
    }
}
