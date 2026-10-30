using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class CloseCallTests
{
    [Test]
    public void DodgeEvent_ReportsAttackerAndTelemetryCountsItsName()
    {
        GameObject player = PlayerWithGuaranteedDodge(out Health playerHealth, out _);
        GameObject attacker = MobWithHealth("Rogue", Vector2.right, out Health attackerHealth);
        var recorder = RunTelemetryRecorder.Begin(() => 0f, null);
        Health reported = null;
        playerHealth.OnDamageDodged += source => reported = source;

        playerHealth.DealDamage(-1f, attackerHealth);
        RunTelemetry telemetry = recorder.Finish();

        Assert.That(reported, Is.SameAs(attackerHealth));
        Assert.That(telemetry.dodges.Single().source, Is.EqualTo("Rogue"));
        Assert.That(telemetry.dodges.Single().count, Is.EqualTo(1));

        Object.DestroyImmediate(player);
        Object.DestroyImmediate(attacker);
    }

    [Test]
    public void Counter_TargetsLivingAttackerOtherwiseNearestMob()
    {
        GameObject attacker = MobWithHealth("Rogue", new Vector2(8f, 0f), out Health attackerHealth);
        GameObject near = MobWithHealth("Blob", new Vector2(2f, 0f), out Health nearHealth);
        GameObject far = MobWithHealth("Brute", new Vector2(4f, 0f), out Health farHealth);

        Assert.That(CloseCallEffects.ResolveTarget(Vector2.zero, attackerHealth,
            new[] { farHealth, nearHealth }), Is.SameAs(attackerHealth));

        attackerHealth.currentHP = 0f;
        Assert.That(CloseCallEffects.ResolveTarget(Vector2.zero, attackerHealth,
            new[] { farHealth, nearHealth }), Is.SameAs(nearHealth));

        Object.DestroyImmediate(attacker);
        Object.DestroyImmediate(near);
        Object.DestroyImmediate(far);
    }

    [Test]
    public void Dodge_WithCloseCallDamagesAttackerAsItsOwnSource()
    {
        GameObject player = PlayerWithGuaranteedDodge(out Health playerHealth, out Stats stats);
        GameObject attacker = MobWithHealth("Spitter", Vector2.right, out Health attackerHealth);
        stats.closeCallRanks = 2;
        stats.movementSpeed = 8f;
        var recorder = RunTelemetryRecorder.Begin(() => 0f, null);

        playerHealth.DealDamage(-1f, attackerHealth);
        RunTelemetry telemetry = recorder.Finish();

        Assert.That(attackerHealth.currentHP, Is.EqualTo(4f));
        Assert.That(telemetry.damageDealt.Single(entry => entry.source == CloseCallEffects.DamageSource).value,
            Is.EqualTo(6f));

        Object.DestroyImmediate(player);
        Object.DestroyImmediate(attacker);
    }

    [TestCase(1, .5f)]
    [TestCase(2, .75f)]
    [TestCase(4, 1.25f)]
    public void Counter_MultiplierGrowsOncePerPick(int picks, float expected)
    {
        Assert.That(CloseCallEffects.DamageMultiplier(picks), Is.EqualTo(expected));
    }

    [Test]
    public void Counter_UsesMovementSpeedAndHomeBonusButNotShotDamage()
    {
        GameObject player = PlayerWithGuaranteedDodge(out Health playerHealth, out Stats stats);
        GameObject attacker = MobWithHealth("Brute", Vector2.right, out Health attackerHealth);
        stats.closeCallRanks = 1;
        stats.closeCallStrengthMultiplier = 1.5f;
        stats.movementSpeed = 8f;
        stats.damage = 99f;

        playerHealth.DealDamage(-1f, attackerHealth);

        Assert.That(attackerHealth.currentHP, Is.EqualTo(4f));
        Object.DestroyImmediate(player);
        Object.DestroyImmediate(attacker);
    }

    [Test]
    public void CardText_ShowsMovementSpeedDamageForNextRank()
    {
        GameObject player = new GameObject("Player");
        Stats stats = player.AddComponent<Stats>();
        stats.movementSpeed = 8f;
        stats.closeCallRanks = 1;
        var perk = new CloseCallPerk(1f, stats) { strengthMultiplier = 1.5f };

        Assert.That(perk.GetNameWithRarity(), Is.EqualTo(
            "Dodges zap the attacker for 9 damage (grows with movement speed)"));

        Object.DestroyImmediate(player);
    }

    [Test]
    public void SwiftSchool_ContainsRepeatableCloseCallSpecial()
    {
        GameObject player = new GameObject("Player");
        Stats stats = player.AddComponent<Stats>();
        var list = new PerkList(stats);

        var offer = list.RollPerks(3, 0, 5, new[] { PerkSchool.Swift }, new System.Random(4));
        IPerk closeCall = offer.Single(perk => perk is CloseCallPerk);
        closeCall.callback(stats, closeCall);
        closeCall.callback(stats, closeCall);

        Assert.That(closeCall.isSpecial, Is.True);
        Assert.That(stats.closeCallRanks, Is.EqualTo(2));

        Object.DestroyImmediate(player);
    }

    private static GameObject PlayerWithGuaranteedDodge(out Health health, out Stats stats)
    {
        GameObject player = new GameObject("Player");
        GameObject healthObject = new GameObject("Health");
        healthObject.transform.SetParent(player.transform);
        stats = player.AddComponent<Stats>();
        stats.dodge = 1f;
        health = healthObject.AddComponent<Health>();
        health.stats = stats;
        health.SetMaxHP(3f);
        return player;
    }

    private static GameObject MobWithHealth(string name, Vector2 position, out Health health)
    {
        GameObject root = new GameObject(name + " wrapper");
        GameObject body = new GameObject(name);
        GameObject healthObject = new GameObject("Health");
        body.transform.SetParent(root.transform);
        healthObject.transform.SetParent(body.transform);
        body.transform.position = position;
        body.AddComponent<SpriteRenderer>();
        body.AddComponent<Rigidbody2D>();
        Mob mob = body.AddComponent<Mob>();
        EnemyDefinition definition = ScriptableObject.CreateInstance<EnemyDefinition>();
        definition.displayName = name;
        mob.definition = definition;
        health = healthObject.AddComponent<Health>();
        health.SetMaxHP(10f);
        return root;
    }
}
