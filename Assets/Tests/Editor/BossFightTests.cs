using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class BossFightTests
{
    [Test]
    public void EventsTriggerAtEachFifthAndEachTypeOnlyOnce()
    {
        var schedule = Schedule();
        BossEventType[] started = new BossEventType[4];

        schedule.ObserveHp(.8f, .1f);
        Assert.That(schedule.TryStartNext(out started[0]), Is.True);
        schedule.CompleteCurrent();
        schedule.ObserveHp(.6f, .1f);
        Assert.That(schedule.TryStartNext(out started[1]), Is.True);
        schedule.CompleteCurrent();
        schedule.ObserveHp(.4f, .1f);
        Assert.That(schedule.TryStartNext(out started[2]), Is.True);
        schedule.CompleteCurrent();
        schedule.ObserveHp(.2f, .1f);
        Assert.That(schedule.TryStartNext(out started[3]), Is.True);
        schedule.CompleteCurrent();

        CollectionAssert.AreEquivalent(new[]
            { BossEventType.BigOne, BossEventType.Tantrum, BossEventType.Rush, BossEventType.Hiccups }, started);
        Assert.That(started.Distinct().Count(), Is.EqualTo(4));
        Assert.That(schedule.TryStartNext(out _), Is.False);
    }

    [Test]
    public void ThresholdCrossedDuringEventWaitsUntilItEnds()
    {
        var schedule = Schedule();
        schedule.ObserveHp(.8f, .1f);
        Assert.That(schedule.TryStartNext(out BossEventType first), Is.True);

        schedule.ObserveHp(.35f, .1f);

        Assert.That(schedule.PendingCount, Is.EqualTo(2));
        Assert.That(schedule.TryStartNext(out _), Is.False);
        schedule.CompleteCurrent();
        Assert.That(schedule.TryStartNext(out BossEventType second), Is.True);
        Assert.That(second, Is.Not.EqualTo(first));
    }

    [Test]
    public void LastGaspStartsAtTenPercentIndependentlyOfQueuedEvents()
    {
        var schedule = Schedule();

        schedule.ObserveHp(.1001f, .1f);
        Assert.That(schedule.LastGasp, Is.False);
        schedule.ObserveHp(.1f, .1f);

        Assert.That(schedule.LastGasp, Is.True);
        Assert.That(schedule.PendingCount, Is.EqualTo(4));
    }

    [Test]
    public void CalibrationContainsBossFightStartingValues()
    {
        CalibrationData data = Calibration.LoadRequired();

        Assert.That(data.Mob("Solbebid").hp, Is.EqualTo(700f));
        Assert.That(data.boss.projectileSpeed, Is.EqualTo(8f));
        Assert.That(data.boss.slamDamage, Is.EqualTo(4f));
        Assert.That(data.boss.slamRadius, Is.EqualTo(3f));
        Assert.That(data.boss.lastGaspSpeedMultiplier, Is.EqualTo(2.5f));
        Assert.That(data.boss.rushSpeed, Is.EqualTo(18f));
        Assert.That(data.boss.rushDamage, Is.EqualTo(2f));
        Assert.That(data.boss.lastGaspWarningDuration, Is.EqualTo(1f));
        Assert.That(data.boss.hiccupWarningDuration, Is.EqualTo(1f));
        Assert.That(data.boss.hiccupDuration, Is.EqualTo(10f));
        Assert.That(data.boss.hiccupMovingDuration, Is.EqualTo(1f));
        Assert.That(data.boss.hiccupStuckDuration, Is.EqualTo(1f));
    }

    [Test]
    public void EveryEventHasAnUnmistakableDramaticShout()
    {
        Assert.That(BossFightController.EventShout(BossEventType.BigOne), Is.EqualTo("THE BIG ONE!"));
        Assert.That(BossFightController.EventShout(BossEventType.Tantrum), Is.EqualTo("TANTRUM!"));
        Assert.That(BossFightController.EventShout(BossEventType.Rush), Is.EqualTo("RUSH!"));
        Assert.That(BossFightController.EventShout(BossEventType.Hiccups), Is.EqualTo("hic...?"));
    }

    [Test]
    public void RushSlidesTowardCapturedTargetWithoutTeleportingOrRetargeting()
    {
        Vector3 captured = new Vector3(10f, 0f);

        Vector3 afterFirstFrame = BossFightController.RushPosition(Vector3.zero, captured, 18f, .1f);
        Vector3 afterSecondFrame = BossFightController.RushPosition(afterFirstFrame, captured, 18f, .1f);

        Assert.That(afterFirstFrame.x, Is.EqualTo(1.8f).Within(.001f));
        Assert.That(afterSecondFrame.x, Is.EqualTo(3.6f).Within(.001f));
        Assert.That(afterSecondFrame, Is.Not.EqualTo(captured));
    }

    private static BossEventSchedule Schedule() => new BossEventSchedule(
        new[] { .8f, .6f, .4f, .2f },
        new[] { BossEventType.BigOne, BossEventType.Tantrum, BossEventType.Rush, BossEventType.Hiccups });
}
