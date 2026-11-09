using System;
using NUnit.Framework;

public class RunSummaryTests
{
    [Test]
    public void Summary_ShowsRerollsGainedNextToRerollsUsed()
    {
        var telemetry = new RunTelemetry { rerollsUsed = 4, rerollsGainedFromPerks = 3 };
        Run run = new Run(new DateTime(2026, 10, 31), "Politician",
            new[] { Loadout.Beam }, 10, 300, 2, false, "Blob", null, telemetry);

        Assert.That(RunSummaryView.SummaryText(run),
            Does.Contain("Rerolls used / gained from perks\n4 / +3"));
    }

    [Test]
    public void Summary_ShowsBigShotsFired()
    {
        var telemetry = new RunTelemetry { bigShotsFired = 7 };
        Run run = new Run(new DateTime(2026, 10, 30), "Dibeblos",
            new[] { Loadout.Beam }, 10, 300, 2, false, "Blob", null, telemetry);

        Assert.That(RunSummaryView.SummaryText(run), Does.Contain("Big shots fired\n7"));
    }

    [Test]
    public void Summary_ShowsWhatHappenedWhileStuck()
    {
        var telemetry = new RunTelemetry { hiccupHitsTaken = 2, hiccupDashesUsed = 1 };
        Run run = new Run(new DateTime(2026, 10, 29), "Virus",
            new[] { Loadout.Beam }, 20, 690, 3, false, "Solbebid", null, telemetry);

        string summary = RunSummaryView.SummaryText(run);

        Assert.That(summary, Does.Contain("Hits taken while hiccup-stuck\n2"));
        Assert.That(summary, Does.Contain("Dashes used while hiccup-stuck\n1"));
    }

    [Test]
    public void Summary_ShowsDamageAbsorbedByFeather()
    {
        var telemetry = new RunTelemetry();
        telemetry.damagePrevented.Add(new SourceFloat { source = Loadout.Feather, value = 4.5f });
        Run run = new Run(new DateTime(2026, 10, 30), "Virus",
            new[] { Loadout.Beam, Loadout.Feather }, 12, 400, 2, false, "Brute", null, telemetry);

        Assert.That(RunSummaryView.SummaryText(run), Does.Contain("Feather absorbed 4.5"));
    }

    [TestCase(true, "Defeated in 1:30")]
    [TestCase(false, "37.5 HP left after 1:30")]
    public void Summary_ShowsBossTimeOrHpLeft(bool won, string expected)
    {
        var telemetry = new RunTelemetry
        {
            bossSpawnTime = 600f,
            bossDeathTime = won ? 690f : -1f,
            bossFightDuration = 90f,
            bossHpWhenPlayerDied = won ? -1f : 37.5f
        };
        Run run = new Run(new DateTime(2026, 10, 29), "Dibeblos",
            new[] { Loadout.Beam }, 20, 690, 3, won, won ? "Nobody" : "Solbebid", null, telemetry);

        Assert.That(RunSummaryView.SummaryText(run), Does.Contain("Boss fight\n" + expected));
    }

    [Test]
    public void Summary_ShowsPassiveItemLevelsFromTheRunSnapshot()
    {
        RunTelemetry telemetry = new RunTelemetry();
        telemetry.levels.items.Add(new ThingLevel
            { kind = ItemLevels.Kind, name = Loadout.PlotArmor, level = 3 });
        Run run = new Run(new DateTime(2026, 10, 24), "Welder",
            new[] { Loadout.Beam, Loadout.PlotArmor }, 2, 70, 0, false, "Blob", null, telemetry,
            null, null, 2, 4);

        StringAssert.Contains("Beam · Level 4, Plot Armor · Level 3", RunSummaryView.SummaryText(run));
    }

    [Test]
    public void Summary_IncludesEveryRecordedRunField()
    {
        Run run = new Run(new DateTime(2026, 10, 24, 18, 42, 0), "Welder",
            new[] { Loadout.DogLauncher, Loadout.VampireFangs, "Armor Plate" }, 13, 125, 4, false, "Leakwalker");

        string summary = RunSummaryView.SummaryText(run);

        Assert.That(summary, Does.Contain("RUN OVER"));
        Assert.That(summary, Does.Contain("Welder"));
        Assert.That(summary, Does.Contain("Dog Launcher"));
        Assert.That(summary, Does.Contain("Vampire Fangs"));
        Assert.That(summary, Does.Contain("Armor Plate"));
        Assert.That(summary, Does.Contain("2:05"));
        Assert.That(summary, Does.Contain("13"));
        Assert.That(summary, Does.Contain("Leakwalker"));
        Assert.That(summary, Does.Contain("4"));
    }

    [Test]
    public void Summary_ShowsWeaponLevelNextToWeapon()
    {
        Run run = new Run(new DateTime(2026, 10, 24), "Virus",
            new[] { Loadout.PlasmaGrenade, Loadout.GreedyWig }, 4, 42, 1, false, "Blob",
            null, null, null, null, 2, 5);

        Assert.That(RunSummaryView.SummaryText(run),
            Does.Contain("Plasma Grenade · Level 5, Greedy Wig"));
    }

    [Test]
    public void Summary_ListsItemsUnlockedDuringTheRun()
    {
        Run run = new Run(new DateTime(2026, 10, 24), "Virus",
            new[] { Loadout.Beam }, 4, 42, 1, false, "Blob",
            new[] { Loadout.Laser, Loadout.GreedyWig });

        string summary = RunSummaryView.SummaryText(run);

        Assert.That(summary, Does.Contain("NEW UNLOCKS"));
        Assert.That(summary, Does.Contain("Laser"));
        Assert.That(summary, Does.Contain("Greedy Wig"));
    }

    [Test]
    public void Summary_ShowsCurrencyWhenChestFoundNoLockedItems()
    {
        var telemetry = new RunTelemetry { chestReward = "+1 currency" };
        Run run = new Run(new DateTime(2026, 10, 24), "Dibeblos",
            new[] { Loadout.Beam }, 12, 620, 3, true, "Nobody", null, telemetry);

        string summary = RunSummaryView.SummaryText(run);

        Assert.That(summary, Does.Contain("CHEST REWARD"));
        Assert.That(summary, Does.Contain("+1 currency"));
    }

    [Test]
    public void HistoryLabel_TellsTheRunAtAGlance()
    {
        var telemetry = new RunTelemetry
        {
            chestDropTime = 611f,
            chestDroppedBy = "Boss"
        };
        Run run = new Run(new DateTime(2026, 10, 24, 18, 42, 0), "Politician",
            new[] { Loadout.PlasmaGrenade }, 42, 638, 12480, true, "Nobody", null, telemetry);

        string label = RunSummaryView.HistoryLabel(12, run);

        Assert.That(label, Does.Contain("RUN 12"));
        Assert.That(label, Does.Contain("POLITICIAN"));
        Assert.That(label, Does.Contain("PLASMA GRENADE"));
        Assert.That(label, Does.Contain("10:38"));
        Assert.That(label, Does.Contain("BOSS KILLED"));
        Assert.That(label, Does.Contain("LEVEL 42"));
        Assert.That(label, Does.Contain("12,480"));
        Assert.That(label, Does.Contain("CHEST DROPPED"));
        Assert.That(label, Does.Contain("OPEN FULL SUMMARY"));
    }

    [Test]
    public void HistoryLabel_DescribesADeathWithoutAChest()
    {
        Run run = new Run(new DateTime(2026, 10, 24), "Druid",
            new[] { Loadout.DogLauncher }, 3, 65, 2, false, "Blob");

        string label = RunSummaryView.HistoryLabel(2, run);

        Assert.That(label, Does.Contain("DIED"));
        Assert.That(label, Does.Contain("NO CHEST"));
    }

    [Test]
    public void Summary_ShowsTelemetryHeadlines()
    {
        var telemetry = new RunTelemetry();
        telemetry.damageDealt.Add(new SourceFloat { source = Loadout.Beam, value = 42.5f });
        telemetry.kills.Add(new SourceCount { source = "Blob", count = 10 });
        telemetry.levelUps.Add(new LevelUpTelemetry { time = 65f });
        Run run = new Run(new DateTime(2026, 10, 24), "Druid", new[] { Loadout.Beam }, 2, 70,
            0, false, "Blob", null, telemetry);

        string summary = RunSummaryView.SummaryText(run);

        Assert.That(summary, Does.Contain("Beam: 42.5"));
        Assert.That(summary, Does.Contain("Blob: 10"));
        Assert.That(summary, Does.Contain("1:05"));
    }

    [Test]
    public void Summary_ShowsShrineNamesGuardHpAndFreePerk()
    {
        var telemetry = new RunTelemetry();
        telemetry.shrines.Add(new ShrineTelemetry
        {
            type = "Firepower Shrine",
            guardHp = 14f,
            claimed = true,
            perkPicked = new PerkOffer { name = "+X% damage", rarity = "Rare", school = "Firepower" }
        });
        Run run = new Run(new DateTime(2026, 10, 24), "Druid", new[] { Loadout.Beam }, 4, 300,
            0, false, "Blob", null, telemetry);

        Assert.That(RunSummaryView.SummaryText(run),
            Does.Contain("Shrines\nFirepower Shrine (14 HP): +X% damage [Rare]"));
    }

    [Test]
    public void Summary_ShowsHitsBlockedByShield()
    {
        var telemetry = new RunTelemetry { shieldHitsBlocked = 3 };
        Run run = new Run(new DateTime(2026, 10, 24), "Welder", new[] { Loadout.Beam }, 2, 70,
            0, false, "Blob", null, telemetry);

        Assert.That(RunSummaryView.SummaryText(run), Does.Contain("Hits blocked by shield\n3"));
    }

    [Test]
    public void Summary_ShowsHpHealedByCrits()
    {
        var telemetry = new RunTelemetry();
        telemetry.healing.Add(new SourceFloat
            { source = PrecisionEffects.CritHealingSource, value = 4.5f });
        Run run = new Run(new DateTime(2026, 10, 24), "Druid", new[] { Loadout.Beam }, 2, 70,
            0, false, "Blob", null, telemetry);

        Assert.That(RunSummaryView.SummaryText(run), Does.Contain("HP healed by crits\n4.5"));
    }

    [Test]
    public void Summary_ShowsHpHealedByGems()
    {
        var telemetry = new RunTelemetry();
        telemetry.healing.Add(new SourceFloat
            { source = GreedEffects.GemHealingSource, value = 2.5f });
        Run run = new Run(new DateTime(2026, 10, 24), "Druid", new[] { Loadout.Beam }, 2, 70,
            0, false, "Blob", null, telemetry);

        Assert.That(RunSummaryView.SummaryText(run), Does.Contain("HP healed by gems\n2.5"));
    }

    [Test]
    public void Summary_ShowsDoubleGemsDropped()
    {
        var telemetry = new RunTelemetry { doubleXpGemsDropped = 7 };
        Run run = new Run(new DateTime(2026, 10, 24), "Politician",
            new[] { Loadout.Beam }, 2, 70, 0, false, "Blob", null, telemetry);

        Assert.That(RunSummaryView.SummaryText(run), Does.Contain("Double gems dropped\n7"));
    }

    [Test]
    public void Summary_ShowsFangsHealingAndBlockedHealingBySource()
    {
        var telemetry = new RunTelemetry();
        telemetry.healing.Add(new SourceFloat { source = Loadout.VampireFangs, value = 1.25f });
        telemetry.blockedHealing.Add(new SourceFloat { source = "HP regeneration", value = 3f });
        Run run = new Run(new DateTime(2026, 10, 24), "Druid",
            new[] { Loadout.Beam, Loadout.VampireFangs }, 2, 70, 0, false, "Blob", null, telemetry);

        string summary = RunSummaryView.SummaryText(run);
        Assert.That(summary, Does.Contain("Fangs healed 1.3 HP"));
        Assert.That(summary, Does.Contain("Healing blocked by Fangs\nHP regeneration: 3"));
    }

    [Test]
    public void Summary_ShowsCooledGemsOnlyWhenGreedyWigWasWorn()
    {
        var telemetry = new RunTelemetry { hotGemsVanished = 7, hotGemXpVanished = 14f };
        Run wigRun = new Run(new DateTime(2026, 10, 24), "Druid",
            new[] { Loadout.Beam, Loadout.GreedyWig }, 2, 70, 0, false, "Blob", null, telemetry);
        Run plainRun = new Run(new DateTime(2026, 10, 24), "Druid",
            new[] { Loadout.Beam }, 2, 70, 0, false, "Blob", null, telemetry);

        Assert.That(RunSummaryView.SummaryText(wigRun),
            Does.Contain("Gems that cooled down: 7"));
        Assert.That(RunSummaryView.SummaryText(plainRun),
            Does.Not.Contain("Gems that cooled down"));
    }

    [Test]
    public void Summary_ShowsCommittedSchools()
    {
        var telemetry = new RunTelemetry();
        telemetry.schools.Add(new SchoolCommitment { school = "Firepower", level = 2 });
        telemetry.schools.Add(new SchoolCommitment { school = "Toughness", level = 3 });
        Run run = new Run(new DateTime(2026, 10, 24), "Welder", new[] { Loadout.Beam }, 5, 70,
            0, false, "Blob", null, telemetry);

        Assert.That(RunSummaryView.SummaryText(run), Does.Contain("Schools\nFirepower, Bulk"));
    }

    [Test]
    public void Summary_MarksTheHeroHomeSchoolAmongSchools()
    {
        var telemetry = new RunTelemetry { heroHomeSchool = "Toughness" };
        telemetry.schools.Add(new SchoolCommitment { school = "Toughness", level = 1 });
        telemetry.schools.Add(new SchoolCommitment { school = "Greed", level = 3 });
        Run run = new Run(new DateTime(2026, 10, 24), "Welder", new[] { Loadout.Beam }, 5, 70,
            0, false, "Blob", null, telemetry);

        Assert.That(RunSummaryView.SummaryText(run),
            Does.Contain("Schools\nBulk (home), Greed"));
    }

    [Test]
    public void Summary_MarksClaimedBannedSchoolShrineAndItsPick()
    {
        var telemetry = new RunTelemetry();
        telemetry.shrines.Add(new ShrineTelemetry
        {
            type = "Firepower Shrine",
            guardHp = 1f,
            claimed = true,
            bannedSchool = true,
            perkPicked = new PerkOffer { name = "+X% damage", rarity = "Common" }
        });
        Run run = new Run(new DateTime(2026, 10, 24), "Druid", new[] { Loadout.Beam }, 5, 70,
            0, false, "Blob", null, telemetry);

        Assert.That(run.ShrinesText(),
            Does.Contain("Firepower Shrine (1 HP, BANNED): +X% damage [Common]"));
    }

    [Test]
    public void Summary_KeepsHistoricalSlipperySchoolName()
    {
        var telemetry = new RunTelemetry { version = 9 };
        telemetry.schools.Add(new SchoolCommitment { school = "Slippery", level = 2 });
        Run run = new Run(new DateTime(2026, 10, 24), "Virus", new[] { Loadout.Beam }, 5, 70,
            0, false, "Blob", null, telemetry);

        Assert.That(RunSummaryView.SummaryText(run), Does.Contain("Schools\nSlippery"));
    }

    [Test]
    public void Summary_ShowsDashesUsed()
    {
        var telemetry = new RunTelemetry { dashesUsed = 7, swiftShrineDashesUsed = 1 };
        Run run = new Run(new DateTime(2026, 10, 24), "Virus", new[] { Loadout.Beam }, 5, 70,
            0, false, "Blob", null, telemetry);

        Assert.That(RunSummaryView.SummaryText(run), Does.Contain("Dashes used\n7"));
        Assert.That(RunSummaryView.SummaryText(run), Does.Contain("Swift Shrine dashes used\n1"));
    }

    [Test]
    public void Summary_ShowsDibeblosTimeAtFullSpeed()
    {
        var telemetry = new RunTelemetry { dibeblosFullSpeedSeconds = 12.6f };
        Run run = new Run(new DateTime(2026, 10, 24), "Dibeblos", new[] { Loadout.Beam }, 5, 70,
            0, false, "Blob", null, telemetry);

        Assert.That(RunSummaryView.SummaryText(run), Does.Contain("Time at full speed\n0:13"));
    }

    [Test]
    public void Summary_ShowsFinalAimWanderAndStandingStillMaximum()
    {
        var telemetry = new RunTelemetry { aimWander = 9f, standingStillMaximum = 2f };
        Run run = new Run(new DateTime(2026, 10, 31), "Welder", new[] { Loadout.Beam }, 10, 180,
            0, false, "Blob", null, telemetry);

        string summary = RunSummaryView.SummaryText(run);
        Assert.That(summary, Does.Contain("Aim wander\n±9°"));
        Assert.That(summary, Does.Contain("Standing-still maximum\n2×"));
    }

    [Test]
    public void Summary_ShowsDodgesByAttacker()
    {
        var telemetry = new RunTelemetry();
        telemetry.dodges.Add(new SourceCount { source = "Rogue", count = 3 });
        telemetry.dodges.Add(new SourceCount { source = "Spitter", count = 1 });
        Run run = new Run(new DateTime(2026, 10, 24), "Virus", new[] { Loadout.Beam }, 5, 70,
            0, false, "Blob", null, telemetry);

        Assert.That(RunSummaryView.SummaryText(run), Does.Contain("Dodges\nRogue: 3, Spitter: 1"));
    }

    [Test]
    public void Summary_ShowsControlPerkActivity()
    {
        var telemetry = new RunTelemetry { perkFreezes = 9, shockwavesFired = 4 };
        Run run = new Run(new DateTime(2026, 10, 24), "Druid", new[] { Loadout.Beam }, 5, 70,
            0, false, "Blob", null, telemetry);

        string summary = RunSummaryView.SummaryText(run);

        Assert.That(summary, Does.Contain("Perk freezes\n9"));
        Assert.That(summary, Does.Contain("Shockwaves fired\n4"));
    }

    [Test]
    public void Summary_ShowsFinalArea()
    {
        var telemetry = new RunTelemetry { area = .675f };
        Run run = new Run(new DateTime(2026, 10, 30), "Druid", new[] { Loadout.Beam }, 5, 70,
            0, false, "Blob", null, telemetry);

        Assert.That(RunSummaryView.SummaryText(run), Does.Contain("Area\n+67.5%"));
    }

    [Test]
    public void Summary_ShowsDruidPolymorphActivity()
    {
        var telemetry = new RunTelemetry { mobsTurnedIntoSheep = 7, sheepKilled = 4 };
        Run run = new Run(new DateTime(2026, 10, 24), "Druid", new[] { Loadout.Beam }, 5, 70,
            0, false, "Blob", null, telemetry);

        Assert.That(RunSummaryView.SummaryText(run), Does.Contain("Mobs turned into sheep\n7"));
        Assert.That(RunSummaryView.SummaryText(run), Does.Contain("Sheep killed\n4"));
    }

    [Test]
    public void Summary_ShowsCopiesMadeFromAnOldRun()
    {
        var telemetry = new RunTelemetry { version = 26, copiesMade = 6 };
        Run run = new Run(new DateTime(2026, 10, 24), "Virus", new[] { Loadout.Beam }, 5, 70,
            0, false, "Blob", null, telemetry);

        Assert.That(RunSummaryView.SummaryText(run), Does.Contain("Copies made\n6"));
    }

    [Test]
    public void Summary_DropsCopiesMadeFromNewRuns()
    {
        var telemetry = new RunTelemetry { version = RunTelemetry.CurrentVersion };
        Run run = new Run(new DateTime(2026, 10, 30), "Virus", new[] { Loadout.Beam }, 5, 70,
            0, false, "Blob", null, telemetry);

        Assert.That(RunSummaryView.SummaryText(run), Does.Not.Contain("Copies made"));
    }

    [Test]
    public void Summary_ShowsGatheredCurrencyAndWhenTheRegularCapWasReached()
    {
        var telemetry = new RunTelemetry
        {
            upgradeGemsDropped = 5,
            bossUpgradeGemsDropped = 2,
            currencyPerRunCap = 3
        };
        Run run = new Run(new DateTime(2026, 10, 24), "Druid", new[] { Loadout.Beam }, 2, 70,
            4, true, "Nobody", null, telemetry);

        string summary = RunSummaryView.SummaryText(run);

        Assert.That(summary, Does.Contain("Upgrades gathered\n4 (cap reached)"));
    }

    [TestCase(true, "COLLECTED")]
    [TestCase(false, "LEFT IN SPACE")]
    public void VictorySummary_ShowsWhetherBossLootWasCollected(bool collected, string expected)
    {
        var telemetry = new RunTelemetry { bossDeathTime = 610f, bossDropsCollected = collected };
        Run run = new Run(new DateTime(2026, 10, 24), "Druid", new[] { Loadout.Beam }, 20,
            620, 2, true, "Nobody", null, telemetry);

        Assert.That(RunSummaryView.SummaryText(run), Does.Contain("Boss loot\n" + expected));
    }

    [Test]
    public void KillerName_UsesEnemyDefinitionDisplayName()
    {
        UnityEngine.GameObject enemy = new UnityEngine.GameObject("Mob wrapper");
        UnityEngine.GameObject body = new UnityEngine.GameObject("Body");
        UnityEngine.GameObject healthObject = new UnityEngine.GameObject("Health");
        EnemyDefinition definition = UnityEngine.ScriptableObject.CreateInstance<EnemyDefinition>();
        try
        {
            body.transform.SetParent(enemy.transform);
            healthObject.transform.SetParent(body.transform);
            body.AddComponent<UnityEngine.SpriteRenderer>();
            body.AddComponent<UnityEngine.Rigidbody2D>();
            Mob mob = body.AddComponent<Mob>();
            definition.displayName = "Gravity Goon";
            mob.definition = definition;
            Health source = healthObject.AddComponent<Health>();

            Assert.That(Health.DescribeDamageSource(source), Is.EqualTo("Gravity Goon"));
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(enemy);
            UnityEngine.Object.DestroyImmediate(definition);
        }
    }
}
