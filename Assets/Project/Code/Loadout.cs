using System;

public static class Loadout
{
    public const string Beam = "Beam";
    public const string DogLauncher = "Dog Launcher";
    public const string Laser = "Laser";
    public const string PlasmaGrenade = "Plasma Grenade";

    public const string ArmorPlate = "Armor Plate";
    public const string Thorns = "Thorns";
    public const string MagicMirror = "Magic Mirror";
    public const string PlotArmor = "Plot Armor";
    public const string GreedyWig = "Greedy Wig";
    public const string GlassCannon = "Glass Cannon";

    public static readonly string[] PassiveItems =
    {
        ArmorPlate, Thorns, MagicMirror, PlotArmor, GreedyWig, GlassCannon
    };

    public static readonly string[] StartingItems = { Beam, DogLauncher, Laser };

    public static readonly string[] UnlockableItems =
    {
        PlasmaGrenade, ArmorPlate, Thorns, MagicMirror, PlotArmor, GreedyWig, GlassCannon
    };

    public static string PassiveDescription(string item)
    {
        switch (item)
        {
            case ArmorPlate: return $"+{Calibration.Current.passives.armorPlateArmor} armor";
            case Thorns: return $"Return {Calibration.Current.passives.thorns * 100:0}% damage taken";
            case MagicMirror: return $"Backward copies deal {Calibration.Current.passives.mirrorDamage * 100:0}% damage";
            case PlotArmor: return "Survive 1 lethal hit at 1 HP";
            case GreedyWig: return $"+{(Calibration.Current.passives.greedyWigXp - 1) * 100:0}% XP  /  -{Calibration.Current.passives.greedyWigHp} max HP";
            case GlassCannon: return $"x{Calibration.Current.passives.glassCannonDamage:0.#} damage dealt  /  x{Calibration.Current.passives.glassCannonIncomingDamage:0.#} taken";
            default: return "No passive item";
        }
    }

    public static string PassiveIcon(string item)
    {
        switch (item)
        {
            case ArmorPlate: return "PassiveItems/armor-plate";
            case Thorns: return "PassiveItems/thorns";
            case MagicMirror: return "PassiveItems/magic-mirror";
            case PlotArmor: return "PassiveItems/plot-armor";
            case GreedyWig: return "PassiveItems/greedy-wig";
            case GlassCannon: return "PassiveItems/glass-cannon";
            default: return null;
        }
    }

    public static bool CanEquip(string hero, string item)
    {
        if (item == Beam || item == DogLauncher || item == PlasmaGrenade)
            return true;

        return hero == "Dibeblos" && item == Laser;
    }

    public static bool CanEquip(string hero, string item, GameSetup gameSetup)
    {
        return CanEquip(hero, item) && gameSetup != null && gameSetup.IsItemUnlocked(item);
    }

    public static bool IsKnownItem(string item)
    {
        return Array.IndexOf(StartingItems, item) >= 0 || Array.IndexOf(UnlockableItems, item) >= 0;
    }
}
