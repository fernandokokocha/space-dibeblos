using NUnit.Framework;
using UnityEngine;

public class WeaponLevelTests
{
    [TestCase(Loadout.Beam, 1, 1f)]
    [TestCase(Loadout.Beam, 3, 1.2f)]
    [TestCase(Loadout.Beam, 5, 1.4f)]
    [TestCase(Loadout.Laser, 1, 1f)]
    [TestCase(Loadout.Laser, 3, 1.2f)]
    [TestCase(Loadout.Laser, 5, 1.4f)]
    [TestCase(Loadout.DogLauncher, 1, 1f)]
    [TestCase(Loadout.DogLauncher, 3, 1.2f)]
    [TestCase(Loadout.DogLauncher, 5, 1.4f)]
    [TestCase(Loadout.PlasmaGrenade, 1, 1f)]
    [TestCase(Loadout.PlasmaGrenade, 3, 1.2f)]
    [TestCase(Loadout.PlasmaGrenade, 5, 1.4f)]
    public void EveryWeapon_DamageChangesEvenlyAtLevelsOneThreeAndFive(
        string weapon, int level, float expected)
    {
        Assert.That(WeaponLevels.DamageMultiplier(weapon, level),
            Is.EqualTo(expected).Within(.0001f));
    }

    [TestCase(Loadout.Beam, 1, 0f)]
    [TestCase(Loadout.Beam, 5, .1f)]
    [TestCase(Loadout.Laser, 1, .2f)]
    [TestCase(Loadout.Laser, 5, .45f)]
    [TestCase(Loadout.PlasmaGrenade, 1, 1.35f)]
    [TestCase(Loadout.PlasmaGrenade, 5, 1.15f)]
    [TestCase(Loadout.DogLauncher, 1, .5f)]
    [TestCase(Loadout.DogLauncher, 5, .7f)]
    public void WeaponTrait_HasExpectedLevelOneAndFiveValues(
        string weapon, int level, float expected)
    {
        Assert.That(WeaponLevels.TraitValue(weapon, level), Is.EqualTo(expected).Within(.0001f));
    }

    [Test]
    public void BeamLevel_AddsItsCritChanceToTheRunChance()
    {
        Assert.That(WeaponLevels.CritChance(Loadout.Beam, 1, .01f), Is.EqualTo(.01f));
        Assert.That(WeaponLevels.CritChance(Loadout.Beam, 5, .01f), Is.EqualTo(.11f));
        Assert.That(WeaponLevels.CritChance(Loadout.Laser, 5, .01f), Is.EqualTo(.01f));
    }

    [TestCase(Loadout.Beam, 3, "Level 3: +20% damage, +5% crit chance")]
    [TestCase(Loadout.Laser, 3, "Level 3: +20% damage, loses 68% per pierce")]
    [TestCase(Loadout.DogLauncher, 3, "Level 3: +20% damage, second hit +20%")]
    [TestCase(Loadout.PlasmaGrenade, 3, "Level 3: +20% damage, 1.3 s cooldown")]
    public void NextDescription_NamesDamageAndWeaponTrait(
        string weapon, int level, string expected)
    {
        Assert.That(WeaponLevels.NextDescription(weapon, level), Is.EqualTo(expected));
    }

    [Test]
    public void LockedLaser_CannotLevel()
    {
        GameSetup setup = ScriptableObject.CreateInstance<GameSetup>();
        try
        {
            setup.upgrades = 10;
            setup.LockAllItems();

            Assert.That(setup.CanLevel(WeaponLevels.Kind, Loadout.Laser), Is.False);
            Assert.That(setup.TryLevelUp(WeaponLevels.Kind, Loadout.Laser), Is.False);
            Assert.That(setup.LevelOf(WeaponLevels.Kind, Loadout.Laser), Is.EqualTo(1));

            setup.UnlockItem(Loadout.Laser);
            Assert.That(setup.TryLevelUp(WeaponLevels.Kind, Loadout.Laser), Is.True);
            Assert.That(setup.LevelOf(WeaponLevels.Kind, Loadout.Laser), Is.EqualTo(2));
        }
        finally
        {
            Object.DestroyImmediate(setup);
        }
    }
}
