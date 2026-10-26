using UnityEngine;

public static class PerkSchoolVisuals
{
    public static readonly Color Ink = new Color32(17, 17, 17, 255);
    public static readonly Color CommonCellColor = new Color32(212, 212, 216, 255);
    public static readonly Color RareColor = new Color32(35, 64, 200, 255);
    public static readonly Color EpicColor = new Color32(138, 43, 226, 255);
    public static readonly Color SpecialColor = new Color32(245, 197, 66, 255);

    private static readonly float[] WhiteMixPerVariant = { 0.38f, 0.62f, 0.84f };
    public static int VariantCount => WhiteMixPerVariant.Length;

    public static Color SchoolColor(PerkSchool school)
    {
        switch (school)
        {
            case PerkSchool.Firepower: return new Color32(210, 69, 58, 255);
            case PerkSchool.Precision: return new Color32(34, 167, 181, 255);
            case PerkSchool.Toughness: return new Color32(154, 120, 83, 255);
            case PerkSchool.Slippery: return new Color32(79, 168, 74, 255);
            case PerkSchool.Greed: return new Color32(217, 174, 46, 255);
            case PerkSchool.Control: return new Color32(110, 127, 140, 255);
            default: return Color.white;
        }
    }

    public static Color Tint(PerkSchool school, int variant) =>
        Color.Lerp(SchoolColor(school), Color.white, WhiteMixPerVariant[variant]);

    public static Color PerkColor(IPerk perk) => Tint(perk.school, Variant(perk));

    private static int Variant(IPerk perk)
    {
        if (perk is DamagePerk || perk is CritMultiplierPerk || perk is ArmorPerk) return 1;
        if (perk is HPRegenPerk) return 2;
        return 0;
    }
}
