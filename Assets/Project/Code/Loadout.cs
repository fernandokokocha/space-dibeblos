using System;

public static class Loadout
{
    public const string Beam = "Beam";
    public const string DogLauncher = "Dog Launcher";
    public const string Laser = "Laser";
    public const string PlasmaGrenade = "Plasma Grenade";
    public const string Binzooka = "Binzooka";

    public const string Feather = "Feather";
    public const string VampireFangs = "Vampire Fangs";
    public const string MagicMirror = "Magic Mirror";
    public const string PlotArmor = "Plot Armor";
    public const string GreedyWig = "Greedy Wig";
    public const string PetRock = "Pet Rock";

    public static readonly string[] PassiveItems =
    {
        Feather, VampireFangs, MagicMirror, PlotArmor, GreedyWig, PetRock
    };

    public static readonly string[] StartingItems = { Beam, DogLauncher };

    public static readonly string[] UnlockableItems =
    {
        Laser, PlasmaGrenade, Binzooka, Feather, VampireFangs, MagicMirror, PlotArmor, GreedyWig, PetRock
    };

    public static string PassiveDescription(string item)
    {
        switch (item)
        {
            case Feather: return "No hit takes more than 1/3 of your max HP";
            case VampireFangs: return "Every hit heals 2% of its damage. No other healing works.";
            case MagicMirror: return "Doubles your projectiles; mirrored shots start at 50% damage";
            case PlotArmor: return "Survive a lethal hit at 1 HP";
            case GreedyWig: return "Gems are worth ×1.5 XP, but start by vanishing after 4 s";
            case PetRock: return "A rock circles you, bonking mobs away";
            default: return "No passive item";
        }
    }

    public static string PassiveIcon(string item)
    {
        switch (item)
        {
            case Feather: return "PassiveItems/feather";
            case VampireFangs: return "PassiveItems/vampire-fangs";
            case MagicMirror: return "PassiveItems/magic-mirror";
            case PlotArmor: return "PassiveItems/plot-armor";
            case GreedyWig: return "PassiveItems/greedy-wig";
            case PetRock: return "PassiveItems/pet-rock";
            default: return null;
        }
    }

    public static bool CanEquip(string hero, string item)
    {
        return item == Beam || item == DogLauncher || item == Laser || item == PlasmaGrenade ||
            item == Binzooka;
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
