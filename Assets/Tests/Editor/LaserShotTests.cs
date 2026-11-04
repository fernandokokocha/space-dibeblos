using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class LaserShotTests
{
    private readonly List<GameObject> objects = new List<GameObject>();

    [TearDown]
    public void TearDown()
    {
        foreach (GameObject gameObject in objects)
            Object.DestroyImmediate(gameObject);
        objects.Clear();
    }

    [Test]
    public void FindHits_ReturnsFirstThreeMobsInsideLineWidth_WithPiercingDamageFalloff()
    {
        Collider2D first = CreateMob("First", new Vector2(2f, 0.1f));
        Collider2D outsideWidth = CreateMob("Outside width", new Vector2(3f, 1f));
        Collider2D second = CreateMob("Second", new Vector2(5f, -0.1f));
        Collider2D third = CreateMob("Third", new Vector2(8f, 0f));
        CreateMob("Fourth", new Vector2(10f, 0f));
        CreateMob("Past range", new Vector2(15f, 0f));
        Physics2D.SyncTransforms();

        LaserHit[] hits = LaserShot.FindHits(Vector2.zero, Vector2.right, 14f, 0.2f);

        Assert.That(hits, Has.Length.EqualTo(3));
        Assert.That(hits[0].collider, Is.SameAs(first));
        Assert.That(hits[1].collider, Is.SameAs(second));
        Assert.That(hits[2].collider, Is.SameAs(third));
        Assert.That(hits[0].collider, Is.Not.SameAs(outsideWidth));
        Assert.That(hits[1].collider, Is.Not.SameAs(outsideWidth));
        Assert.That(hits[2].collider, Is.Not.SameAs(outsideWidth));
        Assert.That(hits[0].damageMultiplier, Is.EqualTo(1f));
        Assert.That(hits[1].damageMultiplier, Is.EqualTo(0.2f));
        Assert.That(hits[2].damageMultiplier, Is.EqualTo(0.04f).Within(0.0001f));
        Assert.That(LaserShot.DamageForHit(100f, 0), Is.EqualTo(100f));
        Assert.That(LaserShot.DamageForHit(100f, 1), Is.EqualTo(20f));
        Assert.That(LaserShot.DamageForHit(100f, 2), Is.EqualTo(4f).Within(0.0001f));
    }

    [Test]
    public void DamageForHit_SideProjectileUsesFullDamageWithNormalFalloff()
    {
        Assert.That(LaserShot.DamageForHit(100f, 0), Is.EqualTo(100f));
        Assert.That(LaserShot.DamageForHit(100f, 1), Is.EqualTo(20f));
        Assert.That(LaserShot.DamageForHit(100f, 2), Is.EqualTo(4f).Within(0.0001f));
    }

    [Test]
    public void LevelFive_KeepsFortyFivePercentPerPierce()
    {
        Assert.That(LaserShot.DamageForHit(100f, 1, 1f, 5), Is.EqualTo(45f));
        Assert.That(LaserShot.DamageForHit(100f, 2, 1f, 5), Is.EqualTo(20.25f).Within(.0001f));
    }

    [Test]
    public void ConfigureVisualSorting_PutsLaserOnProjectileLayerBehindPanels()
    {
        GameObject lineObject = new GameObject("Laser line");
        objects.Add(lineObject);
        LineRenderer line = lineObject.AddComponent<LineRenderer>();

        LaserShot.ConfigureVisualSorting(line);

        Assert.That(line.sortingLayerName, Is.EqualTo(DrawOrder.Projectiles));
        Assert.That(line.sortingOrder, Is.Zero);
        Assert.That(SortingLayer.GetLayerValueFromName(line.sortingLayerName),
            Is.LessThan(SortingLayer.GetLayerValueFromName(DrawOrder.Panels)));
    }

    private Collider2D CreateMob(string name, Vector2 position)
    {
        GameObject mob = new GameObject(name);
        objects.Add(mob);
        mob.transform.position = position;

        GameObject hitbox = new GameObject(name + " hitbox");
        hitbox.tag = "MobsToPlayer";
        hitbox.transform.SetParent(mob.transform, false);
        CircleCollider2D collider = hitbox.AddComponent<CircleCollider2D>();
        collider.radius = 0.1f;
        return collider;
    }
}
