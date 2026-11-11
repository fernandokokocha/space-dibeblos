using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class ShieldPopTests
{
    private readonly List<Object> created = new List<Object>();

    [TearDown]
    public void TearDown()
    {
        RunTelemetryRecorder.Active?.Finish();
        for (int i = created.Count - 1; i >= 0; i--)
            if (created[i]) Object.DestroyImmediate(created[i]);
        created.Clear();
    }

    [Test]
    public void BlockedHit_DamagesMobsInsideRadiusButNotOutside()
    {
        Health player = CreatePlayer(3f, true);
        Mob insideMob = CreateMob("Inside", new Vector2(3.9f, 0f), 10f);
        Mob outsideMob = CreateMob("Outside", new Vector2(4.1f, 0f), 10f);
        Health inside = insideMob.myHealth;
        Health outside = outsideMob.myHealth;
        var recorder = RunTelemetryRecorder.Begin(() => 1f, null);

        Assert.That(player.DealDamage(-1f), Is.False);

        Assert.That(inside.currentHP, Is.EqualTo(7f));
        Assert.That(insideMob.IsPushSliding, Is.True);
        Assert.That(outside.currentHP, Is.EqualTo(10f));
        Assert.That(outsideMob.IsPushSliding, Is.False);
        Assert.That(recorder.Finish().damageDealt.Single(value =>
            value.source == ShieldPopEffects.DamageSource).value, Is.EqualTo(3f));
    }

    [Test]
    public void UnblockedHit_DoesNotPop()
    {
        Health player = CreatePlayer(3f, true);
        player.DealDamage(-1f);
        Health freshMob = CreateMob("Fresh", Vector2.right, 10f).myHealth;

        Assert.That(player.DealDamage(-1f), Is.True);
        Assert.That(freshMob.currentHP, Is.EqualTo(10f));
    }

    [Test]
    public void MaxHpRaisesDamageAndAreaRaisesRadius()
    {
        Health player = CreatePlayer(6f, true, .5f);
        Health mob = CreateMob("Area catch", new Vector2(4.4f, 0f), 20f).myHealth;

        player.DealDamage(-1f);

        Assert.That(ShieldPopEffects.Radius(.5f), Is.EqualTo(6f));
        Assert.That(mob.currentHP, Is.EqualTo(14f));
    }

    [Test]
    public void ShieldPop_UsesPlayersCurrentPositionAsInstantCentre()
    {
        Health player = CreatePlayer(3f, true);
        player.transform.root.position = new Vector2(5f, 0f);
        Mob currentInside = CreateMob("At current position", new Vector2(7.99f, 0f), 10f);
        Mob oldInside = CreateMob("At old position", new Vector2(.5f, 0f), 10f);

        player.DealDamage(-1f);

        Assert.That(currentInside.myHealth.currentHP, Is.EqualTo(7f));
        Assert.That(currentInside.IsPushSliding, Is.True);
        Assert.That(oldInside.myHealth.currentHP, Is.EqualTo(10f));
        Assert.That(oldInside.IsPushSliding, Is.False);
    }

    [Test]
    public void ShieldPop_CentresOnHeroInsteadOfOffsetHealthBar()
    {
        Health player = CreatePlayer(3f, true);
        player.transform.localPosition = new Vector2(0f, 1.23f);
        Mob southInside = CreateMob("South inside", new Vector2(0f, -3.99f), 10f);
        Mob northOutside = CreateMob("North outside", new Vector2(0f, 4.01f), 10f);

        player.DealDamage(-1f);

        Assert.That(southInside.myHealth.currentHP, Is.EqualTo(7f));
        Assert.That(southInside.IsPushSliding, Is.True);
        Assert.That(northOutside.myHealth.currentHP, Is.EqualTo(10f));
        Assert.That(northOutside.IsPushSliding, Is.False);
    }

    [Test]
    public void BulkShrineShieldPopsForHeroWithoutWelderShield()
    {
        Health player = CreatePlayer(3f, false);
        Health mob = CreateMob("Blob", Vector2.right, 10f).myHealth;
        ShrineEffects.GrantBulk(player);

        player.DealDamage(-1f);

        Assert.That(mob.currentHP, Is.EqualTo(7f));
    }

    [Test]
    public void BulkAndWelderBlocksMakeTwoPopsOverTwoHits()
    {
        Health player = CreatePlayer(3f, true);
        Health mob = CreateMob("Brute", Vector2.right, 20f).myHealth;
        ShrineEffects.GrantBulk(player);
        var recorder = RunTelemetryRecorder.Begin(() => 1f, null);

        Assert.That(player.DealDamage(-1f), Is.False);
        Assert.That(player.DealDamage(-1f), Is.False);

        Assert.That(mob.currentHP, Is.EqualTo(14f));
        Assert.That(recorder.Finish().shockwavesFired, Is.EqualTo(2));
    }

    [Test]
    public void ShockwaveAndPopOfSameRadiusCatchAndPushTheSameMobs()
    {
        Mob shockwaveInside = CreateMob("Shockwave inside", new Vector2(3.9f, 0f), 20f);
        Mob shockwaveOutside = CreateMob("Shockwave outside", new Vector2(4.1f, 0f), 20f);
        Mob popInside = CreateMob("Pop inside", new Vector2(3.9f, 2f), 20f);
        Mob popOutside = CreateMob("Pop outside", new Vector2(4.1f, 2f), 20f);

        int shockwaveHits = ControlEffects.ApplyShockwaveBurst(null, Vector2.zero, 4f, 1f,
            new[] { shockwaveInside, shockwaveOutside });
        int popHits = ShieldPopEffects.ApplyBurst(null, Vector2.up * 2f, 4f, 3f,
            new[] { popInside, popOutside });

        Assert.That(shockwaveHits, Is.EqualTo(1));
        Assert.That(popHits, Is.EqualTo(1));
        Assert.That(shockwaveInside.PushSlideTarget - (Vector2)shockwaveInside.transform.position,
            Is.EqualTo(popInside.PushSlideTarget - (Vector2)popInside.transform.position));
        Assert.That(shockwaveOutside.IsPushSliding, Is.False);
        Assert.That(popOutside.IsPushSliding, Is.False);
    }

    [Test]
    public void SharedBlastUsesOneRadiusAndOnlyDamageFormulaDiffers()
    {
        Mob shockwaveTarget = CreateMob("Shockwave target", Vector2.right, 20f);
        Mob popTarget = CreateMob("Pop target", Vector2.left, 20f);

        ControlEffects.ApplyShockwaveBurst(null, Vector2.zero,
            ControlEffects.ShockwaveRadius(.5f), 1f, new[] { shockwaveTarget });
        ShieldPopEffects.ApplyBurst(null, Vector2.zero,
            ShieldPopEffects.Radius(.5f), ShieldPopEffects.Damage(3f), new[] { popTarget });

        Assert.That(ShieldPopEffects.Radius(.5f),
            Is.EqualTo(ControlEffects.ShockwaveRadius(.5f)));
        Assert.That(shockwaveTarget.myHealth.currentHP, Is.EqualTo(19.98f).Within(.0001f));
        Assert.That(popTarget.myHealth.currentHP, Is.EqualTo(17f));
        Assert.That(shockwaveTarget.PushSlideTarget.x, Is.EqualTo(4f).Within(.001f));
        Assert.That(popTarget.PushSlideTarget.x, Is.EqualTo(-4f).Within(.001f));
    }

    [Test]
    public void FrozenMobsTakeDoubleAndPopCanFreezeSurvivors()
    {
        Health player = CreatePlayer(3f, true);
        player.stats.freezeChance = 1f;
        Mob mob = CreateMob("Frozen target", Vector2.right, 20f);
        mob.FreezeFor(10f);

        player.DealDamage(-1f);

        Assert.That(mob.myHealth.currentHP, Is.EqualTo(14f));
        Assert.That(mob.IsFrozen, Is.True);
    }

    [Test]
    public void BossAndShrineGuardTakeDamageButAreNotPushable()
    {
        Mob boss = CreateMob("Boss", Vector2.right, 20f);
        Mob guard = CreateMob("Guard", Vector2.left, 20f);
        boss.isBoss = true;
        guard.isShrineGuard = true;

        Assert.That(ShieldPopEffects.ShouldPush(boss), Is.False);
        Assert.That(ShieldPopEffects.ShouldPush(guard), Is.False);
        ShieldPopEffects.ApplyBurst(null, Vector2.zero, 4f, 3f, new[] { boss, guard });
        ControlEffects.ApplyShockwaveBurst(null, Vector2.zero, 4f, 1f,
            new[] { boss, guard });
        Assert.That(boss.myHealth.currentHP, Is.EqualTo(16.96f).Within(.0001f));
        Assert.That(guard.myHealth.currentHP, Is.EqualTo(16.96f).Within(.0001f));
        Assert.That(boss.IsPushSliding, Is.False);
        Assert.That(guard.IsPushSliding, Is.False);
    }

    [Test]
    public void BulkShrineRewardMentionsThePoppingShield()
    {
        Assert.That(ShrineSettings.RewardMessage(ShrineType.Bulk),
            Does.Contain("shield that blocks one hit and pops"));
    }

    private Health CreatePlayer(float maxHp, bool welderShield, float area = 0f)
    {
        GameObject player = Track(new GameObject("Player"));
        Stats stats = player.AddComponent<Stats>();
        stats.area = area;
        GameObject healthObject = new GameObject("Health");
        healthObject.transform.SetParent(player.transform, false);
        Health health = healthObject.AddComponent<Health>();
        health.stats = stats;
        health.playerInvulnerabilityDuration = 0f;
        health.SetMaxHP(maxHp);
        if (welderShield)
        {
            PlayerShield shield = healthObject.AddComponent<PlayerShield>();
            shield.Initialize(health, 8f, false);
        }
        return health;
    }

    private Mob CreateMob(string name, Vector2 position, float hp)
    {
        GameObject root = Track(new GameObject(name));
        root.transform.position = position;
        root.AddComponent<SpriteRenderer>();
        root.AddComponent<Rigidbody2D>();
        GameObject healthObject = new GameObject("Health");
        healthObject.transform.SetParent(root.transform, false);
        Health health = healthObject.AddComponent<Health>();
        health.SetMaxHP(hp);
        Mob mob = root.AddComponent<Mob>();
        mob.myHealth = health;
        return mob;
    }

    private GameObject Track(GameObject value)
    {
        created.Add(value);
        return value;
    }
}
