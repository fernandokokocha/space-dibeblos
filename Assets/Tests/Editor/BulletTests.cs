using System.Reflection;
using NUnit.Framework;
using UnityEngine;

public class BulletTests
{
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
}
