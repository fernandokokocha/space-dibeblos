using System.Reflection;
using NUnit.Framework;
using UnityEngine;

public class BulletTests
{
    [Test]
    public void ProjectileVisuals_UseDifferentBodiesForPrimaryAndSecondaryShots()
    {
        GameObject primaryObject = CreateProjectile("Primary");
        GameObject secondaryObject = CreateProjectile("Secondary");

        try
        {
            ProjectileVisuals.Apply(primaryObject, true, false, false, false);
            ProjectileVisuals.Apply(secondaryObject, false, false, false, false);

            SpriteRenderer primary = GetVisualBody(primaryObject);
            SpriteRenderer secondary = GetVisualBody(secondaryObject);

            Assert.That(primary.color, Is.EqualTo(ProjectileVisuals.PrimaryColor));
            Assert.That(secondary.color, Is.EqualTo(ProjectileVisuals.SecondaryColor));
            Assert.That(primary.transform.localScale.x, Is.GreaterThan(secondary.transform.localScale.x));
        }
        finally
        {
            Object.DestroyImmediate(primaryObject);
            Object.DestroyImmediate(secondaryObject);
        }
    }

    [Test]
    public void ProjectileVisuals_LayerEffectMarkersWithoutHidingProjectileRole()
    {
        GameObject projectile = CreateProjectile("All effects");

        try
        {
            ProjectileVisuals.Apply(projectile, false, true, true, true);

            SpriteRenderer body = GetVisualBody(projectile);
            Assert.That(body.color, Is.EqualTo(ProjectileVisuals.SecondaryColor));

            Transform lifestealCore = body.transform.Find(ProjectileVisuals.LifestealMarkerName);
            Assert.That(lifestealCore, Is.Not.Null);
            Assert.That(lifestealCore.GetComponent<SpriteRenderer>().color, Is.EqualTo(ProjectileVisuals.LifestealColor));

            Transform criticalHalo = body.transform.Find(ProjectileVisuals.CriticalMarkerName);
            Assert.That(criticalHalo, Is.Not.Null);
            Assert.That(criticalHalo.GetComponent<SpriteRenderer>().color, Is.EqualTo(ProjectileVisuals.CriticalColor));

            TrailRenderer trail = projectile.GetComponent<TrailRenderer>();
            Assert.That(trail.enabled, Is.True);
            Assert.That(trail.time, Is.LessThanOrEqualTo(0.08f));
            Assert.That(trail.widthMultiplier, Is.LessThan(1f));
        }
        finally
        {
            Object.DestroyImmediate(projectile);
        }
    }

    [Test]
    public void PiercingWeapon_GivesSecondaryProjectilePiercingAndTrailWithoutEffects()
    {
        GameObject playerObject = new GameObject("Player");
        GameObject statsObject = new GameObject("Stats");
        GameObject bulletObject = CreateProjectile("Secondary piercing bullet");

        try
        {
            playerObject.tag = "Player";
            Stats stats = statsObject.AddComponent<Stats>();
            stats.range = 8f;
            stats.critChance = 1f;

            Bullet bullet = bulletObject.AddComponent<Bullet>();
            bullet.Setup(stats, 10f, false, false, true, null);

            Assert.That(bullet.piercingsLeft, Is.EqualTo(2));
            Assert.That(bulletObject.GetComponent<TrailRenderer>().enabled, Is.True);
            Assert.That(bullet.lifesteal, Is.Zero);
            Assert.That(bullet.isCrit, Is.False);
        }
        finally
        {
            Object.DestroyImmediate(bulletObject);
            Object.DestroyImmediate(statsObject);
            Object.DestroyImmediate(playerObject);
        }
    }

    [Test]
    public void ProjectileRoleVisuals_DoNotChangeColliderSize()
    {
        GameObject unmodified = CreateProjectile("Unmodified");
        GameObject primary = CreateProjectile("Primary");
        GameObject secondary = CreateProjectile("Secondary");

        try
        {
            float originalRadius = GetWorldColliderRadius(unmodified);

            ProjectileVisuals.Apply(primary, true, false, false, false);
            ProjectileVisuals.Apply(secondary, false, false, false, false);

            Assert.That(GetWorldColliderRadius(primary), Is.EqualTo(originalRadius).Within(0.0001f));
            Assert.That(GetWorldColliderRadius(secondary), Is.EqualTo(originalRadius).Within(0.0001f));
            Assert.That(GetWorldColliderRadius(primary), Is.EqualTo(GetWorldColliderRadius(secondary)).Within(0.0001f));
        }
        finally
        {
            Object.DestroyImmediate(unmodified);
            Object.DestroyImmediate(primary);
            Object.DestroyImmediate(secondary);
        }
    }

    [Test]
    public void ProjectileVisuals_DisablePiercingTrailForOrdinaryShots()
    {
        GameObject projectile = CreateProjectile("Ordinary");

        try
        {
            TrailRenderer trail = projectile.GetComponent<TrailRenderer>();
            trail.enabled = true;

            ProjectileVisuals.Apply(projectile, true, false, false, false);

            Assert.That(trail.enabled, Is.False);
        }
        finally
        {
            Object.DestroyImmediate(projectile);
        }
    }

    [Test]
    public void PiercingSecondaryProjectile_AppliesProjectilePenaltyOnlyOnce()
    {
        GameObject statsObject = new GameObject("Stats");
        GameObject bulletObject = new GameObject("Bullet");

        try
        {
            Stats stats = statsObject.AddComponent<Stats>();
            stats.projectileDamagePercent = 0.2f;
            stats.critChance = 0f;

            Bullet bullet = bulletObject.AddComponent<Bullet>();
            SetPrivateField(bullet, "stats", stats);
            SetPrivateField(bullet, "isMainProjectile", false);
            SetPrivateField(bullet, "withEffect", false);

            InvokePrivateMethod(bullet, "CalcDamage", 100f);
            InvokePrivateMethod(bullet, "ApplyPiercingDamage");

            Assert.That(bullet.damage, Is.EqualTo(18f).Within(0.001f));
        }
        finally
        {
            Object.DestroyImmediate(bulletObject);
            Object.DestroyImmediate(statsObject);
        }
    }

    private static void SetPrivateField(object target, string name, object value)
    {
        FieldInfo field = target.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic);
        Assert.That(field, Is.Not.Null, $"Expected private field {name}");
        field.SetValue(target, value);
    }

    private static void InvokePrivateMethod(object target, string name, params object[] arguments)
    {
        MethodInfo method = target.GetType().GetMethod(name, BindingFlags.Instance | BindingFlags.NonPublic);
        Assert.That(method, Is.Not.Null, $"Expected private method {name}");
        method.Invoke(target, arguments);
    }

    private static GameObject CreateProjectile(string name)
    {
        GameObject projectile = new GameObject(name);
        projectile.transform.localScale = new Vector3(0.3f, 0.3f, 1f);
        projectile.AddComponent<SpriteRenderer>();
        projectile.AddComponent<TrailRenderer>();
        projectile.AddComponent<CircleCollider2D>().radius = 0.5f;
        return projectile;
    }

    private static SpriteRenderer GetVisualBody(GameObject projectile)
    {
        Transform body = projectile.transform.Find(ProjectileVisuals.BodyName);
        Assert.That(body, Is.Not.Null);
        return body.GetComponent<SpriteRenderer>();
    }

    private static float GetWorldColliderRadius(GameObject projectile)
    {
        CircleCollider2D collider = projectile.GetComponent<CircleCollider2D>();
        Vector3 scale = projectile.transform.lossyScale;
        return collider.radius * Mathf.Max(Mathf.Abs(scale.x), Mathf.Abs(scale.y));
    }
}
