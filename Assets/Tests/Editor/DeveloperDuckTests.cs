using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;

public class DeveloperDuckTests
{
    private readonly List<Object> objects = new List<Object>();

    [TearDown]
    public void TearDown()
    {
        foreach (Object value in objects)
            if (value) Object.DestroyImmediate(value);
        objects.Clear();
    }

    [Test]
    public void MarkedMobAlwaysCrits_WhileOtherMobsUseTheNormalRoll()
    {
        Mob marked = CreateMob("Marked", Vector2.zero);
        Mob ordinary = CreateMob("Ordinary", Vector2.right);
        marked.gameObject.AddComponent<DeveloperDuckMark>().active = true;

        CritResult forced = CritResolver.Resolve(marked.transform, false, 2f, 2.5f);
        CritResult missed = CritResolver.Resolve(ordinary.transform, false, 2f, 2.5f);
        CritResult natural = CritResolver.Resolve(ordinary.transform, true, 2f, 2.5f);

        Assert.That(forced.isCrit, Is.True);
        Assert.That(forced.forcedByDuck, Is.True);
        Assert.That(forced.damage, Is.EqualTo(5f));
        Assert.That(missed.isCrit, Is.False);
        Assert.That(missed.damage, Is.EqualTo(2f));
        Assert.That(natural.isCrit, Is.True);
        Assert.That(natural.forcedByDuck, Is.False);
    }

    [Test]
    public void DuckDamageBonusMultipliesTheCritAtHeroLevelFive()
    {
        Mob marked = CreateMob("Marked", Vector2.zero);
        DeveloperDuckMark mark = marked.gameObject.AddComponent<DeveloperDuckMark>();
        mark.active = true;
        mark.damageMultiplier = 1f + HeroLevels.PerkValue("Developer", 5);

        CritResult result = CritResolver.Resolve(marked.transform, false, 2f, 2.5f);

        Assert.That(result.damage, Is.EqualTo(7.5f).Within(.001f));
    }

    [Test]
    public void DuckKeepsLivingOnScreenMob_AndMovesAfterDeathOrLeavingScreen()
    {
        Mob mob = CreateMob("Target", Vector2.zero);

        Assert.That(DeveloperDuckRuntime.ShouldKeepTarget(mob, true), Is.True);
        mob.transform.position = new Vector2(100f, 0f);
        Assert.That(DeveloperDuckRuntime.ShouldKeepTarget(mob, true), Is.True,
            "Leaving attack range alone must not move the duck");
        Assert.That(DeveloperDuckRuntime.ShouldKeepTarget(mob, false), Is.False);

        mob.GetComponentInChildren<Health>().DealDamage(-10f, null, "test");
        Assert.That(DeveloperDuckRuntime.ShouldKeepTarget(mob, true), Is.False);
    }

    [Test]
    public void DuckChoosesOnlyNonBossMobsInsideAttackRange()
    {
        Mob allowed = CreateMob("Shrine guard", new Vector2(3f, 0f));
        Mob boss = CreateMob("Boss", new Vector2(2f, 0f));
        Mob farAway = CreateMob("Far away", new Vector2(9f, 0f));
        boss.isBoss = true;

        Mob[] candidates = DeveloperDuckRuntime.EligibleCandidates(Vector2.zero, 8f,
            new[] { allowed, boss, farAway });

        Assert.That(candidates, Is.EqualTo(new[] { allowed }));
    }

    [Test]
    public void OtherHeroesDoNotGetADuckRuntime()
    {
        GameObject player = NewObject("Player");
        Stats stats = player.AddComponent<Stats>();

        DeveloperDuckRuntime runtime = DeveloperDuckRuntime.AddForHero(player, stats, "Druid");

        Assert.That(runtime, Is.Null);
        Assert.That(player.GetComponent<DeveloperDuckRuntime>(), Is.Null);
    }

    [Test]
    public void PickerExplainsDeveloperDuck()
    {
        Assert.That(PickHero.HeroKitText(Calibration.Current.Hero("Developer")),
            Does.Contain("A rubber duck marks a mob: hits on it always crit"));
    }

    [Test]
    public void DuckSprite_IsImportedAndLoadable()
    {
        Assert.That(DeveloperDuckRuntime.LoadDuckSprite(), Is.Not.Null);
    }

    [Test]
    public void PickerReplacesVirusRawImageWithHeroSpriteFrame()
    {
        GameObject portrait = NewObject("Portrait");
        RawImage rawImage = portrait.AddComponent<RawImage>();
        Texture2D oldTexture = new Texture2D(16, 16);
        Texture2D heroSheet = new Texture2D(96, 192);
        objects.Add(oldTexture);
        objects.Add(heroSheet);
        rawImage.texture = oldTexture;
        Sprite heroFrame = Sprite.Create(heroSheet, new Rect(0f, 96f, 96f, 96f),
            new Vector2(.5f, .5f));
        objects.Add(heroFrame);

        PickHero.ApplyPortrait(portrait.transform, heroFrame);

        Assert.That(rawImage.texture, Is.SameAs(heroSheet));
        Assert.That(rawImage.uvRect, Is.EqualTo(new Rect(0f, .5f, 1f, .5f)));
    }

    [Test]
    public void DuckTelemetryRecordsOnlyForcedCritsAndTheirActualBonusDamage()
    {
        RunTelemetryRecorder recorder = new RunTelemetryRecorder(() => 12f);
        recorder.RecordDuckCrit(2f);
        recorder.RecordDuckCrit(0.5f);

        RunTelemetry telemetry = recorder.Finish();

        Assert.That(telemetry.version, Is.EqualTo(RunTelemetry.CurrentVersion));
        Assert.That(telemetry.forcedCrits[0].source, Is.EqualTo(CritResolver.DuckSource));
        Assert.That(telemetry.forcedCrits[0].count, Is.EqualTo(2));
        Assert.That(telemetry.forcedCritBonusDamage[0].source, Is.EqualTo(CritResolver.DuckSource));
        Assert.That(telemetry.forcedCritBonusDamage[0].value, Is.EqualTo(2.5f));
    }

    private Mob CreateMob(string name, Vector2 position)
    {
        GameObject mobObject = NewObject(name);
        mobObject.transform.position = position;
        GameObject healthObject = NewObject(name + " Health");
        healthObject.transform.SetParent(mobObject.transform, false);
        healthObject.AddComponent<Health>().SetMaxHP(5f);
        return mobObject.AddComponent<Mob>();
    }

    private GameObject NewObject(string name)
    {
        GameObject value = new GameObject(name);
        objects.Add(value);
        return value;
    }
}
