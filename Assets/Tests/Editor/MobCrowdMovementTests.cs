using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class MobCrowdMovementTests
{
    private readonly List<GameObject> objects = new List<GameObject>();

    [TearDown]
    public void TearDown()
    {
        foreach (GameObject value in objects)
            Object.DestroyImmediate(value);
        objects.Clear();
    }

    [Test]
    public void CrowdMass_FollowsMobAreaSoLightMobMovesMoreInACollision()
    {
        float blobMass = Mob.CrowdMassForScale(new Vector2(1.5f, 1.5f));
        float bruteMass = Mob.CrowdMassForScale(new Vector2(2.15f, 2.15f));

        float bruteMovementFromBlob = blobMass / bruteMass;
        float blobMovementFromBrute = bruteMass / blobMass;

        Assert.That(bruteMass, Is.GreaterThan(blobMass));
        Assert.That(bruteMovementFromBlob, Is.LessThan(blobMovementFromBrute));

        Mob blob = CreateMob(Vector2.zero, 1.5f);
        Mob brute = CreateMob(Vector2.right * 3f, 2.15f);
        Mob.ConfigureCrowdBody(blob.GetComponent<Rigidbody2D>(), blob.transform.lossyScale);
        Mob.ConfigureCrowdBody(brute.GetComponent<Rigidbody2D>(), brute.transform.lossyScale);
        Assert.That(blob.GetComponent<Rigidbody2D>().mass, Is.EqualTo(blobMass).Within(.00001f));
        Assert.That(brute.GetComponent<Rigidbody2D>().mass, Is.EqualTo(bruteMass).Within(.00001f));
    }

    [Test]
    public void PushSlide_ReachesTheOldKnockbackTargetOverSeveralPhysicsSteps()
    {
        Vector2 start = new Vector2(3f, 4f);
        Vector2 target = DogFetch.KnockbackTarget(start, Vector2.zero);
        var slide = new MobPushSlide();
        slide.Begin(start, target, .12f);

        Vector2 first = slide.Step(.02f);
        Assert.That(first, Is.Not.EqualTo(start));
        Assert.That(Vector2.Distance(first, target), Is.GreaterThan(.01f));
        Assert.That(slide.IsActive, Is.True);

        Vector2 position = first;
        for (int i = 0; i < 5; i++)
            position = slide.Step(.02f);

        Assert.That(Vector2.Distance(position, target), Is.LessThan(.0001f));
        Assert.That(Vector2.Distance(start, position), Is.EqualTo(DogFetch.KnockbackDistance)
            .Within(.0001f));
        Assert.That(slide.IsActive, Is.False);
    }

    [Test]
    public void WeaponKnockback_StartsSharedSlideWithoutTeleporting()
    {
        Mob mob = CreateMob(new Vector2(3f, 4f));
        Vector2 start = mob.transform.position;

        bool pushed = DogFetch.ApplyKnockback(mob.transform, Vector2.zero);

        Assert.That(pushed, Is.True);
        Assert.That((Vector2)mob.transform.position, Is.EqualTo(start));
        Assert.That(mob.IsPushSliding, Is.True);
        Assert.That(Vector2.Distance(mob.PushSlideTarget,
            DogFetch.KnockbackTarget(start, Vector2.zero)), Is.LessThan(.0001f));
    }

    [Test]
    public void ShockwaveAndShieldPopUseTheSameSharedSlide()
    {
        Mob mob = CreateMob(Vector2.right);

        Assert.That(ControlEffects.BeginPushSlide(mob, Vector2.zero, 3f), Is.True);
        Assert.That(mob.IsPushSliding, Is.True);
        Assert.That(Vector2.Distance(mob.PushSlideTarget, Vector2.right * 4f),
            Is.LessThan(.0001f));

        Assert.That(ControlEffects.BeginPushSlide(mob, Vector2.zero, 2f), Is.True);
        Assert.That(Vector2.Distance(mob.PushSlideTarget, Vector2.right * 3f),
            Is.LessThan(.0001f));
    }

    private Mob CreateMob(Vector2 position, float scale = 1f)
    {
        GameObject root = new GameObject("Mob");
        objects.Add(root);
        root.transform.position = position;
        root.transform.localScale = Vector3.one * scale;
        root.AddComponent<SpriteRenderer>();
        root.AddComponent<Rigidbody2D>();
        GameObject health = new GameObject("Health");
        health.transform.SetParent(root.transform, false);
        health.AddComponent<Health>();
        return root.AddComponent<Mob>();
    }
}
