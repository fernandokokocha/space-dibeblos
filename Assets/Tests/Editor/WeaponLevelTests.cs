using NUnit.Framework;
using UnityEngine;

public class WeaponLevelTests
{
    [TestCase(Loadout.Beam)]
    [TestCase(Loadout.Laser)]
    [TestCase(Loadout.DogLauncher)]
    [TestCase(Loadout.PlasmaGrenade)]
    [TestCase(Loadout.Binzooka)]
    public void EveryWeapon_GainsProjectilesAtLevelsThreeAndFive(string weapon)
    {
        Assert.That(WeaponLevels.ProjectileCount(weapon, 1), Is.EqualTo(1));
        Assert.That(WeaponLevels.ProjectileCount(weapon, 2), Is.EqualTo(1));
        Assert.That(WeaponLevels.ProjectileCount(weapon, 3), Is.EqualTo(2));
        Assert.That(WeaponLevels.ProjectileCount(weapon, 4), Is.EqualTo(2));
        Assert.That(WeaponLevels.ProjectileCount(weapon, 5), Is.EqualTo(3));
    }

    [TestCase("Dibeblos")]
    [TestCase("Druid")]
    [TestCase("Welder")]
    [TestCase("Virus")]
    [TestCase("Developer")]
    [TestCase("Politician")]
    public void EveryHero_GetsTheSameVolleyWithAndWithoutMirror(string hero)
    {
        int weaponProjectiles = WeaponLevels.ProjectileCount(Loadout.Beam, 5);

        Assert.That(weaponProjectiles, Is.EqualTo(3), hero);
        Assert.That(Weapon.ProjectileCount(weaponProjectiles, false), Is.EqualTo(3), hero);
        Assert.That(Weapon.ProjectileCount(weaponProjectiles, true), Is.EqualTo(6), hero);
    }

    [TestCase(Loadout.DogLauncher)]
    [TestCase(Loadout.PlasmaGrenade)]
    [TestCase(Loadout.Binzooka)]
    public void EveryExtraDogAndGrenade_UsesTheFirstProjectilesFullDamage(string weapon)
    {
        int count = WeaponLevels.ProjectileCount(weapon, 5);

        for (int index = 0; index < count; index++)
            Assert.That(Weapon.ProjectileDamageMultiplier(index, count, .5f), Is.EqualTo(1f),
                $"{weapon} projectile {index + 1}");
    }

    [TestCase(Loadout.Beam, 1, 1f)]
    [TestCase(Loadout.Beam, 3, 1.7f)]
    [TestCase(Loadout.Beam, 5, 2.4f)]
    [TestCase(Loadout.Laser, 1, 1f)]
    [TestCase(Loadout.Laser, 3, 1.7f)]
    [TestCase(Loadout.Laser, 5, 2.4f)]
    [TestCase(Loadout.DogLauncher, 1, 1f)]
    [TestCase(Loadout.DogLauncher, 3, 1.7f)]
    [TestCase(Loadout.DogLauncher, 5, 2.4f)]
    [TestCase(Loadout.PlasmaGrenade, 1, 1f)]
    [TestCase(Loadout.PlasmaGrenade, 3, 1.7f)]
    [TestCase(Loadout.PlasmaGrenade, 5, 2.4f)]
    [TestCase(Loadout.Binzooka, 1, 1f)]
    [TestCase(Loadout.Binzooka, 3, 1.7f)]
    [TestCase(Loadout.Binzooka, 5, 2.4f)]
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
    [TestCase(Loadout.PlasmaGrenade, 1, 1.1f)]
    [TestCase(Loadout.PlasmaGrenade, 5, .95f)]
    [TestCase(Loadout.DogLauncher, 1, .5f)]
    [TestCase(Loadout.DogLauncher, 5, .7f)]
    [TestCase(Loadout.Binzooka, 1, 3f)]
    [TestCase(Loadout.Binzooka, 5, 4.5f)]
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

    [TestCase(Loadout.Beam, 3, "Level 3: +1 projectile, +70% damage, +5% crit chance")]
    [TestCase(Loadout.Laser, 3, "Level 3: +1 projectile, +70% damage, loses 68% per pierce")]
    [TestCase(Loadout.DogLauncher, 3, "Level 3: +1 projectile, +70% damage, second hit +20%")]
    [TestCase(Loadout.PlasmaGrenade, 3, "Level 3: +1 projectile, +70% damage, 1 s cooldown")]
    [TestCase(Loadout.Binzooka, 3, "Level 3: +1 projectile, +70% damage, 3.8 knockback")]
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
