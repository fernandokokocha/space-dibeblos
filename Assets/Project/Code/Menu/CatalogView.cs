using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class CatalogPerkEntry
{
    public readonly string id;
    public readonly PerkSchool school;
    public readonly string label;
    public readonly bool special;

    public CatalogPerkEntry(Type type, PerkSchool school, string label, bool special = false)
    {
        id = type.Name;
        this.school = school;
        this.label = label;
        this.special = special;
    }
}

public static class CatalogData
{
    public static readonly PerkSchool[] Schools =
    {
        PerkSchool.Firepower, PerkSchool.Precision, PerkSchool.Bulk,
        PerkSchool.Swift, PerkSchool.Greed, PerkSchool.Control
    };

    public static readonly CatalogPerkEntry[] Perks =
    {
        new CatalogPerkEntry(typeof(DamagePerk), PerkSchool.Firepower, "+20% damage"),
        new CatalogPerkEntry(typeof(FirepowerRangePerk), PerkSchool.Firepower, "Damage, range, wander"),
        new CatalogPerkEntry(typeof(BigShotPerk), PerkSchool.Firepower, "Every 5th shot is big"),
        new CatalogPerkEntry(typeof(FirepowerStandingStillPerk), PerkSchool.Firepower, "Stand-still barrage", true),
        new CatalogPerkEntry(typeof(CritStatsPerk), PerkSchool.Precision, "Crit chance and damage"),
        new CatalogPerkEntry(typeof(FirstHitCritPerk), PerkSchool.Precision, "First hits always crit"),
        new CatalogPerkEntry(typeof(CritKillPopPerk), PerkSchool.Precision, "Crit kills pop"),
        new CatalogPerkEntry(typeof(CritHealingPerk), PerkSchool.Precision, "Crits heal", true),
        new CatalogPerkEntry(typeof(HPRegenPerk), PerkSchool.Bulk, "HP regeneration"),
        new CatalogPerkEntry(typeof(MaxHpPerk), PerkSchool.Bulk, "More max HP"),
        new CatalogPerkEntry(typeof(SlowAuraPerk), PerkSchool.Bulk, "Nearby mobs slow down"),
        new CatalogPerkEntry(typeof(BulkBurnPerk), PerkSchool.Bulk, "Revenge burn", true),
        new CatalogPerkEntry(typeof(AttackSpeedPerk), PerkSchool.Swift, "Attack speed"),
        new CatalogPerkEntry(typeof(MovementSpeedPerk), PerkSchool.Swift, "Movement speed"),
        new CatalogPerkEntry(typeof(DodgePerk), PerkSchool.Swift, "Dodge"),
        new CatalogPerkEntry(typeof(CloseCallPerk), PerkSchool.Swift, "Dodge zap", true),
        new CatalogPerkEntry(typeof(RerollPerk), PerkSchool.Greed, "Reroll"),
        new CatalogPerkEntry(typeof(GemPopPerk), PerkSchool.Greed, "Gems pop"),
        new CatalogPerkEntry(typeof(DoubleGemPerk), PerkSchool.Greed, "Double gems"),
        new CatalogPerkEntry(typeof(GemHealingPerk), PerkSchool.Greed, "Gem snacks heal", true),
        new CatalogPerkEntry(typeof(ArmorPerk), PerkSchool.Control, "Armor"),
        new CatalogPerkEntry(typeof(AreaPerk), PerkSchool.Control, "Area"),
        new CatalogPerkEntry(typeof(FreezeChancePerk), PerkSchool.Control, "Freeze on hit"),
        new CatalogPerkEntry(typeof(ShockwavePerk), PerkSchool.Control, "Shockwave", true)
    };

    public static bool IsKnownPerk(string id) => Perks.Any(value => value.id == id);

    public static Dictionary<string, string> PerkDescriptions()
    {
        GameObject preview = new GameObject("Catalog perk descriptions");
        Stats stats = preview.AddComponent<Stats>();
        var result = new PerkList(stats).AllPerks.ToDictionary(
            perk => perk.GetType().Name, perk => perk.GetNameWithRarity());
        if (Application.isPlaying) UnityEngine.Object.Destroy(preview);
        else UnityEngine.Object.DestroyImmediate(preview);
        return result;
    }
}

public static class CatalogDiscovery
{
    public static bool OfferPerks(GameSetup setup, IEnumerable<IPerk> offered)
    {
        if (!setup || offered == null) return false;
        bool changed = false;
        foreach (IPerk perk in offered)
            if (perk != null && setup.DiscoverPerk(perk.GetType().Name)) changed = true;
        return changed;
    }

    public static bool MeetMob(GameSetup setup, string mobName) =>
        setup && setup.DiscoverMob(mobName);
}

public sealed class CatalogView : MonoBehaviour
{
    private static readonly Color Ink = new Color32(32, 25, 54, 255);
    private static readonly Color Line = new Color32(23, 17, 38, 255);
    private static readonly Color Paper = new Color32(255, 251, 239, 255);
    private static readonly Color Unknown = new Color32(196, 196, 203, 255);
    private static readonly Color Pink = new Color32(240, 166, 195, 255);
    private static readonly Color Yellow = new Color32(255, 232, 135, 255);
    private GameSetup setup;
    private GameObject screen;
    private Transform content;
    private Transform page;
    private ScrollRect scroll;
    private TMP_Text title;
    private Button schoolsTab;
    private Button mobsTab;

    public static CatalogView Create(Transform parent, GameSetup setup)
    {
        GameObject root = Rect("Catalog overlay", parent);
        Stretch(root.GetComponent<RectTransform>());
        CatalogView view = root.AddComponent<CatalogView>();
        view.setup = setup;
        view.Build();
        return view;
    }

    public void Toggle()
    {
        bool open = !screen.activeSelf;
        screen.SetActive(open);
        if (open)
        {
            transform.SetAsLastSibling();
            ShowSchools();
        }
    }

    public void ShowSchools()
    {
        ClearContent();
        page = Rect("Schools page", content).transform;
        ConfigureScrollPage(720f);
        title.text = "SCHOOLS AND PERKS";
        SetActiveTab(schoolsTab, mobsTab);
        VerticalLayoutGroup rows = page.gameObject.AddComponent<VerticalLayoutGroup>();
        rows.spacing = 6f;
        rows.childControlHeight = true;
        rows.childControlWidth = true;
        rows.childForceExpandHeight = false;
        rows.padding = new RectOffset(0, 0, 3, 0);

        Dictionary<string, string> descriptions = CatalogData.PerkDescriptions();
        foreach (PerkSchool school in CatalogData.Schools)
            BuildSchoolRow(school, descriptions);
        scroll.verticalNormalizedPosition = 1f;
    }

    public void ShowMobs()
    {
        ClearContent();
        page = Rect("Mobs page", content).transform;
        ConfigureScrollPage(642f);
        title.text = "MOBS";
        SetActiveTab(mobsTab, schoolsTab);
        GridLayoutGroup grid = page.gameObject.AddComponent<GridLayoutGroup>();
        grid.cellSize = new Vector2(184f, 150f);
        grid.spacing = new Vector2(10f, 10f);
        grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        grid.constraintCount = 2;
        grid.childAlignment = TextAnchor.UpperCenter;
        grid.padding = new RectOffset(0, 0, 10, 0);
        foreach (MobCalibration mob in Calibration.Current.mobs)
            BuildMobCard(mob);
        scroll.verticalNormalizedPosition = 1f;
    }

    private void Build()
    {
        screen = Rect("Catalog screen", transform);
        Stretch(screen.GetComponent<RectTransform>());
        Image outside = screen.AddComponent<Image>();
        outside.color = Color.clear;
        outside.raycastTarget = false;

        GameObject panel = Rect("Catalog panel", screen.transform);
        MenuWindowFrame.Apply(panel.GetComponent<RectTransform>(), MenuWindowFrame.CatalogSize);
        panel.AddComponent<Image>().color = Paper;
        Outline(panel, 4f);

        TMP_Text eyebrow = Text("CATALOG", panel.transform, 13f, Ink, TextAlignmentOptions.Left);
        eyebrow.fontStyle = FontStyles.Bold;
        Place(eyebrow.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
            new Vector2(16f, -14f), new Vector2(180f, 18f), new Vector2(0f, 1f));
        title = Text("SCHOOLS AND PERKS", panel.transform, 27f, Ink, TextAlignmentOptions.Left);
        title.fontStyle = FontStyles.Bold;
        Place(title.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
            new Vector2(16f, -32f), new Vector2(300f, 34f), new Vector2(0f, 1f));

        schoolsTab = Button("Schools and perks", panel.transform, Yellow, 150f, 34f, 12f);
        Place(schoolsTab.GetComponent<RectTransform>(), new Vector2(0f, 1f), new Vector2(0f, 1f),
            new Vector2(16f, -70f), new Vector2(150f, 34f), new Vector2(0f, 1f));
        schoolsTab.onClick.AddListener(ShowSchools);
        mobsTab = Button("Mobs", panel.transform, Paper, 90f, 34f, 12f);
        Place(mobsTab.GetComponent<RectTransform>(), new Vector2(0f, 1f), new Vector2(0f, 1f),
            new Vector2(174f, -70f), new Vector2(90f, 34f), new Vector2(0f, 1f));
        mobsTab.onClick.AddListener(ShowMobs);
        Button close = Button("×", panel.transform, Pink, 48f, 42f, 26f);
        Place(close.GetComponent<RectTransform>(), Vector2.one, Vector2.one,
            new Vector2(-10f, -10f), new Vector2(44f, 40f), Vector2.one);
        close.onClick.AddListener(Toggle);

        GameObject rule = Rect("Header rule", panel.transform);
        Place(rule.GetComponent<RectTransform>(), new Vector2(0f, 1f), Vector2.one,
            new Vector2(0f, -111f), new Vector2(-32f, 3f), new Vector2(.5f, 1f));
        rule.AddComponent<Image>().color = Line;

        BuildScrollArea(panel.transform);
        screen.SetActive(false);
    }

    private void BuildScrollArea(Transform panel)
    {
        GameObject area = Rect("Scroll area", panel);
        RectTransform areaRect = area.GetComponent<RectTransform>();
        areaRect.anchorMin = Vector2.zero;
        areaRect.anchorMax = Vector2.one;
        areaRect.offsetMin = new Vector2(16f, 14f);
        areaRect.offsetMax = new Vector2(-16f, -120f);
        scroll = area.AddComponent<ScrollRect>();
        scroll.horizontal = false;
        scroll.vertical = true;
        scroll.movementType = ScrollRect.MovementType.Clamped;
        scroll.scrollSensitivity = 28f;

        GameObject viewport = Rect("Viewport", area.transform);
        RectTransform viewportRect = viewport.GetComponent<RectTransform>();
        Stretch(viewportRect);
        viewportRect.offsetMax = new Vector2(-20f, 0f);
        viewport.AddComponent<RectMask2D>();

        content = Rect("Content", viewport.transform).transform;
        RectTransform contentRect = (RectTransform)content;
        contentRect.anchorMin = new Vector2(0f, 1f);
        contentRect.anchorMax = Vector2.one;
        contentRect.pivot = new Vector2(.5f, 1f);
        contentRect.anchoredPosition = Vector2.zero;
        contentRect.sizeDelta = Vector2.zero;
        scroll.viewport = viewportRect;
        scroll.content = contentRect;

        GameObject barObject = Rect("Scrollbar", area.transform);
        Image barImage = barObject.AddComponent<Image>();
        barImage.color = new Color32(207, 203, 211, 255);
        Outline(barObject, 2f);
        RectTransform barRect = barObject.GetComponent<RectTransform>();
        barRect.anchorMin = new Vector2(1f, 0f);
        barRect.anchorMax = Vector2.one;
        barRect.pivot = new Vector2(1f, .5f);
        barRect.anchoredPosition = Vector2.zero;
        barRect.sizeDelta = new Vector2(14f, 0f);

        GameObject handleArea = Rect("Sliding area", barObject.transform);
        Stretch(handleArea.GetComponent<RectTransform>(), 2f);
        GameObject handle = Rect("Handle", handleArea.transform);
        Stretch(handle.GetComponent<RectTransform>());
        Image handleImage = handle.AddComponent<Image>();
        handleImage.color = Line;

        Scrollbar bar = barObject.AddComponent<Scrollbar>();
        bar.targetGraphic = handleImage;
        bar.handleRect = handle.GetComponent<RectTransform>();
        bar.direction = Scrollbar.Direction.BottomToTop;
        scroll.verticalScrollbar = bar;
        scroll.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.Permanent;
        scroll.verticalScrollbarSpacing = 6f;
    }

    private void ConfigureScrollPage(float height)
    {
        RectTransform contentRect = (RectTransform)content;
        contentRect.sizeDelta = new Vector2(0f, height);
        contentRect.anchoredPosition = Vector2.zero;
        Stretch((RectTransform)page);
    }

    private void BuildSchoolRow(PerkSchool school, Dictionary<string, string> descriptions)
    {
        GameObject row = Rect(school.ToString(), page);
        row.AddComponent<LayoutElement>().preferredHeight = 114f;
        HorizontalLayoutGroup layout = row.AddComponent<HorizontalLayoutGroup>();
        layout.spacing = 4f;
        layout.childControlHeight = true;
        layout.childControlWidth = true;
        layout.childForceExpandHeight = true;
        layout.childForceExpandWidth = false;

        GameObject schoolCell = Cell(school.ToString(), row.transform,
            PerkSchoolVisuals.SchoolColor(school), 96f);
        TMP_Text schoolName = Text(school.ToString().ToUpperInvariant(), schoolCell.transform,
            12f, Color.white, TextAlignmentOptions.Center);
        schoolName.fontStyle = FontStyles.Bold;
        Stretch(schoolName.rectTransform, 8f);
        schoolName.margin = Vector4.zero;

        foreach (CatalogPerkEntry perk in CatalogData.Perks.Where(value => value.school == school))
        {
            bool discovered = setup && setup.DiscoveredPerks.Contains(perk.id);
            Color color = discovered
                ? (perk.special ? PerkSchoolVisuals.SpecialColor : PerkSchoolVisuals.Tint(school, 1))
                : Unknown;
            string description = descriptions[perk.id];
            GameObject cell = Cell(discovered ? description : "Unknown", row.transform, color, 68f);
            string label = discovered ? description : "?  UNKNOWN";
            TMP_Text text = Text(label, cell.transform, 8.5f, Ink, TextAlignmentOptions.Center);
            text.fontStyle = FontStyles.Bold;
            text.enableWordWrapping = true;
            Stretch(text.rectTransform, 7f);
            if (discovered && perk.special)
            {
                TMP_Text special = Text("SPECIAL", cell.transform, 8.5f, Ink,
                    TextAlignmentOptions.Bottom);
                special.fontStyle = FontStyles.Bold;
                Place(special.rectTransform, Vector2.zero, new Vector2(1f, 0f),
                    new Vector2(0f, 5f), new Vector2(-10f, 12f), new Vector2(.5f, 0f));
                text.rectTransform.offsetMin = new Vector2(7f, 19f);
            }
        }
    }

    private void BuildMobCard(MobCalibration mob)
    {
        bool discovered = setup && setup.DiscoveredMobs.Contains(mob.name);
        GameObject card = Rect(discovered ? mob.name : "Unknown", page);
        card.AddComponent<Image>().color = discovered ? Color.white : Unknown;
        Outline(card, 3f);
        GameObject iconBox = Rect("Icon", card.transform);
        iconBox.AddComponent<Image>().color = discovered ? Yellow : new Color32(155, 155, 164, 255);
        Place(iconBox.GetComponent<RectTransform>(), new Vector2(0f, 1f), new Vector2(0f, 1f),
            new Vector2(10f, -10f), new Vector2(54f, 54f), new Vector2(0f, 1f));
        TMP_Text icon = Text(discovered ? mob.name.Substring(0, 1) : "?", iconBox.transform,
            36f, Ink, TextAlignmentOptions.Center);
        icon.fontStyle = FontStyles.Bold;
        Stretch(icon.rectTransform);
        TMP_Text name = Text(discovered ? mob.name : "UNKNOWN", card.transform,
            15f, Ink, TextAlignmentOptions.Left);
        name.fontStyle = FontStyles.Bold;
        Place(name.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f),
            new Vector2(72f, -10f), new Vector2(-82f, 54f), new Vector2(0f, 1f));
        if (!discovered) return;

        string reward = mob.gemsPerDrop > 1
            ? $"Gems  {mob.gemsPerDrop}"
            : mob.upgradeGemChance > 0f
                ? $"Upgrade  {mob.upgradeGemChance * 100f:0}%"
                : $"Gem  {mob.gemChance * 100f:0}%";
        TMP_Text stats = Text($"HP  {mob.hp:0.##}   Speed  {mob.speed:0.##}\n" +
            $"Damage  {mob.damage:0.##}\n{reward}", card.transform, 11.5f, Ink,
            TextAlignmentOptions.TopLeft);
        stats.fontStyle = FontStyles.Bold;
        Place(stats.rectTransform, Vector2.zero, Vector2.one,
            new Vector2(10f, 8f), new Vector2(-20f, -80f), Vector2.zero);
    }

    private void ClearContent()
    {
        var children = new List<GameObject>();
        foreach (Transform child in content) children.Add(child.gameObject);
        foreach (GameObject child in children) DestroyObject(child);
        page = null;
    }

    private static void DestroyObject(UnityEngine.Object value)
    {
        if (Application.isPlaying) Destroy(value);
        else DestroyImmediate(value);
    }

    private static void SetActiveTab(Button active, Button inactive)
    {
        active.GetComponent<Image>().color = Yellow;
        inactive.GetComponent<Image>().color = Paper;
    }

    private static GameObject Cell(string name, Transform parent, Color color, float width)
    {
        GameObject result = Rect(name, parent);
        result.AddComponent<Image>().color = color;
        Outline(result, 2f);
        LayoutElement element = result.AddComponent<LayoutElement>();
        element.preferredWidth = width;
        element.flexibleWidth = 0f;
        return result;
    }

    private static Button Button(string label, Transform parent, Color color, float width,
        float height, float fontSize)
    {
        GameObject root = Rect(label, parent);
        root.AddComponent<Image>().color = color;
        Outline(root, 2f);
        Button button = root.AddComponent<Button>();
        button.targetGraphic = root.GetComponent<Image>();
        TMP_Text text = Text(label, root.transform, fontSize, Ink, TextAlignmentOptions.Center);
        text.fontStyle = FontStyles.Bold;
        Stretch(text.rectTransform, 5f);
        return button;
    }

    private static TMP_Text Text(string value, Transform parent, float size, Color color,
        TextAlignmentOptions alignment)
    {
        GameObject root = Rect(value, parent);
        TextMeshProUGUI text = root.AddComponent<TextMeshProUGUI>();
        text.text = value;
        text.fontSize = size;
        text.color = color;
        text.alignment = alignment;
        text.enableAutoSizing = false;
        text.enableWordWrapping = false;
        text.overflowMode = TextOverflowModes.Overflow;
        text.raycastTarget = false;
        return text;
    }

    private static GameObject Rect(string name, Transform parent)
    {
        GameObject result = new GameObject(name, typeof(RectTransform));
        result.layer = 5;
        result.transform.SetParent(parent, false);
        return result;
    }

    private static void Outline(GameObject target, float width)
    {
        Outline outline = target.AddComponent<Outline>();
        outline.effectColor = Line;
        outline.effectDistance = new Vector2(width, -width);
        outline.useGraphicAlpha = false;
    }

    private static void Stretch(RectTransform rect, float inset = 0f)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.one * inset;
        rect.offsetMax = -Vector2.one * inset;
    }

    private static void Place(RectTransform rect, Vector2 anchorMin, Vector2 anchorMax,
        Vector2 position, Vector2 size, Vector2 pivot)
    {
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.pivot = pivot;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
    }
}
