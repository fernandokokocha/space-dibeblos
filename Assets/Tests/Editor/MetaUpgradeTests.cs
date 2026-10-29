using NUnit.Framework;
using UnityEngine;

public class MetaUpgradeTests
{
    [Test]
    public void HeroLevelCostsAreOneTwoThreeFourAndFiveIsTheCap()
    {
        CollectionAssert.AreEqual(new[] { 1, 2, 3, 4 }, Calibration.Current.levels.costs);
        GameSetup setup = ScriptableObject.CreateInstance<GameSetup>();
        try
        {
            setup.upgrades = 10;
            for (int expected = 2; expected <= 5; expected++)
            {
                Assert.That(setup.TryLevelUp(HeroLevels.Kind, "Welder"), Is.True);
                Assert.That(setup.LevelOf(HeroLevels.Kind, "Welder"), Is.EqualTo(expected));
            }
            Assert.That(setup.upgrades, Is.Zero);
            Assert.That(setup.TryLevelUp(HeroLevels.Kind, "Welder"), Is.False);
        }
        finally { Object.DestroyImmediate(setup); }
    }

    [Test]
    public void NotEnoughCurrencyAndLockedThingsCannotLevel()
    {
        GameSetup setup = ScriptableObject.CreateInstance<GameSetup>();
        try
        {
            Assert.That(setup.TryLevelUp(HeroLevels.Kind, "Druid"), Is.False);
            setup.upgrades = 10;
            Assert.That(setup.TryLevelUp("item", Loadout.PlasmaGrenade), Is.False);
            Assert.That(setup.TryLevelUp(HeroLevels.Kind, "Held by Solbebid"), Is.False);
        }
        finally { Object.DestroyImmediate(setup); }
    }

    [TestCase("Dibeblos", 1, 2f)] [TestCase("Dibeblos", 3, 2.5f)] [TestCase("Dibeblos", 5, 3f)]
    [TestCase("Druid", 1, 6f)] [TestCase("Druid", 3, 4.5f)] [TestCase("Druid", 5, 3f)]
    [TestCase("Welder", 1, 8f)] [TestCase("Welder", 3, 6f)] [TestCase("Welder", 5, 4f)]
    [TestCase("Virus", 1, 4f)] [TestCase("Virus", 3, 3f)] [TestCase("Virus", 5, 2f)]
    public void HeroPerkValuesInterpolateEvenly(string hero, int level, float expected)
    {
        Assert.That(HeroLevels.PerkValue(hero, level), Is.EqualTo(expected).Within(.001f));
    }

    [Test]
    public void EveryRunStartsWithThreeRerolls()
    {
        GameSetup setup = ScriptableObject.CreateInstance<GameSetup>();
        GameObject player = new GameObject("Player");
        try
        {
            setup.klass = "Dibeblos";
            Stats stats = player.AddComponent<Stats>();
            stats.Setup(setup);
            Assert.That(stats.rerollsLeft, Is.EqualTo(3));
        }
        finally { Object.DestroyImmediate(player); Object.DestroyImmediate(setup); }
    }

    [Test]
    public void TelemetrySnapshotsHeroWeaponAndItemLevelsInsteadOfShopStats()
    {
        GameSetup setup = ScriptableObject.CreateInstance<GameSetup>();
        try
        {
            setup.upgrades = 2;
            setup.klass = "Welder";
            setup.weapon = Loadout.Beam;
            setup.passiveItem = Loadout.PlotArmor;
            Assert.That(setup.TryLevelUp(HeroLevels.Kind, "Welder"), Is.True);

            RunTelemetry telemetry = new RunTelemetryRecorder(() => 0f, setup).Finish();

            Assert.That(telemetry.version, Is.EqualTo(19));
            Assert.That(telemetry.levels.hero, Is.EqualTo("Welder"));
            Assert.That(telemetry.levels.heroLevel, Is.EqualTo(2));
            Assert.That(telemetry.levels.weaponLevel, Is.EqualTo(1));
            Assert.That(telemetry.levels.items[0].level, Is.EqualTo(1));
        }
        finally { Object.DestroyImmediate(setup); }
    }
}
