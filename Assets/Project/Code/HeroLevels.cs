using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;

[Serializable]
public sealed class ThingLevel
{
    public string kind;
    public string name;
    public int level;
}

public static class HeroLevels
{
    public const string Kind = "hero";

    public static int CostForLevel(int level)
    {
        LevelCalibration values = Calibration.Current.levels;
        int index = level - values.minimum;
        return index >= 0 && index < values.costs.Length ? values.costs[index] : 0;
    }

    public static float PerkValue(string hero, int level)
    {
        HeroCalibration values = Calibration.Current.Hero(hero);
        float start;
        float end;
        switch (hero)
        {
            case "Dibeblos": start = values.standingStillMaxAttackSpeedMultiplier; end = values.standingStillMaxAttackSpeedMultiplierAtLevel5; break;
            case "Druid": start = values.polymorphInterval; end = values.polymorphIntervalAtLevel5; break;
            case "Welder": start = values.shieldRechargeSeconds; end = values.shieldRechargeSecondsAtLevel5; break;
            case "Virus": start = Calibration.Current.dash.recharge; end = values.dashRechargeAtLevel5; break;
            case "Developer": start = values.duckDamageBonus; end = values.duckDamageBonusAtLevel5; break;
            case "Politician": start = values.switchDuration; end = values.switchDurationAtLevel5; break;
            default: return 0f;
        }
        float t = Mathf.InverseLerp(Calibration.Current.levels.minimum, Calibration.Current.levels.maximum,
            Mathf.Clamp(level, Calibration.Current.levels.minimum, Calibration.Current.levels.maximum));
        return Mathf.Lerp(start, end, t);
    }

    public static float HomeStatBonus(string hero, int level)
    {
        int gainedLevels = Mathf.Max(0, Mathf.Clamp(level,
            Calibration.Current.levels.minimum, Calibration.Current.levels.maximum) - 1);
        HeroLevelStatCalibration values = Calibration.Current.heroLevelStats;
        switch (hero)
        {
            case "Dibeblos": return gainedLevels * values.Dibeblos;
            case "Druid": return gainedLevels * values.Druid;
            case "Welder": return gainedLevels * values.Welder;
            case "Virus": return gainedLevels * values.Virus;
            case "Developer": return gainedLevels * values.Developer;
            case "Politician": return gainedLevels * values.Politician;
            default: return 0f;
        }
    }

    public static void ApplyHomeStat(Stats stats, string hero, int level)
    {
        if (!stats) return;
        float bonus = HomeStatBonus(hero, level);
        switch (hero)
        {
            case "Dibeblos": stats.damage += stats.baseDamage * bonus; break;
            case "Druid": stats.area += bonus; break;
            case "Welder": stats.baseHP += bonus; break;
            case "Virus": stats.dodge += bonus; break;
            case "Developer": stats.critChance += bonus; break;
            case "Politician": stats.doubleGemChance += bonus; break;
        }
    }

    public static string NextDescription(string hero, int nextLevel)
    {
        float value = PerkValue(hero, nextLevel);
        string number = value.ToString("0.##", CultureInfo.InvariantCulture);
        string perk;
        switch (hero)
        {
            case "Dibeblos": perk = $"up to {number}× fire rate while standing still"; break;
            case "Druid": perk = $"a sheep every {number} s"; break;
            case "Welder": perk = $"shield returns after {number} s"; break;
            case "Virus": perk = $"dash recharges in {number} s"; break;
            case "Developer": perk = $"duck's mob takes +{value * 100f:0}% damage"; break;
            case "Politician": perk = $"switched for {number} s"; break;
            default: return $"Level {nextLevel}";
        }
        return nextLevel <= Calibration.Current.levels.minimum
            ? $"Level {nextLevel}: {perk}"
            : $"Level {nextLevel}: {StatPerLevelDescription(hero)} · {perk}";
    }

    private static string StatPerLevelDescription(string hero)
    {
        switch (hero)
        {
            case "Dibeblos": return "+5% damage";
            case "Druid": return "+10% area";
            case "Welder": return "+0.5 max HP";
            case "Virus": return "+3% dodge";
            case "Developer": return "+3% crit chance";
            case "Politician": return "+3% double gems";
            default: return string.Empty;
        }
    }
}
