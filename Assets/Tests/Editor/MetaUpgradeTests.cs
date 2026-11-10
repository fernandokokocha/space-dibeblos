using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class MetaUpgradeTests
{
    [Test]
    public void LockedCards_ShowQuestionMarksInsteadOfTheirName()
    {
        Assert.That(PickHero.Concealed("DOG LAUNCHER", false), Is.EqualTo("???"));
        Assert.That(PickHero.Concealed("DOG LAUNCHER", true), Is.EqualTo("DOG LAUNCHER"));
    }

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

    [TestCase("Dibeblos", 1, 1.5f)] [TestCase("Dibeblos", 3, 1.75f)] [TestCase("Dibeblos", 5, 2f)]
    [TestCase("Druid", 1, 6f)] [TestCase("Druid", 3, 4.5f)] [TestCase("Druid", 5, 3f)]
    [TestCase("Welder", 1, 8f)] [TestCase("Welder", 3, 6f)] [TestCase("Welder", 5, 4f)]
    [TestCase("Virus", 1, 4f)] [TestCase("Virus", 3, 3f)] [TestCase("Virus", 5, 2f)]
    [TestCase("Developer", 1, 0f)] [TestCase("Developer", 5, .4f)]
    [TestCase("Politician", 1, 5f)] [TestCase("Politician", 5, 8f)]
    public void HeroPerkValuesInterpolateEvenly(string hero, int level, float expected)
    {
        Assert.That(HeroLevels.PerkValue(hero, level), Is.EqualTo(expected).Within(.001f));
    }

    [TestCase("Dibeblos", 1, 1f)] [TestCase("Dibeblos", 2, 1.05f)]
    [TestCase("Dibeblos", 3, 1.10f)] [TestCase("Dibeblos", 4, 1.15f)]
    [TestCase("Dibeblos", 5, 1.20f)]
    [TestCase("Druid", 1, 0f)] [TestCase("Druid", 2, .10f)]
    [TestCase("Druid", 3, .20f)] [TestCase("Druid", 4, .30f)]
    [TestCase("Druid", 5, .40f)]
    [TestCase("Welder", 1, 3f)] [TestCase("Welder", 2, 3.5f)]
    [TestCase("Welder", 3, 4f)] [TestCase("Welder", 4, 4.5f)]
    [TestCase("Welder", 5, 5f)]
    [TestCase("Virus", 1, 0f)] [TestCase("Virus", 2, .03f)]
    [TestCase("Virus", 3, .06f)] [TestCase("Virus", 4, .09f)]
    [TestCase("Virus", 5, .12f)]
    [TestCase("Developer", 1, 0f)] [TestCase("Developer", 2, .03f)]
    [TestCase("Developer", 3, .06f)] [TestCase("Developer", 4, .09f)]
    [TestCase("Developer", 5, .12f)]
    [TestCase("Politician", 1, 0f)] [TestCase("Politician", 2, .03f)]
    [TestCase("Politician", 3, .06f)] [TestCase("Politician", 4, .09f)]
    [TestCase("Politician", 5, .12f)]
    public void EveryHeroLevelAppliesItsHomeSchoolStat(string hero, int level, float expected)
    {
        GameSetup setup = ScriptableObject.CreateInstance<GameSetup>();
        GameObject player = new GameObject(hero);
        try
        {
            setup.klass = hero;
            setup.SetLevels(new[] { new ThingLevel { kind = HeroLevels.Kind, name = hero, level = level } });
            Stats stats = player.AddComponent<Stats>();
            stats.Setup(setup);

            float actual;
            switch (hero)
            {
                case "Dibeblos": actual = stats.damage; break;
                case "Druid": actual = stats.area; break;
                case "Welder": actual = stats.baseHP; break;
                case "Virus": actual = stats.dodge; break;
                case "Developer": actual = stats.critChance; break;
                default: actual = stats.doubleGemChance; break;
            }
            Assert.That(actual, Is.EqualTo(expected).Within(.001f));
        }
        finally { Object.DestroyImmediate(player); Object.DestroyImmediate(setup); }
    }

    [TestCase("Dibeblos", "5% damage", "fire rate")]
    [TestCase("Druid", "10% area", "sheep")]
    [TestCase("Welder", "+0.5 max HP", "shield")]
    [TestCase("Virus", "3% dodge", "dash")]
    [TestCase("Developer", "3% crit chance", "duck")]
    [TestCase("Politician", "3% double gems", "switched")]
    public void HeroLevelDescriptionNamesStatAndPerkChange(string hero, string stat, string perk)
    {
        string description = HeroLevels.NextDescription(hero, 5);
        Assert.That(description, Does.Contain(stat));
        Assert.That(description, Does.Contain(perk));
    }

    [Test]
    public void EveryHeroStartsWithOneProjectile()
    {
        foreach (string hero in Calibration.Current.heroes.Select(value => value.name))
        {
            GameSetup setup = ScriptableObject.CreateInstance<GameSetup>();
            GameObject player = new GameObject(hero);
            try
            {
                setup.klass = hero;
                Stats stats = player.AddComponent<Stats>();
                stats.Setup(setup);
                Assert.That(stats.projectiles, Is.EqualTo(1), hero);
            }
            finally { Object.DestroyImmediate(player); Object.DestroyImmediate(setup); }
        }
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

            Assert.That(telemetry.version, Is.EqualTo(RunTelemetry.CurrentVersion));
            Assert.That(telemetry.levels.hero, Is.EqualTo("Welder"));
            Assert.That(telemetry.levels.heroLevel, Is.EqualTo(2));
            Assert.That(telemetry.levels.weaponLevel, Is.EqualTo(1));
            Assert.That(telemetry.levels.items[0].level, Is.EqualTo(1));
        }
        finally { Object.DestroyImmediate(setup); }
    }

    [TestCase(Loadout.MagicMirror, 1, .5f)]
    [TestCase(Loadout.MagicMirror, 3, .75f)]
    [TestCase(Loadout.MagicMirror, 5, 1f)]
    [TestCase(Loadout.GreedyWig, 1, 4f)]
    [TestCase(Loadout.GreedyWig, 3, 6f)]
    [TestCase(Loadout.GreedyWig, 5, 8f)]
    [TestCase(Loadout.VampireFangs, 1, .02f)]
    [TestCase(Loadout.VampireFangs, 3, .035f)]
    [TestCase(Loadout.VampireFangs, 5, .05f)]
    [TestCase(Loadout.Feather, 1, 1f / 3f)]
    [TestCase(Loadout.Feather, 3, .26666668f)]
    [TestCase(Loadout.Feather, 5, .2f)]
    public void ItemValuesInterpolateEvenly(string item, int level, float expected)
    {
        Assert.That(ItemLevels.Value(item, level), Is.EqualTo(expected).Within(.001f));
    }

    [TestCase(1, 1)]
    [TestCase(2, 1)]
    [TestCase(3, 2)]
    [TestCase(4, 2)]
    [TestCase(5, 3)]
    public void PetRockCountIncreasesAtLevelsThreeAndFive(int level, int expected)
    {
        Assert.That(ItemLevels.PetRockCount(level), Is.EqualTo(expected));
    }

    [TestCase(1, 1)]
    [TestCase(3, 2)]
    [TestCase(5, 3)]
    public void PlotArmorSavesIncreaseAtLevelsThreeAndFive(int level, int expected)
    {
        Assert.That(ItemLevels.PlotArmorSaves(level), Is.EqualTo(expected));
    }

    [Test]
    public void LockedPassiveItemCannotLevel()
    {
        GameSetup setup = ScriptableObject.CreateInstance<GameSetup>();
        try
        {
            setup.upgrades = 10;
            Assert.That(setup.TryLevelUp(ItemLevels.Kind, Loadout.MagicMirror), Is.False);
            setup.UnlockItem(Loadout.MagicMirror);
            Assert.That(setup.TryLevelUp(ItemLevels.Kind, Loadout.MagicMirror), Is.True);
            Assert.That(setup.LevelOf(ItemLevels.Kind, Loadout.MagicMirror), Is.EqualTo(2));
        }
        finally { Object.DestroyImmediate(setup); }
    }

    [Test]
    public void FeatherDeveloperAndPoliticianCanLevelOnceUnlocked()
    {
        GameSetup setup = ScriptableObject.CreateInstance<GameSetup>();
        try
        {
            setup.UnlockItem(Loadout.Feather);
            setup.RecordBossKill("Dibeblos", .1f);
            setup.RecordBossKill("Druid", .9f);

            Assert.That(ItemLevels.IsSupported(Loadout.Feather), Is.True);
            Assert.That(setup.CanLevel(ItemLevels.Kind, Loadout.Feather), Is.True);
            Assert.That(setup.CanLevel(HeroLevels.Kind, "Developer"), Is.True);
            Assert.That(setup.CanLevel(HeroLevels.Kind, "Politician"), Is.True);
            Assert.That(ItemLevels.NextDescription(Loadout.Feather, 2),
                Is.EqualTo("Level 2: no hit over 30% of max HP"));
            Assert.That(HeroLevels.NextDescription("Developer", 5),
                Is.EqualTo("Level 5: +3% crit chance · duck's mob takes +40% damage"));
            Assert.That(HeroLevels.NextDescription("Politician", 5),
                Is.EqualTo("Level 5: +3% double gems · switched for 8 s"));
        }
        finally { Object.DestroyImmediate(setup); }
    }
}
