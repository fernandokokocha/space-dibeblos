using NUnit.Framework;
using System.Linq;
using UnityEngine;

public class PassiveItemTests
{
    [Test]
    public void AllSixPassiveItems_AreAvailableFromTheStart()
    {
        CollectionAssert.AreEquivalent(new[]
        {
            Loadout.Feather, Loadout.VampireFangs, Loadout.MagicMirror,
            Loadout.PlotArmor, Loadout.GreedyWig, Loadout.PetRock
        }, Loadout.PassiveItems);
    }

    [TestCase(Loadout.Feather)]
    [TestCase(Loadout.VampireFangs)]
    [TestCase(Loadout.MagicMirror)]
    [TestCase(Loadout.PlotArmor)]
    [TestCase(Loadout.GreedyWig)]
    [TestCase(Loadout.PetRock)]
    public void PassiveItem_HasAnImportedIconAndExactDescription(string item)
    {
        Assert.That(Resources.Load<Sprite>(Loadout.PassiveIcon(item)), Is.Not.Null);
        Assert.That(Loadout.PassiveDescription(item), Is.Not.Empty);
    }

    [Test]
    public void ReworkedItems_HaveExactDescriptions()
    {
        Assert.That(Loadout.PassiveDescription(Loadout.Feather),
            Is.EqualTo("No hit takes more than 1/3 of your max HP"));
        Assert.That(Loadout.PassiveDescription(Loadout.MagicMirror),
            Does.Contain("50% damage"));
        Assert.That(Loadout.PassiveDescription(Loadout.GreedyWig),
            Does.Contain("vanishing after 4 s"));
        Assert.That(Loadout.PassiveDescription(Loadout.VampireFangs),
            Is.EqualTo("Every hit heals 2% of its damage. No other healing works."));
        Assert.That(Loadout.PassiveDescription(Loadout.PetRock),
            Is.EqualTo("A rock circles you, bonking mobs away"));
    }

    [TestCase(Loadout.Feather, 0, 3, 1f, false, false, false)]
    [TestCase(Loadout.VampireFangs, 0, 3, 1f, false, true, false)]
    [TestCase(Loadout.MagicMirror, 0, 3, 1f, true, false, false)]
    [TestCase(Loadout.PlotArmor, 0, 3, 1f, false, false, true)]
    [TestCase(Loadout.GreedyWig, 0, 3, 1f, false, false, false)]
    [TestCase(Loadout.PetRock, 0, 3, 1f, false, false, false)]
    public void PassiveItem_AppliesSharedRunStats(string item, int armor, int hp,
        float damage, bool mirror, bool vampireFangs, bool plotArmor)
    {
        GameSetup setup = ScriptableObject.CreateInstance<GameSetup>();
        GameObject player = new GameObject("Player");
        try
        {
            setup.passiveItem = item;
            Stats stats = player.AddComponent<Stats>();
            stats.Setup(setup);

            Assert.That(stats.armor, Is.EqualTo(armor));
            Assert.That(stats.baseHP, Is.EqualTo(hp));
            Assert.That(stats.damage, Is.EqualTo(damage));
            Assert.That(stats.magicMirror, Is.EqualTo(mirror));
            Assert.That(stats.vampireFangs, Is.EqualTo(vampireFangs));
            Assert.That(stats.lifesteal, Is.EqualTo(vampireFangs ? .02f : 0f).Within(.001f));
            Assert.That(stats.plotArmorAvailable, Is.EqualTo(plotArmor));
        }
        finally
        {
            Object.DestroyImmediate(player);
            Object.DestroyImmediate(setup);
        }
    }

    [Test]
    public void TwoPassiveItems_ApplyTogether()
    {
        GameSetup setup = ScriptableObject.CreateInstance<GameSetup>();
        GameObject player = new GameObject("Player");
        try
        {
            setup.passiveItem = Loadout.Feather;
            setup.passiveItemSlot3 = Loadout.PetRock;
            Stats stats = player.AddComponent<Stats>();

            stats.Setup(setup);

            Assert.That(stats.feather, Is.True);
            Assert.That(stats.petRock, Is.True);
            Assert.That(stats.petRockCount, Is.EqualTo(1));
        }
        finally
        {
            Object.DestroyImmediate(player);
            Object.DestroyImmediate(setup);
        }
    }

    [Test]
    public void Feather_CapsLargeHitsAfterArmor_LeavesSmallHitsAlone_AndRecordsAbsorption()
    {
        GameObject player = PlayerWithHealth(out Health health, out Stats stats);
        RunTelemetryRecorder recorder = RunTelemetryRecorder.Begin(() => 0f, null);
        try
        {
            stats.feather = true;
            stats.damageReduction = .5f;
            health.SetMaxHP(3f);
            health.playerInvulnerabilityDuration = 0f;

            Assert.That(health.DealDamage(-4f), Is.True);
            Assert.That(health.currentHP, Is.EqualTo(2f), "armor reduces 4 to 2, then Feather caps it at 1");

            health.SetMaxHP(3f);
            Assert.That(health.DealDamage(-1f), Is.True);
            Assert.That(health.currentHP, Is.EqualTo(2.5f), "the 0.5 hit after armor stays below the cap");

            RunTelemetry telemetry = recorder.Finish();
            Assert.That(telemetry.damagePrevented.Single(entry => entry.source == Loadout.Feather).value,
                Is.EqualTo(1f).Within(.001f));
        }
        finally
        {
            if (RunTelemetryRecorder.Active != null) recorder.Finish();
            Object.DestroyImmediate(player);
        }
    }

    [TestCase(1, 2f)]
    [TestCase(3, 2.2f)]
    [TestCase(5, 2.4f)]
    public void FeatherCapUsesItemLevel(int level, float expectedHp)
    {
        GameSetup setup = ScriptableObject.CreateInstance<GameSetup>();
        GameObject player = PlayerWithHealth(out Health health, out Stats stats);
        try
        {
            setup.UnlockItem(Loadout.Feather);
            setup.upgrades = 10;
            for (int current = 1; current < level; current++)
                Assert.That(setup.TryLevelUp(ItemLevels.Kind, Loadout.Feather), Is.True);
            setup.passiveItem = Loadout.Feather;
            stats.Setup(setup);
            health.SetMaxHP(3f);
            health.playerInvulnerabilityDuration = 0f;

            health.DealDamage(-10f);

            Assert.That(health.currentHP, Is.EqualTo(expectedHp).Within(.001f));
        }
        finally
        {
            Object.DestroyImmediate(player);
            Object.DestroyImmediate(setup);
        }
    }

    [Test]
    public void Feather_DoublesVirusAndSwiftShrineDashDistance_WithoutChangingRecharge()
    {
        GameSetup setup = ScriptableObject.CreateInstance<GameSetup>();
        GameObject player = new GameObject("Feather dashes");
        try
        {
            setup.klass = "Virus";
            setup.passiveItem = Loadout.Feather;
            Stats stats = player.AddComponent<Stats>();
            stats.Setup(setup);
            var dash = new DashAbility(stats);

            Assert.That(dash.TryStart(Vector2.right, 0f), Is.True);
            dash.Advance(Calibration.Current.dash.duration, out Vector3 virusMovement);
            Assert.That(virusMovement.x, Is.EqualTo(Calibration.Current.dash.distance *
                Calibration.Current.passives.featherDashDistanceMultiplier).Within(.001f));
            Assert.That(dash.TryStart(Vector2.right, stats.dashRecharge - .01f), Is.False);

            stats.dashUnlocked = false;
            var shrineDash = new DashAbility(stats);
            shrineDash.GrantShrineCharges(1);
            Assert.That(shrineDash.TryStart(Vector2.right, 0f), Is.True);
            shrineDash.Advance(Calibration.Current.dash.duration, out Vector3 shrineMovement);
            Assert.That(shrineMovement.x, Is.EqualTo(Calibration.Current.dash.distance *
                Calibration.Current.passives.featherDashDistanceMultiplier).Within(.001f));
        }
        finally
        {
            Object.DestroyImmediate(player);
            Object.DestroyImmediate(setup);
        }
    }

    [Test]
    public void PlotArmor_LevelThreeSavesExactlyTwoLethalHits()
    {
        GameObject player = PlayerWithHealth(out Health health, out Stats stats);
        try
        {
            stats.plotArmorSavesRemaining = 2;
            stats.plotArmorAvailable = true;
            health.SetMaxHP(3f);
            health.playerInvulnerabilityDuration = 0f;

            Assert.That(health.DealDamage(-99f), Is.True);
            Assert.That(health.currentHP, Is.EqualTo(1f));
            Assert.That(stats.plotArmorSavesRemaining, Is.EqualTo(1));
            Assert.That(stats.plotArmorAvailable, Is.True);

            Assert.That(health.DealDamage(-99f), Is.True);
            Assert.That(health.currentHP, Is.EqualTo(1f));
            Assert.That(stats.plotArmorAvailable, Is.False);

            Assert.That(health.DealDamage(-99f), Is.True);
            Assert.That(health.currentHP, Is.Zero);
        }
        finally { Object.DestroyImmediate(player); }
    }

    [Test]
    public void VampireFangs_BlockEveryOtherHeal_RecordTheCost_KeepMaxHpAndShrineShield()
    {
        GameObject player = PlayerWithHealth(out Health playerHealth, out Stats stats);
        RunTelemetryRecorder recorder = RunTelemetryRecorder.Begin(() => 0f, null);
        try
        {
            stats.vampireFangs = true;
            stats.hpRegenPerMinute = 60f;
            playerHealth.SetMaxHP(10f);
            playerHealth.currentHP = 2f;

            playerHealth.ApplyRegeneration(1f);
            stats.critHealingRanks = 1;
            PrecisionEffects.TryHealFromCrit(stats);
            stats.gemHealingRanks = 1;
            stats.gemsTowardsHealing = GreedEffects.HealingThreshold(1) - 1;
            GreedEffects.OnGemPickedUp(stats);
            ShrineEffects.GrantBulk(playerHealth);
            var maxHp = new MaxHpPerk(1f);
            MaxHpPerk.Apply(stats, maxHp);

            Assert.That(playerHealth.currentHP, Is.EqualTo(2f));
            Assert.That(playerHealth.maxHP, Is.EqualTo(11f));
            Assert.That(player.GetComponentInChildren<PlayerShield>(), Is.Not.Null);

            RunTelemetry telemetry = recorder.Finish();
            CollectionAssert.IsSupersetOf(telemetry.blockedHealing.Select(value => value.source),
                new[] { "HP regeneration", PrecisionEffects.CritHealingSource,
                    GreedEffects.GemHealingSource, ShrineSettings.DisplayName(ShrineType.Bulk),
                    "Max HP perk" });
        }
        finally
        {
            if (RunTelemetryRecorder.Active != null) recorder.Finish();
            Object.DestroyImmediate(player);
        }
    }

    [Test]
    public void MagicMirror_DoublesEachHerosProjectilesAndLevelsMirroredDamage()
    {
        Assert.That(Weapon.ProjectileCount(1, true), Is.EqualTo(2));
        Assert.That(Weapon.ProjectileCount(3, true), Is.EqualTo(6));
        Assert.That(Weapon.ProjectileDamageMultiplier(0, 2, .5f), Is.EqualTo(1f));
        Assert.That(Weapon.ProjectileDamageMultiplier(1, 2, .5f), Is.EqualTo(1f));
        Assert.That(Weapon.ProjectileDamageMultiplier(2, 2, .5f), Is.EqualTo(.5f));
        Assert.That(LaserShot.DamageForHit(10f, 0), Is.EqualTo(10f));
    }

    [Test]
    public void GreedyWig_DoesNotReduceMaxHpOrRepeatTheXpPerk()
    {
        GameSetup setup = ScriptableObject.CreateInstance<GameSetup>();
        GameObject player = new GameObject("Player");
        try
        {
            setup.passiveItem = Loadout.GreedyWig;
            Stats stats = player.AddComponent<Stats>();
            stats.Setup(setup);

            Assert.That(stats.baseHP, Is.EqualTo(Calibration.Current.player.hp));
            Assert.That(GemXP.ExperienceValue(true), Is.EqualTo(1.5f));
            Assert.That(stats.greedyWig, Is.True);
        }
        finally
        {
            Object.DestroyImmediate(player);
            Object.DestroyImmediate(setup);
        }
    }

    private static GameObject PlayerWithHealth(out Health health, out Stats stats)
    {
        GameObject player = new GameObject("Player");
        GameObject healthObject = new GameObject("Health");
        healthObject.transform.SetParent(player.transform);
        stats = player.AddComponent<Stats>();
        health = healthObject.AddComponent<Health>();
        health.stats = stats;
        return player;
    }
}
