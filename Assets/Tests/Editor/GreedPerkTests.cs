using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class GreedPerkTests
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
    public void DoubleGemPerk_StacksRarityAndHomeBonusAndCapsAtOneHundredPercent()
    {
        Stats stats = CreateObject("Politician").AddComponent<Stats>();
        var perk = new DoubleGemPerk(1f) { strengthMultiplier = 1.5f };
        perk.ApplyRarity(Rarity.Rare);

        perk.callback(stats, perk);
        Assert.That(stats.doubleGemChance, Is.EqualTo(.18f).Within(.0001f));
        Assert.That(perk.GetNameWithRarity(), Is.EqualTo("18% of gems are worth double"));

        for (int i = 0; i < 10; i++)
            perk.callback(stats, perk);
        Assert.That(stats.doubleGemChance, Is.EqualTo(1f));
    }

    [TestCase(0f, .99f, false)]
    [TestCase(1f, 0f, true)]
    public void DoubleGemRoll_AtZeroAndOneHundredPercentIsCertain(
        float chance, float roll, bool expected)
    {
        Assert.That(GreedEffects.IsDoubleGem(chance, roll), Is.EqualTo(expected));
    }

    [Test]
    public void DoubleGem_IsWorthTwiceAsMuchAndStacksWithGreedyWig()
    {
        Assert.That(GemXP.ExperienceValue(false, false), Is.EqualTo(1f));
        Assert.That(GemXP.ExperienceValue(false, true), Is.EqualTo(2f));
        Assert.That(GemXP.ExperienceValue(true, true), Is.EqualTo(3f));
    }

    [Test]
    public void GemHealingSpecial_HealsConfiguredShareOfMaxHpAndNeverPastMaxHp()
    {
        Stats stats = PlayerWithHealth(12f, out Health health);
        health.currentHP = 5f;
        stats.gemHealingRanks = 1;

        for (int i = 0; i < 19; i++)
            Assert.That(GreedEffects.OnGemPickedUp(stats), Is.False);

        Assert.That(health.currentHP, Is.EqualTo(5f));
        Assert.That(GreedEffects.OnGemPickedUp(stats), Is.True);
        Assert.That(health.currentHP, Is.EqualTo(8.96f).Within(.0001f));

        for (int i = 0; i < 20; i++)
            GreedEffects.OnGemPickedUp(stats);

        Assert.That(health.currentHP, Is.EqualTo(12f));
    }

    [Test]
    public void GemHealingSpecial_RepeatPicksLowerThresholdToConfiguredMinimum()
    {
        Stats stats = PlayerWithHealth(5f, out Health health);
        health.currentHP = 1f;
        var perk = new GemHealingPerk(1f, stats);

        Assert.That(perk.GetNameWithRarity(), Is.EqualTo("Every 20 gems picked up heal 33% of max HP"));
        perk.callback(stats, perk);
        Assert.That(perk.GetNameWithRarity(), Is.EqualTo("Every 15 gems picked up heal 33% of max HP"));
        perk.callback(stats, perk);
        Assert.That(perk.GetNameWithRarity(), Is.EqualTo("Every 10 gems picked up heal 33% of max HP"));
        perk.callback(stats, perk);
        Assert.That(perk.GetNameWithRarity(), Is.EqualTo("Every 5 gems picked up heal 33% of max HP"));
        perk.callback(stats, perk);

        for (int i = 0; i < 4; i++)
            Assert.That(GreedEffects.OnGemPickedUp(stats), Is.False);
        Assert.That(GreedEffects.OnGemPickedUp(stats), Is.True);
        Assert.That(health.currentHP, Is.EqualTo(2.65f).Within(.0001f));
        perk.callback(stats, perk);
        Assert.That(stats.gemHealingRanks, Is.EqualTo(4));
        Assert.That(perk.disabled, Is.True);
        Assert.That(perk.GetNameWithRarity(), Is.EqualTo("Every 5 gems picked up heal 33% of max HP"));
    }

    [Test]
    public void GemHealingSpecial_IsOfferedAgainAtLaterGreedSpecialLevels()
    {
        Stats stats = CreateObject("Stats").AddComponent<Stats>();
        var list = new PerkList(stats);

        List<IPerk> firstOffer = list.RollPerks(3, 5,
            new[] { PerkSchool.Greed }, new System.Random(2));
        GemHealingPerk perk = firstOffer.Single() as GemHealingPerk;
        Assert.That(perk, Is.Not.Null);
        perk.callback(stats, perk);

        List<IPerk> nextOffer = list.RollPerks(3, 10,
            new[] { PerkSchool.Greed }, new System.Random(2));
        Assert.That(nextOffer.Single(), Is.TypeOf<GemHealingPerk>());
    }

    [Test]
    public void GemHealing_RecordsOnlyHpActuallyRestored()
    {
        Stats stats = PlayerWithHealth(3f, out Health health);
        health.currentHP = 2.5f;
        stats.gemHealingRanks = 1;
        stats.gemsTowardsHealing = Calibration.Current.perks.gemHealingBaseThreshold - 1;
        var recorder = RunTelemetryRecorder.Begin(() => 10f, null);

        Assert.That(GreedEffects.OnGemPickedUp(stats), Is.True);

        RunTelemetry telemetry = recorder.Finish();
        Assert.That(telemetry.healing.Single(value =>
            value.source == GreedEffects.GemHealingSource).value, Is.EqualTo(.5f));
    }

    [Test]
    public void GreedSchool_ContainsRerollsGemPopsAndDoubleGems()
    {
        Stats stats = CreateObject("Stats").AddComponent<Stats>();
        var list = new PerkList(stats);

        CollectionAssert.AreEquivalent(
            new[] { typeof(RerollPerk), typeof(GemPopPerk), typeof(DoubleGemPerk) },
            list.RollShrinePerks(PerkSchool.Greed, new System.Random(1))
                .Select(perk => perk.GetType()));
    }

    [TestCase(Rarity.Common, 1)]
    [TestCase(Rarity.Rare, 3)]
    [TestCase(Rarity.Epic, 6)]
    public void RerollPerk_AddsRarityScaledWholeRerolls(Rarity rarity, int expected)
    {
        Stats stats = CreateObject("Stats").AddComponent<Stats>();
        var perk = new RerollPerk(1f);
        perk.ApplyRarity(rarity);

        perk.callback(stats, perk);

        Assert.That(stats.rerollsLeft, Is.EqualTo(expected));
        Assert.That(perk.GetNameWithRarity(), Is.EqualTo($"+{expected} reroll" +
            (expected == 1 ? string.Empty : "s")));
    }

    [Test]
    public void PoliticianCommonRerollPerk_AddsTwo()
    {
        Stats stats = CreateObject("Stats").AddComponent<Stats>();
        var perk = new RerollPerk(1f) { strengthMultiplier = 1.5f };
        perk.ApplyRarity(Rarity.Common);

        perk.callback(stats, perk);

        Assert.That(stats.rerollsLeft, Is.EqualTo(2));
        Assert.That(perk.GetNameWithRarity(), Is.EqualTo("+2 rerolls"));
    }

    [Test]
    public void GemPopPerk_AddsDamageAndPullRangeWithRarity()
    {
        Stats stats = CreateObject("Stats").AddComponent<Stats>();
        var perk = new GemPopPerk(1f, stats);
        perk.ApplyRarity(Rarity.Rare);

        Assert.That(perk.GetNameWithRarity(),
            Is.EqualTo("Gems pop when picked up: 1.05 damage to nearby mobs, +3 gem pull range"));
        perk.callback(stats, perk);

        Assert.That(stats.gemPopDamage, Is.EqualTo(1.05f).Within(.0001f));
        Assert.That(stats.pullGemsRange,
            Is.EqualTo(stats.basePullGemsRange + 3f));
    }

    [Test]
    public void GemPickup_OnlyPopsWithPerkAndDoubleGemDealsDoubleDamage()
    {
        Stats stats = CreateObject("Player").AddComponent<Stats>();
        Health inside = CreateMob("Inside", new Vector2(1.4f, 0f), 10f);
        Health outside = CreateMob("Outside", new Vector2(1.6f, 0f), 10f);
        Physics2D.SyncTransforms();

        Assert.That(GreedEffects.PopGem(stats, false, Color.green), Is.Zero);
        Assert.That(inside.currentHP, Is.EqualTo(10f));

        stats.gemPopDamage = .5f;
        Assert.That(GreedEffects.PopGem(stats, false, Color.green), Is.EqualTo(1));
        Assert.That(inside.currentHP, Is.EqualTo(9.5f));
        Assert.That(outside.currentHP, Is.EqualTo(10f));

        Assert.That(GreedEffects.PopGem(stats, true, Color.green), Is.EqualTo(1));
        Assert.That(inside.currentHP, Is.EqualTo(8.5f));
    }

    [Test]
    public void GemPopRadius_GrowsWithArea()
    {
        Stats stats = CreateObject("Player").AddComponent<Stats>();
        stats.gemPopDamage = .5f;
        stats.area = .2f;
        Health mob = CreateMob("Area mob", new Vector2(1.7f, 0f), 10f);
        Physics2D.SyncTransforms();

        Assert.That(GreedEffects.PopGem(stats, false, Color.cyan), Is.EqualTo(1));
        Assert.That(mob.currentHP, Is.EqualTo(9.5f));
    }

    private Health CreateMob(string name, Vector2 position, float hp)
    {
        GameObject root = CreateObject(name);
        root.transform.position = position;
        GameObject hitbox = CreateObject(name + " hitbox");
        hitbox.transform.SetParent(root.transform, false);
        hitbox.tag = "MobsToPlayer";
        hitbox.AddComponent<CircleCollider2D>().radius = .05f;
        Health health = hitbox.AddComponent<Health>();
        health.SetMaxHP(hp);
        return health;
    }

    private Stats PlayerWithHealth(float maxHp, out Health health)
    {
        GameObject player = CreateObject("Player");
        Stats stats = player.AddComponent<Stats>();
        GameObject healthObject = CreateObject("Health");
        healthObject.transform.SetParent(player.transform);
        health = healthObject.AddComponent<Health>();
        health.SetMaxHP(maxHp);
        return stats;
    }

    private GameObject CreateObject(string name)
    {
        var gameObject = new GameObject(name);
        objects.Add(gameObject);
        return gameObject;
    }
}
