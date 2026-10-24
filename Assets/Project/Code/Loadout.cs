public static class Loadout
{
    public const string Beam = "Beam";
    public const string DogLauncher = "Dog Launcher";
    public const string Laser = "Laser";

    public static bool CanEquip(string hero, string item)
    {
        if (item == Beam || item == DogLauncher)
            return true;

        return hero == "Dibeblos" && item == Laser;
    }
}
