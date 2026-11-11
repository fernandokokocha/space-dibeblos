using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PerkButton : MonoBehaviour
{
    private const float TabHeight = 30f;
    private const float TabGap = 0f;
    private const float PadlockSize = 16f;
    private const float HomeSize = 17f;
    private const float RarityCellHeight = 26f;
    private const float OutlineThickness = 4f;
    private const float GlowSpread = 24f;
    private const float StarOffset = 48f;
    private const float StarSize = 10f;

    private Sprite glowSprite;
    private Sprite starSprite;
    private Sprite padlockSprite;
    private Sprite homeSprite;

    private IPerk perk;
    private Stats stats;
    private Action<IPerk> Clean;

    private void LoadSprites()
    {
        glowSprite = Resources.Load<Sprite>("PerkCard/glow");
        starSprite = Resources.Load<Sprite>("PerkCard/star");
        padlockSprite = Resources.Load<Sprite>("PerkCard/padlock");
        homeSprite = Resources.Load<Sprite>("PerkCard/house");
    }

    public void Decorate(IPerk perk, Stats stats, Action<IPerk> Clean, bool schoolLocked = false)
    {
        this.perk = perk;
        this.stats = stats;
        this.Clean = Clean;
        LoadSprites();

        Image card = GetComponent<Image>();
        card.sprite = null;
        card.color = PerkSchoolVisuals.PerkColor(perk);

        DecorateDescription();
        DecorateSchoolTab(schoolLocked);
        DecorateRarityCell();
        DecorateRarityOutline();
        DecorateSpecialGlow();
    }

    public void Pick()
    {
        perk.callback(stats, perk);
        Clean(perk);
    }

    private void DecorateDescription()
    {
        TMP_Text description = transform.Find("Desc").GetComponent<TMP_Text>();
        description.text = perk.GetNameWithRarity();
        AreaIconText.Apply(description, AreaScaling.UsesArea(perk));
        description.color = PerkSchoolVisuals.Ink;
        description.font = UiBlocks.Font;
        description.fontSize = UiBlocks.TextSize;
        description.fontStyle = FontStyles.Normal;
        description.margin = Vector4.zero;
        Place(description.rectTransform, Vector2.zero, Vector2.one,
            new Vector2(8f, RarityCellHeight + 6f), new Vector2(-8f, -6f));
    }

    private void DecorateSchoolTab(bool schoolLocked)
    {
        PerkCardPresentation presentation = PerkCardPresentation.For(perk, schoolLocked);
        RectTransform tab = Part(transform, "School tab", typeof(Image));
        tab.GetComponent<Image>().color = PerkSchoolVisuals.SchoolColor(perk.school);
        Place(tab, new Vector2(0f, 1f), Vector2.one, new Vector2(0f, TabGap), new Vector2(0f, TabGap + TabHeight));

        TMP_Text schoolName = Text(tab, "Name");
        bool isHome = presentation.ShowHomeMark;
        schoolName.text = presentation.School;
        schoolName.font = UiBlocks.Font;
        schoolName.fontSize = UiBlocks.TextSize;
        schoolName.fontStyle = FontStyles.Normal;
        schoolName.color = PerkSchoolVisuals.Ink;
        schoolName.alignment = TextAlignmentOptions.Left;
        schoolName.margin = Vector4.zero;
        int badgeCount = (isHome ? 1 : 0) + (presentation.ShowLockMark ? 1 : 0);
        Place(schoolName.rectTransform, Vector2.zero, Vector2.one,
            new Vector2(8f, 0f), new Vector2(-badgeCount * TabHeight, 0f));

        RectTransform homeCell = Part(tab, "Home", typeof(Image));
        homeCell.gameObject.SetActive(isHome);
        homeCell.GetComponent<Image>().color = PerkSchoolVisuals.Ink;
        float homeRight = presentation.ShowLockMark ? -TabHeight : 0f;
        Place(homeCell, new Vector2(1f, 0f), Vector2.one,
            new Vector2(homeRight - TabHeight, 0f), new Vector2(homeRight, 0f));

        Image home = Icon(homeCell, "Icon", homeSprite, Color.white);
        Vector2 halfHome = Vector2.one * HomeSize / 2f;
        Place(home.rectTransform, Vector2.one * 0.5f, Vector2.one * 0.5f, -halfHome, halfHome);

        RectTransform lockCell = Part(tab, "Lock", typeof(Image));
        lockCell.gameObject.SetActive(presentation.ShowLockMark);
        lockCell.GetComponent<Image>().color = PerkSchoolVisuals.Ink;
        Place(lockCell, new Vector2(1f, 0f), Vector2.one, new Vector2(-TabHeight, 0f), Vector2.zero);

        Image padlock = Icon(lockCell, "Icon", padlockSprite, Color.white);
        Vector2 halfIcon = Vector2.one * PadlockSize / 2f;
        Place(padlock.rectTransform, Vector2.one * 0.5f, Vector2.one * 0.5f, -halfIcon, halfIcon);
    }

    private void DecorateRarityCell()
    {
        PerkCardPresentation presentation = PerkCardPresentation.For(perk, false);
        (Color cellColor, Color textColor) = RarityCellStyle();

        RectTransform cell = (RectTransform)transform.Find("Backdrop");
        Image cellImage = cell.GetComponent<Image>();
        cellImage.sprite = null;
        cellImage.color = cellColor;
        Place(cell, Vector2.zero, new Vector2(1f, 0f), Vector2.zero, new Vector2(0f, RarityCellHeight));

        TMP_Text rarity = transform.Find("Rarity").GetComponent<TMP_Text>();
        rarity.text = presentation.Rarity;
        rarity.color = textColor;
        rarity.font = UiBlocks.Font;
        rarity.fontSize = UiBlocks.SmallSize;
        rarity.fontStyle = FontStyles.Normal;
        rarity.characterSpacing = 0;
        rarity.alignment = TextAlignmentOptions.Center;
        rarity.margin = Vector4.zero;
        Place(rarity.rectTransform, Vector2.zero, new Vector2(1f, 0f), Vector2.zero, new Vector2(0f, RarityCellHeight));

        foreach (float side in new[] { -1f, 1f })
        {
            Image star = Icon(cell, side < 0 ? "Star left" : "Star right", starSprite, PerkSchoolVisuals.SpecialColor);
            star.gameObject.SetActive(perk.isSpecial);
            Vector2 center = new Vector2(side * StarOffset, 0f);
            Vector2 half = Vector2.one * StarSize / 2f;
            Place(star.rectTransform, Vector2.one * 0.5f, Vector2.one * 0.5f, center - half, center + half);
        }
    }

    private (Color cell, Color text) RarityCellStyle()
    {
        if (perk.isSpecial) return (PerkSchoolVisuals.Ink, PerkSchoolVisuals.SpecialColor);
        switch (perk.rarity)
        {
            case Rarity.Rare: return (PerkSchoolVisuals.RareColor, Color.white);
            case Rarity.Epic: return (PerkSchoolVisuals.EpicColor, Color.white);
            default: return (PerkSchoolVisuals.CommonCellColor, PerkSchoolVisuals.Ink);
        }
    }

    private void DecorateRarityOutline()
    {
        Color color = perk.isSpecial ? PerkSchoolVisuals.SpecialColor
            : perk.rarity == Rarity.Epic ? PerkSchoolVisuals.EpicColor
            : perk.rarity == Rarity.Rare ? PerkSchoolVisuals.RareColor
            : PerkSchoolVisuals.Ink;
        float t = perk.isSpecial || perk.rarity != Rarity.Common ? OutlineThickness : UiBlocks.Edge;
        float top = TabGap + TabHeight;
        SetOutlinePart("Rarity outline top", true, color, new Vector2(0f, 1f), Vector2.one,
            new Vector2(-t, top), new Vector2(t, top + t));
        SetOutlinePart("Rarity outline bottom", true, color, Vector2.zero, new Vector2(1f, 0f),
            new Vector2(-t, -t), new Vector2(t, 0f));
        SetOutlinePart("Rarity outline left", true, color, Vector2.zero, new Vector2(0f, 1f),
            new Vector2(-t, 0f), new Vector2(0f, top));
        SetOutlinePart("Rarity outline right", true, color, new Vector2(1f, 0f), Vector2.one,
            Vector2.zero, new Vector2(t, top));
    }

    private void SetOutlinePart(string name, bool visible, Color color, Vector2 anchorMin, Vector2 anchorMax,
        Vector2 offsetMin, Vector2 offsetMax)
    {
        RectTransform part = Part(transform, name, typeof(Image));
        part.gameObject.SetActive(visible);
        part.GetComponent<Image>().color = color;
        Place(part, anchorMin, anchorMax, offsetMin, offsetMax);
    }

    private void DecorateSpecialGlow()
    {
        RectTransform glow = Part(transform, "Special glow", typeof(Image));
        glow.SetAsFirstSibling();
        glow.gameObject.SetActive(perk.isSpecial);
        Image image = glow.GetComponent<Image>();
        image.sprite = glowSprite;
        image.type = Image.Type.Sliced;
        image.fillCenter = false;
        image.color = PerkSchoolVisuals.SpecialColor;
        Place(glow, Vector2.zero, Vector2.one, -Vector2.one * GlowSpread,
            new Vector2(GlowSpread, GlowSpread + TabGap + TabHeight));
    }

    private static RectTransform Part(Transform parent, string name, Type graphic)
    {
        Transform existing = parent.Find(name);
        if (existing) return (RectTransform)existing;

        GameObject part = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), graphic);
        part.transform.SetParent(parent, false);
        part.GetComponent<Graphic>().raycastTarget = false;
        return (RectTransform)part.transform;
    }

    private static TMP_Text Text(Transform parent, string name) =>
        Part(parent, name, typeof(TextMeshProUGUI)).GetComponent<TMP_Text>();

    private static Image Icon(Transform parent, string name, Sprite sprite, Color color)
    {
        Image icon = Part(parent, name, typeof(Image)).GetComponent<Image>();
        icon.sprite = sprite;
        icon.color = color;
        icon.preserveAspect = true;
        return icon;
    }

    private static void Place(RectTransform rect, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax)
    {
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.offsetMin = offsetMin;
        rect.offsetMax = offsetMax;
    }
}

public readonly struct PerkCardPresentation
{
    public string School { get; }
    public string Rarity { get; }
    public bool ShowHomeMark { get; }
    public bool ShowLockMark { get; }

    private PerkCardPresentation(string school, string rarity, bool showHomeMark, bool showLockMark)
    {
        School = school;
        Rarity = rarity;
        ShowHomeMark = showHomeMark;
        ShowLockMark = showLockMark;
    }

    public static PerkCardPresentation For(IPerk perk, bool schoolLocked)
    {
        int multiplier = perk.GetRarityMultiplier();
        string rarity = perk.isSpecial ? "Special"
            : perk.rarity == global::Rarity.Epic ? $"Epic · ×{multiplier}"
            : perk.rarity == global::Rarity.Rare ? $"Rare · ×{multiplier}"
            : $"Common · ×{multiplier}";
        return new PerkCardPresentation(perk.school.ToString(), rarity,
            perk.strengthMultiplier > 1f, schoolLocked);
    }
}
