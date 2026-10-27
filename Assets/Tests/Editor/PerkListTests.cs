using System.Reflection;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class PerkListTests
{
    private GameObject statsObject;

    [SetUp]
    public void SetUp() => statsObject = new GameObject("Stats");

    [TearDown]
    public void TearDown() => Object.DestroyImmediate(statsObject);

    [Test]
    public void FindPerkIndex_WhenRollEqualsTotalWeight_SelectsLastPerk()
    {
        PerkList perkList = new PerkList(statsObject.AddComponent<Stats>());
        MethodInfo method = typeof(PerkList).GetMethod(
            "FindPerkIndex",
            BindingFlags.Instance | BindingFlags.NonPublic);

        Assert.That(method, Is.Not.Null, "Expected private method FindPerkIndex");
        Assert.That(method.Invoke(perkList, new object[] { 17f }), Is.EqualTo(16));
    }

    [Test]
    public void NormalOffer_ReservesOneCardForEveryCommittedSchool()
    {
        var list = new PerkList(statsObject.AddComponent<Stats>());
        var held = new[] { PerkSchool.Precision, PerkSchool.Toughness };

        for (int seed = 0; seed < 30; seed++)
        {
            List<IPerk> offer = list.RollPerks(3, 0, 7, held, new System.Random(seed));
            Assert.That(offer.Count(perk => perk.school == PerkSchool.Precision), Is.GreaterThanOrEqualTo(1));
            Assert.That(offer.Count(perk => perk.school == PerkSchool.Toughness), Is.GreaterThanOrEqualTo(1));
        }
    }

    [Test]
    public void NormalOffer_OpenSlotsOnlyIntroduceUncommittedSchools()
    {
        var list = new PerkList(statsObject.AddComponent<Stats>());

        for (int seed = 0; seed < 30; seed++)
        {
            List<IPerk> offer = list.RollPerks(3, 0, 7,
                new[] { PerkSchool.Firepower }, new System.Random(seed));

            Assert.That(offer[0].school, Is.EqualTo(PerkSchool.Firepower));
            Assert.That(offer.Skip(1).All(perk => perk.school != PerkSchool.Firepower), Is.True);
        }
    }

    [Test]
    public void NormalOffer_WithThreeSchools_HasExactlyOneCardFromEach()
    {
        var list = new PerkList(statsObject.AddComponent<Stats>());
        var held = new[] { PerkSchool.Firepower, PerkSchool.Slippery, PerkSchool.Control };

        List<IPerk> offer = list.RollPerks(3, 0, 8, held, new System.Random(4));

        CollectionAssert.AreEquivalent(held, offer.Select(perk => perk.school));
    }

    [Test]
    public void EveryFifthLevel_UsesOnlyEligibleSpecialsFromHeldSchools()
    {
        var list = new PerkList(statsObject.AddComponent<Stats>());
        var held = new[] { PerkSchool.Firepower, PerkSchool.Toughness, PerkSchool.Precision };

        List<IPerk> offer = list.RollPerks(3, 0, 10, held, new System.Random(2));

        Assert.That(offer, Has.Count.EqualTo(3));
        Assert.That(offer.All(perk => perk.isSpecial), Is.True);
        CollectionAssert.AreEquivalent(held, offer.Select(perk => perk.school));
        Assert.That(offer.Any(perk => perk.school == PerkSchool.Firepower), Is.True);
        Assert.That(offer.Any(perk => perk.school == PerkSchool.Toughness), Is.True);
        Assert.That(offer.Any(perk => perk.school == PerkSchool.Precision), Is.True);
        Assert.That(offer.Select(perk => perk.GetType()).Distinct().Count(), Is.EqualTo(3));
    }

    [Test]
    public void EveryFifthLevel_WithOneAvailableSpecial_ShowsOneOption()
    {
        var list = new PerkList(statsObject.AddComponent<Stats>());

        List<IPerk> offer = list.RollPerks(3, 0, 5,
            new[] { PerkSchool.Firepower }, new System.Random(2));

        Assert.That(offer, Has.Count.EqualTo(1));
        Assert.That(offer[0], Is.TypeOf<ProjectilesPerk>());
    }

    [Test]
    public void EveryFifthLevel_WithPrecision_ShowsCritKillPopSpecial()
    {
        var list = new PerkList(statsObject.AddComponent<Stats>());
        var held = new[] { PerkSchool.Precision };

        List<IPerk> offer = list.RollPerks(3, 0, 5, held, new System.Random(9));

        Assert.That(offer, Has.Count.EqualTo(1));
        Assert.That(offer[0], Is.TypeOf<CritKillPopPerk>());
    }

    [Test]
    public void EveryFifthLevel_WithGreed_ShowsOncePerRunCurrencySpecial()
    {
        Stats stats = statsObject.AddComponent<Stats>();
        var list = new PerkList(stats);
        var recorder = RunTelemetryRecorder.Begin(() => 0f, null);

        try
        {
            List<IPerk> offer = list.RollPerks(3, 0, 5,
                new[] { PerkSchool.Greed }, new System.Random(3));

            Assert.That(offer, Has.Count.EqualTo(1));
            Assert.That(offer[0], Is.TypeOf<GreedCurrencyPerk>());
            Assert.That(offer[0].GetNameWithRarity(), Does.Not.Contain("cap").IgnoreCase);

            offer[0].callback(stats, offer[0]);
            offer[0].DisableIfNeeded(stats);

            Assert.That(stats.currencyDropChanceMultiplier,
                Is.EqualTo(Calibration.Current.perks.greedCurrencyDropChanceMultiplier));
            Assert.That(stats.currencyCapBonus,
                Is.EqualTo(Calibration.Current.perks.greedCurrencyCapBonus));
            Assert.That(recorder.Finish().currencyPerRunCap,
                Is.EqualTo(Calibration.Current.currency.perRunCap +
                    Calibration.Current.perks.greedCurrencyCapBonus));

            List<IPerk> laterOffer = list.RollPerks(3, 0, 10,
                new[] { PerkSchool.Greed }, new System.Random(4));
            Assert.That(laterOffer.All(perk => !(perk is GreedCurrencyPerk)), Is.True);
        }
        finally
        {
            RunTelemetryRecorder.Active?.Finish();
        }
    }

    [Test]
    public void ProjectileSpecial_AtProjectileCap_IsSkipped()
    {
        Stats stats = statsObject.AddComponent<Stats>();
        stats.projectiles = stats.maxProjectiles;
        var list = new PerkList(stats);

        List<IPerk> offer = list.RollPerks(3, 0, 5,
            new[] { PerkSchool.Firepower }, new System.Random(1));

        Assert.That(offer.All(perk => !perk.isSpecial), Is.True);
    }

    [Test]
    public void EverySchoolHasADistinctVisualColor()
    {
        Color[] colors = System.Enum.GetValues(typeof(PerkSchool)).Cast<PerkSchool>()
            .Select(PerkSchoolVisuals.SchoolColor).ToArray();

        Assert.That(colors.Distinct().Count(), Is.EqualTo(colors.Length));
    }
}
