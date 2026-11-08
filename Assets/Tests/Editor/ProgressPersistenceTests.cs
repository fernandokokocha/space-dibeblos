using System;
using NUnit.Framework;
using UnityEngine;

public class ProgressPersistenceTests
{
    private const string OldPlayerPrefsKey = "space-dibeblos.save";

    private GameSetup setup;
    private GameHistory history;

    [SetUp]
    public void SetUp()
    {
        PlayerPrefs.DeleteKey(ProgressPersistence.PlayerPrefsKey);
        PlayerPrefs.DeleteKey(OldPlayerPrefsKey);
        setup = ScriptableObject.CreateInstance<GameSetup>();
        history = ScriptableObject.CreateInstance<GameHistory>();
    }

    [TearDown]
    public void TearDown()
    {
        PlayerPrefs.DeleteKey(ProgressPersistence.PlayerPrefsKey);
        PlayerPrefs.DeleteKey(OldPlayerPrefsKey);
        UnityEngine.Object.DestroyImmediate(setup);
        UnityEngine.Object.DestroyImmediate(history);
    }

    [Test]
    public void NewKeySaveAndLoadRestoresCurrencyLevelsUnlocksAndHistory()
    {
        setup.upgrades = 10;
        Assert.That(setup.TryLevelUp(HeroLevels.Kind, "Welder"), Is.True);
        setup.UnlockItem(Loadout.Laser);
        Assert.That(setup.TryLevelUp(WeaponLevels.Kind, Loadout.Laser), Is.True);
        history.runs.Add(new Run(DateTime.UtcNow, "Welder", new[] { Loadout.Beam }, 3, 20,
            1, false, "Blob", null, null, null, "player", 2, 4));
        ProgressPersistence.Save(setup, history);
        Assert.That(PlayerPrefs.GetString(ProgressPersistence.PlayerPrefsKey),
            Does.Contain("\"version\":1"));
        setup.ResetProgression();
        history.runs.Clear();

        Assert.That(ProgressPersistence.Load(setup, history), Is.True);
        Assert.That(setup.upgrades, Is.EqualTo(8));
        Assert.That(setup.LevelOf(HeroLevels.Kind, "Welder"), Is.EqualTo(2));
        Assert.That(setup.LevelOf(WeaponLevels.Kind, Loadout.Laser), Is.EqualTo(2));
        Assert.That(setup.IsItemUnlocked(Loadout.Laser), Is.True);
        Assert.That(history.runs, Has.Count.EqualTo(1));
        Assert.That(history.runs[0].heroLevel, Is.EqualTo(2));
        Assert.That(history.runs[0].weaponLevel, Is.EqualTo(4));
    }

    [Test]
    public void OnlyOldKeyPresentStartsFreshWithoutReadingOrChangingIt()
    {
        const string oldSave = "{\"version\":15,\"progression\":{\"upgrades\":12," +
            "\"unlockedItems\":[\"Beam\",\"Dog Launcher\",\"Laser\"]," +
            "\"unlockedHeroes\":[\"Dibeblos\",\"Druid\",\"Welder\",\"Virus\",\"Developer\"]}," +
            "\"runs\":[{\"ended\":\"2026-10-29T12:00:00.0000000Z\",\"klass\":\"Welder\"}]}";
        PlayerPrefs.SetString(OldPlayerPrefsKey, oldSave);
        setup.upgrades = 99;
        setup.UnlockItem(Loadout.Laser);
        setup.RecordBossKill("Dibeblos", .1f);
        history.runs.Add(new Run(DateTime.UtcNow, "Welder", new[] { Loadout.Beam }, 3, 20,
            1, false, "Blob"));

        Assert.That(ProgressPersistence.Load(setup, history), Is.False);
        Assert.That(setup.upgrades, Is.Zero);
        Assert.That(setup.IsItemUnlocked(Loadout.Laser), Is.False);
        Assert.That(setup.IsHeroUnlocked("Developer"), Is.False);
        Assert.That(history.runs, Is.Empty);

        ProgressPersistence.Save(setup, history);
        Assert.That(PlayerPrefs.GetString(OldPlayerPrefsKey), Is.EqualTo(oldSave));
    }

    [Test]
    public void MissingSaveStartsAtLevelOneWithOnlyStartingItems()
    {
        Assert.That(ProgressPersistence.Load(setup, history), Is.False);
        Assert.That(setup.LevelOf(HeroLevels.Kind, "Dibeblos"), Is.EqualTo(1));
        CollectionAssert.AreEquivalent(Loadout.StartingItems, setup.UnlockedItems);
    }

    [Test]
    public void FinishedRunSummaryIsIdenticalAfterSavingAndLoadingHistory()
    {
        var telemetry = new RunTelemetry
        {
            rerollsUsed = 7,
            rerollsGainedFromPerks = 2,
            dashesUsed = 11,
            upgradeGemsDropped = 20,
            currencyPerRunCap = 20,
            bossSpawnTime = 600f,
            bossDeathTime = 638f,
            bossFightDuration = 38f,
            bossDropsCollected = true,
            chestReward = "+1 currency",
            heroFreed = "Politician",
            heroHomeSchool = "Control"
        };
        telemetry.levels.items.Add(new ThingLevel
            { kind = ItemLevels.Kind, name = Loadout.MagicMirror, level = 5 });
        telemetry.schools.Add(new SchoolCommitment { school = "Control", level = 7 });
        telemetry.schools.Add(new SchoolCommitment { school = "Precision", level = 6 });
        telemetry.damageDealt.Add(new SourceFloat { source = Loadout.Laser, value = 48201.5f });
        telemetry.damageDealt.Add(new SourceFloat { source = "Mirror copy", value = 19208.25f });
        telemetry.kills.Add(new SourceCount { source = "Blob", count = 1204 });
        telemetry.kills.Add(new SourceCount { source = "Solbebid", count = 1 });
        telemetry.shrines.Add(new ShrineTelemetry
        {
            type = "Control Shrine",
            guardHp = 120f,
            claimed = true,
            perkPicked = new PerkOffer { name = "Sheepish Business", rarity = "Rare", school = "Control" }
        });
        telemetry.levelUps.Add(new LevelUpTelemetry { time = 65f });

        var original = new Run(new DateTime(2026, 11, 7, 22, 14, 0, DateTimeKind.Local), "Druid",
            new[] { Loadout.Laser, Loadout.MagicMirror }, 42, 638, 18, true,
            "Nothing — Solbebid got dibeblosed", new[] { Loadout.PlasmaGrenade }, telemetry,
            new BuildIdentity { version = "0.9", commit = "menu-feedback", calibrationHash = "hash" },
            "player", 5, 5);
        history.runs.Add(original);
        string summaryAtRunEnd = RunSummaryView.SummaryText(original);

        ProgressPersistence.Save(setup, history);
        history.runs.Clear();
        Assert.That(ProgressPersistence.Load(setup, history), Is.True);

        Assert.That(history.runs, Has.Count.EqualTo(1));
        Assert.That(RunSummaryView.SummaryText(history.runs[0]), Is.EqualTo(summaryAtRunEnd));
    }
}
