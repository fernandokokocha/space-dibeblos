using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class ShrineTests
{
    [Test]
    public void Schedule_UsesTheFourConfiguredSpawnTimes()
    {
        Assert.That(ShrineSchedule.SpawnIndexAt(149.99f), Is.EqualTo(-1));
        Assert.That(ShrineSchedule.SpawnIndexAt(150f), Is.EqualTo(0));
        Assert.That(ShrineSchedule.SpawnIndexAt(269.99f), Is.EqualTo(0));
        Assert.That(ShrineSchedule.SpawnIndexAt(270f), Is.EqualTo(1));
        Assert.That(ShrineSchedule.SpawnIndexAt(360f), Is.EqualTo(2));
        Assert.That(ShrineSchedule.SpawnIndexAt(450f), Is.EqualTo(3));
        Assert.That(ShrineSchedule.SpawnIndexAt(900f), Is.EqualTo(3));
    }

    [Test]
    public void TypeDeck_NeverRepeatsATypeDuringTheRun()
    {
        var deck = new ShrineTypeDeck(null);
        var seen = new HashSet<ShrineType>();

        while (deck.Count > 0)
            Assert.That(seen.Add(deck.Draw(0)), Is.True);

        Assert.That(seen, Has.Count.EqualTo(6));
    }

    [Test]
    public void TypeDeck_RemovesTheHeroBannedSchool()
    {
        var deck = new ShrineTypeDeck(PerkSchool.Firepower);
        var seen = new HashSet<ShrineType>();

        while (deck.Count > 0)
            seen.Add(deck.Draw(0));

        Assert.That(seen.Contains(ShrineType.Firepower), Is.False);
        Assert.That(seen, Has.Count.EqualTo(5));
    }

    [Test]
    public void Politician_TypeDeckNeverContainsControlShrine()
    {
        var deck = new ShrineTypeDeck(Calibration.Current.Hero("Politician").BannedSchool);

        while (deck.Count > 0)
            Assert.That(deck.Draw(0), Is.Not.EqualTo(ShrineType.Control));
    }

    [Test]
    public void Magnet_MarksEveryGemToFlyToPlayer()
    {
        var player = new GameObject("Player");
        var first = new GameObject("Gem 1").AddComponent<GemXP>();
        var second = new GameObject("Gem 2").AddComponent<GemXP>();
        try
        {
            int affected = ShrineEffects.Magnetize(new[] { first, second }, player.transform);

            Assert.That(affected, Is.EqualTo(2));
            Assert.That(first.IsMagnetized, Is.True);
            Assert.That(second.IsMagnetized, Is.True);
        }
        finally
        {
            Object.DestroyImmediate(first.gameObject);
            Object.DestroyImmediate(second.gameObject);
            Object.DestroyImmediate(player);
        }
    }

    [Test]
    public void GuardHp_ComesFromConfiguredMobHpAndMultiplier()
    {
        Assert.That(ShrineSettings.GuardHP(0), Is.EqualTo(Calibration.Current.Mob("Blob").hp));
        Assert.That(ShrineSettings.GuardHP(1), Is.EqualTo(Calibration.Current.Mob("Charger").hp));
        Assert.That(ShrineSettings.GuardHP(2), Is.EqualTo(Calibration.Current.Mob("Brute").hp));
        Assert.That(ShrineSettings.GuardHP(3), Is.EqualTo(Calibration.Current.Mob("Brute").hp * 2f));
    }

    [Test]
    public void ShrineLevelUp_OffersAllThreeNormalSchoolPerksAtRareOrBetter()
    {
        var player = new GameObject("Druid");
        try
        {
            Stats stats = player.AddComponent<Stats>();
            stats.klass = "Druid";
            var list = new PerkList(stats);

            List<IPerk> offer = list.RollShrinePerks(PerkSchool.Firepower, new System.Random(7));

            Assert.That(offer, Has.Count.EqualTo(3));
            Assert.That(offer.TrueForAll(perk => perk.school == PerkSchool.Firepower), Is.True);
            Assert.That(offer.TrueForAll(perk => !perk.isSpecial), Is.True);
            Assert.That(offer.TrueForAll(perk => perk.rarity >= Rarity.Rare), Is.True);
        }
        finally
        {
            Object.DestroyImmediate(player);
        }
    }

    [Test]
    public void Frenzy_DoublesAttackSpeedForConfiguredDuration()
    {
        Assert.That(ShrineEffects.AttackCooldown(0.8f, true), Is.EqualTo(0.4f));
        Assert.That(ShrineEffects.AttackCooldown(0.8f, false), Is.EqualTo(0.8f));
        Assert.That(ShrineSettings.FrenzyDuration, Is.EqualTo(10f));
    }

    [Test]
    public void Freeze_StopsMobsUntilConfiguredEndTime()
    {
        Assert.That(ShrineEffects.IsFrozen(14.99f, 15f), Is.True);
        Assert.That(ShrineEffects.IsFrozen(15f, 15f), Is.False);
        Assert.That(ShrineSettings.FreezeDuration, Is.EqualTo(5f));
    }

    [Test]
    public void Swift_GrantsOneDashThenNoneToAHeroWithoutADash()
    {
        var player = new GameObject("Dibeblos");
        try
        {
            Stats stats = player.AddComponent<Stats>();
            var dash = new DashAbility(stats);
            dash.GrantShrineCharges(ShrineSettings.SwiftDashCharges);

            Assert.That(dash.TryStart(Vector2.right, 10f), Is.True);
            Assert.That(dash.LastDashUsedShrineCharge, Is.True);
            Assert.That(dash.Advance(Calibration.Current.dash.duration, out Vector3 movement), Is.True);
            Assert.That(movement.x, Is.EqualTo(Calibration.Current.dash.distance).Within(.001f));
            Assert.That(dash.TryStart(Vector2.right, 11f), Is.False);
        }
        finally
        {
            Object.DestroyImmediate(player);
        }
    }

    [Test]
    public void Swift_GivesVirusAnExtraDashUsedBeforeItsRechargingDash()
    {
        var player = new GameObject("Virus");
        try
        {
            Stats stats = player.AddComponent<Stats>();
            stats.dashUnlocked = true;
            stats.dashDistance = Calibration.Current.dash.distance;
            stats.dashRecharge = Calibration.Current.dash.recharge;
            var dash = new DashAbility(stats);
            dash.GrantShrineCharges(ShrineSettings.SwiftDashCharges);

            Assert.That(dash.TryStart(Vector2.right, 10f), Is.True);
            Assert.That(dash.LastDashUsedShrineCharge, Is.True);
            dash.Advance(Calibration.Current.dash.duration, out _);

            float secondDashAt = 10f + Calibration.Current.dash.duration;
            Assert.That(dash.TryStart(Vector2.right, secondDashAt), Is.True);
            Assert.That(dash.LastDashUsedShrineCharge, Is.False);
            dash.Advance(Calibration.Current.dash.duration, out _);
            Assert.That(dash.TryStart(Vector2.right,
                secondDashAt + Calibration.Current.dash.recharge - .01f), Is.False);
            Assert.That(dash.TryStart(Vector2.right,
                secondDashAt + Calibration.Current.dash.recharge), Is.True);
        }
        finally
        {
            Object.DestroyImmediate(player);
        }
    }

    [Test]
    public void Toughness_FullyHealsAndGrantsOneShieldBlock()
    {
        var player = new GameObject("Player");
        Stats stats = player.AddComponent<Stats>();
        Health health = player.AddComponent<Health>();
        health.stats = stats;
        health.playerInvulnerabilityDuration = 0f;
        health.SetMaxHP(3f);
        try
        {
            health.DealDamage(-2f);

            ShrineEffects.GrantToughness(health);

            Assert.That(health.currentHP, Is.EqualTo(3f));
            Assert.That(health.DealDamage(-1f), Is.False);
            Assert.That(health.currentHP, Is.EqualTo(3f));
            Assert.That(health.DealDamage(-1f), Is.True);
            Assert.That(health.currentHP, Is.EqualTo(2f));
        }
        finally
        {
            Object.DestroyImmediate(player);
        }
    }

    [Test]
    public void Toughness_AddsOneBlockOnTopOfChargedWelderShield()
    {
        var player = new GameObject("Welder");
        Stats stats = player.AddComponent<Stats>();
        Health health = player.AddComponent<Health>();
        health.stats = stats;
        health.playerInvulnerabilityDuration = 0f;
        health.SetMaxHP(3f);
        PlayerShield shield = player.AddComponent<PlayerShield>();
        shield.Initialize(health, 8f, false);
        try
        {
            ShrineEffects.GrantToughness(health);

            Assert.That(health.DealDamage(-1f), Is.False);
            Assert.That(shield.IsCharged, Is.True,
                "the shrine's disposable block should be spent before the Welder's charge");
            Assert.That(health.DealDamage(-1f), Is.False);
            Assert.That(shield.IsCharged, Is.False);
            Assert.That(health.DealDamage(-1f), Is.True);
            Assert.That(health.currentHP, Is.EqualTo(2f));
        }
        finally
        {
            Object.DestroyImmediate(player);
        }
    }

    [Test]
    public void GuardProjectileSprite_IsRoundAndTransparentAtItsCorners()
    {
        Texture2D texture = ShrineArt.CircleSprite.texture;

        Assert.That(texture.GetPixel(texture.width / 2, texture.height / 2).a, Is.GreaterThan(0.95f));
        Assert.That(texture.GetPixel(0, 0).a, Is.LessThan(0.05f));
    }

    [Test]
    public void EveryShrineType_HasAnImportedSprite()
    {
        foreach (ShrineType type in System.Enum.GetValues(typeof(ShrineType)))
            Assert.That(Resources.Load<Sprite>("Shrines/" + type), Is.Not.Null, type.ToString());
    }

    [Test]
    public void Bomb_KillsVisibleMobsAndReportsItsOwnDamageSource()
    {
        var recorder = RunTelemetryRecorder.Begin(() => 200f, null);
        var mob = new GameObject("Visible Mob");
        var healthObject = new GameObject("Health");
        healthObject.transform.SetParent(mob.transform);
        Health health = healthObject.AddComponent<Health>();
        health.SetMaxHP(3f);
        try
        {
            float damage = ShrineEffects.Detonate(new[] { health });
            RunTelemetry telemetry = recorder.Finish();

            Assert.That(damage, Is.EqualTo(3f));
            Assert.That(health.currentHP, Is.Zero);
            Assert.That(telemetry.damageDealt.Exists(entry =>
                entry.source == ShrineSettings.BombDamageSource && entry.value == 3f), Is.True);
        }
        finally
        {
            Object.DestroyImmediate(mob);
        }
    }

    [Test]
    public void Telemetry_CountsShrinesSpawnedAndClaimedByType()
    {
        var recorder = new RunTelemetryRecorder(() => 180f);
        recorder.RecordShrineSpawned(ShrineType.Control, 20f);
        recorder.RecordShrineSpawned(ShrineType.Precision, 14f);
        recorder.RecordShrineClaimed(ShrineType.Control);

        RunTelemetry telemetry = recorder.Finish();

        Assert.That(telemetry.shrinesSpawned.Exists(entry => entry.source == "Control" && entry.count == 1), Is.True);
        Assert.That(telemetry.shrinesSpawned.Exists(entry => entry.source == "Precision" && entry.count == 1), Is.True);
        Assert.That(telemetry.shrinesClaimed.Exists(entry => entry.source == "Control" && entry.count == 1), Is.True);
        Assert.That(telemetry.shrines[0].guardHp, Is.EqualTo(20f));
    }
}
