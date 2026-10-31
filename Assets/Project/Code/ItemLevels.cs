using System.Globalization;
using UnityEngine;

public static class ItemLevels
{
    public const string Kind = "item";

    public static bool IsSupported(string item) =>
        item == Loadout.MagicMirror || item == Loadout.PlotArmor || item == Loadout.GreedyWig ||
        item == Loadout.VampireFangs || item == Loadout.PetRock || item == Loadout.Feather;

    public static float Value(string item, int level)
    {
        PassiveCalibration values = Calibration.Current.passives;
        float t = Mathf.InverseLerp(Calibration.Current.levels.minimum,
            Calibration.Current.levels.maximum,
            Mathf.Clamp(level, Calibration.Current.levels.minimum, Calibration.Current.levels.maximum));
        switch (item)
        {
            case Loadout.Feather:
                return Mathf.Lerp(values.featherMaxHitMaxHpFraction,
                    Calibration.Current.levels.featherMaxHitMaxHpFractionAtLevel5, t);
            case Loadout.MagicMirror:
                return Mathf.Lerp(values.magicMirrorDamageMultiplierAtLevel1,
                    values.magicMirrorDamageMultiplierAtLevel5, t);
            case Loadout.GreedyWig:
                return Mathf.Lerp(values.hotGemLifetimeAtLevel1, values.hotGemLifetimeAtLevel5, t);
            case Loadout.VampireFangs:
                return Mathf.Lerp(values.vampireFangsLifestealAtLevel1,
                    values.vampireFangsLifestealAtLevel5, t);
            default:
                return 0f;
        }
    }

    public static int PlotArmorSaves(int level)
    {
        PassiveCalibration values = Calibration.Current.passives;
        if (level >= Calibration.Current.levels.maximum) return values.plotArmorSavesAtLevel5;
        if (level >= values.plotArmorSecondSaveLevel) return values.plotArmorSavesAtLevel3;
        return values.plotArmorSavesAtLevel1;
    }

    public static int PetRockCount(int level)
    {
        PassiveCalibration values = Calibration.Current.passives;
        if (level >= Calibration.Current.levels.maximum) return values.petRockCountAtLevel5;
        if (level >= values.petRockSecondRockLevel) return values.petRockCountAtLevel3;
        return values.petRockCountAtLevel1;
    }

    public static string NextDescription(string item, int nextLevel)
    {
        switch (item)
        {
            case Loadout.Feather:
                return $"Level {nextLevel}: no hit over {Value(item, nextLevel) * 100f:0}% of max HP";
            case Loadout.MagicMirror:
                return $"Level {nextLevel}: mirrored hits {Value(item, nextLevel) * 100f:0}%";
            case Loadout.PlotArmor:
                return $"Level {nextLevel}: {PlotArmorSaves(nextLevel)} " +
                    (PlotArmorSaves(nextLevel) == 1 ? "save" : "saves");
            case Loadout.GreedyWig:
                return $"Level {nextLevel}: gems stay hot {Value(item, nextLevel).ToString("0.#", CultureInfo.InvariantCulture)} s";
            case Loadout.VampireFangs:
                return $"Level {nextLevel}: hits heal {Value(item, nextLevel) * 100f:0.#}%";
            case Loadout.PetRock:
                return $"Level {nextLevel}: {PetRockCount(nextLevel)} " +
                    (PetRockCount(nextLevel) == 1 ? "rock" : "rocks");
            default:
                return $"Level {nextLevel}";
        }
    }
}
