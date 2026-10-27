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
        var held = new[] { PerkSchool.Firepower, PerkSchool.Swift, PerkSchool.Control };

        List<IPerk> offer = list.RollPerks(3, 0, 8, held, new System.Random(4));

        CollectionAssert.AreEquivalent(held, offer.Select(perk => perk.school));
    }

    [Test]
    public void EveryFifthLevel_UsesOnlyEligibleSpecialsFromHeldSchools()
    {
        var list = new PerkList(statsObject.AddComponent<Stats>());
        var held = new[] { PerkSchool.Firepower, PerkSchool.Swift, PerkSchool.Control };

        List<IPerk> offer = list.RollPerks(3, 0, 10, held, new System.Random(2));

        Assert.That(offer, Has.Count.EqualTo(3));
        Assert.That(offer.All(perk => perk.isSpecial), Is.True);
        CollectionAssert.AreEquivalent(held, offer.Select(perk => perk.school));
        Assert.That(offer.Any(perk => perk.school == PerkSchool.Firepower), Is.True);
        Assert.That(offer.Any(perk => perk.school == PerkSchool.Swift), Is.True);
        Assert.That(offer.Any(perk => perk.school == PerkSchool.Control), Is.True);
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
    public void EveryFifthLevel_OffersSpecialsFromToughnessPrecisionAndFirepower()
    {
        var list = new PerkList(statsObject.AddComponent<Stats>());
        var held = new[] { PerkSchool.Precision, PerkSchool.Toughness, PerkSchool.Firepower };

        List<IPerk> offer = list.RollPerks(3, 0, 5, held, new System.Random(9));

        Assert.That(offer, Has.Count.EqualTo(3));
        Assert.That(offer.Any(perk => perk is ProjectilesPerk), Is.True);
        Assert.That(offer.Any(perk => perk is CritHealingPerk), Is.True);
        Assert.That(offer.Any(perk => perk is ToughnessBurnPerk), Is.True);
    }

    [Test]
    public void RemovedPerksAndDash_AreNeverOffered()
    {
        Stats stats = statsObject.AddComponent<Stats>();
        var list = new PerkList(stats);
        var offeredTypes = new HashSet<System.Type>();
        for (int seed = 0; seed < 200; seed++)
        {
            foreach (IPerk perk in list.RollPerks(3, 0, 7,
                new PerkSchool[0], new System.Random(seed)))
                offeredTypes.Add(perk.GetType());
        }

        Assert.That(offeredTypes.Contains(typeof(DashPerk)), Is.False);
        Assert.That(offeredTypes.Select(type => type.Name), Has.None.Contains("LifeSteal"));
        Assert.That(offeredTypes.Select(type => type.Name), Has.None.Contains("BigMob"));
        Assert.That(offeredTypes.Select(type => type.Name), Has.None.Contains("CritKnockback"));
        Assert.That(offeredTypes.Select(type => type.Name), Has.None.Contains("GreedCurrency"));
    }

    [Test]
    public void CritPopAndMaxHp_AppearInNormalOffers()
    {
        var list = new PerkList(statsObject.AddComponent<Stats>());
        var offeredTypes = new HashSet<System.Type>();

        for (int seed = 0; seed < 200; seed++)
        {
            foreach (IPerk perk in list.RollPerks(3, 0, 7,
                new[] { PerkSchool.Precision, PerkSchool.Toughness }, new System.Random(seed)))
                offeredTypes.Add(perk.GetType());
        }

        Assert.That(offeredTypes.Contains(typeof(CritKillPopPerk)), Is.True);
        Assert.That(offeredTypes.Contains(typeof(MaxHpPerk)), Is.True);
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
