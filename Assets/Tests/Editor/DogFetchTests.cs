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
    public void DogBite_WithoutKnockbackPerk_DoesNotMoveMob()
    {
        Transform mob = CreateMob("Mob", new Vector2(3f, 4f));
        Stats stats = new GameObject("Stats").AddComponent<Stats>();
        objects.Add(stats.gameObject);

        bool moved = BigShot.ApplyKnockback(stats, mob, Vector2.zero, false);

        Assert.That(moved, Is.False);
        Assert.That((Vector2)mob.position, Is.EqualTo(new Vector2(3f, 4f)));
        Assert.That(mob.GetComponent<Mob>().IsPushSliding, Is.False);
    }

    [Test]
    public void DogBite_WithKnockbackPerk_PushesByPerkAmount()
    {
        Vector2 start = new Vector2(3f, 4f);
        Transform mob = CreateMob("Mob", start);
        Stats stats = new GameObject("Stats").AddComponent<Stats>();
        objects.Add(stats.gameObject);
        stats.knockback = .75f;

        bool moved = BigShot.ApplyKnockback(stats, mob, Vector2.zero, false);

        Assert.That(moved, Is.True);
        Assert.That((Vector2)mob.position, Is.EqualTo(start));
        Assert.That(Vector2.Distance(start, mob.GetComponent<Mob>().PushSlideTarget),
            Is.EqualTo(stats.knockback).Within(.0001f));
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
