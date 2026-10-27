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
    Slippery,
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
    public void ApplyRarity(Rarity rarity);
    public int GetRarityMultiplier();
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
    public virtual string GetNameWithRarity()
    {
        int bonus = baseBonus * GetRarityMultiplier();
        return FormatBonus(name, bonus);
    }
    public static string FormatBonus(string template, int bonus)
    {
        int placeholder = template.IndexOf('X');
        if (placeholder < 0) return template;
        return template.Substring(0, placeholder) + bonus + template.Substring(placeholder + 1);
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
        stats.attackSpeed += stats.baseAttackSpeed * Calibration.Current.perks.attackSpeed * perk.GetRarityMultiplier();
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
        stats.damage += stats.baseDamage * Calibration.Current.perks.damage * perk.GetRarityMultiplier();
    }
}
public class AttackRangePerk : NormalPerk
{
    public AttackRangePerk(float weight) : base("+X% attack range", Mathf.RoundToInt(Calibration.Current.perks.range * 100), weight, Color.magenta, Apply, PerkSchool.Control)
    {
    }
    public static void Apply(Stats stats, IPerk perk)
    {
        stats.range += stats.baseRange * Calibration.Current.perks.range * perk.GetRarityMultiplier();
    }
}
public class LifeStealPerk : NormalPerk
{
    public LifeStealPerk(float weight) : base("+X% life steal (effect)", Mathf.RoundToInt(Calibration.Current.perks.lifesteal * 100), weight, Color.white, Apply, PerkSchool.Toughness)
    {
    }
    public static void Apply(Stats stats, IPerk perk)
    {
        stats.lifesteal += Calibration.Current.perks.lifesteal * perk.GetRarityMultiplier();
    }
}
public class CritChancePerk : NormalPerk
{
    public CritChancePerk(float weight) : base("+X% crit chance (effect)", Mathf.RoundToInt(Calibration.Current.perks.critChance * 100), weight, Color.cyan, Apply, PerkSchool.Precision)
    {
    }
    public static void Apply(Stats stats, IPerk perk)
    {
        stats.critChance += Calibration.Current.perks.critChance * perk.GetRarityMultiplier();
    }
}
public class CritMultiplierPerk : NormalPerk
{
    public CritMultiplierPerk(float weight) : base("+X% crit multiplier", Mathf.RoundToInt(Calibration.Current.perks.critMultiplier * 100), weight, new Color32(174, 138, 255, 255), Apply, PerkSchool.Precision)
    {
    }
    public static void Apply(Stats stats, IPerk perk)
    {
        stats.critMultiplier += Calibration.Current.perks.critMultiplier * perk.GetRarityMultiplier();
    }
}
public class CritKnockbackPerk : NormalPerk
{
    public CritKnockbackPerk(float weight) : base("Crits knock mobs back X units",
        Mathf.RoundToInt(Calibration.Current.perks.critKnockbackPerPick), weight,
        new Color32(77, 205, 220, 255), Apply, PerkSchool.Precision)
    {
    }

    public static void Apply(Stats stats, IPerk perk)
    {
        stats.critKnockback += Calibration.Current.perks.critKnockbackPerPick *
            perk.GetRarityMultiplier();
    }
}
public class CritKillPopPerk : NormalPerk
{
    public CritKillPopPerk(float weight) : base(
        $"Once per run, a crit kill pops for {Mathf.RoundToInt(Calibration.Current.perks.critPopDamageFraction * 100f)}% damage",
        0, weight, new Color32(255, 125, 215, 255), Apply, PerkSchool.Precision, true)
    {
    }

    public static void Apply(Stats stats, IPerk perk)
    {
        if (stats.critKillPopUnlocked) return;
        stats.critKillPopUnlocked = true;
        stats.critKillPopAvailable = true;
    }

    public override void DisableIfNeeded(Stats stats)
    {
        disabled = stats.critKillPopUnlocked;
    }
}
public class ArmorPerk : NormalPerk
{
    public ArmorPerk(float weight) : base("+X armor", Mathf.RoundToInt(Calibration.Current.perks.armor), weight, new Color32(74, 86, 96, 255), Apply, PerkSchool.Toughness)
    {
    }
    public static void Apply(Stats stats, IPerk perk)
    {
        stats.armor += Mathf.RoundToInt(Calibration.Current.perks.armor) * perk.GetRarityMultiplier();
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
        stats.hpRegenPerMinute += perk.baseBonus * perk.GetRarityMultiplier();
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
    public string GetNameWithRarity()
    {
        int bonus = baseBonus * GetRarityMultiplier();
        return NormalPerk.FormatBonus(name, bonus);
    }
    public void DisableIfNeeded(Stats stats)
    {
        if ((stats.maxProjectiles - stats.projectiles) < 1) disabled = true;
    }
    public static void Apply (Stats stats, IPerk perk)
    {
        int bonusProjectiles = perk.baseBonus * perk.GetRarityMultiplier();
        stats.projectiles += bonusProjectiles;
    }
}

public class MaxHpPerk : NormalPerk
{
    public MaxHpPerk(float weight) : base("+X max HP", Mathf.RoundToInt(Calibration.Current.perks.maxHp),
        weight, new Color32(255, 140, 170, 255), Apply, PerkSchool.Toughness, true)
    {
    }

    public static void Apply(Stats stats, IPerk perk)
    {
        int bonus = perk.baseBonus * perk.GetRarityMultiplier();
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
        this.school = PerkSchool.Slippery;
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
    public string GetNameWithRarity()
    {
        int bonus = baseBonus * GetRarityMultiplier();
        return NormalPerk.FormatBonus(name, bonus);
    }
    public void DisableIfNeeded(Stats stats)
    {
        if ((maxDodge - stats.dodge) <= Calibration.Current.perks.dodge) disabled = true;
    }
    public static void Apply(Stats stats, IPerk perk)
    {
        stats.dodge += Calibration.Current.perks.dodge * perk.GetRarityMultiplier();
    }
}

public class MovementSpeedPerk : NormalPerk
{
    public MovementSpeedPerk(float weight) : base("+X% movement speed",
        Mathf.RoundToInt(Calibration.Current.perks.movementSpeed * 100), weight,
        new Color32(66, 190, 255, 255), Apply, PerkSchool.Slippery)
    {
    }

    public static void Apply(Stats stats, IPerk perk)
    {
        stats.movementSpeed += stats.baseMovementSpeed * Calibration.Current.perks.movementSpeed *
            perk.GetRarityMultiplier();
    }
}

public class CloseCallPerk : NormalPerk
{
    private readonly Stats stats;

    public CloseCallPerk(float weight, Stats stats) : base(
        $"Dodges zap the attacker for X× shot damage",
        Mathf.RoundToInt(Calibration.Current.perks.closeCallBaseMultiplier), weight,
        new Color32(75, 235, 255, 255), Apply, PerkSchool.Slippery, true)
    {
        this.stats = stats;
    }

    public static void Apply(Stats stats, IPerk perk)
    {
        stats.closeCallRanks++;
    }

    public override string GetNameWithRarity()
    {
        int nextRank = stats.closeCallRanks + 1;
        float multiplier = CloseCallEffects.DamageMultiplier(nextRank);
        return $"Dodges zap the attacker for {multiplier:0.#}× shot damage";
    }
}

public class DashPerk : NormalPerk
{
    private readonly Stats stats;

    public DashPerk(float weight, Stats stats) : base("Dash X units on Space", 0, weight,
        new Color32(35, 225, 205, 255), Apply, PerkSchool.Slippery)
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
        stats.xpGain += Calibration.Current.perks.xpGain * perk.GetRarityMultiplier();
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
        stats.pullGemsRange += Calibration.Current.perks.pullRange * perk.GetRarityMultiplier();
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
        stats.luck += Calibration.Current.perks.luck * perk.GetRarityMultiplier();
    }
}

public class GreedCurrencyPerk : NormalPerk
{
    public GreedCurrencyPerk(float weight) : base(
        $"Upgrade gems are {Mathf.RoundToInt((Calibration.Current.perks.greedCurrencyDropChanceMultiplier - 1f) * 100f)}% more likely to drop",
        0, weight, new Color32(255, 205, 55, 255), Apply, PerkSchool.Greed, true)
    {
    }

    public static void Apply(Stats stats, IPerk perk)
    {
        if (stats.greedCurrencyUnlocked) return;
        stats.greedCurrencyUnlocked = true;
        stats.currencyDropChanceMultiplier *=
            Calibration.Current.perks.greedCurrencyDropChanceMultiplier;
        stats.currencyCapBonus += Calibration.Current.perks.greedCurrencyCapBonus;
        RunTelemetryRecorder.Active?.SetCurrencyCap(
            Calibration.Current.currency.perRunCap + stats.currencyCapBonus);
    }

    public override void DisableIfNeeded(Stats stats)
    {
        disabled = stats.greedCurrencyUnlocked;
    }
}

public class BigMobDamagePerk : NormalPerk
{
    public BigMobDamagePerk(float weight) : base("+X% damage to Brutes, Chargers and boss",
        Mathf.RoundToInt(Calibration.Current.perks.bigMobDamage * 100), weight,
        new Color32(235, 75, 50, 255), Apply, PerkSchool.Firepower)
    {
    }

    public static void Apply(Stats stats, IPerk perk)
    {
        stats.bigMobDamage += Calibration.Current.perks.bigMobDamage * perk.GetRarityMultiplier();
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
            Calibration.Current.perks.freezeChance * perk.GetRarityMultiplier());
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
            Calibration.Current.perks.slowAuraPerPick * perk.GetRarityMultiplier());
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
        ShockwaveRuntime runtime = stats.GetComponent<ShockwaveRuntime>();
        if (!runtime) runtime = stats.gameObject.AddComponent<ShockwaveRuntime>();
        runtime.Initialize();
    }

    public override void DisableIfNeeded(Stats stats)
    {
        disabled = stats.shockwaveUnlocked;
    }
}
