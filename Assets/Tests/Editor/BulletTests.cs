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

            SpriteRenderer primary = primaryObject.GetComponent<SpriteRenderer>();
            SpriteRenderer secondary = secondaryObject.GetComponent<SpriteRenderer>();

            Assert.That(primary.color, Is.EqualTo(ProjectileVisuals.PrimaryColor));
            Assert.That(secondary.color, Is.EqualTo(ProjectileVisuals.SecondaryColor));
            Assert.That(primaryObject.transform.localScale.x, Is.GreaterThan(secondaryObject.transform.localScale.x));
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

            Assert.That(projectile.GetComponent<SpriteRenderer>().color, Is.EqualTo(ProjectileVisuals.SecondaryColor));

            Transform lifestealCore = projectile.transform.Find(ProjectileVisuals.LifestealMarkerName);
            Assert.That(lifestealCore, Is.Not.Null);
            Assert.That(lifestealCore.GetComponent<SpriteRenderer>().color, Is.EqualTo(ProjectileVisuals.LifestealColor));

            Transform criticalHalo = projectile.transform.Find(ProjectileVisuals.CriticalMarkerName);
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
        return projectile;
    }
}
