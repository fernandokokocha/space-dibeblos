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
    public void PrecisionSchool_ContainsCritPopAsARepeatableNormalPerk()
    {
        Stats stats = CreateObject("Stats").AddComponent<Stats>();
        var list = new PerkList(stats);

        var normals = list.RollPerks(3, 0, 7,
            new[] { PerkSchool.Precision, PerkSchool.Firepower, PerkSchool.Toughness },
            new System.Random(3));
        Assert.That(normals.Single(perk => perk.school == PerkSchool.Precision).GetType(),
            Is.EqualTo(typeof(CritChancePerk)).Or.EqualTo(typeof(CritMultiplierPerk))
                .Or.EqualTo(typeof(CritKillPopPerk)));

        var perk = new CritKillPopPerk(1f, stats);
        perk.ApplyRarity(Rarity.Common);
        perk.callback(stats, perk);
        perk.callback(stats, perk);
        Assert.That(perk.isSpecial, Is.False);
        Assert.That(stats.critKillPopRadius,
            Is.EqualTo(Calibration.Current.perks.critPopRadius * 2f));
    }

    [Test]
    public void CritHealingSpecial_HealsOncePerCooldownAndNeverPastMaxHp()
    {
        GameObject player = CreateObject("Player");
        Stats stats = player.AddComponent<Stats>();
        GameObject healthObject = CreateObject("Health");
        healthObject.transform.SetParent(player.transform);
        Health health = healthObject.AddComponent<Health>();
        health.SetMaxHP(3f);
        health.currentHP = 1f;
        var perk = new CritHealingPerk(1f, stats);
        perk.ApplyRarity(Rarity.Common);
        perk.callback(stats, perk);

        Assert.That(PrecisionEffects.TryHealFromCrit(stats, 10f), Is.True);
        Assert.That(health.currentHP, Is.EqualTo(2f));
        Assert.That(PrecisionEffects.TryHealFromCrit(stats, 12.99f), Is.False);
        Assert.That(health.currentHP, Is.EqualTo(2f));
        Assert.That(PrecisionEffects.TryHealFromCrit(stats, 13f), Is.True);
        Assert.That(health.currentHP, Is.EqualTo(3f));
        Assert.That(PrecisionEffects.TryHealFromCrit(stats, 16f), Is.False);
        Assert.That(health.currentHP, Is.EqualTo(3f));
    }

    [Test]
    public void CritHealingSpecial_IsOfferedOnceAndUsesCalibratedCardText()
    {
        Stats stats = CreateObject("Stats").AddComponent<Stats>();
        var list = new PerkList(stats);

        List<IPerk> offer = list.RollPerks(3, 0, 5,
            new[] { PerkSchool.Precision }, new System.Random(2));
        CritHealingPerk perk = offer.Single() as CritHealingPerk;

        Assert.That(perk, Is.Not.Null);
        Assert.That(perk.GetNameWithRarity(), Is.EqualTo("Crits heal 1 HP (at most once every 3 s)"));
        perk.callback(stats, perk);
        perk.DisableIfNeeded(stats);

        List<IPerk> nextOffer = list.RollPerks(3, 0, 10,
            new[] { PerkSchool.Precision }, new System.Random(2));
        Assert.That(nextOffer.Any(candidate => candidate is CritHealingPerk), Is.False);
    }

    [Test]
    public void CritHealing_RecordsOnlyHpActuallyRestored()
    {
        GameObject player = CreateObject("Player");
        Stats stats = player.AddComponent<Stats>();
        stats.critHealingUnlocked = true;
        GameObject healthObject = CreateObject("Health");
        healthObject.transform.SetParent(player.transform);
        Health health = healthObject.AddComponent<Health>();
        health.SetMaxHP(3f);
        health.currentHP = 2.5f;
        var recorder = RunTelemetryRecorder.Begin(() => 10f, null);

        Assert.That(PrecisionEffects.TryHealFromCrit(stats, 10f), Is.True);

        RunTelemetry telemetry = recorder.Finish();
        Assert.That(telemetry.healing.Single(value =>
            value.source == PrecisionEffects.CritHealingSource).value, Is.EqualTo(.5f));
    }

    [Test]
    public void Pop_TriggersOnEveryCriticalKillAndUsesStackedRadius()
    {
        Stats stats = CreateObject("Stats").AddComponent<Stats>();
        stats.critKillPopRadius = Calibration.Current.perks.critPopRadius;
        Health killed = CreateMob("Killed", Vector2.zero, 1f);
        Health inside = CreateMob("Inside", new Vector2(1.1f, 0f), 10f);
        Health outside = CreateMob("Outside", new Vector2(1.31f, 0f), 10f);
        Physics2D.SyncTransforms();

        PrecisionEffects.AfterHit(stats, killed.transform, false, true, 4f);
        Assert.That(inside.currentHP, Is.EqualTo(10f));

        PrecisionEffects.AfterHit(stats, killed.transform, true, true, 4f);
        Assert.That(inside.currentHP, Is.EqualTo(8f).Within(.001f));
        Assert.That(outside.currentHP, Is.EqualTo(10f));

        PrecisionEffects.AfterHit(stats, killed.transform, true, true, 4f);
        Assert.That(inside.currentHP, Is.EqualTo(6f).Within(.001f));

        stats.critKillPopRadius += Calibration.Current.perks.critPopRadius;
        PrecisionEffects.AfterHit(stats, killed.transform, true, true, 4f);
        Assert.That(outside.currentHP, Is.EqualTo(8f).Within(.001f));
        Assert.That(Calibration.Current.perks.critPopRadius, Is.EqualTo(1.2f));
        Assert.That(Calibration.Current.perks.critPopDamageFraction, Is.EqualTo(.5f));
    }

    [Test]
    public void PopDamage_HasItsOwnTelemetrySource()
    {
        Stats stats = CreateObject("Stats").AddComponent<Stats>();
        stats.critKillPopRadius = Calibration.Current.perks.critPopRadius;
        Health killed = CreateMob("Killed", Vector2.zero, 1f);
        CreateMob("Neighbour", new Vector2(.5f, 0f), 10f);
        Physics2D.SyncTransforms();
        var recorder = RunTelemetryRecorder.Begin(() => 10f, null);

        PrecisionEffects.AfterHit(stats, killed.transform, true, true, 4f);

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
