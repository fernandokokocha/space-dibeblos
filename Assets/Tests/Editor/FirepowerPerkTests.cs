using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class FirepowerPerkTests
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
    public void FirepowerSchool_ContainsRepeatableLeftoverDamagePerk()
    {
        Stats stats = CreateObject("Stats").AddComponent<Stats>();
        var list = new PerkList(stats);
        var offeredTypes = new HashSet<System.Type>();
        for (int seed = 0; seed < 100; seed++)
            foreach (IPerk offered in list.RollPerks(3, 0, 7,
                new[] { PerkSchool.Firepower }, new System.Random(seed)))
                offeredTypes.Add(offered.GetType());

        var perk = new LeftoverDamagePerk(1f, stats);
        perk.ApplyRarity(Rarity.Common);

        perk.callback(stats, perk);
        perk.callback(stats, perk);

        Assert.That(perk.isSpecial, Is.False);
        Assert.That(offeredTypes, Does.Contain(typeof(LeftoverDamagePerk)));
        Assert.That(stats.leftoverDamageShare,
            Is.EqualTo(Calibration.Current.perks.leftoverDamageSharePerPick * 2f));
        Assert.That(perk.GetNameWithRarity(),
            Is.EqualTo("Damage left over from a kill jumps to the nearest mob (90%)"));
    }

    [Test]
    public void LeftoverDamage_ReachesNearestMobInRangeAndNoneOutsideRange()
    {
        Stats stats = CreateObject("Stats").AddComponent<Stats>();
        stats.leftoverDamageShare = .3f;
        Health killed = CreateMob("Killed", Vector2.zero, 1f);
        Health nearest = CreateMob("Nearest", new Vector2(2f, 0f), 10f);
        Health farther = CreateMob("Farther", new Vector2(2.5f, 0f), 10f);
        Health outside = CreateMob("Outside", new Vector2(3.1f, 0f), 10f);
        killed.currentHP = 0f;
        Physics2D.SyncTransforms();

        int jumps = FirepowerEffects.AfterKill(stats, killed.transform, 11f, 1f);

        Assert.That(jumps, Is.EqualTo(1));
        Assert.That(nearest.currentHP, Is.EqualTo(7f).Within(.001f));
        Assert.That(farther.currentHP, Is.EqualTo(10f));
        Assert.That(outside.currentHP, Is.EqualTo(10f));

        nearest.currentHP = 0f;
        farther.currentHP = 0f;
        Assert.That(FirepowerEffects.AfterKill(stats, killed.transform, 11f, 1f), Is.Zero);
        Assert.That(outside.currentHP, Is.EqualTo(10f));
    }

    [Test]
    public void JumpThatKills_JumpsAgainAndRecordsItsOwnDamageSource()
    {
        Stats stats = CreateObject("Stats").AddComponent<Stats>();
        stats.leftoverDamageShare = .3f;
        Health killed = CreateMob("Killed", Vector2.zero, 1f);
        Health first = CreateMob("First", Vector2.right, 2f);
        Health second = CreateMob("Second", Vector2.right * 2f, 10f);
        killed.currentHP = 0f;
        Physics2D.SyncTransforms();
        var recorder = RunTelemetryRecorder.Begin(() => 0f, null);

        int jumps = FirepowerEffects.AfterKill(stats, killed.transform, 11f, 1f);
        RunTelemetry telemetry = recorder.Finish();

        Assert.That(jumps, Is.EqualTo(2));
        Assert.That(first.currentHP, Is.Zero);
        Assert.That(second.currentHP, Is.EqualTo(9.7f).Within(.001f));
        Assert.That(telemetry.damageDealt.Single(entry =>
            entry.source == FirepowerEffects.DamageSource).value, Is.EqualTo(2.3f).Within(.001f));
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
