using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class SchoolsReshuffleTests
{
    private readonly List<GameObject> objects = new List<GameObject>();

    [TearDown]
    public void TearDown()
    {
        foreach (GameObject value in objects)
            if (value) UnityEngine.Object.DestroyImmediate(value);
        objects.Clear();
    }

    [TestCase("Virus", PerkSchool.Swift, typeof(AttackSpeedPerk))]
    [TestCase("Dibeblos", PerkSchool.Firepower, typeof(KnockbackPerk))]
    [TestCase("Druid", PerkSchool.Control, typeof(ArmorPerk))]
    [TestCase("Welder", PerkSchool.Bulk, typeof(SlowAuraPerk))]
    public void MovedPerk_ReceivesItsNewHomeHeroBonus(string heroName,
        PerkSchool school, Type perkType)
    {
        Stats stats = CreateStats(heroName);
        var list = new PerkList(stats);

        IPerk perk = list.RollShrinePerks(school, new System.Random(1))
            .Single(value => value.GetType() == perkType);

        Assert.That(perk.strengthMultiplier, Is.EqualTo(1.5f));
    }

    [Test]
    public void VirusCanBeOfferedArmorButPoliticianNeverCan()
    {
        CollectionAssert.Contains(NormalTypesOfferedTo("Virus"), typeof(ArmorPerk));
        CollectionAssert.DoesNotContain(NormalTypesOfferedTo("Politician"), typeof(ArmorPerk));
    }

    [Test]
    public void NormalSchoolsContainOnlyThePostReshufflePerks()
    {
        Stats stats = CreateStats("N/A");
        var list = new PerkList(stats);

        AssertTypes(list, PerkSchool.Firepower, typeof(DamagePerk), typeof(KnockbackPerk),
            typeof(BigShotPerk));
        AssertTypes(list, PerkSchool.Swift, typeof(AttackSpeedPerk), typeof(DodgePerk),
            typeof(MovementSpeedPerk));
        AssertTypes(list, PerkSchool.Bulk, typeof(MaxHpPerk), typeof(HPRegenPerk),
            typeof(SlowAuraPerk));
        AssertTypes(list, PerkSchool.Control, typeof(FreezeChancePerk), typeof(ArmorPerk),
            typeof(AreaPerk));
        AssertTypes(list, PerkSchool.Greed, typeof(RerollPerk), typeof(GemPopPerk),
            typeof(DoubleGemPerk));
    }

    [Test]
    public void ShrinePickDoesNotCommitItsSchool()
    {
        var commitments = new SchoolCommitments(PerkSchool.Swift);

        Assert.That(commitments.RecordPick(PerkSchool.Control, true), Is.False);
        Assert.That(commitments.Schools, Is.EqualTo(new[] { PerkSchool.Swift }));
        Assert.That(commitments.RecordPick(PerkSchool.Firepower, false), Is.True);
        Assert.That(commitments.Schools,
            Is.EqualTo(new[] { PerkSchool.Swift, PerkSchool.Firepower }));
    }

    [Test]
    public void IntimidateAuraUsesTheNewCardText()
    {
        Stats stats = CreateStats("N/A");
        var perk = new SlowAuraPerk(1f, stats);
        perk.ApplyRarity(Rarity.Common);

        Assert.That(perk.GetNameWithRarity(),
            Is.EqualTo("Mobs near you are intimidated: 10% slower"));
    }

    private HashSet<Type> NormalTypesOfferedTo(string heroName)
    {
        Stats stats = CreateStats(heroName);
        var list = new PerkList(stats);
        var result = new HashSet<Type>();
        for (int seed = 0; seed < 300; seed++)
            foreach (IPerk perk in list.RollPerks(3, 1, Array.Empty<PerkSchool>(),
                         new System.Random(seed)))
                result.Add(perk.GetType());
        return result;
    }

    private static void AssertTypes(PerkList list, PerkSchool school, params Type[] expected)
    {
        CollectionAssert.AreEquivalent(expected,
            list.RollShrinePerks(school, new System.Random(1)).Select(perk => perk.GetType()));
    }

    private Stats CreateStats(string heroName)
    {
        GameObject player = new GameObject(heroName);
        objects.Add(player);
        Stats stats = player.AddComponent<Stats>();
        stats.klass = heroName;
        return stats;
    }
}
