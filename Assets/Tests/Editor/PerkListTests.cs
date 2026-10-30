using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class PerkListTests
{
    [Test]
    public void ExplicitHero_SeedsHomeSchoolBeforeStatsSetupRuns()
    {
        GameObject player = new GameObject("Player before Start");
        try
        {
            Stats stats = player.AddComponent<Stats>();
            Assert.That(stats.klass, Is.EqualTo("N/A"));
            var list = new PerkList(stats, Calibration.Current.Hero("Druid"));

            List<IPerk> offer = list.RollPerks(3, 0, 1,
                new PerkSchool[0], new System.Random(3));

            Assert.That(offer.Count(perk => perk.school == PerkSchool.Control), Is.EqualTo(1));
            Assert.That(offer.Single(perk => perk.school == PerkSchool.Control).strengthMultiplier,
                Is.EqualTo(1.5f));
            Assert.That(offer.All(perk => perk.school != PerkSchool.Firepower), Is.True);
        }
        finally
        {
            Object.DestroyImmediate(player);
        }
    }

    [Test]
    public void Welder_HomeSchoolIsReservedAndOnlyHomePerksGetTheBonus()
    {
        GameObject player = new GameObject("Welder");
        try
        {
            Stats stats = player.AddComponent<Stats>();
            stats.klass = "Welder";
            var list = new PerkList(stats);

            List<IPerk> offer = list.RollPerks(3, 0, 1, new PerkSchool[0], new System.Random(12));

            IPerk home = offer.Single(perk => perk.school == PerkSchool.Toughness);
            Assert.That(home.strengthMultiplier, Is.EqualTo(1.5f));
            Assert.That(home.GetNameWithRarity(),
                Is.EqualTo(NormalPerk.FormatBonus(home.name, home.baseBonus * 1.5f)));
            float before = ToughnessValue(stats, home);
            home.callback(stats, home);
            Assert.That(ToughnessValue(stats, home) - before,
                Is.EqualTo(home.baseBonus * 1.5f).Within(.0001f));
            Assert.That(offer.Where(perk => perk.school != PerkSchool.Toughness)
                .All(perk => perk.strengthMultiplier == 1f), Is.True);
        }
        finally
        {
            Object.DestroyImmediate(player);
        }
    }

    private static float ToughnessValue(Stats stats, IPerk perk)
    {
        if (perk is ArmorPerk) return stats.armor;
        if (perk is HPRegenPerk) return stats.hpRegenPerMinute;
        if (perk is MaxHpPerk) return stats.baseHP;
        Assert.Fail($"Unexpected Welder home perk {perk.GetType().Name}");
        return 0f;
    }

    [TestCase("Dibeblos", PerkSchool.Precision)]
    [TestCase("Druid", PerkSchool.Firepower)]
    [TestCase("Welder", PerkSchool.Swift)]
    [TestCase("Virus", PerkSchool.Toughness)]
    [TestCase("Developer", PerkSchool.Greed)]
    [TestCase("Politician", PerkSchool.Control)]
    public void HeroBan_NeverAppearsBeforeThreeSchoolsOrInSpecialOffers(
        string hero, PerkSchool bannedSchool)
    {
        GameObject player = new GameObject(hero);
        try
        {
            Stats stats = player.AddComponent<Stats>();
            stats.klass = hero;
            var list = new PerkList(stats);

            for (int seed = 0; seed < 100; seed++)
            {
                List<IPerk> normal = list.RollPerks(3, 0, 1,
                    new PerkSchool[0], new System.Random(seed));
                List<IPerk> special = list.RollPerks(3, 0, 5,
                    new[] { PerkSchool.Firepower, PerkSchool.Precision, PerkSchool.Toughness,
                        PerkSchool.Swift, PerkSchool.Greed, PerkSchool.Control },
                    new System.Random(seed));
                Assert.That(normal.All(perk => perk.school != bannedSchool), Is.True);
                Assert.That(special.All(perk => perk.school != bannedSchool), Is.True);
            }
        }
        finally
        {
            Object.DestroyImmediate(player);
        }
    }

    [TestCase("Developer", PerkSchool.Precision)]
    [TestCase("Politician", PerkSchool.Greed)]
    public void NewHero_FirstOfferReservesBoostedHomeSchool(string hero, PerkSchool homeSchool)
    {
        GameObject player = new GameObject(hero);
        try
        {
            Stats stats = player.AddComponent<Stats>();
            stats.klass = hero;
            var list = new PerkList(stats);

            for (int seed = 0; seed < 30; seed++)
            {
                List<IPerk> offer = list.RollPerks(3, 0, 1,
                    new PerkSchool[0], new System.Random(seed));
                IPerk home = offer.Single(perk => perk.school == homeSchool);
                Assert.That(home.strengthMultiplier, Is.EqualTo(1.5f));
            }
        }
        finally
        {
            Object.DestroyImmediate(player);
        }
    }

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

        Assert.That(offeredTypes.Select(type => type.Name), Does.Not.Contain("DashPerk"));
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
    public void VampireFangs_NeverOfferHealingOnlyPerks()
    {
        Stats stats = statsObject.AddComponent<Stats>();
        stats.vampireFangs = true;
        var list = new PerkList(stats);

        for (int seed = 0; seed < 200; seed++)
        {
            List<IPerk> normal = list.RollPerks(3, 0, 7,
                new[] { PerkSchool.Toughness, PerkSchool.Greed }, new System.Random(seed));
            List<IPerk> special = list.RollPerks(3, 0, 10,
                new[] { PerkSchool.Precision, PerkSchool.Greed }, new System.Random(seed));
            Assert.That(normal.Any(perk => perk is HPRegenPerk || perk is GemHealingPerk), Is.False);
            Assert.That(special.Any(perk => perk is CritHealingPerk || perk is GemHealingPerk), Is.False);
        }
    }

    [Test]
    public void EverySchoolHasADistinctVisualColor()
    {
        Color[] colors = System.Enum.GetValues(typeof(PerkSchool)).Cast<PerkSchool>()
            .Select(PerkSchoolVisuals.SchoolColor).ToArray();

        Assert.That(colors.Distinct().Count(), Is.EqualTo(colors.Length));
    }
}
