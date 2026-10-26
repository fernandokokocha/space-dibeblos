using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class PrecisionPerkTests
{
    private readonly List<GameObject> objects = new List<GameObject>();

    [TearDown]
    public void TearDown()
    {
        RunTelemetryRecorder.Active?.Finish();
        foreach (GameObject gameObject in objects)
            if (gameObject) Object.DestroyImmediate(gameObject);
        objects.Clear();
    }

    [Test]
    public void PrecisionSchool_ContainsKnockbackNormalAndCritPopSpecial()
    {
        Stats stats = CreateObject("Stats").AddComponent<Stats>();
        var list = new PerkList(stats);

        var normals = list.RollPerks(3, 0, 7,
            new[] { PerkSchool.Precision, PerkSchool.Firepower, PerkSchool.Toughness },
            new System.Random(3));
        var special = list.RollPerks(3, 0, 5,
            new[] { PerkSchool.Precision }, new System.Random(1));

        Assert.That(normals.Single(perk => perk.school == PerkSchool.Precision).GetType(),
            Is.EqualTo(typeof(CritChancePerk)).Or.EqualTo(typeof(CritMultiplierPerk))
                .Or.EqualTo(typeof(CritKnockbackPerk)));
        Assert.That(special, Has.Count.EqualTo(1));
        Assert.That(special[0], Is.TypeOf<CritKillPopPerk>());
    }

    [Test]
    public void Knockback_AppliesOnlyToCriticalHitsAndStacksPerPick()
    {
        Stats stats = CreateObject("Stats").AddComponent<Stats>();
        var perk = new CritKnockbackPerk(1f);
        perk.ApplyRarity(Rarity.Common);
        CritKnockbackPerk.Apply(stats, perk);
        CritKnockbackPerk.Apply(stats, perk);
        Transform mob = CreateMob("Mob", new Vector2(2f, 0f), 10f).transform;

        PrecisionEffects.AfterHit(stats, mob, Vector2.zero, false, false, 4f);
        Assert.That(mob.position.x, Is.EqualTo(2f).Within(.001f));

        PrecisionEffects.AfterHit(stats, mob, Vector2.zero, true, false, 4f);
        Assert.That(mob.position.x, Is.EqualTo(4f).Within(.001f));
    }

    [Test]
    public void Pop_TriggersOnlyOnCriticalKillOnceAndUsesConfiguredRadiusAndDamage()
    {
        Stats stats = CreateObject("Stats").AddComponent<Stats>();
        stats.critKillPopAvailable = true;
        Health killed = CreateMob("Killed", Vector2.zero, 1f);
        Health inside = CreateMob("Inside", new Vector2(1.1f, 0f), 10f);
        Health outside = CreateMob("Outside", new Vector2(1.31f, 0f), 10f);
        Physics2D.SyncTransforms();

        PrecisionEffects.AfterHit(stats, killed.transform, Vector2.left, false, true, 4f);
        Assert.That(stats.critKillPopAvailable, Is.True);
        Assert.That(inside.currentHP, Is.EqualTo(10f));

        PrecisionEffects.AfterHit(stats, killed.transform, Vector2.left, true, true, 4f);
        Assert.That(stats.critKillPopAvailable, Is.False);
        Assert.That(inside.currentHP, Is.EqualTo(8f).Within(.001f));
        Assert.That(outside.currentHP, Is.EqualTo(10f));

        PrecisionEffects.AfterHit(stats, killed.transform, Vector2.left, true, true, 4f);
        Assert.That(inside.currentHP, Is.EqualTo(8f).Within(.001f));
        Assert.That(Calibration.Current.perks.critPopRadius, Is.EqualTo(1.2f));
        Assert.That(Calibration.Current.perks.critPopDamageFraction, Is.EqualTo(.5f));
    }

    [Test]
    public void PopDamage_HasItsOwnTelemetrySource()
    {
        Stats stats = CreateObject("Stats").AddComponent<Stats>();
        stats.critKillPopAvailable = true;
        Health killed = CreateMob("Killed", Vector2.zero, 1f);
        CreateMob("Neighbour", new Vector2(.5f, 0f), 10f);
        Physics2D.SyncTransforms();
        var recorder = RunTelemetryRecorder.Begin(() => 10f, null);

        PrecisionEffects.AfterHit(stats, killed.transform, Vector2.left, true, true, 4f);

        Assert.That(recorder.Finish().damageDealt.Any(entry =>
            entry.source == PrecisionEffects.PopDamageSource && entry.value == 2f), Is.True);
    }

    private GameObject CreateObject(string name)
    {
        var gameObject = new GameObject(name);
        objects.Add(gameObject);
        return gameObject;
    }

    private Health CreateMob(string name, Vector2 position, float hp)
    {
        GameObject mob = CreateObject(name);
        mob.transform.position = position;
        Health health = mob.AddComponent<Health>();
        health.SetMaxHP(hp);
        GameObject hitbox = CreateObject(name + " hitbox");
        hitbox.transform.SetParent(mob.transform, false);
        hitbox.tag = "MobsToPlayer";
        hitbox.AddComponent<CircleCollider2D>().radius = .1f;
        return health;
    }
}
