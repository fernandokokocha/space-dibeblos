using UnityEngine;

public static class WeaponLevels
{
    public const string Kind = "weapon";

    public static float DamageMultiplier(string weapon, int level)
    {
        LevelCalibration values = Calibration.Current.levels;
        return Mathf.Lerp(values.weaponDamageMultiplierAtLevel1,
            values.weaponDamageMultiplierAtLevel5, LevelProgress(level));
    }

    public static int ProjectileCount(string weapon, int level)
    {
        int clamped = Mathf.Clamp(level, Calibration.Current.levels.minimum,
            Calibration.Current.levels.maximum);
        int count = Calibration.Current.player.projectiles;
        foreach (int projectileLevel in Calibration.Current.levels.weaponProjectileLevels)
            if (clamped >= projectileLevel) count++;
        return count;
    }

    public static float TraitValue(string weapon, int level)
    {
        WeaponCalibration values = Calibration.Current.Weapon(weapon);
        float t = LevelProgress(level);
        switch (weapon)
        {
            case Loadout.Beam:
                return Mathf.Lerp(values.critChanceBonusAtLevel1,
                    values.critChanceBonusAtLevel5, t);
            case Loadout.Laser:
                return Mathf.Lerp(values.piercingFactorAtLevel1,
                    values.piercingFactorAtLevel5, t);
            case Loadout.PlasmaGrenade:
                return Mathf.Lerp(values.cooldownAtLevel1, values.cooldownAtLevel5, t);
            case Loadout.DogLauncher:
                return values.secondaryHitDamage * Mathf.Lerp(
                    values.secondaryHitDamageMultiplierAtLevel1,
                    values.secondaryHitDamageMultiplierAtLevel5, t);
            case Loadout.Binzooka:
                return Mathf.Lerp(values.knockbackAtLevel1, values.knockbackAtLevel5, t);
            default:
                return 0f;
        }
    }

    public static float CritChance(string weapon, int level, float runCritChance) =>
        Mathf.Min(Calibration.Current.perks.maxCritChance,
            runCritChance + (weapon == Loadout.Beam ? TraitValue(weapon, level) : 0f));

    public static float Cooldown(string weapon, int level)
    {
        WeaponCalibration values = Calibration.Current.Weapon(weapon);
        return weapon == Loadout.PlasmaGrenade ? TraitValue(weapon, level) : values.cooldown;
    }

    public static string NextDescription(string weapon, int nextLevel)
    {
        WeaponCalibration values = Calibration.Current.Weapon(weapon);
        float damage = (DamageMultiplier(weapon, nextLevel) - 1f) * 100f;
        float value = TraitValue(weapon, nextLevel);
        string projectile = System.Array.IndexOf(
            Calibration.Current.levels.weaponProjectileLevels, nextLevel) >= 0
            ? "+1 projectile, " : string.Empty;
        string prefix = $"Level {nextLevel}: {projectile}+{Mathf.RoundToInt(damage)}% damage, ";
        switch (weapon)
        {
            case Loadout.Beam:
                return prefix + $"+{Mathf.RoundToInt(value * 100f)}% crit chance";
            case Loadout.Laser:
                return prefix + $"loses {Mathf.RoundToInt((1f - value) * 100f)}% per pierce";
            case Loadout.PlasmaGrenade:
                return prefix + $"{value:0.#} s cooldown";
            case Loadout.DogLauncher:
                return prefix + $"second hit +{Mathf.RoundToInt((value / values.secondaryHitDamage - 1f) * 100f)}%";
            case Loadout.Binzooka:
                return prefix + $"{value:0.#} knockback";
            default:
                return $"Level {nextLevel}";
        }
    }

    private static float LevelProgress(int level) =>
        Mathf.InverseLerp(Calibration.Current.levels.minimum,
            Calibration.Current.levels.maximum,
            Mathf.Clamp(level, Calibration.Current.levels.minimum, Calibration.Current.levels.maximum));

    public static float BaseDamageMultiplier(string weapon)
    {
        float value = Calibration.Current.Weapon(weapon).damageMultiplier;
        return value > 0f ? value : 1f;
    }
}
