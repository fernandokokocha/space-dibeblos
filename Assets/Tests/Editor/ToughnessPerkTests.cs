using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class ToughnessPerkTests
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
    public void ToughnessSchool_ContainsOncePerRunBurnSpecialWithCardText()
    {
        Stats stats = CreateObject("Stats").AddComponent<Stats>();
        var list = new PerkList(stats);

        List<IPerk> offer = list.RollPerks(3, 0, 5,
            new[] { PerkSchool.Toughness }, new System.Random(1));
        ToughnessBurnPerk perk = offer.Single() as ToughnessBurnPerk;

        Assert.That(perk, Is.Not.Null);
        Assert.That(perk.GetNameWithRarity(),
            Is.EqualTo("Every hit you take burns the mobs around you"));
        perk.callback(stats, perk);
        List<IPerk> laterOffer = list.RollPerks(3, 0, 10,
            new[] { PerkSchool.Toughness }, new System.Random(1));
        Assert.That(laterOffer.Any(candidate => candidate is ToughnessBurnPerk), Is.False);
    }

    [Test]
    public void AcceptedHit_BurnsEveryMobWithinConfiguredRadiusOverConfiguredDuration()
    {
        Health playerHealth = CreatePlayerWithBurn(out Stats stats);
        Health edge = CreateMob("Edge", new Vector2(2.5f, 0f), 10f);
        Health outside = CreateMob("Outside", new Vector2(2.51f, 0f), 10f);
        Physics2D.SyncTransforms();

        Assert.That(playerHealth.DealDamage(-1f), Is.True);
        ToughnessBurnStatus burn = edge.GetComponent<ToughnessBurnStatus>();
        Assert.That(burn, Is.Not.Null);
        Assert.That(outside.GetComponent<ToughnessBurnStatus>(), Is.Null);
        Assert.That(burn.RemainingDamage, Is.EqualTo(1f));

        burn.Advance(1f);
        Assert.That(edge.currentHP, Is.EqualTo(9.5f).Within(.001f));
        burn.Advance(1f);
        Assert.That(edge.currentHP, Is.EqualTo(9f).Within(.001f));
        Assert.That(Calibration.Current.perks.toughnessBurnRadius, Is.EqualTo(2.5f));
        Assert.That(Calibration.Current.perks.toughnessBurnDuration, Is.EqualTo(2f));
    }

    [Test]
    public void ShieldBlockedHit_AlsoBurnsNearbyMobs()
    {
        Health playerHealth = CreatePlayerWithBurn(out Stats stats);
        Health mob = CreateMob("Blob", Vector2.right, 10f);
        Physics2D.SyncTransforms();

        playerHealth.NotifyDamageBlocked();

        Assert.That(playerHealth.currentHP, Is.EqualTo(6f));
        Assert.That(mob.GetComponent<ToughnessBurnStatus>(), Is.Not.Null);
    }

    [Test]
    public void BurnDamage_HasItsOwnTelemetrySource()
    {
        Health playerHealth = CreatePlayerWithBurn(out Stats stats);
        Health mob = CreateMob("Blob", Vector2.right, 10f);
        Physics2D.SyncTransforms();
        var recorder = RunTelemetryRecorder.Begin(() => 10f, null);

        playerHealth.DealDamage(-1f);
        mob.GetComponent<ToughnessBurnStatus>().Advance(2f);

        Assert.That(recorder.Finish().damageDealt.Single(entry =>
            entry.source == ToughnessEffects.DamageSource).value, Is.EqualTo(1f));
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
        var perk = new ToughnessBurnPerk(1f);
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
