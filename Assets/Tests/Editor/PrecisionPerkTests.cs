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
    public void PrecisionSchool_ContainsItsThreeRepeatableNormalPerks()
    {
        Stats stats = CreateObject("Stats").AddComponent<Stats>();
        var list = new PerkList(stats);

        var normals = list.RollPerks(3, 7,
            new[] { PerkSchool.Precision, PerkSchool.Firepower, PerkSchool.Bulk },
            new System.Random(3));
        Assert.That(normals.Single(perk => perk.school == PerkSchool.Precision).GetType(),
            Is.EqualTo(typeof(CritStatsPerk)).Or.EqualTo(typeof(FirstHitCritPerk))
                .Or.EqualTo(typeof(CritKillPopPerk)));

        var perk = new CritKillPopPerk(1f, stats);
        perk.ApplyRarity(Rarity.Common);
        perk.callback(stats, perk);
        perk.callback(stats, perk);
        Assert.That(perk.isSpecial, Is.False);
        Assert.That(stats.critKillPopDamageShare,
            Is.EqualTo(Calibration.Current.perks.critPopDamageFraction * 2f));
    }

    [Test]
    public void Stats_StartWithOnePercentCritChance()
    {
        Stats stats = CreateObject("Stats").AddComponent<Stats>();
        stats.InitializeFromCalibration();

        Assert.That(stats.baseCritChance, Is.EqualTo(.01f));
        Assert.That(stats.critChance, Is.EqualTo(.01f));
    }

    [TestCase(Rarity.Common, 1f)]
    [TestCase(Rarity.Rare, 3f)]
    [TestCase(Rarity.Epic, 6f)]
    public void CombinedCritPerk_AddsChanceAndMultiplier(Rarity rarity, float strength)
    {
        Stats stats = CreateObject("Stats").AddComponent<Stats>();
        stats.InitializeFromCalibration();
        var perk = new CritStatsPerk(1f);
        perk.ApplyRarity(rarity);

        perk.callback(stats, perk);

        Assert.That(stats.critChance, Is.EqualTo(.01f + .08f * strength).Within(.0001f));
        Assert.That(stats.critMultiplier, Is.EqualTo(2f + .3f * strength).Within(.0001f));
        Assert.That(perk.GetNameWithRarity(), Does.Contain($"+{8 * strength:0}% crit chance"));
        Assert.That(perk.GetNameWithRarity(), Does.Contain($"+{30 * strength:0}% crit multiplier"));
    }

    [Test]
    public void FirstHitCrits_AreCountedSeparatelyForEachMob()
    {
        Transform first = CreateObject("First mob").transform;
        Transform second = CreateObject("Second mob").transform;

        Assert.That(CritResolver.Resolve(first, false, 1f, 2f, 2).forcedByFirstHits, Is.True);
        Assert.That(CritResolver.Resolve(first, false, 1f, 2f, 2).forcedByFirstHits, Is.True);
        Assert.That(CritResolver.Resolve(first, false, 1f, 2f, 2).isCrit, Is.False);
        Assert.That(CritResolver.Resolve(first, true, 1f, 2f, 2).isCrit, Is.True,
            "the hit after the guarantee still uses its natural crit roll");
        Assert.That(CritResolver.Resolve(second, false, 1f, 2f, 2).forcedByFirstHits, Is.True);
    }

    [Test]
    public void FirstHitCrits_AreRecordedInTelemetry()
    {
        Transform mob = CreateObject("Mob").transform;
        var recorder = RunTelemetryRecorder.Begin(() => 0f, null);
        CritResult result = CritResolver.Resolve(mob, false, 2f, 2f, 1);

        CritResolver.RecordForcedCritBonus(result, 10f, null);

        RunTelemetry telemetry = recorder.Finish();
        Assert.That(telemetry.version, Is.EqualTo(RunTelemetry.CurrentVersion));
        Assert.That(telemetry.forcedCrits.Single().source, Is.EqualTo(CritResolver.FirstHitsSource));
        Assert.That(telemetry.forcedCrits.Single().count, Is.EqualTo(1));
        Assert.That(telemetry.forcedCritBonusDamage.Single().value, Is.EqualTo(2f));
    }

    [Test]
    public void FirstHitCritPerk_AppliesRarityAndRoundsHomeBonusDown()
    {
        Stats stats = CreateObject("Stats").AddComponent<Stats>();
        var perk = new FirstHitCritPerk(1f, stats) { strengthMultiplier = 1.5f };
        perk.ApplyRarity(Rarity.Rare);

        perk.callback(stats, perk);

        Assert.That(stats.guaranteedFirstCritHits, Is.EqualTo(4));
        Assert.That(perk.GetNameWithRarity(), Is.EqualTo("The first 8 hits on each mob always crit"));
    }

    [Test]
    public void CritHealingSpecial_TwoCritsInARowBothHealAndNeverPastMaxHp()
    {
        GameObject player = CreateObject("Player");
        Stats stats = player.AddComponent<Stats>();
        GameObject healthObject = CreateObject("Health");
        healthObject.transform.SetParent(player.transform);
        Health health = healthObject.AddComponent<Health>();
        health.SetMaxHP(10f);
        health.currentHP = 9.9f;
        var perk = new CritHealingPerk(1f, stats);
        perk.ApplyRarity(Rarity.Common);
        perk.callback(stats, perk);
        Transform mob = CreateObject("Mob").transform;

        PrecisionEffects.AfterHit(stats, mob, true, false, 1f);
        Assert.That(health.currentHP, Is.EqualTo(9.95f).Within(.001f));
        PrecisionEffects.AfterHit(stats, mob, true, false, 1f);
        Assert.That(health.currentHP, Is.EqualTo(10f));
        Assert.That(PrecisionEffects.TryHealFromCrit(stats), Is.False);
        Assert.That(health.currentHP, Is.EqualTo(10f));
    }

    [Test]
    public void CritHealingSpecial_LevelTwoHealsTwiceAsMuchAsLevelOne()
    {
        GameObject player = CreateObject("Player");
        Stats stats = player.AddComponent<Stats>();
        GameObject healthObject = CreateObject("Health");
        healthObject.transform.SetParent(player.transform);
        Health health = healthObject.AddComponent<Health>();
        health.SetMaxHP(100f);
        health.currentHP = 50f;

        stats.critHealingRanks = 1;
        PrecisionEffects.TryHealFromCrit(stats);
        float levelOneHealing = health.currentHP - 50f;
        stats.critHealingRanks = 2;
        PrecisionEffects.TryHealFromCrit(stats);
        float levelTwoHealing = health.currentHP - 50f - levelOneHealing;

        Assert.That(levelTwoHealing, Is.EqualTo(levelOneHealing * 2f).Within(.001f));
    }

    [Test]
    public void CritHealingSpecial_IsOfferedAgainAndCardTextShowsNextLevel()
    {
        Stats stats = CreateObject("Stats").AddComponent<Stats>();
        var list = new PerkList(stats);

        List<IPerk> offer = list.RollPerks(3, 5,
            new[] { PerkSchool.Precision }, new System.Random(2));
        CritHealingPerk perk = offer.Single() as CritHealingPerk;

        Assert.That(perk, Is.Not.Null);
        Assert.That(perk.GetNameWithRarity(), Is.EqualTo("Every crit heals 0.5% of max HP"));
        perk.callback(stats, perk);

        List<IPerk> nextOffer = list.RollPerks(3, 10,
            new[] { PerkSchool.Precision }, new System.Random(2));
        CritHealingPerk nextPerk = nextOffer.Single() as CritHealingPerk;
        Assert.That(nextPerk, Is.Not.Null);
        Assert.That(nextPerk.GetNameWithRarity(), Is.EqualTo("Every crit heals 1% of max HP"));
    }

    [Test]
    public void CritHealing_RecordsOnlyHpActuallyRestored()
    {
        GameObject player = CreateObject("Player");
        Stats stats = player.AddComponent<Stats>();
        stats.critHealingRanks = 1;
        GameObject healthObject = CreateObject("Health");
        healthObject.transform.SetParent(player.transform);
        Health health = healthObject.AddComponent<Health>();
        health.SetMaxHP(10f);
        health.currentHP = 9.9f;
        var recorder = RunTelemetryRecorder.Begin(() => 10f, null);

        Assert.That(PrecisionEffects.TryHealFromCrit(stats), Is.True);

        RunTelemetry telemetry = recorder.Finish();
        Assert.That(telemetry.healing.Single(value =>
            value.source == PrecisionEffects.CritHealingSource).value, Is.EqualTo(.05f).Within(.001f));
    }

    [Test]
    public void CritHealingPopup_RoundsTheAccumulatedTotalAndSuppressesTinyTotals()
    {
        Assert.That(MessageManager.RoundedHealingPopupAmount(.04f), Is.Zero);
        Assert.That(MessageManager.RoundedHealingPopupAmount(.0675f), Is.EqualTo(.1f));
        Assert.That(MessageManager.RoundedHealingPopupAmount(.16f), Is.EqualTo(.2f));
    }

    [Test]
    public void Pop_TriggersOnEveryCriticalKillAndUsesStackedDamageShare()
    {
        Stats stats = CreateObject("Stats").AddComponent<Stats>();
        stats.critKillPopDamageShare = Calibration.Current.perks.critPopDamageFraction;
        Health killed = CreateMob("Killed", Vector2.zero, 1f);
        Health inside = CreateMob("Inside", new Vector2(1.1f, 0f), 10f);
        Health outside = CreateMob("Outside", new Vector2(1.31f, 0f), 10f);
        Physics2D.SyncTransforms();

        PrecisionEffects.AfterHit(stats, killed.transform, false, true, 4f);
        Assert.That(inside.currentHP, Is.EqualTo(10f));

        PrecisionEffects.AfterHit(stats, killed.transform, true, true, 4f);
        Assert.That(inside.currentHP, Is.EqualTo(9.2f).Within(.001f));
        Assert.That(outside.currentHP, Is.EqualTo(10f));

        PrecisionEffects.AfterHit(stats, killed.transform, true, true, 4f);
        Assert.That(inside.currentHP, Is.EqualTo(8.4f).Within(.001f));

        stats.critKillPopDamageShare += Calibration.Current.perks.critPopDamageFraction;
        PrecisionEffects.AfterHit(stats, killed.transform, true, true, 4f);
        Assert.That(inside.currentHP, Is.EqualTo(6.8f).Within(.001f));
        Assert.That(outside.currentHP, Is.EqualTo(10f), "a second pick must not widen the pop");
        Assert.That(Calibration.Current.perks.critPopRadius, Is.EqualTo(1.2f));
        Assert.That(Calibration.Current.perks.critPopDamageFraction, Is.EqualTo(.2f));
    }

    [Test]
    public void PopRadius_IsMultipliedByArea()
    {
        Stats stats = CreateObject("Stats").AddComponent<Stats>();
        stats.area = .5f;
        stats.critKillPopDamageShare = Calibration.Current.perks.critPopDamageFraction;
        Health killed = CreateMob("Killed", Vector2.zero, 1f);
        Health insideAreaOnly = CreateMob("Inside area only", new Vector2(1.7f, 0f), 10f);
        Physics2D.SyncTransforms();

        PrecisionEffects.AfterHit(stats, killed.transform, true, true, 4f);

        Assert.That(insideAreaOnly.currentHP, Is.EqualTo(9.2f).Within(.001f));
    }

    [Test]
    public void PopDamage_HasItsOwnTelemetrySource()
    {
        Stats stats = CreateObject("Stats").AddComponent<Stats>();
        stats.critKillPopDamageShare = Calibration.Current.perks.critPopDamageFraction;
        Health killed = CreateMob("Killed", Vector2.zero, 1f);
        CreateMob("Neighbour", new Vector2(.5f, 0f), 10f);
        Physics2D.SyncTransforms();
        var recorder = RunTelemetryRecorder.Begin(() => 10f, null);

        PrecisionEffects.AfterHit(stats, killed.transform, true, true, 4f);

        Assert.That(recorder.Finish().damageDealt.Any(entry =>
            entry.source == PrecisionEffects.PopDamageSource &&
            Mathf.Abs(entry.value - .8f) < .001f), Is.True);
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
