using NUnit.Framework;
using UnityEditor;
using UnityEngine;

public class BazookaTests
{
    [Test]
    public void HitDealsHeavyDamageAndPushesMobAwayFromPlayer()
    {
        HitResult result = HitMob(false, false, 20f);

        Assert.That(result.hp, Is.EqualTo(17f).Within(.001f));
        Assert.That(result.pushed, Is.True);
        Assert.That(Vector2.Distance(result.pushTarget, Vector2.right * 4f), Is.LessThan(.001f));
    }

    [TestCase(true, false)]
    [TestCase(false, true)]
    public void BossAndShrineGuardTakeDamageButDoNotMove(bool boss, bool shrineGuard)
    {
        HitResult result = HitMob(boss, shrineGuard, 20f);

        Assert.That(result.hp, Is.EqualTo(17f).Within(.001f));
        Assert.That(result.pushed, Is.False);
        Assert.That(result.pushTarget, Is.EqualTo(Vector2.zero));
    }

    [Test]
    public void LevelOneFirstHitKillsABlob()
    {
        float damage = Calibration.Current.player.damage *
            WeaponLevels.BaseDamageMultiplier(Loadout.Bazooka) *
            WeaponLevels.DamageMultiplier(Loadout.Bazooka, 1);

        Assert.That(damage, Is.GreaterThanOrEqualTo(Calibration.Current.Mob("Blob").hp));
    }

    [Test]
    public void KnockbackPerkAddsToTheBuiltInLaunch()
    {
        Assert.That(BazookaShot.Knockback(1, .75f),
            Is.EqualTo(Calibration.Current.Weapon(Loadout.Bazooka).knockbackAtLevel1 + .75f));
    }

    [Test]
    public void WeaponAndProjectilePrefabsUseTheApprovedProfileAndArt()
    {
        GameObject weaponObject = AssetDatabase.LoadAssetAtPath<GameObject>(
            "Assets/Project/Prefabs/Weapon Bazooka.prefab");
        Weapon weapon = weaponObject.GetComponent<Weapon>();

        Assert.That(weapon.itemName, Is.EqualTo(Loadout.Bazooka));
        Assert.That(weapon.attackSound, Is.EqualTo(SoundEffect.BazookaShot));
        Assert.That(weapon.hasPiercing, Is.False);
        Assert.That(BazookaArt.Sprite, Is.Not.Null);
        Assert.That(weapon.bulletPrefab.GetComponent<BoxCollider2D>(), Is.Not.Null);
    }

    private static HitResult HitMob(bool boss, bool shrineGuard, float hp)
    {
        GameObject mobObject = null;
        GameObject statsObject = null;
        try
        {
            statsObject = new GameObject("Stats");
            Stats stats = statsObject.AddComponent<Stats>();
            mobObject = new GameObject("Mob");
            mobObject.transform.position = Vector2.right;
            mobObject.AddComponent<Rigidbody2D>();
            Mob mob = mobObject.AddComponent<Mob>();
            mob.isBoss = boss;
            mob.isShrineGuard = shrineGuard;
            GameObject healthObject = new GameObject("Health");
            healthObject.transform.SetParent(mobObject.transform, false);
            Health health = healthObject.AddComponent<Health>();
            health.SetMaxHP(hp);
            mob.myHealth = health;
            float damage = Calibration.Current.player.damage *
                WeaponLevels.BaseDamageMultiplier(Loadout.Bazooka);
            BazookaShot.ApplyImpact(stats, mob, health, damage, Vector2.zero, 1);

            return new HitResult
            {
                hp = health.currentHP,
                pushed = mob.IsPushSliding,
                pushTarget = mob.PushSlideTarget
            };
        }
        finally
        {
            if (mobObject) Object.DestroyImmediate(mobObject);
            if (statsObject) Object.DestroyImmediate(statsObject);
        }
    }

    private struct HitResult
    {
        public float hp;
        public bool pushed;
        public Vector2 pushTarget;
    }
}
