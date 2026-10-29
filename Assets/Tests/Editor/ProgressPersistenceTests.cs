using System;
using NUnit.Framework;
using UnityEngine;

public class ProgressPersistenceTests
{
    private GameSetup setup;
    private GameHistory history;

    [SetUp] public void SetUp()
    {
        PlayerPrefs.DeleteKey(ProgressPersistence.PlayerPrefsKey);
        setup = ScriptableObject.CreateInstance<GameSetup>();
        history = ScriptableObject.CreateInstance<GameHistory>();
    }

    [TearDown] public void TearDown()
    {
        PlayerPrefs.DeleteKey(ProgressPersistence.PlayerPrefsKey);
        UnityEngine.Object.DestroyImmediate(setup);
        UnityEngine.Object.DestroyImmediate(history);
    }

    [Test]
    public void SaveAndLoadRestoresCurrencyLevelsUnlocksAndHistory()
    {
        setup.upgrades = 10;
        Assert.That(setup.TryLevelUp(HeroLevels.Kind, "Welder"), Is.True);
        setup.UnlockItem(Loadout.Laser);
        history.runs.Add(new Run(DateTime.UtcNow, "Welder", new[] { Loadout.Beam }, 3, 20,
            1, false, "Blob", null, null, null, "player", 2));
        ProgressPersistence.Save(setup, history);
        setup.ResetProgression();
        history.runs.Clear();

        Assert.That(ProgressPersistence.Load(setup, history), Is.True);
        Assert.That(setup.upgrades, Is.EqualTo(9));
        Assert.That(setup.LevelOf(HeroLevels.Kind, "Welder"), Is.EqualTo(2));
        Assert.That(setup.IsItemUnlocked(Loadout.Laser), Is.True);
        Assert.That(history.runs[0].heroLevel, Is.EqualTo(2));
    }

    [Test]
    public void OldShopCurrencyIsReturnedOnceAndOldUpgradeFieldsDisappear()
    {
        PlayerPrefs.SetString(ProgressPersistence.PlayerPrefsKey,
            "{\"version\":9,\"progression\":{\"upgrades\":12,\"luck\":9,\"pullRange\":14," +
            "\"xpGain\":120,\"rerolls\":2,\"upgradeHP\":3,\"upgradeMovementSpeed\":1.5," +
            "\"upgradeHpRegen\":2},\"runs\":[]}");

        Assert.That(ProgressPersistence.Load(setup, history), Is.True);
        Assert.That(setup.upgrades, Is.EqualTo(12));
        string migrated = PlayerPrefs.GetString(ProgressPersistence.PlayerPrefsKey);
        Assert.That(migrated, Does.Contain("\"version\":10"));
        Assert.That(migrated, Does.Not.Contain("upgradeHP"));

        setup.upgrades = 9;
        ProgressPersistence.SaveProgression(setup);
        Assert.That(ProgressPersistence.Load(setup, history), Is.True);
        Assert.That(setup.upgrades, Is.EqualTo(9), "a second load must not refund again");
    }

    [Test]
    public void MissingSaveStartsAtLevelOneWithOnlyStartingItems()
    {
        Assert.That(ProgressPersistence.Load(setup, history), Is.False);
        Assert.That(setup.LevelOf(HeroLevels.Kind, "Dibeblos"), Is.EqualTo(1));
        CollectionAssert.AreEquivalent(Loadout.StartingItems, setup.UnlockedItems);
    }
}
