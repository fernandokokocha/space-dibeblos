using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class ChestRewardTests
{
    [Test]
    public void ChestTexture_IsAvailableAtRuntime()
    {
        Assert.That(Resources.Load<Texture2D>("Chest/chest"), Is.Not.Null);
    }

    [Test]
    public void LockedPool_ContainsThreeWeaponsAndSixPassivesButNeverStartingItems()
    {
        GameSetup setup = ScriptableObject.CreateInstance<GameSetup>();
        try
        {
            setup.LockAllItems();
            string[] locked = ChestRewards.LockedItems(setup).ToArray();

            Assert.That(locked, Has.Length.EqualTo(9));
            Assert.That(locked, Does.Contain(Loadout.Laser));
            Assert.That(locked, Does.Contain(Loadout.PlasmaGrenade));
            Assert.That(locked, Does.Contain(Loadout.Binzooka));
            CollectionAssert.IsSubsetOf(Loadout.PassiveItems, locked);
            Assert.That(locked, Does.Not.Contain(Loadout.Beam));
            Assert.That(locked, Does.Not.Contain(Loadout.DogLauncher));
        }
        finally
        {
            Object.DestroyImmediate(setup);
        }
    }

    [Test]
    public void ReadinessChance_IsZeroBeforeSixMinutesAndMatchesTheTimedCurve()
    {
        ChestCalibration values = Calibration.LoadRequired().chests;

        Assert.That(ChestDropSchedule.CumulativeReadyChance(359.99f, values), Is.Zero);
        Assert.That(ChestDropSchedule.CumulativeReadyChance(360f, values), Is.Zero);
        Assert.That(ChestDropSchedule.CumulativeReadyChance(420f, values), Is.EqualTo(.25f).Within(.02f));
        Assert.That(ChestDropSchedule.CumulativeReadyChance(450f, values), Is.EqualTo(.50f).Within(.02f));
        Assert.That(ChestDropSchedule.CumulativeReadyChance(480f, values), Is.EqualTo(.70f).Within(.02f));
        Assert.That(ChestDropSchedule.CumulativeReadyChance(540f, values), Is.EqualTo(.95f).Within(.02f));
    }

    [Test]
    public void OnlyBruteAndChargerCanDropReadyChestAndNeverASecondOne()
    {
        ChestCalibration values = Calibration.LoadRequired().chests;
        var schedule = new ChestDropSchedule(values);
        schedule.Update(361f, () => 0f);

        Assert.That(schedule.IsReady, Is.True);
        Assert.That(schedule.TryDropFrom("Blob"), Is.False);
        Assert.That(schedule.TryDropFrom("Rogue"), Is.False);
        Assert.That(schedule.TryDropFrom("Brute"), Is.True);
        Assert.That(schedule.TryDropFrom("Charger"), Is.False);
        Assert.That(schedule.TryDropFromBoss(), Is.False);
    }

    [Test]
    public void BossFallbackDropsOnlyWhenNoChestHasDropped()
    {
        ChestCalibration values = Calibration.LoadRequired().chests;
        var fallback = new ChestDropSchedule(values);
        var alreadyDropped = new ChestDropSchedule(values);
        alreadyDropped.Update(361f, () => 0f);
        Assert.That(alreadyDropped.TryDropFrom("Charger"), Is.True);

        Assert.That(fallback.TryDropFromBoss(), Is.True);
        Assert.That(fallback.TryDropFromBoss(), Is.False);
        Assert.That(alreadyDropped.TryDropFromBoss(), Is.False);
    }
}
