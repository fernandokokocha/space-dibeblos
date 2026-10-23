using UnityEngine;
using System;

public enum Rarity
{
    Common,
    Rare,
    Epic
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

    const int rareMultiplier = 2;
    const int epicMultiplier = 3;

    public NormalPerk(string name, int baseBonus, float weight, Color color, Action<Stats, IPerk> callback)
    {
        this.picked = false;
        this.disabled = false;
        this.name = name;
        this.baseBonus = baseBonus;
        this.weight = weight;
        this.color = color;
        this.callback = callback;
    }
    public void ApplyRarity(Rarity rarity)
    {
        this.rarity = rarity;
    }
    public int GetRarityMultiplier()
    {
        if (rarity == Rarity.Epic) return epicMultiplier;
        if (rarity == Rarity.Rare) return rareMultiplier;
        return 1;
    }
    public string GetNameWithRarity()
    {
        int bonus = baseBonus * GetRarityMultiplier();
        return name.Replace("X", bonus.ToString());
    }
    public void DisableIfNeeded(Stats stats) { }
}

public class AttackSpeedPerk : NormalPerk
{
    public AttackSpeedPerk (float weight) : base("+X% attack speed", 4, weight, Color.green, Apply)
    {
    }
    public static void Apply(Stats stats, IPerk perk)
    {
        stats.attackSpeed += stats.baseAttackSpeed * 0.04f * perk.GetRarityMultiplier();
        stats.cooldown = 1 / stats.attackSpeed;
    }
}
public class DamagePerk : NormalPerk
{
    public DamagePerk(float weight) : base("+X% damage", 5, weight, Color.red, Apply)
    {
    }
    public static void Apply(Stats stats, IPerk perk)
    {
        stats.damage += stats.baseDamage * 0.05f * perk.GetRarityMultiplier();
    }
}
public class AttackRangePerk : NormalPerk
{
    public AttackRangePerk(float weight) : base("+X% attack range", 10, weight, Color.magenta, Apply)
    {
    }
    public static void Apply(Stats stats, IPerk perk)
    {
        stats.range += stats.baseRange * 0.1f * perk.GetRarityMultiplier();
    }
}
public class LifeStealPerk : NormalPerk
{
    public LifeStealPerk(float weight) : base("+X% life steal (effect)", 5, weight, Color.white, Apply)
    {
    }
    public static void Apply(Stats stats, IPerk perk)
    {
        stats.lifesteal += 0.05f * perk.GetRarityMultiplier();
    }
}
public class CritChancePerk : NormalPerk
{
    public CritChancePerk(float weight) : base("+X% crit chance (effect)", 5, weight, Color.cyan, Apply)
    {
    }
    public static void Apply(Stats stats, IPerk perk)
    {
        stats.critChance += 0.05f * perk.GetRarityMultiplier();
    }
}
public class CritMultiplierPerk : NormalPerk
{
    public CritMultiplierPerk(float weight) : base("+X% crit multiplier", 25, weight, new Color32(174, 138, 255, 255), Apply)
    {
    }
    public static void Apply(Stats stats, IPerk perk)
    {
        stats.critMultiplier += 0.25f * perk.GetRarityMultiplier();
    }
}
public class ProjectilesDamagePerk : NormalPerk
{
    public ProjectilesDamagePerk(float weight) : base("+X% secondary projectiles damage", 5, weight, new Color32(153, 247, 89, 255), Apply)
    {
    }
    public static void Apply(Stats stats, IPerk perk)
    {
        stats.projectileDamagePercent += 0.05f * perk.GetRarityMultiplier();
    }
}
public class ArmorPerk : NormalPerk
{
    public ArmorPerk(float weight) : base("+X armor", 2, weight, new Color32(74, 86, 96, 255), Apply)
    {
    }
    public static void Apply(Stats stats, IPerk perk)
    {
        stats.armor += 2 * perk.GetRarityMultiplier();
        stats.damageReduction = Rules.ArmorToDamageReduction(stats.armor);
    }
}
public class HPRegenPerk : NormalPerk
{
    public HPRegenPerk(float weight) : base("+X HP per minute", 1, weight, new Color32(255, 140, 170, 255), Apply)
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
    public Stats stats { get; set; }

    const int rareMultiplier = 2;
    const int epicMultiplier = 3;

    public ProjectilesPerk(float weight, Stats stats)
    {
        this.picked = false;
        this.disabled = false;
        this.name = "+X projectile";
        this.baseBonus = 1;
        this.weight = weight;
        this.color = Color.yellow;
        this.callback = Apply;
        this.stats = stats;
    }
    public void ApplyRarity(Rarity rarity)
    {
        int projectilesSpace = stats.maxProjectiles - stats.projectiles;

        Rarity appliedRarity = Rarity.Common;
        if (projectilesSpace >= 3 && rarity == Rarity.Epic) appliedRarity = Rarity.Epic;
        else if (projectilesSpace >= 2 && rarity != Rarity.Common) appliedRarity = Rarity.Rare;

        this.rarity = appliedRarity;
    }
    public int GetRarityMultiplier()
    {
        if (rarity == Rarity.Epic) return epicMultiplier;
        if (rarity == Rarity.Rare) return rareMultiplier;
        return 1;
    }
    public string GetNameWithRarity()
    {
        int bonus = baseBonus * GetRarityMultiplier();
        return name.Replace("X", bonus.ToString());
    }
    public void DisableIfNeeded(Stats stats)
    {
        if ((stats.maxProjectiles - stats.projectiles) < 1) disabled = true;
    }
    public static void Apply (Stats stats, IPerk perk)
    {
        int bonusProjectiles = perk.GetRarityMultiplier();
        stats.projectiles += bonusProjectiles;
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
    public Stats stats { get; set; }

    const int rareMultiplier = 2;
    const int epicMultiplier = 3;

    private const float maxDodge = 0.9f;

    public DodgePerk(float weight, Stats stats)
    {
        this.picked = false;
        this.disabled = false;
        this.name = "+X% dodge";
        this.baseBonus = 3;
        this.weight = weight;
        this.color = new Color32(42, 119, 196, 255);
        this.callback = Apply;
        this.stats = stats;
    }
    public void ApplyRarity(Rarity rarity)
    {
        float dodgeSpace = maxDodge - stats.dodge;

        Rarity appliedRarity = Rarity.Common;
        if (dodgeSpace >= 0.09 && rarity == Rarity.Epic) appliedRarity = Rarity.Epic;
        else if (dodgeSpace >= 0.06 && rarity != Rarity.Common) appliedRarity = Rarity.Rare;

        this.rarity = appliedRarity;
    }
    public int GetRarityMultiplier()
    {
        if (rarity == Rarity.Epic) return epicMultiplier;
        if (rarity == Rarity.Rare) return rareMultiplier;
        return 1;
    }
    public string GetNameWithRarity()
    {
        int bonus = baseBonus * GetRarityMultiplier();
        return name.Replace("X", bonus.ToString());
    }
    public void DisableIfNeeded(Stats stats)
    {
        if ((maxDodge - stats.dodge) <= 0.03f) disabled = true;
    }
    public static void Apply(Stats stats, IPerk perk)
    {
        stats.dodge += 0.03f * perk.GetRarityMultiplier();
    }
}
