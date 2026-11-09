using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class PerkLimitsTests
{
    private GameObject player;
    private Stats stats;

    [SetUp]
    public void SetUp()
    {
        player = new GameObject("Limited perks");
        stats = player.AddComponent<Stats>();
        stats.InitializeFromCalibration();
    }

    [TearDown]
    public void TearDown() => Object.DestroyImmediate(player);

    [TestCase(typeof(CritChancePerk), Rarity.Epic)]
    [TestCase(typeof(FreezeChancePerk), Rarity.Epic)]
    [TestCase(typeof(SlowAuraPerk), Rarity.Epic)]
    [TestCase(typeof(DoubleGemPerk), Rarity.Epic)]
    [TestCase(typeof(MovementSpeedPerk), Rarity.Epic)]
    [TestCase(typeof(DodgePerk), Rarity.Epic)]
    [TestCase(typeof(KnockbackPerk), Rarity.Epic)]
    public void LimitedPerks_StepRarityDownNeverPassLimitAndDisappearAtLimit(
        System.Type perkType, Rarity requested)
    {
        IPerk perk = NewLimitedPerk(perkType);
        SetOneRarePickFromLimit(perkType);
        perk.ApplyRarity(requested);

        Assert.That(perk.rarity, Is.EqualTo(Rarity.Common));
        perk.callback(stats, perk);
        Assert.That(CurrentValue(perkType), Is.EqualTo(Limit(perkType)).Within(.0001f));
        Assert.That(perk.disabled, Is.True, "the live perk list must stop offering it immediately");

        var refreshed = new PerkList(stats);
        Assert.That(refreshed.AllPerks.Any(candidate => candidate.GetType() == perkType && !candidate.disabled),
            Is.False);
    }

    [Test]
    public void CritChanceLimit_IncludesBeamLevelBonus()
    {
        stats.weaponCritChanceBonus = .1f;
        stats.critChance = Calibration.Current.perks.maxCritChance - .1f -
            Calibration.Current.perks.critChance;
        var perk = new CritChancePerk(1f, stats);
        perk.ApplyRarity(Rarity.Epic);

        perk.callback(stats, perk);

        Assert.That(perk.rarity, Is.EqualTo(Rarity.Common));
        Assert.That(WeaponLevels.CritChance(Loadout.Beam, 5, stats.critChance),
            Is.EqualTo(Calibration.Current.perks.maxCritChance).Within(.0001f));
        Assert.That(new PerkList(stats).AllPerks.OfType<CritChancePerk>().Single().disabled,
            Is.True);
    }

    [Test]
    public void SloppySpecial_StopsRangeAtLimitButKeepsDamageAndWanderRepeatable()
    {
        stats.baseRange = 8f;
        stats.range = Calibration.Current.perks.maxRange;
        var perk = new FirepowerRangePerk(1f, stats);
        perk.ApplyRarity(Rarity.Rare);
        float damage = stats.damage;

        perk.callback(stats, perk);

        Assert.That(stats.range, Is.EqualTo(Calibration.Current.perks.maxRange));
        Assert.That(stats.damage, Is.GreaterThan(damage));
        Assert.That(stats.aimWander, Is.EqualTo(
            Calibration.Current.perks.firepowerRangeAimWander * 3f));
        Assert.That(perk.disabled, Is.False);
    }

    [Test]
    public void RangeLimit_NeverShortensLongerBaseWeapon()
    {
        stats.baseRange = stats.range = 14f;
        var perk = new FirepowerRangePerk(1f, stats);

        perk.callback(stats, perk);

        Assert.That(stats.range, Is.EqualTo(14f));
    }

    private IPerk NewLimitedPerk(System.Type type)
    {
        if (type == typeof(CritChancePerk)) return new CritChancePerk(1f, stats);
        if (type == typeof(FreezeChancePerk)) return new FreezeChancePerk(1f, stats);
        if (type == typeof(SlowAuraPerk)) return new SlowAuraPerk(1f, stats);
        if (type == typeof(DoubleGemPerk)) return new DoubleGemPerk(1f, stats);
        if (type == typeof(MovementSpeedPerk)) return new MovementSpeedPerk(1f, stats);
        if (type == typeof(KnockbackPerk)) return new KnockbackPerk(1f, stats);
        return new DodgePerk(1f, stats);
    }

    private void SetOneRarePickFromLimit(System.Type type)
    {
        float common = type == typeof(CritChancePerk) ? Calibration.Current.perks.critChance :
            type == typeof(FreezeChancePerk) ? Calibration.Current.perks.freezeChance :
            type == typeof(SlowAuraPerk) ? Calibration.Current.perks.slowAuraPerPick :
            type == typeof(DoubleGemPerk) ? Calibration.Current.perks.doubleGemChancePerPick :
            type == typeof(MovementSpeedPerk)
                ? stats.baseMovementSpeed * Calibration.Current.perks.movementSpeed
                : type == typeof(KnockbackPerk) ? Calibration.Current.perks.knockback
                : Calibration.Current.perks.dodge;
        SetCurrent(type, Limit(type) - common);
    }

    private float Limit(System.Type type)
    {
        if (type == typeof(CritChancePerk)) return Calibration.Current.perks.maxCritChance;
        if (type == typeof(FreezeChancePerk)) return Calibration.Current.perks.maxFreezeChance;
        if (type == typeof(SlowAuraPerk)) return Calibration.Current.perks.maxSlowAura;
        if (type == typeof(DoubleGemPerk)) return Calibration.Current.perks.maxDoubleGemChance;
        if (type == typeof(MovementSpeedPerk))
            return stats.baseMovementSpeed * (1f + Calibration.Current.perks.maxMovementSpeedBonus);
        if (type == typeof(KnockbackPerk)) return Calibration.Current.perks.maxKnockback;
        return Calibration.Current.perks.maxDodge;
    }

    private float CurrentValue(System.Type type)
    {
        if (type == typeof(CritChancePerk)) return stats.critChance;
        if (type == typeof(FreezeChancePerk)) return stats.freezeChance;
        if (type == typeof(SlowAuraPerk)) return stats.nearbyMobSlow;
        if (type == typeof(DoubleGemPerk)) return stats.doubleGemChance;
        if (type == typeof(MovementSpeedPerk)) return stats.movementSpeed;
        if (type == typeof(KnockbackPerk)) return stats.knockback;
        return stats.dodge;
    }

    private void SetCurrent(System.Type type, float value)
    {
        if (type == typeof(CritChancePerk)) stats.critChance = value;
        else if (type == typeof(FreezeChancePerk)) stats.freezeChance = value;
        else if (type == typeof(SlowAuraPerk)) stats.nearbyMobSlow = value;
        else if (type == typeof(DoubleGemPerk)) stats.doubleGemChance = value;
        else if (type == typeof(MovementSpeedPerk)) stats.movementSpeed = value;
        else if (type == typeof(KnockbackPerk)) stats.knockback = value;
        else stats.dodge = value;
    }
}
