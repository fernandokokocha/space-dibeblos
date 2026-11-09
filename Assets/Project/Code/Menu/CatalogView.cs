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

    public static string SchoolLine(PerkSchool school)
    {
        switch (school)
        {
            case PerkSchool.Firepower: return "Accuracy is somebody else's problem.";
            case PerkSchool.Precision: return "Put the pointy bit exactly where it hurts.";
            case PerkSchool.Bulk: return "More hero per hero.";
            case PerkSchool.Swift: return "Being elsewhere is excellent armor.";
            case PerkSchool.Greed: return "Pick it up. It might be important.";
            default: return "The crowd belongs over there.";
        }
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
    private static readonly Color Night = new Color32(18, 22, 40, 255);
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
        Stretch((RectTransform)page);
        title.text = "SCHOOLS AND PERKS";
        SetActiveTab(schoolsTab, mobsTab);
        VerticalLayoutGroup rows = page.gameObject.AddComponent<VerticalLayoutGroup>();
        rows.spacing = 6f;
        rows.childControlHeight = false;
        rows.childControlWidth = true;
        rows.childForceExpandHeight = false;
        rows.padding = new RectOffset(0, 0, 3, 0);

        foreach (PerkSchool school in CatalogData.Schools)
            BuildSchoolRow(school);
    }

    public void ShowMobs()
    {
        ClearContent();
        page = Rect("Mobs page", content).transform;
        Stretch((RectTransform)page);
        title.text = "MOBS";
        SetActiveTab(mobsTab, schoolsTab);
        GridLayoutGroup grid = page.gameObject.AddComponent<GridLayoutGroup>();
        grid.cellSize = new Vector2(158f, 182f);
        grid.spacing = new Vector2(10f, 10f);
        grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        grid.constraintCount = 4;
        grid.childAlignment = TextAnchor.UpperCenter;
        grid.padding = new RectOffset(0, 0, 10, 0);
        foreach (MobCalibration mob in Calibration.Current.mobs)
            BuildMobCard(mob);
    }

    private void Build()
    {
        screen = Rect("Catalog screen", transform);
        Stretch(screen.GetComponent<RectTransform>());
        Image shade = screen.AddComponent<Image>();
        shade.color = Night;
        shade.raycastTarget = true;

        GameObject panel = Rect("Catalog panel", screen.transform);
        Place(panel.GetComponent<RectTransform>(), Vector2.one * .5f, Vector2.one * .5f,
            Vector2.zero, new Vector2(720f, 540f), Vector2.one * .5f);
        panel.AddComponent<Image>().color = Paper;
        Outline(panel, 4f);

        TMP_Text eyebrow = Text("CATALOG", panel.transform, 13f, Ink, TextAlignmentOptions.Left);
        eyebrow.fontStyle = FontStyles.Bold;
        Place(eyebrow.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
            new Vector2(22f, -20f), new Vector2(180f, 22f), new Vector2(0f, 1f));
        title = Text("SCHOOLS AND PERKS", panel.transform, 27f, Ink, TextAlignmentOptions.Left);
        title.fontStyle = FontStyles.Bold;
        Place(title.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
            new Vector2(22f, -42f), new Vector2(340f, 40f), new Vector2(0f, 1f));

        schoolsTab = Button("Schools and perks", panel.transform, Yellow, 150f, 38f, 14f);
        Place(schoolsTab.GetComponent<RectTransform>(), Vector2.one, Vector2.one,
            new Vector2(-330f, -29f), new Vector2(150f, 38f), Vector2.one);
        schoolsTab.onClick.AddListener(ShowSchools);
        mobsTab = Button("Mobs", panel.transform, Paper, 90f, 38f, 14f);
        Place(mobsTab.GetComponent<RectTransform>(), Vector2.one, Vector2.one,
            new Vector2(-232f, -29f), new Vector2(90f, 38f), Vector2.one);
        mobsTab.onClick.AddListener(ShowMobs);
        Button close = Button("×", panel.transform, Pink, 48f, 42f, 26f);
        Place(close.GetComponent<RectTransform>(), Vector2.one, Vector2.one,
            new Vector2(-14f, -14f), new Vector2(48f, 42f), Vector2.one);
        close.onClick.AddListener(Toggle);

        GameObject rule = Rect("Header rule", panel.transform);
        Place(rule.GetComponent<RectTransform>(), new Vector2(0f, 1f), Vector2.one,
            new Vector2(0f, -91f), new Vector2(-44f, 4f), new Vector2(.5f, 1f));
        rule.AddComponent<Image>().color = Line;

        content = Rect("Content", panel.transform).transform;
        RectTransform contentRect = (RectTransform)content;
        contentRect.anchorMin = Vector2.zero;
        contentRect.anchorMax = Vector2.one;
        contentRect.offsetMin = new Vector2(22f, 18f);
        contentRect.offsetMax = new Vector2(-22f, -98f);
        screen.SetActive(false);
    }

    private void BuildSchoolRow(PerkSchool school)
    {
        GameObject row = Rect(school.ToString(), page);
        row.AddComponent<LayoutElement>().preferredHeight = 64f;
        HorizontalLayoutGroup layout = row.AddComponent<HorizontalLayoutGroup>();
        layout.spacing = 6f;
        layout.childControlHeight = true;
        layout.childControlWidth = false;
        layout.childForceExpandHeight = true;
        layout.childForceExpandWidth = false;

        GameObject schoolCell = Cell(school.ToString(), row.transform,
            PerkSchoolVisuals.SchoolColor(school), 130f);
        TMP_Text schoolName = Text(school.ToString().ToUpperInvariant(), schoolCell.transform,
            16f, Color.white, TextAlignmentOptions.TopLeft);
        schoolName.fontStyle = FontStyles.Bold;
        Stretch(schoolName.rectTransform, 8f);
        schoolName.margin = new Vector4(0f, 4f, 0f, 24f);
        TMP_Text line = Text(CatalogData.SchoolLine(school), schoolCell.transform,
            9.5f, Color.white, TextAlignmentOptions.BottomLeft);
        line.enableWordWrapping = true;
        Stretch(line.rectTransform, 8f);
        line.margin = new Vector4(0f, 28f, 0f, 0f);

        foreach (CatalogPerkEntry perk in CatalogData.Perks.Where(value => value.school == school))
        {
            bool discovered = setup && setup.DiscoveredPerks.Contains(perk.id);
            Color color = discovered
                ? (perk.special ? PerkSchoolVisuals.SpecialColor : PerkSchoolVisuals.Tint(school, 1))
                : Unknown;
            GameObject cell = Cell(discovered ? perk.label : "Unknown", row.transform, color, 130f);
            string label = discovered ? perk.label : "?  UNKNOWN";
            TMP_Text text = Text(label, cell.transform, 11.5f, Ink, TextAlignmentOptions.Center);
            text.fontStyle = FontStyles.Bold;
            text.enableWordWrapping = true;
            Stretch(text.rectTransform, 7f);
            if (discovered && perk.special)
            {
                TMP_Text special = Text("SPECIAL", cell.transform, 8.5f, Ink,
                    TextAlignmentOptions.Bottom);
                special.fontStyle = FontStyles.Bold;
                Stretch(special.rectTransform, 5f);
                special.margin = new Vector4(0f, 42f, 0f, 0f);
                text.margin = new Vector4(0f, 0f, 0f, 14f);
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
