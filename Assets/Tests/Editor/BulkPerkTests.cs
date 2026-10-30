using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class BulkPerkTests
{
    private readonly List<GameObject> objects = new List<GameObject>();

    [TearDown]
    public void TearDown()
    {
        RunTelemetryRecorder.Active?.Finish();
        foreach (GameObject gameObject in objects)
            if (gameObject) Object.DestroyImmediate(gameObject);
        objects.Clear();
    }

    [Test]
    public void BulkSchool_ContainsOncePerRunBurnSpecialWithCardText()
    {
        Stats stats = CreateObject("Stats").AddComponent<Stats>();
        var list = new PerkList(stats);

        List<IPerk> offer = list.RollPerks(3, 0, 5,
            new[] { PerkSchool.Bulk }, new System.Random(1));
        BulkBurnPerk perk = offer.Single() as BulkBurnPerk;

        Assert.That(perk, Is.Not.Null);
        Assert.That(perk.GetNameWithRarity(),
            Is.EqualTo("Every hit you take burns the mobs around you for your max HP (3)"));
        perk.callback(stats, perk);
        List<IPerk> laterOffer = list.RollPerks(3, 0, 10,
            new[] { PerkSchool.Bulk }, new System.Random(1));
        Assert.That(laterOffer.Any(candidate => candidate is BulkBurnPerk), Is.False);
    }

    [Test]
    public void AcceptedHit_BurnsEveryMobWithinConfiguredRadiusOverConfiguredDuration()
    {
        Health playerHealth = CreatePlayerWithBurn(out Stats stats);
        Health edge = CreateMob("Edge", new Vector2(2.5f, 0f), 10f);
        Health outside = CreateMob("Outside", new Vector2(2.51f, 0f), 10f);
        Physics2D.SyncTransforms();

        Assert.That(playerHealth.DealDamage(-1f), Is.True);
        BulkBurnStatus burn = edge.GetComponent<BulkBurnStatus>();
        Assert.That(burn, Is.Not.Null);
        Assert.That(outside.GetComponent<BulkBurnStatus>(), Is.Null);
        Assert.That(burn.RemainingDamage, Is.EqualTo(6f));

        burn.Advance(1f);
        Assert.That(edge.currentHP, Is.EqualTo(7f).Within(.001f));
        burn.Advance(1f);
        Assert.That(edge.currentHP, Is.EqualTo(4f).Within(.001f));
        Assert.That(Calibration.Current.perks.bulkBurnRadius, Is.EqualTo(2.5f));
        Assert.That(Calibration.Current.perks.bulkBurnDuration, Is.EqualTo(2f));
    }

    [TestCase(3f, 1f, 3f)]
    [TestCase(10f, 1f, 10f)]
    [TestCase(10f, 1.5f, 15f)]
    public void BurnDamage_UsesMaxHpAtHitTimeAndHomeBonus(float maxHp,
        float strengthMultiplier, float expectedDamage)
    {
        Health playerHealth = CreatePlayerWithBurn(out Stats stats);
        stats.bulkBurnStrengthMultiplier = strengthMultiplier;
        playerHealth.SetMaxHP(maxHp);
        Health mob = CreateMob("Brute", Vector2.right, 30f);
        Physics2D.SyncTransforms();

        playerHealth.DealDamage(-1f);

        Assert.That(mob.GetComponent<BulkBurnStatus>().RemainingDamage,
            Is.EqualTo(expectedDamage));
    }

    [Test]
    public void ShieldBlockedHit_AlsoBurnsNearbyMobs()
    {
        Health playerHealth = CreatePlayerWithBurn(out Stats stats);
        Health mob = CreateMob("Blob", Vector2.right, 10f);
        Physics2D.SyncTransforms();

        playerHealth.NotifyDamageBlocked();

        Assert.That(playerHealth.currentHP, Is.EqualTo(6f));
        Assert.That(mob.GetComponent<BulkBurnStatus>(), Is.Not.Null);
    }

    [Test]
    public void BurnDamage_HasItsOwnTelemetrySource()
    {
        Health playerHealth = CreatePlayerWithBurn(out Stats stats);
        Health mob = CreateMob("Blob", Vector2.right, 10f);
        Physics2D.SyncTransforms();
        var recorder = RunTelemetryRecorder.Begin(() => 10f, null);

        playerHealth.DealDamage(-1f);
        mob.GetComponent<BulkBurnStatus>().Advance(2f);

        Assert.That(recorder.Finish().damageDealt.Single(entry =>
            entry.source == BulkEffects.DamageSource).value, Is.EqualTo(6f));
    }

    private Health CreatePlayerWithBurn(out Stats stats)
    {
        GameObject player = CreateObject("Player");
        stats = player.AddComponent<Stats>();
        GameObject healthObject = CreateObject("Player Health");
        healthObject.transform.SetParent(player.transform, false);
        Health health = healthObject.AddComponent<Health>();
        health.stats = stats;
        health.SetMaxHP(6f);
        var perk = new BulkBurnPerk(1f, stats);
        perk.callback(stats, perk);
        return health;
    }

    private Health CreateMob(string name, Vector2 position, float hp)
    {
        GameObject mob = CreateObject(name);
        mob.transform.position = position;
        Health health = mob.AddComponent<Health>();
        health.SetMaxHP(hp);
        GameObject hitbox = CreateObject(name + " hitbox");
        hitbox.transform.SetParent(mob.transform, false);
        hitbox.tag = "MobsToPlayer";
        hitbox.AddComponent<CircleCollider2D>().radius = .1f;
        return health;
    }

    private GameObject CreateObject(string name)
    {
        GameObject gameObject = new GameObject(name);
        objects.Add(gameObject);
        return gameObject;
    }
}
