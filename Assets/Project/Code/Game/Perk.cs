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
    Toughness,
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
    public void ApplyRarity(Rarity rarity)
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

public class AttackSpeedPerk : NormalPerk
{
    public AttackSpeedPerk (float weight) : base("+X% attack speed", Mathf.RoundToInt(Calibration.Current.perks.attackSpeed * 100), weight, Color.green, Apply, PerkSchool.Firepower)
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
public class LeftoverDamagePerk : NormalPerk
{
    private readonly Stats stats;

    public LeftoverDamagePerk(float weight, Stats stats) : base(string.Empty, 0, weight,
        new Color32(255, 104, 48, 255), Apply, PerkSchool.Firepower)
    {
        this.stats = stats;
    }

    public static void Apply(Stats stats, IPerk perk)
    {
        stats.leftoverDamageShare += Calibration.Current.perks.leftoverDamageSharePerPick *
            perk.GetStrengthMultiplier();
    }

    public override string GetNameWithRarity()
    {
        float share = stats.leftoverDamageShare +
            Calibration.Current.perks.leftoverDamageSharePerPick * GetStrengthMultiplier();
        return $"Damage left over from a kill jumps to the nearest mob ({Mathf.RoundToInt(share * 100f)}%)";
    }
}
public class AttackRangePerk : NormalPerk
{
    public AttackRangePerk(float weight) : base("+X% attack range", Mathf.RoundToInt(Calibration.Current.perks.range * 100), weight, Color.magenta, Apply, PerkSchool.Control)
    {
    }
    public static void Apply(Stats stats, IPerk perk)
    {
        stats.range += stats.baseRange * Calibration.Current.perks.range * perk.GetStrengthMultiplier();
    }
}
public class CritChancePerk : NormalPerk
{
    public CritChancePerk(float weight) : base("+X% crit chance (effect)", Mathf.RoundToInt(Calibration.Current.perks.critChance * 100), weight, Color.cyan, Apply, PerkSchool.Precision)
    {
    }
    public static void Apply(Stats stats, IPerk perk)
    {
        stats.critChance += Calibration.Current.perks.critChance * perk.GetStrengthMultiplier();
    }
}
public class CritMultiplierPerk : NormalPerk
{
    public CritMultiplierPerk(float weight) : base("+X% crit multiplier", Mathf.RoundToInt(Calibration.Current.perks.critMultiplier * 100), weight, new Color32(174, 138, 255, 255), Apply, PerkSchool.Precision)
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
        stats.critKillPopRadius += Calibration.Current.perks.critPopRadius *
            perk.GetStrengthMultiplier();
    }

    public override string GetNameWithRarity()
    {
        float radius = stats.critKillPopRadius + Calibration.Current.perks.critPopRadius *
            GetStrengthMultiplier();
        return $"Crit kills pop in a {radius:0.#}-unit radius";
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
    public ArmorPerk(float weight) : base("+X armor", Mathf.RoundToInt(Calibration.Current.perks.armor), weight, new Color32(74, 86, 96, 255), Apply, PerkSchool.Toughness)
    {
    }
    public static void Apply(Stats stats, IPerk perk)
    {
        stats.armor += Mathf.RoundToInt(Calibration.Current.perks.armor * perk.GetStrengthMultiplier());
        stats.damageReduction = Rules.ArmorToDamageReduction(stats.armor);
    }
}
public class HPRegenPerk : NormalPerk
{
    public HPRegenPerk(float weight) : base("+X HP per minute", Mathf.RoundToInt(Calibration.Current.perks.hpRegen), weight, new Color32(255, 140, 170, 255), Apply, PerkSchool.Toughness)
    {
    }
    public static void Apply(Stats stats, IPerk perk)
    {
        stats.hpRegenPerMinute += perk.baseBonus * perk.GetStrengthMultiplier();
    }
}
public class ToughnessBurnPerk : NormalPerk
{
    public ToughnessBurnPerk(float weight) : base(
        "Every hit you take burns the mobs around you", 0, weight,
        new Color32(255, 132, 45, 255), Apply, PerkSchool.Toughness, true)
    {
    }

    public static void Apply(Stats stats, IPerk perk)
    {
        if (stats.toughnessBurnUnlocked) return;
        stats.toughnessBurnUnlocked = true;
        stats.toughnessBurnStrengthMultiplier = perk.strengthMultiplier;
        perk.disabled = true;
        ToughnessEffects runtime = stats.GetComponent<ToughnessEffects>();
        if (!runtime) runtime = stats.gameObject.AddComponent<ToughnessEffects>();
        runtime.Initialize(stats);
    }

    public override void DisableIfNeeded(Stats stats)
    {
        disabled = stats.toughnessBurnUnlocked;
    }
}
public class ProjectilesPerk : IPerk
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
    public Stats stats { get; set; }

    public ProjectilesPerk(float weight, Stats stats)
    {
        this.picked = false;
        this.disabled = false;
        this.name = "+X projectile";
        this.baseBonus = Mathf.RoundToInt(Calibration.Current.perks.projectiles);
        this.weight = weight;
        this.color = Color.yellow;
        this.callback = Apply;
        this.stats = stats;
        this.school = PerkSchool.Firepower;
        this.isSpecial = true;
    }
    public void ApplyRarity(Rarity rarity)
    {
        int projectilesSpace = stats.maxProjectiles - stats.projectiles;

        Rarity appliedRarity = Rarity.Common;
        if (projectilesSpace >= baseBonus * Calibration.Current.rarity.epicMultiplier && rarity == Rarity.Epic)
            appliedRarity = Rarity.Epic;
        else if (projectilesSpace >= baseBonus * Calibration.Current.rarity.rareMultiplier && rarity != Rarity.Common)
            appliedRarity = Rarity.Rare;

        this.rarity = appliedRarity;
    }
    public int GetRarityMultiplier()
    {
        if (rarity == Rarity.Epic) return Calibration.Current.rarity.epicMultiplier;
        if (rarity == Rarity.Rare) return Calibration.Current.rarity.rareMultiplier;
        return 1;
    }
    public float GetStrengthMultiplier() => GetRarityMultiplier() * strengthMultiplier;
    public string GetNameWithRarity()
    {
        int bonus = Mathf.Min(stats.maxProjectiles - stats.projectiles,
            Mathf.RoundToInt(baseBonus * GetStrengthMultiplier()));
        return NormalPerk.FormatBonus(name, bonus);
    }
    public void DisableIfNeeded(Stats stats)
    {
        if ((stats.maxProjectiles - stats.projectiles) < 1) disabled = true;
    }
    public static void Apply (Stats stats, IPerk perk)
    {
        int bonusProjectiles = Mathf.Min(stats.maxProjectiles - stats.projectiles,
            Mathf.RoundToInt(perk.baseBonus * perk.GetStrengthMultiplier()));
        stats.projectiles += bonusProjectiles;
    }
}

public class MaxHpPerk : NormalPerk
{
    public MaxHpPerk(float weight) : base("+X max HP", Mathf.RoundToInt(Calibration.Current.perks.maxHp),
        weight, new Color32(255, 140, 170, 255), Apply, PerkSchool.Toughness)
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

public class DodgePerk : IPerk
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
    public Stats stats { get; set; }

    private static float maxDodge => Calibration.Current.perks.maxDodge;

    public DodgePerk(float weight, Stats stats)
    {
        this.picked = false;
        this.disabled = false;
        this.name = "+X% dodge";
        this.baseBonus = Mathf.RoundToInt(Calibration.Current.perks.dodge * 100);
        this.weight = weight;
        this.color = new Color32(42, 119, 196, 255);
        this.callback = Apply;
        this.stats = stats;
        this.school = PerkSchool.Swift;
        this.isSpecial = false;
    }
    public void ApplyRarity(Rarity rarity)
    {
        float dodgeSpace = maxDodge - stats.dodge;

        Rarity appliedRarity = Rarity.Common;
        if (dodgeSpace >= Calibration.Current.perks.dodge * Calibration.Current.rarity.epicMultiplier && rarity == Rarity.Epic)
            appliedRarity = Rarity.Epic;
        else if (dodgeSpace >= Calibration.Current.perks.dodge * Calibration.Current.rarity.rareMultiplier && rarity != Rarity.Common)
            appliedRarity = Rarity.Rare;

        this.rarity = appliedRarity;
    }
    public int GetRarityMultiplier()
    {
        if (rarity == Rarity.Epic) return Calibration.Current.rarity.epicMultiplier;
        if (rarity == Rarity.Rare) return Calibration.Current.rarity.rareMultiplier;
        return 1;
    }
    public float GetStrengthMultiplier() => GetRarityMultiplier() * strengthMultiplier;
    public string GetNameWithRarity()
    {
        float bonus = baseBonus * GetStrengthMultiplier();
        return NormalPerk.FormatBonus(name, bonus);
    }
    public void DisableIfNeeded(Stats stats)
    {
        if ((maxDodge - stats.dodge) <= Calibration.Current.perks.dodge) disabled = true;
    }
    public static void Apply(Stats stats, IPerk perk)
    {
        stats.dodge = Mathf.Min(maxDodge,
            stats.dodge + Calibration.Current.perks.dodge * perk.GetStrengthMultiplier());
    }
}

public class MovementSpeedPerk : NormalPerk
{
    public MovementSpeedPerk(float weight) : base("+X% movement speed",
        Mathf.RoundToInt(Calibration.Current.perks.movementSpeed * 100), weight,
        new Color32(66, 190, 255, 255), Apply, PerkSchool.Swift)
    {
    }

    public static void Apply(Stats stats, IPerk perk)
    {
        stats.movementSpeed += stats.baseMovementSpeed * Calibration.Current.perks.movementSpeed *
            perk.GetStrengthMultiplier();
    }
}

public class SwiftCopyPerk : NormalPerk
{
    private readonly Stats stats;

    public SwiftCopyPerk(float weight, Stats stats) : base(string.Empty, 0, weight,
        new Color32(125, 225, 255, 255), Apply, PerkSchool.Swift)
    {
        this.stats = stats;
    }

    public static void Apply(Stats stats, IPerk perk)
    {
        stats.swiftCopyRanks += perk.GetRarityMultiplier();
        stats.swiftCopyDuration = DurationForRanks(stats.swiftCopyRanks) * perk.strengthMultiplier;
        SwiftCopyRuntime runtime = stats.GetComponent<SwiftCopyRuntime>();
        if (!runtime) runtime = stats.gameObject.AddComponent<SwiftCopyRuntime>();
        runtime.Initialize(stats);
    }

    public override string GetNameWithRarity()
    {
        int ranksAfterPick = stats.swiftCopyRanks + GetRarityMultiplier();
        return $"A dodge leaves a copy of you that mobs chase for {DurationForRanks(ranksAfterPick) * strengthMultiplier:0.#} s";
    }

    public static float DurationForRanks(int ranks)
    {
        if (ranks <= 0) return 0f;
        return Calibration.Current.perks.swiftCopyBaseDuration +
            (ranks - 1) * Calibration.Current.perks.swiftCopyDurationPerPick;
    }
}

public class CloseCallPerk : NormalPerk
{
    private readonly Stats stats;

    public CloseCallPerk(float weight, Stats stats) : base(
        $"Dodges zap the attacker for X× shot damage",
        Mathf.RoundToInt(Calibration.Current.perks.closeCallBaseMultiplier), weight,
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
        float multiplier = CloseCallEffects.DamageMultiplier(nextRank) * strengthMultiplier;
        return $"Dodges zap the attacker for {multiplier:0.#}× shot damage";
    }
}

public class DashPerk : NormalPerk
{
    private readonly Stats stats;

    public DashPerk(float weight, Stats stats) : base("Dash X units on Space", 0, weight,
        new Color32(35, 225, 205, 255), Apply, PerkSchool.Swift)
    {
        this.stats = stats;
    }

    public override string GetNameWithRarity()
    {
        int ranks = GetRarityMultiplier();
        if (!stats.dashUnlocked)
        {
            float recharge = Calibration.Current.dash.recharge *
                Mathf.Pow(1f - Calibration.Current.dash.rechargeReduction, ranks - 1);
            return $"Dash {Calibration.Current.dash.distance:0.#} units on Space ({recharge:0.##} s recharge)";
        }
        float reduction = 1f - Mathf.Pow(1f - Calibration.Current.dash.rechargeReduction, ranks);
        int percent = Mathf.RoundToInt(reduction * 100f);
        return $"Dash recharge -{percent}%";
    }

    public static void Apply(Stats stats, IPerk perk)
    {
        stats.dashRanks += perk.GetRarityMultiplier();
        stats.dashUnlocked = true;
        stats.dashDistance = Calibration.Current.dash.distance;
        stats.dashRecharge = Calibration.Current.dash.recharge *
            Mathf.Pow(1f - Calibration.Current.dash.rechargeReduction, stats.dashRanks - 1);
    }
}

public class XpGainPerk : NormalPerk
{
    public XpGainPerk(float weight) : base("+X% XP gain",
        Mathf.RoundToInt(Calibration.Current.perks.xpGain * 100), weight,
        new Color32(255, 215, 70, 255), Apply, PerkSchool.Greed)
    {
    }

    public static void Apply(Stats stats, IPerk perk)
    {
        stats.xpGain += Calibration.Current.perks.xpGain * perk.GetStrengthMultiplier();
    }
}

public class PullRangePerk : NormalPerk
{
    public PullRangePerk(float weight) : base("+X gem pull range",
        Mathf.RoundToInt(Calibration.Current.perks.pullRange), weight,
        new Color32(255, 190, 55, 255), Apply, PerkSchool.Greed)
    {
    }

    public static void Apply(Stats stats, IPerk perk)
    {
        stats.pullGemsRange += Calibration.Current.perks.pullRange * perk.GetStrengthMultiplier();
        PlayerMovement movement = stats.GetComponent<PlayerMovement>();
        if (movement) movement.RescalePullGems();
    }
}

public class LuckPerk : NormalPerk
{
    public LuckPerk(float weight) : base("+X luck",
        Calibration.Current.perks.luck, weight, new Color32(255, 160, 45, 255), Apply,
        PerkSchool.Greed)
    {
    }

    public static void Apply(Stats stats, IPerk perk)
    {
        stats.luck += Mathf.RoundToInt(Calibration.Current.perks.luck * perk.GetStrengthMultiplier());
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
        return $"Every {threshold} gems picked up heal {Calibration.Current.perks.gemHealingAmount:0.#} HP";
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
    public FreezeChancePerk(float weight) : base(
        $"X% chance to freeze mobs for {Calibration.Current.perks.freezeDuration:0.#} s on hit",
        Mathf.RoundToInt(Calibration.Current.perks.freezeChance * 100f), weight,
        new Color32(80, 220, 255, 255), Apply, PerkSchool.Control)
    {
    }

    public static void Apply(Stats stats, IPerk perk)
    {
        stats.freezeChance = Mathf.Clamp01(stats.freezeChance +
            Calibration.Current.perks.freezeChance * perk.GetStrengthMultiplier());
    }
}

public class SlowAuraPerk : NormalPerk
{
    public SlowAuraPerk(float weight) : base("Nearby mobs move X% slower",
        Mathf.RoundToInt(Calibration.Current.perks.slowAuraPerPick * 100f), weight,
        new Color32(75, 175, 235, 255), Apply, PerkSchool.Control)
    {
    }

    public static void Apply(Stats stats, IPerk perk)
    {
        stats.nearbyMobSlow = Mathf.Clamp01(stats.nearbyMobSlow +
            Calibration.Current.perks.slowAuraPerPick * perk.GetStrengthMultiplier());
        if (!stats.GetComponent<SlowAuraRuntime>())
            stats.gameObject.AddComponent<SlowAuraRuntime>();
    }
}

public class ShockwavePerk : NormalPerk
{
    public ShockwavePerk(float weight) : base("Shockwave pushes nearby mobs away every X s",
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
