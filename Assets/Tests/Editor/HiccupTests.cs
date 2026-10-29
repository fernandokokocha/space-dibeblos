using NUnit.Framework;
using UnityEngine;

public class HiccupTests
{
    [TestCase(0f, false)]
    [TestCase(.999f, false)]
    [TestCase(1f, true)]
    [TestCase(1.999f, true)]
    [TestCase(2f, false)]
    [TestCase(8.999f, false)]
    [TestCase(9f, true)]
    [TestCase(9.999f, true)]
    [TestCase(10f, false)]
    public void Rhythm_AlternatesOneSecondMovingAndStuckForFiveStops(float elapsed, bool stuck)
    {
        var rhythm = new HiccupRhythm(10f, 1f, 1f);

        Assert.That(rhythm.IsStuck(elapsed), Is.EqualTo(stuck));
        Assert.That(rhythm.IsFinished(elapsed), Is.EqualTo(elapsed >= 10f));
    }

    [Test]
    public void Stuck_BlocksOrdinaryMovementButNotShootingOrDash()
    {
        Assert.That(HiccupRestrictions.AllowsMovement(true), Is.False);
        Assert.That(HiccupRestrictions.AllowsShooting(true), Is.True);
        Assert.That(HiccupRestrictions.AllowsDash(true), Is.True);
        Assert.That(PlayerMovement.CalculateMovement(Vector2.right, 6f, 1f, true),
            Is.EqualTo(Vector3.zero));

        GameObject player = new GameObject("Virus");
        try
        {
            Stats stats = player.AddComponent<Stats>();
            stats.dashUnlocked = true;
            stats.dashDistance = 3f;
            stats.dashRecharge = 4f;
            var dash = new DashAbility(stats);

            Assert.That(dash.TryStart(Vector2.right, 0f), Is.True,
                "the movement lock is deliberately outside DashAbility");
            Assert.That(dash.Advance(.05f, out Vector3 movement), Is.True);
            Assert.That(movement.magnitude, Is.GreaterThan(0f));
        }
        finally
        {
            Object.DestroyImmediate(player);
        }
    }
}
