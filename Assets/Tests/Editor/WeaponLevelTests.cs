using NUnit.Framework;
using UnityEngine;

public class WeaponLevelTests
{
    [TestCase(Loadout.Beam, 1, 1f)]
    [TestCase(Loadout.Beam, 3, 1.2f)]
    [TestCase(Loadout.Beam, 5, 1.4f)]
    [TestCase(Loadout.Laser, 1, .4f)]
    [TestCase(Loadout.Laser, 3, .55f)]
    [TestCase(Loadout.Laser, 5, .7f)]
    [TestCase(Loadout.PlasmaGrenade, 1, 1.2f)]
    [TestCase(Loadout.PlasmaGrenade, 3, 1.44f)]
    [TestCase(Loadout.PlasmaGrenade, 5, 1.68f)]
    [TestCase(Loadout.DogLauncher, 1, .5f)]
    [TestCase(Loadout.DogLauncher, 3, .65f)]
    [TestCase(Loadout.DogLauncher, 5, .8f)]
    public void WeaponValue_ChangesEvenlyAtLevelsOneThreeAndFive(
        string weapon, int level, float expected)
    {
        Assert.That(WeaponLevels.Value(weapon, level), Is.EqualTo(expected).Within(.0001f));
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
