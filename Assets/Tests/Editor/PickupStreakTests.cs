using NUnit.Framework;

public class PickupStreakTests
{
    [Test]
    public void QuickPickupsClimbTheScaleAndStopAtTheTop()
    {
        PickupStreak streak = new PickupStreak(new[] { 0, 2, 4, 5, 7 }, 0.5f);

        int[] semitones = { streak.Next(10f), streak.Next(10.2f), streak.Next(10.4f), streak.Next(10.6f), streak.Next(10.8f), streak.Next(11f) };

        Assert.That(semitones, Is.EqualTo(new[] { 0, 2, 4, 5, 7, 7 }));
    }

    [Test]
    public void APauseStartsAgainFromTheBaseTone()
    {
        PickupStreak streak = new PickupStreak(new[] { 0, 2, 4 }, 0.5f);
        streak.Next(10f);
        streak.Next(10.3f);

        Assert.That(streak.Next(10.81f), Is.EqualTo(0));
    }

    [TestCase(0, 1f)]
    [TestCase(12, 2f)]
    [TestCase(7, 1.4983f)]
    public void SemitonesBecomePitch(int semitones, float pitch)
    {
        Assert.That(PickupStreak.Pitch(semitones), Is.EqualTo(pitch).Within(0.0001f));
    }
}
