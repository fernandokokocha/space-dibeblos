using UnityEngine;

public static class PerkSchoolVisuals
{
    public static readonly Color SpecialColor = new Color32(126, 91, 18, 255);

    public static Color SchoolColor(PerkSchool school)
    {
        switch (school)
        {
            case PerkSchool.Firepower: return new Color32(220, 70, 64, 255);
            case PerkSchool.Precision: return new Color32(45, 191, 210, 255);
            case PerkSchool.Toughness: return new Color32(229, 111, 154, 255);
            case PerkSchool.Slippery: return new Color32(55, 123, 214, 255);
            case PerkSchool.Greed: return new Color32(218, 180, 45, 255);
            case PerkSchool.Control: return new Color32(176, 88, 207, 255);
            default: return Color.white;
        }
    }

    public static Color PerkColor(IPerk perk)
    {
        Color school = SchoolColor(perk.school);
        float whiteMix = Variant(perk) * 0.12f;
        Color tone = Color.Lerp(school, Color.white, whiteMix);
        return Color.Lerp(tone, Color.black, perk.isSpecial ? 0.18f : 0.08f);
    }

    private static int Variant(IPerk perk)
    {
        if (perk is DamagePerk || perk is CritMultiplierPerk || perk is ArmorPerk) return 1;
        if (perk is HPRegenPerk) return 2;
        return 0;
    }
}
