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
}
