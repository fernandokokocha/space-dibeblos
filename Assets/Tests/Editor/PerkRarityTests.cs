using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class PerkRarityTests
{
    private sealed class PerkCase
    {
        public string label;
        public Func<Stats, IPerk> create;
        public Func<Stats, float> appliedBonus;
        public Func<float> baseBonus;
    }

    [Test]
    public void NewStatPerks_BelongToTheirDesignedSchools()
    {
        Assert.That(new MovementSpeedPerk(1).school, Is.EqualTo(PerkSchool.Slippery));
        Assert.That(new XpGainPerk(1).school, Is.EqualTo(PerkSchool.Greed));
        Assert.That(new PullRangePerk(1).school, Is.EqualTo(PerkSchool.Greed));
        Assert.That(new LuckPerk(1).school, Is.EqualTo(PerkSchool.Greed));
        Assert.That(new BigMobDamagePerk(1).school, Is.EqualTo(PerkSchool.Firepower));
    }

    [TestCase(Rarity.Common, 1)]
    [TestCase(Rarity.Rare, 3)]
    [TestCase(Rarity.Epic, 6)]
    public void EveryPerk_DisplaysAndAppliesCalibratedRarityMultiplier(Rarity rarity, int multiplier)
    {
        foreach (PerkCase testCase in Cases())
        {
            GameObject player = new GameObject(testCase.label);

            try
            {
                Stats stats = player.AddComponent<Stats>();
                stats.maxProjectiles = 100;
                IPerk perk = testCase.create(stats);
                float before = testCase.appliedBonus(stats);

                perk.ApplyRarity(rarity);
                perk.callback(stats, perk);

                Assert.That(perk.rarity, Is.EqualTo(rarity), testCase.label);
                Assert.That(perk.GetRarityMultiplier(), Is.EqualTo(multiplier), testCase.label);
                Assert.That(perk.GetNameWithRarity(),
                    Is.EqualTo(ExpectedName(perk, multiplier)), testCase.label);
                Assert.That(testCase.appliedBonus(stats) - before,
                    Is.EqualTo(testCase.baseBonus() * multiplier).Within(0.0001f), testCase.label);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(player);
            }
        }
    }

    [Test]
    public void XpGainPerk_KeepsXpAbbreviationInDisplayedName()
    {
        IPerk perk = new XpGainPerk(1);
        perk.ApplyRarity(Rarity.Epic);

        Assert.That(perk.GetNameWithRarity(), Is.EqualTo("+60% XP gain"));
    }

    private static IEnumerable<PerkCase> Cases()
    {
        yield return Case("attack speed", stats => new AttackSpeedPerk(1), stats => stats.attackSpeed,
            () => Calibration.Current.perks.attackSpeed);
        yield return Case("damage", stats => new DamagePerk(1), stats => stats.damage,
            () => Calibration.Current.player.damage * Calibration.Current.perks.damage);
        yield return Case("range", stats => new AttackRangePerk(1), stats => stats.range,
            () => Calibration.Current.player.range * Calibration.Current.perks.range);
        yield return Case("life steal", stats => new LifeStealPerk(1), stats => stats.lifesteal,
            () => Calibration.Current.perks.lifesteal);
        yield return Case("crit chance", stats => new CritChancePerk(1), stats => stats.critChance,
            () => Calibration.Current.perks.critChance);
        yield return Case("crit multiplier", stats => new CritMultiplierPerk(1), stats => stats.critMultiplier,
            () => Calibration.Current.perks.critMultiplier);
        yield return Case("armor", stats => new ArmorPerk(1), stats => stats.armor,
            () => Mathf.RoundToInt(Calibration.Current.perks.armor));
        yield return Case("HP regen", stats => new HPRegenPerk(1), stats => stats.hpRegenPerMinute,
            () => Mathf.RoundToInt(Calibration.Current.perks.hpRegen));
        yield return Case("projectiles", stats => new ProjectilesPerk(1, stats), stats => stats.projectiles,
            () => Mathf.RoundToInt(Calibration.Current.perks.projectiles));
        yield return Case("dodge", stats => new DodgePerk(1, stats), stats => stats.dodge,
            () => Calibration.Current.perks.dodge);
        yield return Case("movement speed", stats => new MovementSpeedPerk(1), stats => stats.movementSpeed,
            () => Calibration.Current.player.movementSpeed * Calibration.Current.perks.movementSpeed);
        yield return Case("XP gain", stats => new XpGainPerk(1), stats => stats.xpGain,
            () => Calibration.Current.perks.xpGain);
        yield return Case("gem pull range", stats => new PullRangePerk(1), stats => stats.pullGemsRange,
            () => Calibration.Current.perks.pullRange);
        yield return Case("luck", stats => new LuckPerk(1), stats => stats.luck,
            () => Calibration.Current.perks.luck);
        yield return Case("big-mob damage", stats => new BigMobDamagePerk(1), stats => stats.bigMobDamage,
            () => Calibration.Current.perks.bigMobDamage);
    }

    private static PerkCase Case(string label, Func<Stats, IPerk> create,
        Func<Stats, float> appliedBonus, Func<float> baseBonus)
    {
        return new PerkCase
        {
            label = label,
            create = create,
            appliedBonus = appliedBonus,
            baseBonus = baseBonus
        };
    }

    private static string ExpectedName(IPerk perk, int multiplier)
    {
        int placeholder = perk.name.IndexOf('X');
        return perk.name.Substring(0, placeholder) + perk.baseBonus * multiplier +
            perk.name.Substring(placeholder + 1);
    }
}
