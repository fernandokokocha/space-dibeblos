using UnityEngine;

public static class WeaponLevels
{
    public const string Kind = "weapon";

    public static float Value(string weapon, int level)
    {
        WeaponCalibration values = Calibration.Current.Weapon(weapon);
        float t = Mathf.InverseLerp(Calibration.Current.levels.minimum,
            Calibration.Current.levels.maximum,
            Mathf.Clamp(level, Calibration.Current.levels.minimum, Calibration.Current.levels.maximum));
        switch (weapon)
        {
            case Loadout.Beam:
                return Mathf.Lerp(values.hitDamageMultiplierAtLevel1,
                    values.hitDamageMultiplierAtLevel5, t);
            case Loadout.Laser:
                return Mathf.Lerp(values.piercingFactorAtLevel1,
                    values.piercingFactorAtLevel5, t);
            case Loadout.PlasmaGrenade:
                return values.blastRadius * Mathf.Lerp(values.blastRadiusMultiplierAtLevel1,
                    values.blastRadiusMultiplierAtLevel5, t);
            case Loadout.DogLauncher:
                return values.secondaryHitDamage * Mathf.Lerp(
                    values.secondaryHitDamageMultiplierAtLevel1,
                    values.secondaryHitDamageMultiplierAtLevel5, t);
            default:
                return 0f;
        }
    }

    public static string NextDescription(string weapon, int nextLevel)
    {
        WeaponCalibration values = Calibration.Current.Weapon(weapon);
        float value = Value(weapon, nextLevel);
        switch (weapon)
        {
            case Loadout.Beam:
                return $"Level {nextLevel}: hit damage +{Mathf.RoundToInt((value - 1f) * 100f)}%";
            case Loadout.Laser:
                return $"Level {nextLevel}: loses {Mathf.RoundToInt((1f - value) * 100f)}% per pierce";
            case Loadout.PlasmaGrenade:
                return $"Level {nextLevel}: blast radius +{Mathf.RoundToInt((value / values.blastRadius - 1f) * 100f)}%";
            case Loadout.DogLauncher:
                return $"Level {nextLevel}: second hit +{Mathf.RoundToInt((value / values.secondaryHitDamage - 1f) * 100f)}%";
            default:
                return $"Level {nextLevel}";
        }
    }
}
