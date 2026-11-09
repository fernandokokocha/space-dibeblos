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

    public static string NextDescription(string hero, int nextLevel)
    {
        float value = PerkValue(hero, nextLevel);
        string number = value.ToString("0.##", CultureInfo.InvariantCulture);
        switch (hero)
        {
            case "Dibeblos": return $"Level {nextLevel}: up to {number}× fire rate while standing still";
            case "Druid": return $"Level {nextLevel}: a sheep every {number} s";
            case "Welder": return $"Level {nextLevel}: shield returns after {number} s";
            case "Virus": return $"Level {nextLevel}: dash recharges in {number} s";
            case "Developer": return $"Level {nextLevel}: duck's mob takes +{value * 100f:0}% damage";
            case "Politician": return $"Level {nextLevel}: switched for {number} s";
            default: return $"Level {nextLevel}";
        }
    }
}
