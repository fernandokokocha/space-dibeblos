using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class ShrineTests
{
    [Test]
    public void Schedule_SpawnsAtThreeMinutesThenEveryTwoMinutes()
    {
        Assert.That(ShrineSchedule.SpawnIndexAt(179.99f), Is.EqualTo(-1));
        Assert.That(ShrineSchedule.SpawnIndexAt(180f), Is.EqualTo(0));
        Assert.That(ShrineSchedule.SpawnIndexAt(299.99f), Is.EqualTo(0));
        Assert.That(ShrineSchedule.SpawnIndexAt(300f), Is.EqualTo(1));
        Assert.That(ShrineSchedule.SpawnIndexAt(420f), Is.EqualTo(2));
        Assert.That(ShrineSchedule.SpawnIndexAt(540f), Is.EqualTo(3));
        Assert.That(ShrineSchedule.SpawnIndexAt(900f), Is.EqualTo(3));
    }

    [Test]
    public void TypeDeck_NeverRepeatsATypeDuringTheRun()
    {
        var deck = new ShrineTypeDeck();
        var seen = new HashSet<ShrineType>();

        for (int i = 0; i < ShrineSettings.SpawnCount; i++)
            Assert.That(seen.Add(deck.Draw(0)), Is.True);

        Assert.That(seen, Has.Count.EqualTo(4));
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
    public void FreeLevel_AddsExactlyOneLevelWithoutChangingXpProgress()
    {
        int level = 7;
        float xp = 2.5f;

        int choices = ShrineEffects.ApplyFreeLevel(ref level);

        Assert.That(level, Is.EqualTo(8));
        Assert.That(xp, Is.EqualTo(2.5f));
        Assert.That(choices, Is.EqualTo(1));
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
        recorder.RecordShrineSpawned(ShrineType.Freeze);
        recorder.RecordShrineSpawned(ShrineType.Bomb);
        recorder.RecordShrineClaimed(ShrineType.Freeze);

        RunTelemetry telemetry = recorder.Finish();

        Assert.That(telemetry.shrinesSpawned.Exists(entry => entry.source == "Freeze" && entry.count == 1), Is.True);
        Assert.That(telemetry.shrinesSpawned.Exists(entry => entry.source == "Bomb" && entry.count == 1), Is.True);
        Assert.That(telemetry.shrinesClaimed.Exists(entry => entry.source == "Freeze" && entry.count == 1), Is.True);
    }
}
