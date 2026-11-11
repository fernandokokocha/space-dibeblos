using System;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class RunTelemetryTests
{
    [Test]
    public void Recorder_AccumulatesTimeAtFullStandingSpeed()
    {
        var recorder = new RunTelemetryRecorder(() => 0f);

        recorder.RecordDibeblosFullSpeedTime(.4f);
        recorder.RecordDibeblosFullSpeedTime(.6f);

        Assert.That(recorder.Finish().dibeblosFullSpeedSeconds, Is.EqualTo(1f).Within(.001f));
    }

    [Test]
    public void Recorder_RecordsAreaAtEndOfRun()
    {
        var recorder = new RunTelemetryRecorder(() => 0f);

        recorder.RecordFinalArea(.675f);

        Assert.That(recorder.Finish().area, Is.EqualTo(.675f));
    }

    [Test]
    public void Recorder_CountsSourcesAndBuildsMinuteCurve()
    {
        float time = 12f;
        var recorder = new RunTelemetryRecorder(() => time);

        recorder.RecordDamageDealt("Beam", 3f);
        recorder.RecordDamageDealt("Beam", 2f);
        recorder.RecordDamageTaken("Blob", 1f);
        recorder.RecordHealing("Beam", .5f);
        recorder.RecordBlockedHealing("HP regeneration", .25f);
        recorder.RecordKill("Blob");
        recorder.RecordDodge("Rogue");
        recorder.RecordDodge("Rogue");
        recorder.RecordXp(2.5f);
        recorder.RecordDash();
        recorder.RecordDash();
        recorder.RecordDash(true);
        recorder.RecordHiccupHit();
        recorder.RecordHiccupDash();
        recorder.RecordPerkFreeze();
        recorder.RecordPerkFreeze();
        recorder.RecordShockwave();
        recorder.RecordBigShot();
        recorder.RecordMobTurnedIntoSheep();
        recorder.RecordMobTurnedIntoSheep();
        recorder.RecordMobSwitched();
        recorder.RecordMobSwitched();
        recorder.RecordSheepKilled();
        time = 61f;
        recorder.RecordXp(4f);
        recorder.RecordDamageDealt("Crit-kill Pop", 1f);

        RunTelemetry result = recorder.Finish();

        Assert.That(result.version, Is.EqualTo(RunTelemetry.CurrentVersion));
        Assert.That(Value(result.damageDealt, "Beam"), Is.EqualTo(5f));
        Assert.That(Value(result.damageDealt, "Crit-kill Pop"), Is.EqualTo(1f));
        Assert.That(Value(result.damageTaken, "Blob"), Is.EqualTo(1f));
        Assert.That(Value(result.healing, "Beam"), Is.EqualTo(.5f));
        Assert.That(Value(result.blockedHealing, "HP regeneration"), Is.EqualTo(.25f));
        Assert.That(Count(result.kills, "Blob"), Is.EqualTo(1));
        Assert.That(Count(result.dodges, "Rogue"), Is.EqualTo(2));
        Assert.That(result.minutes, Has.Count.EqualTo(2));
        Assert.That(result.minutes[0].xp, Is.EqualTo(2.5f));
        Assert.That(result.minutes[0].damage, Is.EqualTo(5f));
        Assert.That(result.minutes[1].xp, Is.EqualTo(4f));
        Assert.That(result.minutes[1].damage, Is.EqualTo(1f));
        Assert.That(result.dashesUsed, Is.EqualTo(3));
        Assert.That(result.swiftShrineDashesUsed, Is.EqualTo(1));
        Assert.That(result.hiccupHitsTaken, Is.EqualTo(1));
        Assert.That(result.hiccupDashesUsed, Is.EqualTo(1));
        Assert.That(result.perkFreezes, Is.EqualTo(2));
        Assert.That(result.shockwavesFired, Is.EqualTo(1));
        Assert.That(result.bigShotsFired, Is.EqualTo(1));
        Assert.That(result.mobsTurnedIntoSheep, Is.EqualTo(2));
        Assert.That(result.mobsSwitched, Is.EqualTo(2));
        Assert.That(result.sheepKilled, Is.EqualTo(1));
    }

    [Test]
    public void Recorder_RecordsDropsPickupsChestsUnlocksAndLevelUpStory()
    {
        float time = 25.5f;
        var recorder = new RunTelemetryRecorder(() => time);
        var common = new NormalPerk("+X% damage", 5, 1, Color.red, null);
        common.school = PerkSchool.Firepower;
        common.ApplyRarity(Rarity.Common);
        var epic = new NormalPerk("+X HP", 1, 1, Color.green, null);
        epic.school = PerkSchool.Bulk;
        epic.ApplyRarity(Rarity.Epic);

        recorder.RecordXpGemsDropped(3);
        recorder.RecordDoubleXpGemDropped();
        recorder.RecordDoubleXpGemDropped();
        recorder.RecordXpGemPickedUp();
        recorder.RecordRerollUsed();
        recorder.RecordRerollsGained(3);
        recorder.RecordUpgradeGemDropped();
        recorder.RecordUpgradeGemPickedUp();
        time = 26f;
        recorder.RecordUpgradeGemDropped(true);
        recorder.RecordUpgradeGemPickedUp(true);
        time = 25.5f;
        recorder.RecordChestReady();
        time = 27.5f;
        recorder.RecordChestDropped("Brute");
        recorder.RecordChestOpened("Brute");
        recorder.RecordUnlock(Loadout.Laser);
        time = 25.5f;
        recorder.BeginLevelUp(new IPerk[] { common, epic });
        time = 27f;
        recorder.RecordReroll(new IPerk[] { epic, common });
        recorder.RecordPerkPicked(epic);

        RunTelemetry result = recorder.Finish();

        Assert.That(result.xpGemsDropped, Is.EqualTo(3));
        Assert.That(result.doubleXpGemsDropped, Is.EqualTo(2));
        Assert.That(result.xpGemsPickedUp, Is.EqualTo(1));
        Assert.That(result.rerollsUsed, Is.EqualTo(1));
        Assert.That(result.rerollsGainedFromPerks, Is.EqualTo(3));
        Assert.That(result.upgradeGemsDropped, Is.EqualTo(2));
        Assert.That(result.upgradeGemsPickedUp, Is.EqualTo(2));
        Assert.That(result.bossUpgradeGemsDropped, Is.EqualTo(1));
        Assert.That(result.bossUpgradeGemsPickedUp, Is.EqualTo(1));
        CollectionAssert.AreEqual(new[] { 25.5f, 26f }, result.upgradeGemDropTimes);
        Assert.That(Count(result.chestsOpened, "Brute"), Is.EqualTo(1));
        Assert.That(result.chestReadyTime, Is.EqualTo(25.5f));
        Assert.That(result.chestDropTime, Is.EqualTo(27.5f));
        Assert.That(result.chestDroppedBy, Is.EqualTo("Brute"));
        Assert.That(result.chestReward, Is.EqualTo(Loadout.Laser));
        CollectionAssert.AreEqual(new[] { Loadout.Laser }, result.unlocks);
        Assert.That(result.levelUps, Has.Count.EqualTo(1));
        Assert.That(result.levelUps[0].time, Is.EqualTo(25.5f));
        Assert.That(result.levelUps[0].offers[1].rarity, Is.EqualTo("Epic"));
        Assert.That(result.levelUps[0].rerolls, Has.Count.EqualTo(1));
        Assert.That(result.levelUps[0].picked.name, Is.EqualTo("+X HP"));
        Assert.That(result.levelUps[0].offers[0].school, Is.EqualTo("Firepower"));
        Assert.That(result.levelUps[0].picked.school, Is.EqualTo("Bulk"));
        Assert.That(result.schools, Has.Count.EqualTo(1));
        Assert.That(result.schools[0].school, Is.EqualTo("Bulk"));
        Assert.That(result.schools[0].level, Is.EqualTo(1));
    }

    [Test]
    public void Recorder_IdentifiesSpecialOffersAsSpecial()
    {
        var recorder = new RunTelemetryRecorder(() => 10f);
        var special = new ShockwavePerk(1f);

        recorder.BeginLevelUp(new IPerk[] { special });

        Assert.That(recorder.Finish().levelUps.Single().offers.Single().rarity,
            Is.EqualTo("Special"));
    }

    [Test]
    public void Recorder_MarksShrineLevelUpGuardHpAndPickedPerkWithoutCommittingSchool()
    {
        var recorder = new RunTelemetryRecorder(() => 150f);
        var perk = new NormalPerk("+X% damage", 5, 1f, Color.red, null,
            PerkSchool.Firepower);
        perk.ApplyRarity(Rarity.Rare);

        recorder.RecordShrineSpawned(ShrineType.Firepower, 1f);
        recorder.RecordShrineClaimed(ShrineType.Firepower);
        recorder.BeginShrineLevelUp(ShrineType.Firepower, new[] { perk });
        recorder.RecordPerkPicked(perk, 4, true);

        RunTelemetry result = recorder.Finish();

        Assert.That(result.shrines.Single().guardHp, Is.EqualTo(1f));
        Assert.That(result.shrines.Single().perkPicked.name, Is.EqualTo("+X% damage"));
        Assert.That(result.levelUps.Single().isShrine, Is.True);
        Assert.That(result.levelUps.Single().shrine, Is.EqualTo("Firepower Shrine"));
        Assert.That(result.schools, Is.Empty);
    }

    [Test]
    public void Recorder_RecordsBossDeathAndWhetherAllBossDropsWereCollected()
    {
        float time = 612.5f;
        var collected = new RunTelemetryRecorder(() => time);
        collected.RecordUpgradeGemDropped(true);
        collected.RecordUpgradeGemDropped(true);
        collected.RecordBossDeath();
        collected.RecordUpgradeGemPickedUp(true);
        collected.RecordUpgradeGemPickedUp(true);

        RunTelemetry collectedResult = collected.Finish();

        Assert.That(collectedResult.bossDeathTime, Is.EqualTo(612.5f));
        Assert.That(collectedResult.bossDropsCollected, Is.True);

        var missed = new RunTelemetryRecorder(() => time);
        missed.RecordUpgradeGemDropped(true);
        missed.RecordUpgradeGemDropped(true);
        missed.RecordBossDeath();
        missed.RecordUpgradeGemPickedUp(true);

        Assert.That(missed.Finish().bossDropsCollected, Is.False);
    }

    [Test]
    public void Recorder_RecordsBossEventsAndFightOutcomeRelativeToSpawn()
    {
        float time = 600f;
        var recorder = new RunTelemetryRecorder(() => time);
        recorder.RecordBossSpawn();
        time = 625f;
        recorder.RecordBossEvent("Rush", 240f);
        time = 690f;
        recorder.RecordBossPlayerDeath(37.5f);

        RunTelemetry result = recorder.Finish();

        Assert.That(result.version, Is.EqualTo(RunTelemetry.CurrentVersion));
        Assert.That(result.bossEvents.Single().type, Is.EqualTo("Rush"));
        Assert.That(result.bossEvents.Single().time, Is.EqualTo(625f));
        Assert.That(result.bossEvents.Single().hp, Is.EqualTo(240f));
        Assert.That(result.bossFightDuration, Is.EqualTo(90f));
        Assert.That(result.bossHpWhenPlayerDied, Is.EqualTo(37.5f));
    }

    [Test]
    public void NewSchoolTelemetry_UsesSwift()
    {
        var recorder = new RunTelemetryRecorder(() => 5f);
        var perk = new NormalPerk("+X% movement speed", 5, 1f, Color.green, null,
            PerkSchool.Swift);
        recorder.BeginLevelUp(new[] { perk });
        recorder.RecordPerkPicked(perk, 2);

        RunTelemetry result = recorder.Finish();

        Assert.That(result.version, Is.EqualTo(RunTelemetry.CurrentVersion));
        Assert.That(result.levelUps[0].picked.school, Is.EqualTo("Swift"));
        Assert.That(result.schools[0].school, Is.EqualTo("Swift"));
    }

    [TestCase("Welder", "Bulk", "Swift")]
    [TestCase("Developer", "Precision", "Greed")]
    [TestCase("Politician", "Greed", "Control")]
    public void Recorder_RecordsHeroHomeAndBannedSchoolsFromRunStart(
        string hero, string homeSchool, string bannedSchool)
    {
        GameSetup setup = ScriptableObject.CreateInstance<GameSetup>();
        try
        {
            setup.klass = hero;
            var recorder = new RunTelemetryRecorder(() => 0f, setup);

            RunTelemetry result = recorder.Finish();

            Assert.That(result.levels.hero, Is.EqualTo(hero));
            Assert.That(result.heroHomeSchool, Is.EqualTo(homeSchool));
            Assert.That(result.heroBannedSchool, Is.EqualTo(bannedSchool));
            Assert.That(result.schools.Single().school, Is.EqualTo(homeSchool));
            Assert.That(result.schools.Single().level, Is.EqualTo(1));
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(setup);
        }
    }

    [Test]
    public void Recorder_RequiresBossChestToBeOpenedWhenBossDroppedOne()
    {
        var missed = new RunTelemetryRecorder(() => 620f);
        missed.RecordBossDeath();
        missed.RecordChestDropped("Boss");
        Assert.That(missed.Finish().bossDropsCollected, Is.False);

        var collected = new RunTelemetryRecorder(() => 620f);
        collected.RecordBossDeath();
        collected.RecordChestDropped("Boss");
        collected.RecordChestOpened("Boss");
        Assert.That(collected.Finish().bossDropsCollected, Is.True);
    }

    [Test]
    public void Recorder_CountsVanishedHotGemsAndTheirXp()
    {
        var recorder = new RunTelemetryRecorder(() => 4f);

        recorder.RecordHotGemVanished(2f);
        recorder.RecordHotGemVanished(2f);
        RunTelemetry result = recorder.Finish();

        Assert.That(result.hotGemsVanished, Is.EqualTo(2));
        Assert.That(result.hotGemXpVanished, Is.EqualTo(4f));
        Assert.That(result.version, Is.EqualTo(RunTelemetry.CurrentVersion));
    }

    [Test]
    public void Telemetry_SurvivesSaveLoadAndAppearsAsJson()
    {
        string oldSave = PlayerPrefs.GetString(ProgressPersistence.PlayerPrefsKey, null);
        var setup = ScriptableObject.CreateInstance<GameSetup>();
        var history = ScriptableObject.CreateInstance<GameHistory>();
        try
        {
            PlayerPrefs.DeleteKey(ProgressPersistence.PlayerPrefsKey);
            var recorder = new RunTelemetryRecorder(() => 5f);
            recorder.RecordDamageDealt("Beam", 10f);
            recorder.RecordProjectileCount(6);
            Run run = new Run(DateTime.UtcNow, "Druid", new[] { Loadout.Beam }, 2, 5, 0,
                false, "Blob", null, recorder.Finish());
            history.runs.Add(run);

            ProgressPersistence.Save(setup, history);
            string json = PlayerPrefs.GetString(ProgressPersistence.PlayerPrefsKey);
            Assert.That(json, Does.Contain("\"telemetry\""));
            Assert.That(json, Does.Contain($"\"version\":{RunTelemetry.CurrentVersion}"));
            Assert.That(json, Does.Not.Contain("maxProjectiles"));
            Assert.That(json, Does.Not.Contain("projectilesWithEffects"));
            Assert.That(json, Does.Contain("\"projectileCount\":6"));

            history.runs.Clear();
            Assert.That(ProgressPersistence.Load(setup, history), Is.True);
            Assert.That(Value(history.runs[0].telemetry.damageDealt, "Beam"), Is.EqualTo(10f));
            Assert.That(history.runs[0].telemetry.projectileCount, Is.EqualTo(6));
        }
        finally
        {
            if (oldSave == null) PlayerPrefs.DeleteKey(ProgressPersistence.PlayerPrefsKey);
            else PlayerPrefs.SetString(ProgressPersistence.PlayerPrefsKey, oldSave);
            UnityEngine.Object.DestroyImmediate(setup);
            UnityEngine.Object.DestroyImmediate(history);
        }
    }

    private static float Value(System.Collections.Generic.IEnumerable<SourceFloat> values, string source)
    {
        return values.Single(value => value.source == source).value;
    }

    private static int Count(System.Collections.Generic.IEnumerable<SourceCount> values, string source)
    {
        return values.Single(value => value.source == source).count;
    }
}
