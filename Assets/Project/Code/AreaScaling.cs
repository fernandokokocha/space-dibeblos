using System;
using System.Collections.Generic;

public enum AreaEffect
{
    Shockwave,
    IntimidateAura,
    CritKillPop,
    GemPop,
    WelderShieldPop,
    DruidSheepDuration,
    PlasmaGrenadeBlast,
    DogLauncherFetch,
    PetRockOrbit
}

public enum AreaUiSurface
{
    Perk,
    Hero,
    Loadout
}

public sealed class AreaEffectInfo
{
    public AreaEffect Effect { get; }
    public AreaUiSurface Surface { get; }
    public Type PerkType { get; }
    public string Name { get; }

    public AreaEffectInfo(AreaEffect effect, Type perkType)
    {
        Effect = effect;
        Surface = AreaUiSurface.Perk;
        PerkType = perkType;
    }

    public AreaEffectInfo(AreaEffect effect, AreaUiSurface surface, string name)
    {
        Effect = effect;
        Surface = surface;
        Name = name;
    }
}

/// <summary>
/// The single inventory of things grown by Area. Runtime callers must name one of these effects,
/// and every effect also identifies the UI entry that receives the Area icon.
/// </summary>
public static class AreaScaling
{
    private static readonly AreaEffectInfo[] effects =
    {
        new AreaEffectInfo(AreaEffect.Shockwave, typeof(ShockwavePerk)),
        new AreaEffectInfo(AreaEffect.IntimidateAura, typeof(SlowAuraPerk)),
        new AreaEffectInfo(AreaEffect.CritKillPop, typeof(CritKillPopPerk)),
        new AreaEffectInfo(AreaEffect.GemPop, typeof(GemPopPerk)),
        new AreaEffectInfo(AreaEffect.WelderShieldPop, AreaUiSurface.Hero, "Welder"),
        new AreaEffectInfo(AreaEffect.DruidSheepDuration, AreaUiSurface.Hero, "Druid"),
        new AreaEffectInfo(AreaEffect.PlasmaGrenadeBlast, AreaUiSurface.Loadout, Loadout.PlasmaGrenade),
        new AreaEffectInfo(AreaEffect.DogLauncherFetch, AreaUiSurface.Loadout, Loadout.DogLauncher),
        new AreaEffectInfo(AreaEffect.PetRockOrbit, AreaUiSurface.Loadout, Loadout.PetRock)
    };

    private static readonly Dictionary<AreaEffect, AreaEffectInfo> byEffect = BuildIndex();

    public static IReadOnlyList<AreaEffectInfo> Effects => effects;

    public static AreaEffectInfo Info(AreaEffect effect)
    {
        AreaEffectInfo info;
        if (!byEffect.TryGetValue(effect, out info))
            throw new ArgumentOutOfRangeException(nameof(effect), effect,
                "Every AreaMultiplier caller must have a UI mapping.");
        return info;
    }

    public static bool UsesArea(IPerk perk) => perk != null && UsesPerkType(perk.GetType());

    public static bool UsesPerkType(Type type)
    {
        foreach (AreaEffectInfo info in effects)
            if (info.Surface == AreaUiSurface.Perk && info.PerkType == type) return true;
        return false;
    }

    public static bool UsesHero(string hero) => UsesNamed(AreaUiSurface.Hero, hero);
    public static bool UsesLoadout(string item) => UsesNamed(AreaUiSurface.Loadout, item);

    private static bool UsesNamed(AreaUiSurface surface, string name)
    {
        foreach (AreaEffectInfo info in effects)
            if (info.Surface == surface && info.Name == name) return true;
        return false;
    }

    private static Dictionary<AreaEffect, AreaEffectInfo> BuildIndex()
    {
        var result = new Dictionary<AreaEffect, AreaEffectInfo>();
        foreach (AreaEffectInfo info in effects) result.Add(info.Effect, info);
        return result;
    }
}
