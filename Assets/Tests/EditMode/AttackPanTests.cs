using NUnit.Framework;

public class AttackPanTests
{
    [Test]
    public void TheWarningIsCentredInEveryLane()
    {
        foreach (AttackLane lane in System.Enum.GetValues(typeof(AttackLane)))
        {
            Assert.AreEqual(0f, AttackPan.For(AttackPhase.Warning, lane), lane.ToString());
        }
    }

    [Test]
    public void TheLaterCuesLeanIntoTheLane()
    {
        foreach (var phase in new[] { AttackPhase.Telegraph, AttackPhase.Locked })
        {
            Assert.Less(AttackPan.For(phase, AttackLane.Left), 0f, phase.ToString());
            Assert.Greater(AttackPan.For(phase, AttackLane.Right), 0f, phase.ToString());
            Assert.AreEqual(0f, AttackPan.For(phase, AttackLane.Centre), phase.ToString());
        }
    }

    [Test]
    public void TheWidthIsTheSameForEveryCueAfterTheWarning()
    {
        Assert.AreEqual(AttackPan.Width, AttackPan.For(AttackPhase.Telegraph, AttackLane.Right));
        Assert.AreEqual(AttackPan.Width, AttackPan.For(AttackPhase.Locked, AttackLane.Right));
        Assert.AreEqual(-AttackPan.Width, AttackPan.For(AttackPhase.Telegraph, AttackLane.Left));
        Assert.AreEqual(-AttackPan.Width, AttackPan.For(AttackPhase.Locked, AttackLane.Left));
    }

    [Test]
    public void LeftAndRightAreMirrorImages()
    {
        Assert.AreEqual(
            -AttackPan.For(AttackPhase.Locked, AttackLane.Left),
            AttackPan.For(AttackPhase.Locked, AttackLane.Right));
    }

    [Test]
    public void NothingOutsideTheCuesPans()
    {
        foreach (var phase in new[] { AttackPhase.Idle, AttackPhase.Fire, AttackPhase.Resolve, AttackPhase.Cooldown })
        {
            Assert.AreEqual(0f, AttackPan.For(phase, AttackLane.Right), phase.ToString());
        }
    }

    [Test]
    public void ThePanStaysInsideTheStereoField()
    {
        Assert.Less(AttackPan.Width, 1f);
        Assert.Greater(AttackPan.Width, 0f);
    }
}
