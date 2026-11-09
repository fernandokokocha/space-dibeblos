using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class PoliticianSwitchTests
{
    [SetUp]
    public void ResetShrineEffects()
    {
        ShrineEffectRuntime.Reset();
    }

    [TearDown]
    public void CleanUpRuntimeState()
    {
        ShrineEffectRuntime.Reset();
        RunTelemetryRecorder.Active?.Finish();
    }

    [Test]
    public void PoliticianTouch_AlwaysSwitchesWithoutDamage_ButOnlyOneMobAtATime()
    {
        GameObject player = CreatePlayer("Politician", 3f);
        Mob first = CreateMob("First", Vector2.zero, 1f);
        Mob second = CreateMob("Second", Vector2.zero, 1f);
        try
        {
            DealDamage firstContact = first.GetComponentInChildren<DealDamage>();
            Assert.That(firstContact.TryDamagePlayer(player, 1f), Is.False);
            Assert.That(player.GetComponentInChildren<Health>().currentHP, Is.EqualTo(3f));
            Assert.That(first.IsSwitched, Is.True);

            DealDamage secondContact = second.GetComponentInChildren<DealDamage>();
            Assert.That(secondContact.TryDamagePlayer(player, 0f), Is.True);
            Assert.That(player.GetComponentInChildren<Health>().currentHP, Is.EqualTo(2f));
            Assert.That(second.IsSwitched, Is.False);
        }
        finally
        {
            Object.DestroyImmediate(player);
            Object.DestroyImmediate(first.gameObject);
            Object.DestroyImmediate(second.gameObject);
        }
    }

    [Test]
    public void OpposingMobContact_DealsBothMobsDamageAtTheSameTime()
    {
        GameObject player = CreatePlayer("Politician", 3f);
        Mob turncoat = CreateMob("Turncoat", Vector2.right, 3f);
        Mob ordinary = CreateMob("Ordinary", Vector2.zero, 3f);
        try
        {
            Assert.That(turncoat.TrySwitch(player.transform, 1f, 0f), Is.True);
            Assert.That(Mob.NearestSwitchedMob(ordinary, new[] { ordinary, turncoat }),
                Is.SameAs(turncoat));

            Assert.That(ordinary.GetComponentInChildren<DealDamage>().TryDamageMob(turncoat),
                Is.True);
            Assert.That(turncoat.GetComponentInChildren<Health>().currentHP, Is.EqualTo(2f));
            Assert.That(ordinary.GetComponentInChildren<Health>().currentHP, Is.EqualTo(2f));
        }
        finally
        {
            Object.DestroyImmediate(player);
            Object.DestroyImmediate(turncoat.gameObject);
            Object.DestroyImmediate(ordinary.gameObject);
        }
    }

    [TestCase(Loadout.Beam)]
    [TestCase(Loadout.DogLauncher)]
    [TestCase(Loadout.Laser)]
    [TestCase(Loadout.PlasmaGrenade)]
    [TestCase(ControlEffects.ShockwaveDamageSource)]
    [TestCase(ShieldPopEffects.DamageSource)]
    [TestCase(PrecisionEffects.PopDamageSource)]
    [TestCase(GreedEffects.GemPopDamageSource)]
    [TestCase(BulkEffects.DamageSource)]
    [TestCase(CloseCallEffects.DamageSource)]
    [TestCase(Loadout.PetRock)]
    public void SwitchedMob_IgnoresEveryPoliticianDamageSource(string damageSource)
    {
        Mob turncoat = CreateMob("Turncoat", Vector2.zero, 3f);
        try
        {
            turncoat.SetSwitchedStateForTests(true, 5f);
            Health health = turncoat.GetComponentInChildren<Health>();

            Assert.That(health.DealDamage(-1f, null, damageSource), Is.False, damageSource);
            Assert.That(health.currentHP, Is.EqualTo(3f), damageSource);
        }
        finally { Object.DestroyImmediate(turncoat.gameObject); }
    }

    [Test]
    public void SwitchedMob_HurtsMobsNotPlayer_AndReturnsToNormalAfterDuration()
    {
        GameObject player = CreatePlayer("Politician", 3f);
        Mob turncoat = CreateMob("Turncoat", Vector2.zero, 3f);
        Mob target = CreateMob("Target", Vector2.right, 3f);
        try
        {
            Assert.That(turncoat.TrySwitch(player.transform, 0f, 10f), Is.True);
            DealDamage contact = turncoat.GetComponentInChildren<DealDamage>();

            Assert.That(contact.TryDamagePlayer(player, 1f), Is.False);
            Assert.That(player.GetComponentInChildren<Health>().currentHP, Is.EqualTo(3f));
            Assert.That(contact.TryDamageMob(target), Is.True);
            Assert.That(target.GetComponentInChildren<Health>().currentHP, Is.EqualTo(2f));
            Assert.That(turncoat.GetComponentInChildren<Health>().currentHP, Is.EqualTo(2f));

            turncoat.TickSwitchedState(10f + Calibration.Current.Hero("Politician").switchDuration);

            Assert.That(turncoat.IsSwitched, Is.False);
            Assert.That(turncoat.CanAttack, Is.True);
        }
        finally
        {
            Object.DestroyImmediate(player);
            Object.DestroyImmediate(turncoat.gameObject);
            Object.DestroyImmediate(target.gameObject);
        }
    }

    [TestCase(1, 5f)]
    [TestCase(5, 8f)]
    public void SwitchedMobDurationUsesPoliticianLevel(int level, float duration)
    {
        GameObject player = CreatePlayer("Politician", 3f, level);
        Mob turncoat = CreateMob("Turncoat", Vector2.zero, 3f);
        try
        {
            Assert.That(turncoat.TrySwitch(player.transform, 0f, 10f), Is.True);
            turncoat.TickSwitchedState(10f + duration - .01f);
            Assert.That(turncoat.IsSwitched, Is.True);
            turncoat.TickSwitchedState(10f + duration);
            Assert.That(turncoat.IsSwitched, Is.False);
        }
        finally
        {
            Object.DestroyImmediate(player);
            Object.DestroyImmediate(turncoat.gameObject);
        }
    }

    [Test]
    public void BossGuardAndOtherHeroes_NeverSwitchMobs()
    {
        GameObject politician = CreatePlayer("Politician", 3f);
        GameObject druid = CreatePlayer("Druid", 3f);
        Mob boss = CreateMob("Boss", Vector2.zero, 1f);
        Mob guard = CreateMob("Guard", Vector2.zero, 1f);
        Mob ordinary = CreateMob("Ordinary", Vector2.zero, 1f);
        boss.isBoss = true;
        guard.isShrineGuard = true;
        try
        {
            Assert.That(boss.TrySwitch(politician.transform, 0f, 0f), Is.False);
            Assert.That(guard.TrySwitch(politician.transform, 0f, 0f), Is.False);
            Assert.That(ordinary.TrySwitch(druid.transform, 0f, 0f), Is.False);
        }
        finally
        {
            Object.DestroyImmediate(politician);
            Object.DestroyImmediate(druid);
            Object.DestroyImmediate(boss.gameObject);
            Object.DestroyImmediate(guard.gameObject);
            Object.DestroyImmediate(ordinary.gameObject);
        }
    }

    [Test]
    public void SwitchedMob_ChoosesNearestOtherHostileMob()
    {
        Mob source = CreateMob("Source", Vector2.zero, 1f);
        Mob near = CreateMob("Near", Vector2.right, 1f);
        Mob far = CreateMob("Far", Vector2.right * 3f, 1f);
        Mob ally = CreateMob("Ally", Vector2.right * .25f, 1f);
        ally.SetSwitchedStateForTests(true, 5f);
        try
        {
            Assert.That(Mob.NearestHostileMob(source, new[] { far, source, ally, near }), Is.SameAs(near));
        }
        finally
        {
            Object.DestroyImmediate(source.gameObject);
            Object.DestroyImmediate(near.gameObject);
            Object.DestroyImmediate(far.gameObject);
            Object.DestroyImmediate(ally.gameObject);
        }
    }

    [Test]
    public void GunAutoTarget_RejectsSwitchedMobs()
    {
        Mob mob = CreateMob("Mob", Vector2.zero, 1f);
        try
        {
            Assert.That(Weapon.IsAutoTarget(mob.gameObject), Is.True);
            mob.SetSwitchedStateForTests(true, 5f);
            Assert.That(Weapon.IsAutoTarget(mob.gameObject), Is.False);
        }
        finally
        {
            Object.DestroyImmediate(mob.gameObject);
        }
    }

    [Test]
    public void SwitchedMobDamageKillsAndCount_HaveTheirOwnTelemetrySource()
    {
        RunTelemetryRecorder recorder = RunTelemetryRecorder.Begin(() => 0f, null);
        GameObject player = CreatePlayer("Politician", 3f);
        Mob turncoat = CreateMob("Turncoat", Vector2.zero, 1f);
        Mob target = CreateMob("Target", Vector2.right, 1f);
        try
        {
            turncoat.TrySwitch(player.transform, 0f, 0f);
            turncoat.GetComponentInChildren<DealDamage>().TryDamageMob(target);
            RunTelemetry telemetry = recorder.Finish();

            Assert.That(telemetry.mobsSwitched, Is.EqualTo(1));
            Assert.That(telemetry.damageDealt.Single(value =>
                value.source == PoliticianSwitchRuntime.DamageSource).value, Is.EqualTo(1f));
            Assert.That(telemetry.kills.Single(value =>
                value.source == PoliticianSwitchRuntime.DamageSource).count, Is.EqualTo(1));
        }
        finally
        {
            Object.DestroyImmediate(player);
            Object.DestroyImmediate(turncoat.gameObject);
            Object.DestroyImmediate(target.gameObject);
        }
    }

    [Test]
    public void PoliticianPicker_ExplainsSwitchingSides()
    {
        HeroCalibration values = Calibration.Current.Hero("Politician");

        Assert.That(values.switchChance, Is.EqualTo(1f));
        Assert.That(values.switchDuration, Is.EqualTo(5f));
        Assert.That(PickHero.HeroKitText(values), Does.Contain(
            "The first mob that touches you switches sides for a few seconds"));
        Assert.That(Resources.Load<Sprite>("HeroPerks/PoliticianRosette"), Is.Not.Null);
    }

    private static GameObject CreatePlayer(string hero, float hp, int level = 1)
    {
        GameObject player = new GameObject(hero);
        GameObject healthObject = new GameObject("Health");
        healthObject.transform.SetParent(player.transform, false);
        healthObject.AddComponent<Health>().SetMaxHP(hp);
        PoliticianSwitchRuntime.AddForHero(player, hero, level);
        return player;
    }

    private static Mob CreateMob(string name, Vector2 position, float hp)
    {
        GameObject root = new GameObject(name);
        root.tag = "Mob";
        root.transform.position = position;
        root.AddComponent<SpriteRenderer>();
        root.AddComponent<Rigidbody2D>();
        GameObject contactObject = new GameObject("Health and contact");
        contactObject.transform.SetParent(root.transform, false);
        Health health = contactObject.AddComponent<Health>();
        health.SetMaxHP(hp);
        DealDamage contact = contactObject.AddComponent<DealDamage>();
        contact.damage = 1f;
        contact.damageCooldown = 0f;
        return root.AddComponent<Mob>();
    }
}
