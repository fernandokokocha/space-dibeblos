using UnityEngine;
using System;

public enum Rarity
{
    Common,
    Rare,
    Epic
}

public enum PerkSchool
{
    Firepower,
    Precision,
    Bulk,
    Swift,
    Greed,
    Control
}

public interface IPerk
{
    string name { get; set; }
    int baseBonus { get; set; }
    float weight { get; set; }
    Color color { get; set; }
    Action<Stats, IPerk> callback { get; set; }
    bool picked { get; set; }
    bool disabled { get; set; }
    Rarity rarity { get; set; }
    PerkSchool school { get; set; }
    bool isSpecial { get; set; }
    float strengthMultiplier { get; set; }
    public void ApplyRarity(Rarity rarity);
    public int GetRarityMultiplier();
    public float GetStrengthMultiplier();
    public string GetNameWithRarity();
    public void DisableIfNeeded(Stats stats);
}
public class NormalPerk : IPerk
{
    public string name { get; set; }
    public int baseBonus { get; set; }
    public float weight { get; set; }
    public Color color { get; set; }
    public Action<Stats, IPerk> callback { get; set; }
    public bool picked { get; set; }
    public bool disabled { get; set; }
    public Rarity rarity { get; set; }
    public PerkSchool school { get; set; }
    public bool isSpecial { get; set; }
    public float strengthMultiplier { get; set; } = 1f;

    public NormalPerk(string name, int baseBonus, float weight, Color color, Action<Stats, IPerk> callback,
        PerkSchool school = PerkSchool.Firepower, bool isSpecial = false)
    {
        this.picked = false;
        this.disabled = false;
        this.name = name;
        this.baseBonus = baseBonus;
        this.weight = weight;
        this.color = color;
        this.callback = callback;
        this.school = school;
        this.isSpecial = isSpecial;
    }
    public virtual void ApplyRarity(Rarity rarity)
    {
        this.rarity = rarity;
    }
    public int GetRarityMultiplier()
    {
        if (rarity == Rarity.Epic) return Calibration.Current.rarity.epicMultiplier;
        if (rarity == Rarity.Rare) return Calibration.Current.rarity.rareMultiplier;
        return 1;
    }
    public float GetStrengthMultiplier() => GetRarityMultiplier() * strengthMultiplier;
    public virtual string GetNameWithRarity()
    {
        float bonus = baseBonus * GetStrengthMultiplier();
        return FormatBonus(name, bonus);
    }
    public static string FormatBonus(string template, float bonus)
    {
        int placeholder = template.IndexOf('X');
        if (placeholder < 0) return template;
        return template.Substring(0, placeholder) + bonus.ToString("0.##") + template.Substring(placeholder + 1);
    }
    public virtual void DisableIfNeeded(Stats stats) { }
}

public static class PerkLimits
{
    private const float Epsilon = .0001f;

    public static Rarity Fit(Rarity requested, float current, float limit, float commonIncrease,
        float strengthMultiplier)
    {
        float space = Mathf.Max(0f, limit - current);
        if (requested == Rarity.Epic &&
            commonIncrease * Calibration.Current.rarity.epicMultiplier * strengthMultiplier <= space + Epsilon)
            return Rarity.Epic;
        if (requested != Rarity.Common &&
            commonIncrease * Calibration.Current.rarity.rareMultiplier * strengthMultiplier <= space + Epsilon)
            return Rarity.Rare;
        return Rarity.Common;
    }

    public static float Add(float current, float limit, float increase) =>
        Mathf.Min(limit, current + Mathf.Max(0f, increase));

    public static bool Reached(float current, float limit) => current >= limit - Epsilon;
}

public class AttackSpeedPerk : NormalPerk
{
    public AttackSpeedPerk (float weight) : base("+X% attack speed", Mathf.RoundToInt(Calibration.Current.perks.attackSpeed * 100), weight, Color.green, Apply, PerkSchool.Swift)
    {
    }
    public static void Apply(Stats stats, IPerk perk)
    {
        stats.attackSpeed += stats.baseAttackSpeed * Calibration.Current.perks.attackSpeed * perk.GetStrengthMultiplier();
        stats.cooldown = 1 / stats.attackSpeed;
    }
}
public class DamagePerk : NormalPerk
{
    public DamagePerk(float weight) : base("+X% damage", Mathf.RoundToInt(Calibration.Current.perks.damage * 100), weight, Color.red, Apply, PerkSchool.Firepower)
    {
    }
    public static void Apply(Stats stats, IPerk perk)
    {
        stats.damage += stats.baseDamage * Calibration.Current.perks.damage * perk.GetStrengthMultiplier();
    }
}
public class FirepowerRangePerk : NormalPerk
{
    private readonly Stats stats;

    public FirepowerRangePerk(float weight, Stats stats) : base(string.Empty, 0, weight, Color.magenta, Apply,
        PerkSchool.Firepower, true)
    {
        this.stats = stats;
    }
    public static void Apply(Stats stats, IPerk perk)
    {
        stats.damage += stats.baseDamage * Calibration.Current.perks.firepowerRangeDamage *
            perk.GetStrengthMultiplier();
        float rangeLimit = Mathf.Max(stats.baseRange, Calibration.Current.perks.maxRange);
        stats.range = PerkLimits.Add(stats.range, rangeLimit,
            stats.baseRange * Calibration.Current.perks.range * perk.GetStrengthMultiplier());
        stats.aimWander += Calibration.Current.perks.firepowerRangeAimWander *
            perk.GetStrengthMultiplier();
    }

    public override string GetNameWithRarity()
    {
        float strength = GetStrengthMultiplier();
        float rangeLimit = Mathf.Max(stats.baseRange, Calibration.Current.perks.maxRange);
        float rangeIncrease = Mathf.Min(Mathf.Max(0f, rangeLimit - stats.range),
            stats.baseRange * Calibration.Current.perks.range * strength);
        float rangePercent = stats.baseRange <= 0f ? 0f : rangeIncrease / stats.baseRange * 100f;
        return $"+{Calibration.Current.perks.firepowerRangeDamage * strength * 100f:0.##}% damage, " +
            $"+{rangePercent:0.##}% range, shots wander " +
            $"{Calibration.Current.perks.firepowerRangeAimWander * strength:0.##}° more";
    }
}

public class KnockbackPerk : NormalPerk
{
    private readonly Stats stats;

    public KnockbackPerk(float weight, Stats stats) : base("Hits push mobs X units away",
        0, weight, new Color32(255, 190, 65, 255), Apply, PerkSchool.Firepower)
    {
        this.stats = stats;
    }

    public static void Apply(Stats stats, IPerk perk)
    {
        stats.knockback = PerkLimits.Add(stats.knockback, Calibration.Current.perks.maxKnockback,
            Calibration.Current.perks.knockback * perk.GetStrengthMultiplier());
        perk.disabled = PerkLimits.Reached(stats.knockback, Calibration.Current.perks.maxKnockback);
    }

    public override void ApplyRarity(Rarity rarity)
    {
        this.rarity = PerkLimits.Fit(rarity, stats.knockback,
            Calibration.Current.perks.maxKnockback, Calibration.Current.perks.knockback,
            strengthMultiplier);
    }

    public override void DisableIfNeeded(Stats stats) =>
        disabled = PerkLimits.Reached(stats.knockback, Calibration.Current.perks.maxKnockback);

    public override string GetNameWithRarity()
    {
        float amount = Mathf.Min(Calibration.Current.perks.maxKnockback - stats.knockback,
            Calibration.Current.perks.knockback * GetStrengthMultiplier());
        return FormatBonus(name, Mathf.Max(0f, amount));
    }
}
public class BigShotPerk : NormalPerk
{
    private readonly Stats stats;

    public BigShotPerk(float weight, Stats stats) : base(string.Empty, 0, weight,
        new Color32(255, 190, 65, 255), Apply, PerkSchool.Firepower)
    {
        this.stats = stats;
    }

    public static void Apply(Stats stats, IPerk perk)
    {
        stats.bigShotBonus += Calibration.Current.perks.bigShotDamageBonus *
            perk.GetStrengthMultiplier();
    }

    public override string GetNameWithRarity()
    {
        float nextBonus = stats.bigShotBonus + Calibration.Current.perks.bigShotDamageBonus *
            GetStrengthMultiplier();
        return $"Every {Calibration.Current.perks.bigShotInterval}th shot is a big one: " +
            $"+{nextBonus * 100f:0.##}% damage";
    }
}
public class CritChancePerk : NormalPerk
{
    private readonly Stats stats;

    public CritChancePerk(float weight, Stats stats) : base("+X% crit chance",
        Mathf.RoundToInt(Calibration.Current.perks.critChance * 100f), weight, Color.cyan, Apply,
        PerkSchool.Precision)
    {
        this.stats = stats;
    }
    public static void Apply(Stats stats, IPerk perk)
    {
        float runLimit = Mathf.Max(0f,
            Calibration.Current.perks.maxCritChance - stats.weaponCritChanceBonus);
        stats.critChance = PerkLimits.Add(stats.critChance, runLimit,
            Calibration.Current.perks.critChance * perk.GetStrengthMultiplier());
        perk.disabled = PerkLimits.Reached(stats.critChance, runLimit);
    }

    public override void ApplyRarity(Rarity rarity)
    {
        this.rarity = PerkLimits.Fit(rarity, stats.critChance,
            Mathf.Max(0f, Calibration.Current.perks.maxCritChance - stats.weaponCritChanceBonus),
            Calibration.Current.perks.critChance, strengthMultiplier);
    }

    public override void DisableIfNeeded(Stats stats) => disabled = PerkLimits.Reached(
        stats.critChance + stats.weaponCritChanceBonus, Calibration.Current.perks.maxCritChance);

    public override string GetNameWithRarity()
    {
        float runLimit = Mathf.Max(0f,
            Calibration.Current.perks.maxCritChance - stats.weaponCritChanceBonus);
        float amount = Mathf.Min(Mathf.Max(0f, runLimit - stats.critChance),
            Calibration.Current.perks.critChance * GetStrengthMultiplier());
        return FormatBonus(name, amount * 100f);
    }
}

public class CritMultiplierPerk : NormalPerk
{
    public CritMultiplierPerk(float weight) : base("+X% crit multiplier",
        Mathf.RoundToInt(Calibration.Current.perks.critMultiplier * 100f), weight,
        new Color32(174, 138, 255, 255), Apply, PerkSchool.Precision)
    {
    }

    public static void Apply(Stats stats, IPerk perk)
    {
        stats.critMultiplier += Calibration.Current.perks.critMultiplier * perk.GetStrengthMultiplier();
    }
}
public class CritKillPopPerk : NormalPerk
{
    private readonly Stats stats;

    public CritKillPopPerk(float weight, Stats stats) : base(string.Empty, 0, weight,
        new Color32(255, 125, 215, 255), Apply, PerkSchool.Precision)
    {
        this.stats = stats;
    }

    public static void Apply(Stats stats, IPerk perk)
    {
        stats.critKillPopDamageShare += Calibration.Current.perks.critPopDamageFraction *
            perk.GetStrengthMultiplier();
    }

    public override string GetNameWithRarity()
    {
        float share = stats.critKillPopDamageShare +
            Calibration.Current.perks.critPopDamageFraction * GetStrengthMultiplier();
        return $"Crit kills pop for {share * 100f:0.##}% of the hit's damage";
    }
}
public class CritHealingPerk : NormalPerk
{
    private readonly Stats stats;

    public CritHealingPerk(float weight, Stats stats) : base(string.Empty, 0, weight,
        new Color32(92, 225, 125, 255), Apply, PerkSchool.Precision, true)
    {
        this.stats = stats;
    }

    public static void Apply(Stats stats, IPerk perk)
    {
        stats.critHealingRanks++;
    }

    public override string GetNameWithRarity()
    {
        float percent = (stats.critHealingRanks + 1) *
            Calibration.Current.perks.critHealMaxHpSharePerLevel * 100f;
        return $"Every crit heals {percent:0.##}% of max HP";
    }
}
public class ArmorPerk : NormalPerk
{
    public ArmorPerk(float weight) : base("+X armor", Mathf.RoundToInt(Calibration.Current.perks.armor), weight, new Color32(74, 86, 96, 255), Apply, PerkSchool.Control)
    {
    }
    public static void Apply(Stats stats, IPerk perk)
    {
        stats.armor += Mathf.RoundToInt(Calibration.Current.perks.armor * perk.GetStrengthMultiplier());
        stats.damageReduction = Rules.ArmorToDamageReduction(stats.armor);
    }
}
public class AreaPerk : NormalPerk
{
    public AreaPerk(float weight) : base("+X% area",
        Mathf.RoundToInt(Calibration.Current.perks.area * 100f), weight,
        new Color32(74, 220, 225, 255), Apply, PerkSchool.Control)
    {
    }

    public static void Apply(Stats stats, IPerk perk)
    {
        stats.area += Calibration.Current.perks.area * perk.GetStrengthMultiplier();
    }
}
public class HPRegenPerk : NormalPerk
{
    public HPRegenPerk(float weight) : base("+X HP per minute", Mathf.RoundToInt(Calibration.Current.perks.hpRegen), weight, new Color32(255, 140, 170, 255), Apply, PerkSchool.Bulk)
    {
    }
    public static void Apply(Stats stats, IPerk perk)
    {
        stats.hpRegenPerMinute += perk.baseBonus * perk.GetStrengthMultiplier();
    }
}
public class BulkBurnPerk : NormalPerk
{
    private readonly Stats stats;

    public BulkBurnPerk(float weight, Stats stats) : base(
        "Every hit you take burns the mobs around you for your max HP (X)", 0, weight,
        new Color32(255, 132, 45, 255), Apply, PerkSchool.Bulk, true)
    {
        this.stats = stats;
    }

    public static void Apply(Stats stats, IPerk perk)
    {
        if (stats.bulkBurnUnlocked) return;
        stats.bulkBurnUnlocked = true;
        stats.bulkBurnStrengthMultiplier = perk.strengthMultiplier;
        perk.disabled = true;
        BulkEffects runtime = stats.GetComponent<BulkEffects>();
        if (!runtime) runtime = stats.gameObject.AddComponent<BulkEffects>();
        runtime.Initialize(stats);
    }

    public override void DisableIfNeeded(Stats stats)
    {
        disabled = stats.bulkBurnUnlocked;
    }

    public override string GetNameWithRarity()
    {
        Health health = stats ? stats.GetComponentInChildren<Health>() : null;
        float maxHp = health ? health.maxHP : stats ? stats.baseHP : 0f;
        float damage = maxHp * Calibration.Current.perks.bulkBurnMaxHpMultiplier *
            strengthMultiplier;
        return FormatBonus(name, damage);
    }
}
public class MaxHpPerk : NormalPerk
{
    public MaxHpPerk(float weight) : base("+X max HP", Mathf.RoundToInt(Calibration.Current.perks.maxHp),
        weight, new Color32(255, 140, 170, 255), Apply, PerkSchool.Bulk)
    {
    }

    public static void Apply(Stats stats, IPerk perk)
    {
        float bonus = perk.baseBonus * perk.GetStrengthMultiplier();
        stats.baseHP += bonus;
        Health health = stats.GetComponentInChildren<Health>();
        if (!health) return;
        health.maxHP += bonus;
        health.Heal(bonus, "Max HP perk");
    }
}

public class DodgePerk : NormalPerk
{
    private readonly Stats stats;

    private static float maxDodge => Calibration.Current.perks.maxDodge;

    public DodgePerk(float weight, Stats stats) : base("+X% dodge",
        Mathf.RoundToInt(Calibration.Current.perks.dodge * 100f), weight,
        new Color32(42, 119, 196, 255), Apply, PerkSchool.Swift)
    {
        this.stats = stats;
    }
    public override void ApplyRarity(Rarity rarity)
    {
        this.rarity = PerkLimits.Fit(rarity, stats.dodge, maxDodge,
            Calibration.Current.perks.dodge, strengthMultiplier);
    }
    public override void DisableIfNeeded(Stats stats) =>
        disabled = PerkLimits.Reached(stats.dodge, maxDodge);

    public override string GetNameWithRarity()
    {
        float amount = Mathf.Min(Mathf.Max(0f, maxDodge - stats.dodge),
            Calibration.Current.perks.dodge * GetStrengthMultiplier());
        return FormatBonus(name, amount * 100f);
    }
    public static void Apply(Stats stats, IPerk perk)
    {
        stats.dodge = PerkLimits.Add(stats.dodge, maxDodge,
            Calibration.Current.perks.dodge * perk.GetStrengthMultiplier());
        perk.disabled = PerkLimits.Reached(stats.dodge, maxDodge);
    }
}

public class MovementSpeedPerk : NormalPerk
{
    private readonly Stats stats;

    public MovementSpeedPerk(float weight, Stats stats) : base("+X% movement speed",
        Mathf.RoundToInt(Calibration.Current.perks.movementSpeed * 100), weight,
        new Color32(66, 190, 255, 255), Apply, PerkSchool.Swift)
    {
        this.stats = stats;
    }

    public static void Apply(Stats stats, IPerk perk)
    {
        float limit = stats.baseMovementSpeed *
            (1f + Calibration.Current.perks.maxMovementSpeedBonus);
        stats.movementSpeed = PerkLimits.Add(stats.movementSpeed, limit,
            stats.baseMovementSpeed * Calibration.Current.perks.movementSpeed * perk.GetStrengthMultiplier());
        perk.disabled = PerkLimits.Reached(stats.movementSpeed, limit);
    }

    public override void ApplyRarity(Rarity rarity) => this.rarity = PerkLimits.Fit(rarity,
        stats.movementSpeed,
        stats.baseMovementSpeed * (1f + Calibration.Current.perks.maxMovementSpeedBonus),
        stats.baseMovementSpeed * Calibration.Current.perks.movementSpeed, strengthMultiplier);

    public override void DisableIfNeeded(Stats stats) => disabled = PerkLimits.Reached(
        stats.movementSpeed,
        stats.baseMovementSpeed * (1f + Calibration.Current.perks.maxMovementSpeedBonus));

    public override string GetNameWithRarity()
    {
        float limit = stats.baseMovementSpeed *
            (1f + Calibration.Current.perks.maxMovementSpeedBonus);
        float amount = Mathf.Min(Mathf.Max(0f, limit - stats.movementSpeed),
            stats.baseMovementSpeed * Calibration.Current.perks.movementSpeed *
            GetStrengthMultiplier());
        return FormatBonus(name, stats.baseMovementSpeed <= 0f
            ? 0f : amount / stats.baseMovementSpeed * 100f);
    }
}

public class CloseCallPerk : NormalPerk
{
    private readonly Stats stats;

    public CloseCallPerk(float weight, Stats stats) : base(
        "Dodges zap the attacker for X damage (grows with movement speed)", 0, weight,
        new Color32(75, 235, 255, 255), Apply, PerkSchool.Swift, true)
    {
        this.stats = stats;
    }

    public static void Apply(Stats stats, IPerk perk)
    {
        stats.closeCallRanks++;
        stats.closeCallStrengthMultiplier = perk.strengthMultiplier;
    }

    public override string GetNameWithRarity()
    {
        int nextRank = stats.closeCallRanks + 1;
        float damage = stats.movementSpeed * CloseCallEffects.DamageMultiplier(nextRank) *
            strengthMultiplier;
        return FormatBonus(name, damage);
    }
}

public class RerollPerk : NormalPerk
{
    public RerollPerk(float weight) : base(string.Empty, 0, weight,
        new Color32(255, 215, 70, 255), Apply, PerkSchool.Greed)
    {
    }

    public static void Apply(Stats stats, IPerk perk)
    {
        int gained = Amount(perk);
        stats.rerollsLeft += gained;
        RunTelemetryRecorder.Active?.RecordRerollsGained(gained);
    }

    public override string GetNameWithRarity()
    {
        int amount = Amount(this);
        return $"+{amount} reroll" + (amount == 1 ? string.Empty : "s");
    }

    private static int Amount(IPerk perk) =>
        Mathf.FloorToInt(Calibration.Current.perks.rerollsPerPick *
            perk.GetStrengthMultiplier() + .5f);
}

public class GemPopPerk : NormalPerk
{
    private readonly Stats stats;

    public GemPopPerk(float weight, Stats stats) : base(string.Empty, 0, weight,
        new Color32(255, 190, 55, 255), Apply, PerkSchool.Greed)
    {
        this.stats = stats;
    }

    public static void Apply(Stats stats, IPerk perk)
    {
        stats.gemPopDamage += Calibration.Current.perks.gemPopDamagePerPick *
            perk.GetStrengthMultiplier();
    }

    public override string GetNameWithRarity()
    {
        float strength = GetStrengthMultiplier();
        float damage = stats.gemPopDamage +
            Calibration.Current.perks.gemPopDamagePerPick * strength;
        return $"Gems pop when picked up: {damage:0.##} damage to nearby mobs";
    }
}

public class DoubleGemPerk : NormalPerk
{
    private readonly Stats stats;

    public DoubleGemPerk(float weight, Stats stats) : base("X% of gems are worth double",
        Mathf.RoundToInt(Calibration.Current.perks.doubleGemChancePerPick * 100f), weight,
        new Color32(255, 160, 45, 255), Apply,
        PerkSchool.Greed)
    {
        this.stats = stats;
    }

    public static void Apply(Stats stats, IPerk perk)
    {
        stats.doubleGemChance = PerkLimits.Add(stats.doubleGemChance,
            Calibration.Current.perks.maxDoubleGemChance,
            Calibration.Current.perks.doubleGemChancePerPick * perk.GetStrengthMultiplier());
        perk.disabled = PerkLimits.Reached(stats.doubleGemChance,
            Calibration.Current.perks.maxDoubleGemChance);
    }

    public override void ApplyRarity(Rarity rarity) => this.rarity = PerkLimits.Fit(rarity,
        stats.doubleGemChance, Calibration.Current.perks.maxDoubleGemChance,
        Calibration.Current.perks.doubleGemChancePerPick, strengthMultiplier);

    public override void DisableIfNeeded(Stats stats) => disabled = PerkLimits.Reached(
        stats.doubleGemChance, Calibration.Current.perks.maxDoubleGemChance);

    public override string GetNameWithRarity()
    {
        float amount = Mathf.Min(
            Mathf.Max(0f, Calibration.Current.perks.maxDoubleGemChance - stats.doubleGemChance),
            Calibration.Current.perks.doubleGemChancePerPick * GetStrengthMultiplier());
        return FormatBonus(name, amount * 100f);
    }
}

public class GemHealingPerk : NormalPerk
{
    private readonly Stats stats;

    public GemHealingPerk(float weight, Stats stats) : base(string.Empty, 0, weight,
        new Color32(92, 225, 125, 255), Apply, PerkSchool.Greed, true)
    {
        this.stats = stats;
    }

    public static void Apply(Stats stats, IPerk perk)
    {
        if (GreedEffects.HealingThreshold(stats.gemHealingRanks) <=
            Calibration.Current.perks.gemHealingMinimumThreshold)
        {
            perk.disabled = true;
            return;
        }
        stats.gemHealingRanks++;
        perk.disabled = GreedEffects.HealingThreshold(stats.gemHealingRanks) <=
            Calibration.Current.perks.gemHealingMinimumThreshold;
    }

    public override string GetNameWithRarity()
    {
        int threshold = GreedEffects.HealingThreshold(stats.gemHealingRanks + 1);
        return $"Every {threshold} gems picked up heal " +
            $"{Calibration.Current.perks.gemHealingMaxHpShare * 100f:0.#}% of max HP";
    }

    public override void DisableIfNeeded(Stats stats)
    {
        disabled = stats.gemHealingRanks > 0 &&
            GreedEffects.HealingThreshold(stats.gemHealingRanks) <=
            Calibration.Current.perks.gemHealingMinimumThreshold;
    }
}

public class FreezeChancePerk : NormalPerk
{
    private readonly Stats stats;

    public FreezeChancePerk(float weight, Stats stats) : base(
        $"X% chance to freeze mobs for {Calibration.Current.perks.freezeDuration:0.#} s on hit; " +
        "frozen mobs take double damage",
        Mathf.RoundToInt(Calibration.Current.perks.freezeChance * 100f), weight,
        new Color32(80, 220, 255, 255), Apply, PerkSchool.Control)
    {
        this.stats = stats;
    }

    public static void Apply(Stats stats, IPerk perk)
    {
        stats.freezeChance = PerkLimits.Add(stats.freezeChance,
            Calibration.Current.perks.maxFreezeChance,
            Calibration.Current.perks.freezeChance * perk.GetStrengthMultiplier());
        perk.disabled = PerkLimits.Reached(stats.freezeChance,
            Calibration.Current.perks.maxFreezeChance);
    }

    public override void ApplyRarity(Rarity rarity) => this.rarity = PerkLimits.Fit(rarity,
        stats.freezeChance, Calibration.Current.perks.maxFreezeChance,
        Calibration.Current.perks.freezeChance, strengthMultiplier);

    public override void DisableIfNeeded(Stats stats) => disabled = PerkLimits.Reached(
        stats.freezeChance, Calibration.Current.perks.maxFreezeChance);

    public override string GetNameWithRarity()
    {
        float amount = Mathf.Min(
            Mathf.Max(0f, Calibration.Current.perks.maxFreezeChance - stats.freezeChance),
            Calibration.Current.perks.freezeChance * GetStrengthMultiplier());
        return FormatBonus(name, amount * 100f);
    }
}

public class SlowAuraPerk : NormalPerk
{
    private readonly Stats stats;

    public SlowAuraPerk(float weight, Stats stats) : base("Mobs near you are intimidated: X% slower",
        Mathf.RoundToInt(Calibration.Current.perks.slowAuraPerPick * 100f), weight,
        PerkSchoolVisuals.SchoolColor(PerkSchool.Bulk), Apply, PerkSchool.Bulk)
    {
        this.stats = stats;
    }

    public static void Apply(Stats stats, IPerk perk)
    {
        stats.nearbyMobSlow = PerkLimits.Add(stats.nearbyMobSlow,
            Calibration.Current.perks.maxSlowAura,
            Calibration.Current.perks.slowAuraPerPick * perk.GetStrengthMultiplier());
        perk.disabled = PerkLimits.Reached(stats.nearbyMobSlow,
            Calibration.Current.perks.maxSlowAura);
        if (!stats.GetComponent<SlowAuraRuntime>())
            stats.gameObject.AddComponent<SlowAuraRuntime>();
    }

    public override void ApplyRarity(Rarity rarity) => this.rarity = PerkLimits.Fit(rarity,
        stats.nearbyMobSlow, Calibration.Current.perks.maxSlowAura,
        Calibration.Current.perks.slowAuraPerPick, strengthMultiplier);

    public override void DisableIfNeeded(Stats stats) => disabled = PerkLimits.Reached(
        stats.nearbyMobSlow, Calibration.Current.perks.maxSlowAura);

    public override string GetNameWithRarity()
    {
        float amount = Mathf.Min(
            Mathf.Max(0f, Calibration.Current.perks.maxSlowAura - stats.nearbyMobSlow),
            Calibration.Current.perks.slowAuraPerPick * GetStrengthMultiplier());
        return FormatBonus(name, amount * 100f);
    }
}

public class ShockwavePerk : NormalPerk
{
    public ShockwavePerk(float weight) : base(
        "Shockwave every X s: pushes nearby mobs away and hurts them more the more it catches",
        Mathf.RoundToInt(Calibration.Current.perks.shockwaveInterval), weight,
        new Color32(45, 235, 245, 255), Apply, PerkSchool.Control, true)
    {
    }

    public static void Apply(Stats stats, IPerk perk)
    {
        if (stats.shockwaveUnlocked) return;
        stats.shockwaveUnlocked = true;
        stats.shockwaveStrengthMultiplier = perk.strengthMultiplier;
        ShockwaveRuntime runtime = stats.GetComponent<ShockwaveRuntime>();
        if (!runtime) runtime = stats.gameObject.AddComponent<ShockwaveRuntime>();
        runtime.Initialize(stats.shockwaveStrengthMultiplier);
    }

    public override void DisableIfNeeded(Stats stats)
    {
        disabled = stats.shockwaveUnlocked;
    }
}
