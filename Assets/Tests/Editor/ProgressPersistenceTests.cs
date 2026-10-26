using System;
using NUnit.Framework;
using UnityEngine;

public class ProgressPersistenceTests
{
    private GameSetup gameSetup;
    private GameHistory history;

    [SetUp]
    public void SetUp()
    {
        PlayerPrefs.DeleteKey(ProgressPersistence.PlayerPrefsKey);
        gameSetup = ScriptableObject.CreateInstance<GameSetup>();
        history = ScriptableObject.CreateInstance<GameHistory>();
    }

    [TearDown]
    public void TearDown()
    {
        PlayerPrefs.DeleteKey(ProgressPersistence.PlayerPrefsKey);
        UnityEngine.Object.DestroyImmediate(gameSetup);
        UnityEngine.Object.DestroyImmediate(history);
    }

    [Test]
    public void SaveAndLoad_RestoresProgressionAndRunHistory()
    {
        DateTime ended = new DateTime(2026, 10, 20, 18, 30, 45, DateTimeKind.Utc);
        gameSetup.upgrades = 40;
        gameSetup.maxProjectiles = 6;
        gameSetup.maxProjectilesLifesteal = 3;
        gameSetup.luck = 9;
        gameSetup.pullRange = 14;
        gameSetup.xpGain = 120;
        gameSetup.rerolls = 2;
        gameSetup.upgradeHP = 3;
        gameSetup.upgradeMovementSpeed = 1.5f;
        gameSetup.upgradeHpRegen = 2;
        gameSetup.UnlockItem(Loadout.Laser);
        gameSetup.UnlockItem(Loadout.PlasmaGrenade);
        history.runs.Add(new Run(ended, "Dibeblos",
            new[] { Loadout.Laser, Loadout.GlassCannon }, 17, 321, 4, true, "Nothing"));

        ProgressPersistence.Save(gameSetup, history);
        gameSetup.ResetProgression();
        history.runs.Clear();

        bool loaded = ProgressPersistence.Load(gameSetup, history);

        Assert.That(loaded, Is.True);
        Assert.That(gameSetup.upgrades, Is.EqualTo(40));
        Assert.That(gameSetup.maxProjectiles, Is.EqualTo(6));
        Assert.That(gameSetup.maxProjectilesLifesteal, Is.EqualTo(3));
        Assert.That(gameSetup.luck, Is.EqualTo(9));
        Assert.That(gameSetup.pullRange, Is.EqualTo(14));
        Assert.That(gameSetup.xpGain, Is.EqualTo(120));
        Assert.That(gameSetup.rerolls, Is.EqualTo(2));
        Assert.That(gameSetup.upgradeHP, Is.EqualTo(3));
        Assert.That(gameSetup.upgradeMovementSpeed, Is.EqualTo(1.5f));
        Assert.That(gameSetup.upgradeHpRegen, Is.EqualTo(2));
        Assert.That(gameSetup.IsItemUnlocked(Loadout.Laser), Is.True);
        Assert.That(gameSetup.IsItemUnlocked(Loadout.PlasmaGrenade), Is.True);
        Assert.That(gameSetup.IsItemUnlocked(Loadout.GlassCannon), Is.False);
        Assert.That(gameSetup.playerId, Is.Not.Null.And.Not.Empty);
        Assert.That(history.runs, Has.Count.EqualTo(1));
        Assert.That(history.runs[0].ended, Is.EqualTo(ended));
        Assert.That(history.runs[0].klass, Is.EqualTo("Dibeblos"));
        Assert.That(history.runs[0].item, Is.EqualTo(Loadout.Laser));
        CollectionAssert.AreEqual(new[] { Loadout.Laser, Loadout.GlassCannon }, history.runs[0].items);
        Assert.That(history.runs[0].killedBy, Is.EqualTo("Nothing"));
        Assert.That(history.runs[0].level, Is.EqualTo(17));
        Assert.That(history.runs[0].secondsSurvived, Is.EqualTo(321));
        Assert.That(history.runs[0].upgradesGathered, Is.EqualTo(4));
        Assert.That(history.runs[0].success, Is.True);
    }

    [Test]
    public void SaveAndLoad_KeepsOneAnonymousPlayerIdPerInstall()
    {
        ProgressPersistence.Save(gameSetup, history);
        string generatedId = gameSetup.playerId;
        gameSetup.playerId = null;

        Assert.That(ProgressPersistence.Load(gameSetup, history), Is.True);
        Assert.That(gameSetup.playerId, Is.EqualTo(generatedId));
        Assert.That(generatedId, Does.Match("^[0-9a-f]{32}$"));
    }

    [Test]
    public void Load_PreUnlockSaveLocksEverythingExceptStartingItemsAndWritesMigrationOnce()
    {
        PlayerPrefs.SetString(ProgressPersistence.PlayerPrefsKey,
            "{\"version\":4,\"progression\":{\"upgrades\":7},\"runs\":[]}");

        Assert.That(ProgressPersistence.Load(gameSetup, history), Is.True);
        CollectionAssert.AreEquivalent(Loadout.StartingItems, gameSetup.UnlockedItems);
        Assert.That(gameSetup.IsItemUnlocked(Loadout.PlasmaGrenade), Is.False);
        Assert.That(gameSetup.IsItemUnlocked(Loadout.ArmorPlate), Is.False);
        Assert.That(PlayerPrefs.GetString(ProgressPersistence.PlayerPrefsKey),
            Does.Contain("\"version\":8"));

        gameSetup.UnlockItem(Loadout.Thorns);
        ProgressPersistence.Save(gameSetup, history);
        gameSetup.LockAllItems();
        Assert.That(ProgressPersistence.Load(gameSetup, history), Is.True);
        Assert.That(gameSetup.IsItemUnlocked(Loadout.Thorns), Is.True);
    }

    [Test]
    public void Load_MissingSaveStartsWithOnlyStartingItems()
    {
        Assert.That(ProgressPersistence.Load(gameSetup, history), Is.False);

        CollectionAssert.AreEquivalent(Loadout.StartingItems, gameSetup.UnlockedItems);
        Assert.That(gameSetup.IsItemUnlocked(Loadout.Laser), Is.False);
    }

    [Test]
    public void Load_PreLaserUnlockSaveDoesNotGrantFormerStartingLaser()
    {
        PlayerPrefs.SetString(ProgressPersistence.PlayerPrefsKey,
            "{\"version\":7,\"progression\":{\"upgrades\":0," +
            "\"unlockedItems\":[\"Beam\",\"Dog Launcher\",\"Laser\",\"Armor Plate\"]},\"runs\":[]}");

        Assert.That(ProgressPersistence.Load(gameSetup, history), Is.True);
        Assert.That(gameSetup.IsItemUnlocked(Loadout.Beam), Is.True);
        Assert.That(gameSetup.IsItemUnlocked(Loadout.DogLauncher), Is.True);
        Assert.That(gameSetup.IsItemUnlocked(Loadout.ArmorPlate), Is.True);
        Assert.That(gameSetup.IsItemUnlocked(Loadout.Laser), Is.False);
        Assert.That(PlayerPrefs.GetString(ProgressPersistence.PlayerPrefsKey),
            Does.Contain("\"version\":8"));
    }

    [Test]
    public void Load_OldRunSaveUsesItsSingleItemAndUnknownKiller()
    {
        PlayerPrefs.SetString(ProgressPersistence.PlayerPrefsKey,
            "{\"version\":3,\"progression\":{\"upgrades\":0},\"runs\":[{" +
            "\"ended\":\"2026-10-20T18:30:45.0000000Z\",\"klass\":\"Virus\"," +
            "\"item\":\"Beam\",\"level\":3,\"secondsSurvived\":12," +
            "\"upgradesGathered\":1,\"success\":false}]}" );

        Assert.That(ProgressPersistence.Load(gameSetup, history), Is.True);
        CollectionAssert.AreEqual(new[] { Loadout.Beam }, history.runs[0].items);
        Assert.That(history.runs[0].killedBy, Is.EqualTo(Run.UnknownKiller));
    }

    [Test]
    public void Load_SnapsEveryValueToItsGridAndRange()
    {
        string brokenSave = "{\"version\":2,\"progression\":{\"upgrades\":100,\"upgradesPicked\":1," +
            "\"maxProjectiles\":20,\"maxProjectilesLifesteal\":1,\"luck\":10,\"pullRange\":6," +
            "\"xpGain\":125,\"rerolls\":0},\"runs\":[]}";
        PlayerPrefs.SetString(ProgressPersistence.PlayerPrefsKey, brokenSave);

        Assert.That(ProgressPersistence.Load(gameSetup, history), Is.True);
        Assert.That(gameSetup.maxProjectiles, Is.EqualTo(12));
        Assert.That(gameSetup.luck, Is.EqualTo(9));
        Assert.That(gameSetup.xpGain, Is.EqualTo(120));

        string cleanedSave = PlayerPrefs.GetString(ProgressPersistence.PlayerPrefsKey);
        Assert.That(cleanedSave, Does.Not.Contain("upgradesPicked"));
        Assert.That(cleanedSave, Does.Contain("\"xpGain\":120"));
    }

    [Test]
    public void Load_VersionOneSaveStillRefundsOldLuckAndXpWithoutUsingLegacyCounter()
    {
        string oldSave = "{\"version\":1,\"progression\":{\"upgrades\":50,\"upgradesPicked\":50," +
            "\"maxProjectiles\":3,\"maxProjectilesLifesteal\":1,\"luck\":7,\"pullRange\":6," +
            "\"xpGain\":137,\"rerolls\":0},\"runs\":[]}";
        PlayerPrefs.SetString(ProgressPersistence.PlayerPrefsKey, oldSave);

        Assert.That(ProgressPersistence.Load(gameSetup, history), Is.True);

        Assert.That(gameSetup.upgrades, Is.EqualTo(50));
        Assert.That(gameSetup.luck, Is.Zero);
        Assert.That(gameSetup.xpGain, Is.EqualTo(100));
        Assert.That(PlayerPrefs.GetString(ProgressPersistence.PlayerPrefsKey), Does.Not.Contain("upgradesPicked"));
    }

    [Test]
    public void Load_OverSpentSaveRefundsValuesButKeepsOwnedUpgrades()
    {
        PlayerPrefs.SetString(ProgressPersistence.PlayerPrefsKey, SaveWithValues(12, 6, 3, 9, 14, 120, 2, 3, 1.5f, 2));

        Assert.That(ProgressPersistence.Load(gameSetup, history), Is.True);

        Assert.That(gameSetup.upgrades, Is.EqualTo(12));
        Assert.That(gameSetup.SpentPoints(), Is.Zero);
        Assert.That(gameSetup.maxProjectiles, Is.EqualTo(3));
        Assert.That(gameSetup.maxProjectilesLifesteal, Is.EqualTo(1));
        Assert.That(gameSetup.luck, Is.Zero);
        Assert.That(gameSetup.pullRange, Is.EqualTo(6));
        Assert.That(gameSetup.xpGain, Is.EqualTo(100));
    }

    [Test]
    public void Load_ValidSaveKeepsUpgradeValuesUnchanged()
    {
        PlayerPrefs.SetString(ProgressPersistence.PlayerPrefsKey, SaveWithValues(12, 6, 1, 9, 6, 100, 0, 1, 0, 0));

        Assert.That(ProgressPersistence.Load(gameSetup, history), Is.True);

        Assert.That(gameSetup.upgrades, Is.EqualTo(12));
        Assert.That(gameSetup.SpentPoints(), Is.EqualTo(7));
        Assert.That(gameSetup.maxProjectiles, Is.EqualTo(6));
        Assert.That(gameSetup.luck, Is.EqualTo(9));
        Assert.That(gameSetup.upgradeHP, Is.EqualTo(1));
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase("not json")]
    [TestCase("{\"version\":999}")]
    public void Load_WhenSaveIsMissingOrInvalid_UsesCleanDefaults(string json)
    {
        gameSetup.upgrades = 99;
        gameSetup.maxProjectiles = 10;
        history.runs.Add(new Run(DateTime.Now, "Virus", 3, 10, 1, false));
        if (json != null)
        {
            PlayerPrefs.SetString(ProgressPersistence.PlayerPrefsKey, json);
        }

        bool loaded = ProgressPersistence.Load(gameSetup, history);

        Assert.That(loaded, Is.False);
        Assert.That(gameSetup.upgrades, Is.Zero);
        Assert.That(gameSetup.maxProjectiles, Is.EqualTo(3));
        Assert.That(gameSetup.maxProjectilesLifesteal, Is.EqualTo(1));
        Assert.That(gameSetup.luck, Is.Zero);
        Assert.That(gameSetup.pullRange, Is.EqualTo(6));
        Assert.That(gameSetup.xpGain, Is.EqualTo(100));
        Assert.That(gameSetup.rerolls, Is.Zero);
        Assert.That(history.runs, Is.Empty);
    }

    [Test]
    public void SaveAndLoad_KeepsOnlyNewestBoundedRunHistory()
    {
        for (int i = 0; i < ProgressPersistence.MaxRunHistory + 5; i++)
        {
            history.runs.Add(new Run(DateTime.UtcNow.AddMinutes(i), "Druid", i, i, i, false));
        }

        ProgressPersistence.Save(gameSetup, history);
        history.runs.Clear();
        ProgressPersistence.Load(gameSetup, history);

        Assert.That(history.runs, Has.Count.EqualTo(ProgressPersistence.MaxRunHistory));
        Assert.That(history.runs[0].level, Is.EqualTo(5));
        Assert.That(history.runs[history.runs.Count - 1].level, Is.EqualTo(ProgressPersistence.MaxRunHistory + 4));
    }

    private static string SaveWithValues(int upgrades, int projectiles, int projectilesWithEffect,
        int luck, int pullRange, float xpGain, int rerolls, int maxHp, float movementSpeed, float hpRegen)
    {
        return $"{{\"version\":2,\"progression\":{{\"upgrades\":{upgrades}," +
            $"\"maxProjectiles\":{projectiles},\"maxProjectilesLifesteal\":{projectilesWithEffect}," +
            $"\"luck\":{luck},\"pullRange\":{pullRange},\"xpGain\":{xpGain.ToString(System.Globalization.CultureInfo.InvariantCulture)}," +
            $"\"rerolls\":{rerolls},\"upgradeHP\":{maxHp}," +
            $"\"upgradeMovementSpeed\":{movementSpeed.ToString(System.Globalization.CultureInfo.InvariantCulture)}," +
            $"\"upgradeHpRegen\":{hpRegen.ToString(System.Globalization.CultureInfo.InvariantCulture)}}},\"runs\":[]}}";
    }
}
