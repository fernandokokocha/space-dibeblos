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
    Rarity rarity { get; set; }
    public void RollRarity(int luck);
    public int GetRarityMultiplier();
    public string GetNameWithRarity();
    public bool ShouldShow(Stats stats);
}
public class NormalPerk : IPerk
{
    public string name { get; set; }
    public int baseBonus { get; set; }
    public float weight { get; set; }
    public Color color { get; set; }
    public Action<Stats, IPerk> callback { get; set; }
    public bool picked { get; set; }
    public Rarity rarity { get; set; }

    const int rareMultiplier = 2;
    const int epicMultiplier = 3;

    public NormalPerk(string name, int baseBonus, float weight, Color color, Action<Stats, IPerk> callback)
    {
        this.picked = false;
        this.name = name;
        this.baseBonus = baseBonus;
        this.weight = weight;
        this.color = color;
        this.callback = callback;
    }
    public void RollRarity(int luck)
    {
        float r = UnityEngine.Random.Range(0f, 21f);
        float luckToR = luck / 5f;
        r += luckToR;

        if (r > 19f) rarity = Rarity.Epic;
        else if (r > 15f) rarity = Rarity.Rare;
        else rarity = Rarity.Common;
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
    public bool ShouldShow(Stats stats)
    {
        return true;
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
    public Rarity rarity { get; set; }
    public Stats stats { get; set; }

    const int rareMultiplier = 2;
    const int epicMultiplier = 3;

    public ProjectilesPerk(string name, int baseBonus, float weight, Color color, Action<Stats, IPerk> callback, Stats stats)
    {
        this.picked = false;
        this.name = name;
        this.baseBonus = baseBonus;
        this.weight = weight;
        this.color = color;
        this.callback = callback;
        this.stats = stats;
    }
    public void RollRarity(int luck)
    {
        float r = UnityEngine.Random.Range(0f, 21f);
        float luckToR = luck / 5f;
        r += luckToR;

        int projectilesSpace = stats.maxProjectiles - stats.projectiles;

        if (projectilesSpace >= 3 && r > 19f) rarity = Rarity.Epic;
        else if (projectilesSpace >= 2 && r > 15f) rarity = Rarity.Rare;
        else rarity = Rarity.Common;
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
    public bool ShouldShow(Stats stats)
    {
        return (stats.maxProjectiles - stats.projectiles) > 0;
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
    public Rarity rarity { get; set; }
    public Stats stats { get; set; }

    const int rareMultiplier = 2;
    const int epicMultiplier = 3;

    private const float maxDodge = 0.9f;

    public DodgePerk(string name, int baseBonus, float weight, Color color, Action<Stats, IPerk> callback, Stats stats)
    {
        this.picked = false;
        this.name = name;
        this.baseBonus = baseBonus;
        this.weight = weight;
        this.color = color;
        this.callback = callback;
        this.stats = stats;
    }
    public void RollRarity(int luck)
    {
        float r = UnityEngine.Random.Range(0f, 21f);
        float luckToR = luck / 5f;
        r += luckToR;

        float dodgeSpace = maxDodge - stats.dodge;

        if (dodgeSpace >= 0.09 && r > 19f) rarity = Rarity.Epic;
        else if (dodgeSpace >= 0.06 && r > 15f) rarity = Rarity.Rare;
        else rarity = Rarity.Common;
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
    public bool ShouldShow(Stats stats)
    {
        return (maxDodge - stats.dodge) >= 0.03f;
    }
}