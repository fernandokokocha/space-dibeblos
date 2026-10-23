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
        gameSetup.upgrades = 12;
        gameSetup.upgradesPicked = 7;
        gameSetup.maxProjectiles = 6;
        gameSetup.maxProjectilesLifesteal = 3;
        gameSetup.luck = 9;
        gameSetup.pullRange = 14;
        gameSetup.xpGain = 125;
        gameSetup.rerolls = 2;
        gameSetup.upgradeHP = 3;
        gameSetup.upgradeMovementSpeed = 1.5f;
        gameSetup.upgradeHpRegen = 2;
        history.runs.Add(new Run(ended, "Dibeblos", 17, 321, 4, true));

        ProgressPersistence.Save(gameSetup, history);
        gameSetup.ResetProgression();
        history.runs.Clear();

        bool loaded = ProgressPersistence.Load(gameSetup, history);

        Assert.That(loaded, Is.True);
        Assert.That(gameSetup.upgrades, Is.EqualTo(12));
        Assert.That(gameSetup.upgradesPicked, Is.EqualTo(7));
        Assert.That(gameSetup.maxProjectiles, Is.EqualTo(6));
        Assert.That(gameSetup.maxProjectilesLifesteal, Is.EqualTo(3));
        Assert.That(gameSetup.luck, Is.EqualTo(9));
        Assert.That(gameSetup.pullRange, Is.EqualTo(14));
        Assert.That(gameSetup.xpGain, Is.EqualTo(125));
        Assert.That(gameSetup.rerolls, Is.EqualTo(2));
        Assert.That(gameSetup.upgradeHP, Is.EqualTo(3));
        Assert.That(gameSetup.upgradeMovementSpeed, Is.EqualTo(1.5f));
        Assert.That(gameSetup.upgradeHpRegen, Is.EqualTo(2));
        Assert.That(history.runs, Has.Count.EqualTo(1));
        Assert.That(history.runs[0].ended, Is.EqualTo(ended));
        Assert.That(history.runs[0].klass, Is.EqualTo("Dibeblos"));
        Assert.That(history.runs[0].level, Is.EqualTo(17));
        Assert.That(history.runs[0].secondsSurvived, Is.EqualTo(321));
        Assert.That(history.runs[0].upgradesGathered, Is.EqualTo(4));
        Assert.That(history.runs[0].success, Is.True);
    }

    [Test]
    public void Load_VersionOneSave_RefundsOldLuckAndXpExactlyOnce()
    {
        string oldSave = "{\"version\":1,\"progression\":{\"upgrades\":50,\"upgradesPicked\":50," +
            "\"maxProjectiles\":3,\"maxProjectilesLifesteal\":1,\"luck\":7,\"pullRange\":6," +
            "\"xpGain\":137,\"rerolls\":0},\"runs\":[]}";
        PlayerPrefs.SetString(ProgressPersistence.PlayerPrefsKey, oldSave);

        Assert.That(ProgressPersistence.Load(gameSetup, history), Is.True);
        Assert.That(gameSetup.luck, Is.Zero);
        Assert.That(gameSetup.xpGain, Is.EqualTo(100));
        Assert.That(gameSetup.upgrades, Is.EqualTo(50));
        Assert.That(gameSetup.upgradesPicked, Is.EqualTo(6));

        Assert.That(ProgressPersistence.Load(gameSetup, history), Is.True);
        Assert.That(gameSetup.luck, Is.Zero);
        Assert.That(gameSetup.xpGain, Is.EqualTo(100));
        Assert.That(gameSetup.upgradesPicked, Is.EqualTo(6));

        gameSetup.luck = 3;
        gameSetup.xpGain = 110;
        gameSetup.upgradesPicked = 8;
        ProgressPersistence.SaveProgression(gameSetup);
        Assert.That(ProgressPersistence.Load(gameSetup, history), Is.True);
        Assert.That(gameSetup.luck, Is.EqualTo(3));
        Assert.That(gameSetup.xpGain, Is.EqualTo(110));
        Assert.That(gameSetup.upgradesPicked, Is.EqualTo(8));
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase("not json")]
    [TestCase("{\"version\":999}")]
    public void Load_WhenSaveIsMissingOrInvalid_UsesCleanDefaults(string json)
    {
        gameSetup.upgrades = 99;
        gameSetup.upgradesPicked = 88;
        gameSetup.maxProjectiles = 10;
        history.runs.Add(new Run(DateTime.Now, "Virus", 3, 10, 1, false));
        if (json != null)
        {
            PlayerPrefs.SetString(ProgressPersistence.PlayerPrefsKey, json);
        }

        bool loaded = ProgressPersistence.Load(gameSetup, history);

        Assert.That(loaded, Is.False);
        Assert.That(gameSetup.upgrades, Is.Zero);
        Assert.That(gameSetup.upgradesPicked, Is.Zero);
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
}
