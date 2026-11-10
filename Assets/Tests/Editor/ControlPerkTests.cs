using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class ControlPerkTests
{
    [Test]
    public void FrozenMob_TakesDoubleDamageUntilItThaws()
    {
        GameObject mobObject = new GameObject("Frozen mob");
        GameObject healthObject = new GameObject("Health");
        healthObject.transform.SetParent(mobObject.transform, false);
        Health health = healthObject.AddComponent<Health>();
        health.SetMaxHP(20f);
        mobObject.AddComponent<Rigidbody2D>();
        try
        {
            Mob mob = mobObject.AddComponent<Mob>();
            mob.FreezeFor(10f);

            health.DealDamage(-2f, null, "test");
            Assert.That(health.currentHP, Is.EqualTo(16f));

            mob.Thaw();
            health.DealDamage(-2f, null, "test");
            Assert.That(health.currentHP, Is.EqualTo(14f));
        }
        finally
        {
            Object.DestroyImmediate(mobObject);
        }
    }

    [Test]
    public void Area_DoesNotChangeBeamOrLaserShapes()
    {
        var player = new GameObject("Player");
        var bullet = new GameObject("Bullet");
        try
        {
            Stats stats = player.AddComponent<Stats>();
            stats.area = 1f;
            bullet.transform.localScale = Vector3.one * .3f;
            bullet.AddComponent<SpriteRenderer>();
            bullet.AddComponent<TrailRenderer>();
            CircleCollider2D collider = bullet.AddComponent<CircleCollider2D>();
            collider.radius = .5f;
            float bulletRadius = collider.radius * bullet.transform.lossyScale.x;

            ProjectileVisuals.Apply(bullet, Loadout.Beam, true);

            Assert.That(collider.radius * bullet.transform.lossyScale.x, Is.EqualTo(bulletRadius));
            Assert.That(LaserShot.MainWidth, Is.EqualTo(.2f));
            Assert.That(LaserShot.SideWidth, Is.EqualTo(.13f));
        }
        finally
        {
            Object.DestroyImmediate(player);
            Object.DestroyImmediate(bullet);
        }
    }

    [Test]
    public void FreezeRoll_UsesConfiguredChanceAndDuration()
    {
        Assert.That(ControlEffects.ShouldFreeze(.049f, .05f), Is.True);
        Assert.That(ControlEffects.ShouldFreeze(.05f, .05f), Is.False);
        Assert.That(Calibration.Current.perks.freezeChance, Is.EqualTo(.03f));
        Assert.That(Calibration.Current.perks.freezeDuration, Is.EqualTo(1.5f));
    }

    [Test]
    public void NearbyAura_SlowsOnlyMobsInsideConfiguredRadius()
    {
        Assert.That(ControlEffects.MovementMultiplier(2.99f, 3f, .1f), Is.EqualTo(.9f));
        Assert.That(ControlEffects.MovementMultiplier(3f, 3f, .1f), Is.EqualTo(.9f));
        Assert.That(ControlEffects.MovementMultiplier(3.01f, 3f, .1f), Is.EqualTo(1f));
        Assert.That(ControlEffects.MovementMultiplier(1f, 3f, .6f), Is.EqualTo(.4f).Within(.0001f));
        Assert.That(Calibration.Current.perks.slowAuraRadius, Is.EqualTo(4.5f));
        Assert.That(ControlEffects.AuraRadius(.3f), Is.EqualTo(5.85f).Within(.0001f));
    }

    [Test]
    public void NearbyAura_PickCreatesVisibleRadiusOnPlayer()
    {
        var player = new GameObject("Player");
        try
        {
            Stats stats = player.AddComponent<Stats>();
            var perk = new SlowAuraPerk(1f, stats);
            perk.ApplyRarity(Rarity.Common);

            SlowAuraPerk.Apply(stats, perk);

            Assert.That(stats.nearbyMobSlow, Is.EqualTo(.05f).Within(.0001f));
            Assert.That(player.GetComponent<SlowAuraRuntime>(), Is.Not.Null);
            Assert.That(player.GetComponent<SlowAuraRuntime>().WorldRadius, Is.EqualTo(4.5f));
        }
        finally
        {
            Object.DestroyImmediate(player);
        }
    }

    [Test]
    public void Shockwave_FiresOnIntervalAndPushesDirectlyAway()
    {
        var clock = new ShockwaveClock(10f, 6f);

        Assert.That(clock.Tick(15.99f), Is.False);
        Assert.That(clock.Tick(16f), Is.True);
        Assert.That(clock.Tick(21.99f), Is.False);
        Assert.That(clock.Tick(22f), Is.True);
        Assert.That(ControlEffects.PushDestination(Vector2.right * 2f, Vector2.zero, 3f),
            Is.EqualTo(Vector2.right * 5f));
        var slide = new MobPushSlide();
        slide.Begin(Vector2.right * 2f, Vector2.right * 5f, 1f);
        Vector2 halfway = slide.Step(.5f);
        Assert.That(halfway.x, Is.EqualTo(3.5f).Within(.001f));
        Assert.That(Calibration.Current.perks.shockwaveRadius, Is.EqualTo(4f));
        Assert.That(Calibration.Current.perks.shockwavePush, Is.EqualTo(3f));
        Assert.That(Calibration.Current.perks.shockwaveVisualDuration,
            Is.EqualTo(.18f));
        Assert.That(Calibration.Current.perks.shockwavePushDuration,
            Is.EqualTo(.08f));
        Assert.That(ControlEffects.ShockwaveRadius(.3f), Is.EqualTo(5.2f).Within(.0001f));
    }

    [Test]
    public void Shockwave_InstantlyHitsAndPushesInsideCurrentCentreOnly()
    {
        var insideObject = new GameObject("Inside current burst");
        var outsideObject = new GameObject("Outside current burst");
        try
        {
            insideObject.transform.position = new Vector2(8.99f, 0f);
            outsideObject.transform.position = new Vector2(.5f, 0f);
            Health insideHealth = new GameObject("Health").AddComponent<Health>();
            insideHealth.transform.SetParent(insideObject.transform, false);
            insideHealth.SetMaxHP(10f);
            Health outsideHealth = new GameObject("Health").AddComponent<Health>();
            outsideHealth.transform.SetParent(outsideObject.transform, false);
            outsideHealth.SetMaxHP(10f);
            insideObject.AddComponent<Rigidbody2D>();
            outsideObject.AddComponent<Rigidbody2D>();
            Mob inside = insideObject.AddComponent<Mob>();
            Mob outside = outsideObject.AddComponent<Mob>();
            inside.myHealth = insideHealth;
            outside.myHealth = outsideHealth;

            int hitCount = ControlEffects.ApplyShockwaveBurst(null,
                new Vector2(5f, 0f), 4f, 1f, new[] { inside, outside });

            Assert.That(hitCount, Is.EqualTo(1));
            Assert.That(insideHealth.currentHP, Is.EqualTo(9.98f).Within(.0001f));
            Assert.That(inside.IsPushSliding, Is.True);
            Assert.That(inside.PushSlideTarget.x, Is.EqualTo(11.99f).Within(.001f));
            Assert.That(outsideHealth.currentHP, Is.EqualTo(10f));
            Assert.That(outside.IsPushSliding, Is.False);
            Assert.That(ControlEffects.BurstContains(new Vector2(5f, 0f),
                new Vector2(9.001f, 0f), 4f), Is.False);
        }
        finally
        {
            Object.DestroyImmediate(insideObject);
            Object.DestroyImmediate(outsideObject);
        }
    }

    [TestCase(1, .02f)]
    [TestCase(5, .1f)]
    [TestCase(10, .2f)]
    [TestCase(20, .2f)]
    public void Shockwave_DamagePerMobGrowsWithCaughtCrowdAndCapsAtTen(int caught,
        float expectedDamage)
    {
        Assert.That(ControlEffects.ShockwaveDamagePerMob(caught, 1f),
            Is.EqualTo(expectedDamage).Within(.0001f));
        Assert.That(Calibration.Current.perks.shockwaveDamagePerMob, Is.EqualTo(.02f));
        Assert.That(Calibration.Current.perks.shockwaveDamageMobCap, Is.EqualTo(10));
    }

    [Test]
    public void Shockwave_DruidHomeBonusMultipliesDamage()
    {
        var player = new GameObject("Druid");
        try
        {
            Stats stats = player.AddComponent<Stats>();
            stats.klass = "Druid";
            ShockwavePerk perk = new PerkList(stats).RollPerks(3, 5,
                new[] { PerkSchool.Control }, new System.Random(1))
                .OfType<ShockwavePerk>().Single();
            perk.callback(stats, perk);

            Assert.That(stats.shockwaveStrengthMultiplier, Is.EqualTo(1.5f));
            Assert.That(ControlEffects.ShockwaveDamagePerMob(5,
                stats.shockwaveStrengthMultiplier), Is.EqualTo(.15f).Within(.0001f));
        }
        finally
        {
            Object.DestroyImmediate(player);
        }
    }

    [Test]
    public void Shockwave_IsAFreezeHitAndReportsItsOwnDamageSource()
    {
        var player = new GameObject("Player");
        var mobObject = new GameObject("Mob");
        var healthObject = new GameObject("Health");
        healthObject.transform.SetParent(mobObject.transform, false);
        try
        {
            Stats stats = player.AddComponent<Stats>();
            stats.freezeChance = 1f;
            Health health = healthObject.AddComponent<Health>();
            health.SetMaxHP(20f);
            mobObject.AddComponent<Rigidbody2D>();
            Mob mob = mobObject.AddComponent<Mob>();
            mob.FreezeFor(10f);
            var recorder = RunTelemetryRecorder.Begin(() => 1f, null);

            ControlEffects.ApplyShockwaveHit(stats, mob, 2f);

            Assert.That(health.currentHP, Is.EqualTo(16f));
            Assert.That(mob.IsFrozen, Is.True);
            RunTelemetry result = recorder.Finish();
            Assert.That(result.perkFreezes, Is.EqualTo(1));
            Assert.That(result.damageDealt.Single(entry =>
                entry.source == ControlEffects.ShockwaveDamageSource).value, Is.EqualTo(4f));
        }
        finally
        {
            RunTelemetryRecorder.Active?.Finish();
            Object.DestroyImmediate(player);
            Object.DestroyImmediate(mobObject);
        }
    }

    [Test]
    public void AreaPerk_StacksWithRarityAndDruidHomeBonus()
    {
        var gameObject = new GameObject("Druid");
        try
        {
            Stats stats = gameObject.AddComponent<Stats>();
            stats.klass = "Druid";
            AreaPerk perk = new PerkList(stats).RollShrinePerks(PerkSchool.Control,
                new System.Random(3)).OfType<AreaPerk>().Single();
            perk.ApplyRarity(Rarity.Rare);

            perk.callback(stats, perk);
            perk.callback(stats, perk);

            Assert.That(stats.area, Is.EqualTo(.05f * 1.5f * 3f * 2f).Within(.0001f));
            Assert.That(perk.GetNameWithRarity(), Does.Contain("area"));
        }
        finally
        {
            Object.DestroyImmediate(gameObject);
        }
    }

    [Test]
    public void ControlSchool_ContainsFreezeAuraAndShockwaveSpecial()
    {
        var gameObject = new GameObject("Stats");
        try
        {
            var list = new PerkList(gameObject.AddComponent<Stats>());
            var normals = list.RollPerks(3, 7,
                new[] { PerkSchool.Control, PerkSchool.Firepower, PerkSchool.Bulk },
                new System.Random(1));
            var special = list.RollPerks(3, 5,
                new[] { PerkSchool.Control }, new System.Random(1));

            Assert.That(normals.Single(perk => perk.school == PerkSchool.Control).GetType(),
                Is.EqualTo(typeof(ArmorPerk)).Or.EqualTo(typeof(FreezeChancePerk))
                    .Or.EqualTo(typeof(AreaPerk)));
            Assert.That(special, Has.Count.EqualTo(1));
            Assert.That(special[0], Is.TypeOf<ShockwavePerk>());
            Assert.That(special[0].GetNameWithRarity(), Is.EqualTo(
                "Shockwave every 6 s: pushes nearby mobs away and hurts them more the more it catches"));
        }
        finally
        {
            Object.DestroyImmediate(gameObject);
        }
    }
}
