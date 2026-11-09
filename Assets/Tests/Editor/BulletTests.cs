using System.Reflection;
using NUnit.Framework;
using UnityEngine;

public class BulletTests
{
    [Test]
    public void BeamProjectiles_AreYellowAndDifferBySizeOnly()
    {
        GameObject primaryObject = CreateProjectile("Primary");
        GameObject secondaryObject = CreateProjectile("Secondary");

        try
        {
            ProjectileVisuals.Apply(primaryObject, Loadout.Beam, true);
            ProjectileVisuals.Apply(secondaryObject, Loadout.Beam, false);

            SpriteRenderer primary = GetVisualBody(primaryObject);
            SpriteRenderer secondary = GetVisualBody(secondaryObject);

            Assert.That(primary.color, Is.EqualTo(ProjectileVisuals.BeamColor));
            Assert.That(secondary.color, Is.EqualTo(ProjectileVisuals.BeamColor));
            Assert.That(primary.transform.localScale.x, Is.GreaterThan(secondary.transform.localScale.x));
        }
        finally
        {
            Object.DestroyImmediate(primaryObject);
            Object.DestroyImmediate(secondaryObject);
        }
    }

    [Test]
    public void DogProjectiles_KeepTheirSpriteUntinted_AndHaveNoEffectMarkers()
    {
        GameObject projectile = CreateProjectile("All effects");

        try
        {
            ProjectileVisuals.Apply(projectile, Loadout.DogLauncher, false);

            SpriteRenderer body = GetVisualBody(projectile);
            Assert.That(body.color, Is.EqualTo(Color.white));
            Assert.That(body.transform.childCount, Is.Zero);

            TrailRenderer trail = projectile.GetComponent<TrailRenderer>();
            Assert.That(trail.enabled, Is.False);
        }
        finally
        {
            Object.DestroyImmediate(projectile);
        }
    }

    [Test]
    public void SideProjectile_CanPierceCritAndLifestealWithoutVisualEffects()
    {
        GameObject playerObject = new GameObject("Player");
        GameObject statsObject = new GameObject("Stats");
        GameObject bulletObject = CreateProjectile("Secondary piercing bullet");
        Random.State randomState = Random.state;

        try
        {
            playerObject.tag = "Player";
            Stats stats = statsObject.AddComponent<Stats>();
            stats.range = 8f;
            stats.critChance = Calibration.Current.perks.maxCritChance;
            stats.lifesteal = .25f;
            Random.InitState(1);

            Bullet bullet = bulletObject.AddComponent<Bullet>();
            bullet.Setup(stats, 10f, false, true, null);

            Assert.That(bullet.piercingsLeft, Is.EqualTo(2));
            Assert.That(bulletObject.GetComponent<TrailRenderer>().enabled, Is.False);
            Assert.That(bullet.lifesteal, Is.EqualTo(.25f));
            Assert.That(bullet.isCrit, Is.True);
        }
        finally
        {
            Random.state = randomState;
            Object.DestroyImmediate(bulletObject);
            Object.DestroyImmediate(statsObject);
            Object.DestroyImmediate(playerObject);
        }
    }

    [Test]
    public void Setup_KeepsTheSpeedTheDogRunsToItsNextMobWith()
    {
        GameObject playerObject = new GameObject("Player");
        GameObject statsObject = new GameObject("Stats");
        GameObject dogObject = CreateProjectile("Dog");

        try
        {
            playerObject.tag = "Player";
            Stats stats = statsObject.AddComponent<Stats>();
            stats.range = 6f;

            Bullet dog = dogObject.AddComponent<Bullet>();
            dog.Setup(stats, 10f, true, false, null, Loadout.DogLauncher);

            Assert.That(dog.speed, Is.EqualTo(10f));
        }
        finally
        {
            Object.DestroyImmediate(dogObject);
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

            ProjectileVisuals.Apply(primary, Loadout.Beam, true);
            ProjectileVisuals.Apply(secondary, Loadout.Beam, false);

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

            ProjectileVisuals.Apply(projectile, Loadout.Beam, true);

            Assert.That(trail.enabled, Is.False);
        }
        finally
        {
            Object.DestroyImmediate(projectile);
        }
    }

    [Test]
    public void PiercingSideProjectile_DealsFullDamageBeforePiercingFalloff()
    {
        GameObject statsObject = new GameObject("Stats");
        GameObject bulletObject = new GameObject("Bullet");

        try
        {
            Stats stats = statsObject.AddComponent<Stats>();
            stats.critChance = 0f;

            Bullet bullet = bulletObject.AddComponent<Bullet>();
            SetPrivateField(bullet, "stats", stats);
            InvokePrivateMethod(bullet, "CalcDamage", 100f);
            InvokePrivateMethod(bullet, "ApplyPiercingDamage");

            Assert.That(bullet.damage, Is.EqualTo(90f).Within(0.001f));
        }
        finally
        {
            Object.DestroyImmediate(bulletObject);
            Object.DestroyImmediate(statsObject);
        }
    }

    [Test]
    public void ProjectileLifetime_ExpiresAfterCountdownAndCanBeResetForFetch()
    {
        GameObject bulletObject = new GameObject("Dog lifetime");

        try
        {
            Bullet bullet = bulletObject.AddComponent<Bullet>();
            SetPrivateField(bullet, "lifetimeRemaining", 0.6f);

            Assert.That(bullet.TickLifetime(0.59f), Is.False);
            Assert.That(bullet.TickLifetime(0.02f), Is.True);

            InvokePrivateMethod(bullet, "RestartLifetime", 0.4f);
            Assert.That(bullet.TickLifetime(0.39f), Is.False);
            Assert.That(bullet.TickLifetime(0.02f), Is.True);
        }
        finally
        {
            Object.DestroyImmediate(bulletObject);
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
