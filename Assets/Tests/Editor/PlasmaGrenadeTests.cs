using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class PlasmaGrenadeTests
{
    private readonly List<GameObject> objects = new List<GameObject>();

    [TearDown]
    public void TearDown()
    {
        foreach (GameObject gameObject in objects)
            if (gameObject) Object.DestroyImmediate(gameObject);
        objects.Clear();
    }

    [Test]
    public void Blast_HitsEveryMobInsideRadiusAndNoneOutside_WithoutHurtingPlayer()
    {
        Transform player = CreatePlayer(5f);
        Health first = CreateMob("Inside A", new Vector2(0.4f, 0f), 5f);
        Health second = CreateMob("Inside B", new Vector2(-1.09f, 0f), 5f);
        Health outside = CreateMob("Outside", new Vector2(1.31f, 0f), 5f);
        Stats stats = player.GetComponent<Stats>();
        stats.damage = 1f;
        Physics2D.SyncTransforms();

        int hits = PlasmaGrenade.Blast(Vector2.zero, PlasmaGrenade.BlastRadius, stats, player, null);

        Assert.That(hits, Is.EqualTo(2));
        Assert.That(first.currentHP, Is.EqualTo(4f));
        Assert.That(second.currentHP, Is.EqualTo(4f));
        Assert.That(outside.currentHP, Is.EqualTo(5f));
        Assert.That(player.GetChild(0).GetComponent<Health>().currentHP, Is.EqualTo(5f));
    }

    [Test]
    public void LandingPoint_IsCappedAtWeaponRange()
    {
        Assert.That(PlasmaGrenade.LandingPoint(new Vector2(2f, 3f), new Vector2(20f, 3f), 8f),
            Is.EqualTo(new Vector2(10f, 3f)));
        Assert.That(PlasmaGrenade.LandingPoint(new Vector2(2f, 3f), new Vector2(5f, 7f), 8f),
            Is.EqualTo(new Vector2(5f, 7f)));
    }

    [Test]
    public void LevelFive_BlastRadiusIsFortyPercentLarger()
    {
        Assert.That(PlasmaGrenade.BlastRadiusForLevel(5),
            Is.EqualTo(PlasmaGrenade.BlastRadius * 1.4f).Within(.0001f));
    }

    [Test]
    public void Area_MultipliesBlastRadiusOnTopOfWeaponLevel()
    {
        Assert.That(PlasmaGrenade.BlastRadiusForLevel(1, .5f),
            Is.EqualTo(PlasmaGrenade.BlastRadius * 1.5f).Within(.0001f));
        Assert.That(PlasmaGrenade.BlastRadiusForLevel(5, .5f),
            Is.EqualTo(PlasmaGrenade.BlastRadius * 1.4f * 1.5f).Within(.0001f));
    }

    [Test]
    public void SideGrenade_DealsFullDamageCritsAndHeals()
    {
        Transform player = CreatePlayer(5f);
        Health mob = CreateMob("Target", Vector2.zero, 5f);
        Stats stats = player.GetComponent<Stats>();
        stats.damage = 2f;
        stats.critChance = 1f;
        stats.critMultiplier = 2f;
        stats.lifesteal = .5f;
        player.GetChild(0).GetComponent<Health>().DealDamage(-2f);
        Physics2D.SyncTransforms();

        PlasmaGrenade.Blast(Vector2.zero, PlasmaGrenade.BlastRadius, stats, player, null);

        Assert.That(mob.currentHP, Is.EqualTo(1f).Within(0.001f));
        Assert.That(player.GetChild(0).GetComponent<Health>().currentHP, Is.EqualTo(5f));
    }

    [Test]
    public void VampireFangs_HealThreePercentOfActualDamage_NotOverkill()
    {
        Transform player = CreatePlayer(10f);
        Health mob = CreateMob("Tiny target", Vector2.zero, 1f);
        Stats stats = player.GetComponent<Stats>();
        stats.damage = 10f;
        stats.lifesteal = .03f;
        stats.vampireFangs = true;
        Health playerHealth = player.GetChild(0).GetComponent<Health>();
        playerHealth.currentHP = 5f;
        Physics2D.SyncTransforms();

        PlasmaGrenade.Blast(Vector2.zero, PlasmaGrenade.BlastRadius, stats, player, null);

        Assert.That(mob.currentHP, Is.Zero);
        Assert.That(playerHealth.currentHP, Is.EqualTo(5.03f).Within(.001f));
    }

    private Transform CreatePlayer(float hp)
    {
        GameObject player = new GameObject("Player");
        objects.Add(player);
        player.tag = "Player";
        Stats stats = player.AddComponent<Stats>();
        stats.critChance = 0f;
        GameObject healthObject = new GameObject("Health");
        healthObject.transform.SetParent(player.transform, false);
        Health health = healthObject.AddComponent<Health>();
        health.stats = stats;
        health.SetMaxHP(hp);
        CircleCollider2D collider = player.AddComponent<CircleCollider2D>();
        collider.radius = 0.4f;
        return player.transform;
    }

    private Health CreateMob(string name, Vector2 position, float hp)
    {
        GameObject mob = new GameObject(name);
        objects.Add(mob);
        mob.transform.position = position;
        Health health = mob.AddComponent<Health>();
        health.SetMaxHP(hp);
        GameObject hitbox = new GameObject(name + " hitbox");
        hitbox.transform.SetParent(mob.transform, false);
        hitbox.tag = "MobsToPlayer";
        CircleCollider2D collider = hitbox.AddComponent<CircleCollider2D>();
        collider.radius = 0.1f;
        return health;
    }
}
