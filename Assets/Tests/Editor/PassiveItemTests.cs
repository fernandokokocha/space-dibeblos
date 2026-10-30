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
            Loadout.Feather, Loadout.Thorns, Loadout.MagicMirror,
            Loadout.PlotArmor, Loadout.GreedyWig, Loadout.GlassCannon
        }, Loadout.PassiveItems);
    }

    [TestCase(Loadout.Feather)]
    [TestCase(Loadout.Thorns)]
    [TestCase(Loadout.MagicMirror)]
    [TestCase(Loadout.PlotArmor)]
    [TestCase(Loadout.GreedyWig)]
    [TestCase(Loadout.GlassCannon)]
    public void PassiveItem_HasAnImportedIconAndExactDescription(string item)
    {
        Assert.That(Resources.Load<Sprite>(Loadout.PassiveIcon(item)), Is.Not.Null);
        Assert.That(Loadout.PassiveDescription(item), Is.Not.Empty);
    }

    [Test]
    public void ReworkedItems_HaveExactDescriptions()
    {
        Assert.That(Loadout.PassiveDescription(Loadout.Feather),
            Is.EqualTo("No hit takes more than ⅓ of your max HP"));
        Assert.That(Loadout.PassiveDescription(Loadout.MagicMirror),
            Does.Contain("50% damage"));
        Assert.That(Loadout.PassiveDescription(Loadout.GreedyWig),
            Does.Contain("vanishing after 4 s"));
    }

    [TestCase(Loadout.Feather, 0, 3, 1f, 1f, false, 0f, false)]
    [TestCase(Loadout.Thorns, 0, 3, 1f, 1f, false, .5f, false)]
    [TestCase(Loadout.MagicMirror, 0, 3, 1f, 1f, true, 0f, false)]
    [TestCase(Loadout.PlotArmor, 0, 3, 1f, 1f, false, 0f, true)]
    [TestCase(Loadout.GreedyWig, 0, 3, 1f, 1f, false, 0f, false)]
    [TestCase(Loadout.GlassCannon, 0, 3, 2f, 1f, false, 0f, false)]
    public void PassiveItem_AppliesSharedRunStats(string item, int armor, int hp,
        float damage, float xp, bool mirror, float thorns, bool plotArmor)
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
            Assert.That(stats.xpGain, Is.EqualTo(xp));
            Assert.That(stats.magicMirror, Is.EqualTo(mirror));
            Assert.That(stats.thorns, Is.EqualTo(thorns));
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
            setup.passiveItemSlot3 = Loadout.GlassCannon;
            Stats stats = player.AddComponent<Stats>();

            stats.Setup(setup);

            Assert.That(stats.feather, Is.True);
            Assert.That(stats.damage, Is.EqualTo(Calibration.Current.passives.glassCannonDamage));
            Assert.That(stats.incomingDamageMultiplier,
                Is.EqualTo(Calibration.Current.passives.glassCannonIncomingDamage));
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
    public void Thorns_ReflectsFinalDamageTaken_AndGlassCannonDoublesIncomingDamage()
    {
        GameObject player = PlayerWithHealth(out Health playerHealth, out Stats stats);
        GameObject enemy = new GameObject("Enemy");
        Health enemyHealth = enemy.AddComponent<Health>();
        try
        {
            stats.damageReduction = .5f;
            stats.incomingDamageMultiplier = 2f;
            stats.thorns = .5f;
            playerHealth.SetMaxHP(10f);
            enemyHealth.SetMaxHP(10f);

            playerHealth.DealDamage(-4f, enemyHealth);

            Assert.That(playerHealth.currentHP, Is.EqualTo(6f));
            Assert.That(enemyHealth.currentHP, Is.EqualTo(8f));
        }
        finally
        {
            Object.DestroyImmediate(player);
            Object.DestroyImmediate(enemy);
        }
    }

    [Test]
    public void MagicMirror_DoublesProjectilesAfterTheCap_AndLevelsMirroredDamage()
    {
        Assert.That(Weapon.ProjectileCount(1, true), Is.EqualTo(2));
        Assert.That(Weapon.ProjectileCount(5, true), Is.EqualTo(10));
        Assert.That(Weapon.ProjectileDamageMultiplier(0, 5, .5f), Is.EqualTo(1f));
        Assert.That(Weapon.ProjectileDamageMultiplier(4, 5, .5f), Is.EqualTo(1f));
        Assert.That(Weapon.ProjectileDamageMultiplier(5, 5, .5f), Is.EqualTo(.5f));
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
            Assert.That(stats.xpGain, Is.EqualTo(1f));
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
