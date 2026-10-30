using System;
using NUnit.Framework;
using UnityEngine;

public class HostageHeroTests
{
    private GameSetup setup;
    private GameHistory history;

    [SetUp]
    public void SetUp()
    {
        PlayerPrefs.DeleteKey(ProgressPersistence.PlayerPrefsKey);
        setup = ScriptableObject.CreateInstance<GameSetup>();
        history = ScriptableObject.CreateInstance<GameHistory>();
    }

    [TearDown]
    public void TearDown()
    {
        PlayerPrefs.DeleteKey(ProgressPersistence.PlayerPrefsKey);
        UnityEngine.Object.DestroyImmediate(setup);
        UnityEngine.Object.DestroyImmediate(history);
    }

    [Test]
    public void FreshSave_FirstBossKillFreesOne_AndDifferentHeroFreesOther()
    {
        Assert.That(setup.IsHeroUnlocked("Dibeblos"), Is.True);
        Assert.That(setup.IsHeroUnlocked("Developer"), Is.False);
        Assert.That(setup.IsHeroUnlocked("Politician"), Is.False);

        Assert.That(setup.RecordBossKill("Dibeblos", .1f), Is.EqualTo("Developer"));
        Assert.That(setup.IsHeroUnlocked("Developer"), Is.True);
        Assert.That(setup.IsHeroUnlocked("Politician"), Is.False);
        Assert.That(setup.RecordBossKill("Dibeblos", .9f), Is.Null);
        Assert.That(setup.RecordBossKill("Druid", .9f), Is.EqualTo("Politician"));
        Assert.That(setup.IsHeroUnlocked("Politician"), Is.True);
    }

    [Test]
    public void FirstBossKill_RandomlyChoosesEitherHostage()
    {
        Assert.That(setup.RecordBossKill("Welder", .99f), Is.EqualTo("Politician"));
    }

    [Test]
    public void CageDropsOnlyForAFreeingKill()
    {
        Assert.That(HostageCage.ShouldDrop(null), Is.False);
        Assert.That(HostageCage.ShouldDrop("Developer"), Is.True);
    }

    [Test]
    public void BossKillHeroesAndFreedHostageSurviveSaveAndLoad()
    {
        setup.RecordBossKill("Druid", .1f);
        ProgressPersistence.Save(setup, history);
        setup.ResetProgression();

        Assert.That(ProgressPersistence.Load(setup, history), Is.True);
        Assert.That(setup.IsHeroUnlocked("Developer"), Is.True);
        Assert.That(setup.IsHeroUnlocked("Politician"), Is.False);
        Assert.That(setup.HasKilledBoss("Druid"), Is.True);
        Assert.That(setup.CanLevel(HeroLevels.Kind, "Developer"), Is.True);
        Assert.That(setup.CanLevel(HeroLevels.Kind, "Politician"), Is.False);
    }

    [Test]
    public void FreedHeroIsRecordedForTelemetryAndSummary()
    {
        var recorder = new RunTelemetryRecorder(() => 610f);
        recorder.RecordHeroFreed("Developer");
        RunTelemetry telemetry = recorder.Finish();
        Run run = new Run(DateTime.UtcNow, "Dibeblos", new[] { Loadout.Beam }, 20, 620,
            2, true, "Nobody", null, telemetry);

        Assert.That(telemetry.heroFreed, Is.EqualTo("Developer"));
        Assert.That(RunSummaryView.SummaryText(run), Does.Contain("The Developer is free!"));
    }

    [Test]
    public void VersionTwelveSave_WithBossKill_FreesOneHeroAndRemembersTheWinner()
    {
        PlayerPrefs.SetString(ProgressPersistence.PlayerPrefsKey,
            "{\"version\":12,\"progression\":{\"upgrades\":0,\"unlockedItems\":[\"Beam\",\"Dog Launcher\"]}," +
            "\"runs\":[{\"ended\":\"2026-10-30T12:00:00.0000000Z\",\"klass\":\"Virus\",\"success\":true}]}" );

        Assert.That(ProgressPersistence.Load(setup, history), Is.True);
        Assert.That(setup.IsHeroUnlocked("Developer") ^ setup.IsHeroUnlocked("Politician"), Is.True);
        Assert.That(setup.HasKilledBoss("Virus"), Is.True);
    }

    [Test]
    public void VersionTwelveSave_WithoutBossKill_KeepsBothHostagesLocked()
    {
        PlayerPrefs.SetString(ProgressPersistence.PlayerPrefsKey,
            "{\"version\":12,\"progression\":{\"upgrades\":0,\"unlockedItems\":[\"Beam\",\"Dog Launcher\"]}," +
            "\"runs\":[{\"ended\":\"2026-10-30T12:00:00.0000000Z\",\"klass\":\"Virus\",\"success\":false}]}" );

        Assert.That(ProgressPersistence.Load(setup, history), Is.True);
        Assert.That(setup.IsHeroUnlocked("Developer"), Is.False);
        Assert.That(setup.IsHeroUnlocked("Politician"), Is.False);
    }
}
