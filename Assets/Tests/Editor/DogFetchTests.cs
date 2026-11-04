using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class DogFetchTests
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
    public void FindNextMob_ReturnsNearestUnbittenMobWithinFourUnits()
    {
        Transform bitten = CreateMob("Bitten", Vector2.zero);
        Transform nearest = CreateMob("Nearest", new Vector2(2f, 0f));
        CreateMob("Farther", new Vector2(3.5f, 0f));
        CreateMob("Out of reach", new Vector2(4.1f, 0f));

        Transform result = DogFetch.FindNextMob(Vector2.zero, bitten);

        Assert.That(result, Is.SameAs(nearest));
    }

    [Test]
    public void FindNextMob_ReturnsNothingWhenOnlyBittenOrOutOfReachMobsExist()
    {
        Transform bitten = CreateMob("Bitten", Vector2.zero);
        CreateMob("Out of reach", new Vector2(4.1f, 0f));

        Assert.That(DogFetch.FindNextMob(Vector2.zero, bitten), Is.Null);
    }

    [Test]
    public void Area_MultipliesFetchRadius()
    {
        Assert.That(DogFetch.FetchRadiusForArea(.5f),
            Is.EqualTo(DogFetch.FetchRadius * 1.5f).Within(.0001f));
    }

    [Test]
    public void Area_LetsDogFetchAMoreDistantMob()
    {
        Transform bitten = CreateMob("Bitten", Vector2.zero);
        Transform farther = CreateMob("Farther", new Vector2(5.5f, 0f));

        Assert.That(DogFetch.FindNextMob(Vector2.zero, bitten), Is.Null);
        Assert.That(DogFetch.FindNextMob(Vector2.zero, bitten,
            DogFetch.FetchRadiusForArea(.5f)), Is.SameAs(farther));
    }

    [Test]
    public void BiteDamage_IsFullThenHalf()
    {
        Assert.That(DogFetch.DamageForBite(10f, 0), Is.EqualTo(10f));
        Assert.That(DogFetch.DamageForBite(10f, 1), Is.EqualTo(5f));
    }

    [Test]
    public void LevelFive_SecondBiteGrowsByFortyPercent()
    {
        Assert.That(DogFetch.DamageForBite(10f, 0, 5), Is.EqualTo(10f));
        Assert.That(DogFetch.DamageForBite(10f, 1, 5), Is.EqualTo(7f));
    }

    [Test]
    public void KnockbackTarget_IsTwoUnitsAwayFromPlayer()
    {
        Vector2 mob = new Vector2(3f, 4f);

        Vector2 target = DogFetch.KnockbackTarget(mob, Vector2.zero);

        Assert.That(Vector2.Distance(mob, target), Is.EqualTo(2f).Within(0.0001f));
        Assert.That(Vector2.Dot((target - mob).normalized, mob.normalized), Is.EqualTo(1f).Within(0.0001f));
    }

    [Test]
    public void ApplyKnockback_DoesNotMoveBoss()
    {
        Transform boss = CreateMob("Boss", new Vector2(3f, 4f));
        boss.GetComponent<Mob>().isBoss = true;

        bool moved = DogFetch.ApplyKnockback(boss, Vector2.zero);

        Assert.That(moved, Is.False);
        Assert.That((Vector2)boss.position, Is.EqualTo(new Vector2(3f, 4f)));
    }

    [Test]
    public void FinishFetch_RemovesEveryFetchedProjectileFromTheScene()
    {
        GameObject first = new GameObject("Fetched dog 1");
        GameObject second = new GameObject("Fetched dog 2");
        objects.Add(first);
        objects.Add(second);
        DogFetch.BeginFetch(first);
        DogFetch.BeginFetch(second);

        DogFetch.FinishFetch();

        Assert.That(first == null || !first.activeInHierarchy, Is.True);
        Assert.That(second == null || !second.activeInHierarchy, Is.True);
    }

    private Transform CreateMob(string name, Vector2 position)
    {
        GameObject mob = new GameObject(name);
        objects.Add(mob);
        mob.tag = "Mob";
        mob.transform.position = position;
        mob.AddComponent<SpriteRenderer>();
        mob.AddComponent<Rigidbody2D>();

        GameObject health = new GameObject("Health");
        health.transform.SetParent(mob.transform);
        health.AddComponent<Health>();
        mob.AddComponent<Mob>();
        return mob.transform;
    }
}
