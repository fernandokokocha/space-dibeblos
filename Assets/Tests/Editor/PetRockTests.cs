using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class PetRockTests
{
    private readonly List<GameObject> objects = new List<GameObject>();

    [TearDown]
    public void TearDown()
    {
        if (RunTelemetryRecorder.Active != null)
            RunTelemetryRecorder.Active.Finish();
        foreach (GameObject gameObject in objects)
            if (gameObject) Object.DestroyImmediate(gameObject);
        objects.Clear();
    }

    [Test]
    public void Hit_DealsCritShotDamage_KnocksOutward_AndRecordsPetRockDamage()
    {
        Transform player = CreatePlayer(out Stats stats, out Health playerHealth);
        stats.damage = 2f;
        stats.critMultiplier = 2f;
        stats.lifesteal = .25f;
        playerHealth.currentHP = 5f;
        Health mobHealth = CreateMob("Blob", new Vector2(1f, 0f), 10f, false);
        RunTelemetryRecorder recorder = RunTelemetryRecorder.Begin(() => 0f, null);

        bool hit = PetRockRuntime.Hit(stats, mobHealth.GetComponentInParent<Mob>(),
            player, null, true);

        Assert.That(hit, Is.True);
        Assert.That(mobHealth.currentHP, Is.EqualTo(7f));
        Assert.That(mobHealth.transform.parent.position.x, Is.EqualTo(1f).Within(.001f));
        Assert.That(mobHealth.GetComponentInParent<Mob>().PushSlideTarget.x,
            Is.EqualTo(3f).Within(.001f));
        Assert.That(playerHealth.currentHP, Is.EqualTo(5.75f));
        Assert.That(recorder.Finish().damageDealt.Single(value => value.source == Loadout.PetRock).value,
            Is.EqualTo(3f));
    }

    [Test]
    public void Hit_DamagesBossWithoutKnockingItBack()
    {
        Transform player = CreatePlayer(out Stats stats, out _);
        stats.damage = 2f;
        Health bossHealth = CreateMob("Solbebid", new Vector2(1f, 0f), 10f, true);

        Assert.That(PetRockRuntime.Hit(stats, bossHealth.GetComponentInParent<Mob>(),
            player, null, false), Is.True);
        Assert.That(bossHealth.currentHP, Is.EqualTo(8.5f));
        Assert.That((Vector2)bossHealth.transform.parent.position, Is.EqualTo(new Vector2(1f, 0f)));
    }

    [Test]
    public void SameMob_CannotBeHitTwiceWithinHalfASecond()
    {
        Transform player = CreatePlayer(out Stats stats, out _);
        Mob mob = CreateMob("Blob", new Vector2(1f, 0f), 10f, false).GetComponentInParent<Mob>();
        var cooldown = new PetRockHitCooldown(.5f);

        Assert.That(cooldown.TryUse(mob.transform, 10f), Is.True);
        Assert.That(cooldown.TryUse(mob.transform, 10.49f), Is.False);
        Assert.That(cooldown.TryUse(mob.transform, 10.5f), Is.True);
        Assert.That(stats, Is.Not.Null);
    }

    [Test]
    public void OrbitRadius_IsMultipliedByArea()
    {
        Transform player = CreatePlayer(out Stats stats, out _);
        stats.area = .5f;

        Assert.That(PetRockRuntime.OrbitRadius(stats),
            Is.EqualTo(Calibration.Current.passives.petRockOrbitRadius * 1.5f).Within(.0001f));
        Assert.That(player, Is.Not.Null);
    }

    private Transform CreatePlayer(out Stats stats, out Health health)
    {
        GameObject player = new GameObject("Player");
        objects.Add(player);
        stats = player.AddComponent<Stats>();
        GameObject healthObject = new GameObject("Health");
        healthObject.transform.SetParent(player.transform, false);
        health = healthObject.AddComponent<Health>();
        health.stats = stats;
        health.SetMaxHP(10f);
        return player.transform;
    }

    private Health CreateMob(string name, Vector2 position, float hp, bool boss)
    {
        GameObject mobObject = new GameObject(name);
        objects.Add(mobObject);
        mobObject.transform.position = position;
        mobObject.AddComponent<SpriteRenderer>();
        mobObject.AddComponent<Rigidbody2D>();
        GameObject healthObject = new GameObject("Health");
        healthObject.transform.SetParent(mobObject.transform, false);
        Health health = healthObject.AddComponent<Health>();
        health.SetMaxHP(hp);
        Mob mob = mobObject.AddComponent<Mob>();
        mob.isBoss = boss;
        GameObject hitbox = new GameObject("Hitbox");
        hitbox.transform.SetParent(mobObject.transform, false);
        hitbox.tag = "MobsToPlayer";
        hitbox.AddComponent<CircleCollider2D>().radius = .2f;
        return health;
    }
}
