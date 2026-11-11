using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public static class UiPalette
{
    public static readonly Color Paper = new Color32(245, 245, 245, 255);
    public static readonly Color Ink = new Color32(50, 50, 50, 255);
    public static readonly Color Shade = new Color(0f, 0f, 0f, .78f);
    public static readonly Color Yellow = new Color32(255, 232, 135, 255);
    public static readonly Color Pink = new Color32(240, 166, 195, 255);
    public static readonly Color Win = new Color32(107, 232, 144, 255);
    public static readonly Color Lose = new Color32(215, 141, 148, 255);

    public static readonly Color Hero = new Color32(92, 218, 255, 255);
    public static readonly Color Weapon = new Color32(255, 194, 74, 255);
    public static readonly Color Item = new Color32(199, 126, 255, 255);

    public static readonly Color Unknown = new Color32(196, 196, 203, 255);
    public static readonly Color Card = Color.white;
    public static readonly Color Untinted = Color.white;
    public static readonly Color Special = PerkSchoolVisuals.SpecialColor;

    public static Color School(PerkSchool school) => PerkSchoolVisuals.Tint(school, 1);
    public static Color PaleSchool(PerkSchool school) => PerkSchoolVisuals.Tint(school, 2);
    public static Color Perk(IPerk perk) => PerkSchoolVisuals.PerkColor(perk);
}

public static class UiBlocks
{
    public const float TextSize = 18f;
    public const float SmallSize = 12f;
    public const float TitleSize = 20f;
    public const float ButtonHeight = 42f;
    public const float LineHeight = 30f;
    public const float HeaderHeight = 40f;
    public const float CloseSize = 28f;
    public const float Edge = .5f;
    public const float ShineHeight = 1.5f;
    public const float Inset = 1.5f;
    public const float Gap = 8f;
    public const float ScrollbarWidth = 8f;
    public const int Padding = 16;

    private static TMP_FontAsset font;

    public static TMP_FontAsset Font => font
        ? font
        : font = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");

    public static GameObject Overlay(Transform parent, string name, bool dim = false)
    {
        GameObject root = Rect(name, parent);
        Stretch((RectTransform)root.transform);
        Image catcher = root.AddComponent<Image>();
        catcher.color = dim ? UiPalette.Shade : Color.clear;
        catcher.raycastTarget = dim;
        return root;
    }

    public static RectTransform Window(Transform parent, string name)
    {
        GameObject root = Rect(name, parent);
        root.AddComponent<Image>().color = UiPalette.Paper;
        AddEdge(root);
        VerticalLayoutGroup layout = root.AddComponent<VerticalLayoutGroup>();
        layout.childControlWidth = layout.childControlHeight = true;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = false;
        return (RectTransform)root.transform;
    }

    public static RectTransform Header(RectTransform window, string title, UnityAction close = null)
    {
        GameObject root = Rect("Header", window);
        root.AddComponent<Image>().color = UiPalette.Yellow;
        AddEdge(root);
        root.AddComponent<LayoutElement>().minHeight = HeaderHeight;
        HorizontalLayoutGroup layout = Horizontal(root);
        int closeRoom = close == null ? 0 : (int)(CloseSize + Gap);
        layout.padding = new RectOffset(Padding, Padding + closeRoom, 0, 0);

        TMP_Text heading = Label(root.transform, title, TitleSize);
        heading.name = "Title";
        heading.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;
        if (close != null) CloseButton(root.transform, close);
        return (RectTransform)root.transform;
    }

    private static void CloseButton(Transform header, UnityAction close)
    {
        Button button = Button(header, "×", UiPalette.Pink);
        button.GetComponent<LayoutElement>().ignoreLayout = true;
        button.GetComponentInChildren<TMP_Text>().margin = Vector4.zero;
        RectTransform rect = (RectTransform)button.transform;
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(1f, .5f);
        rect.anchoredPosition = new Vector2(-(HeaderHeight - CloseSize) / 2f, 0f);
        rect.sizeDelta = Vector2.one * CloseSize;
        button.onClick.AddListener(close);
    }

    public static RectTransform Body(RectTransform window)
    {
        GameObject root = Rect("Body", window);
        root.AddComponent<LayoutElement>().flexibleHeight = 1f;
        VerticalLayoutGroup layout = root.AddComponent<VerticalLayoutGroup>();
        layout.padding = new RectOffset(Padding, Padding, Padding, Padding);
        layout.spacing = Gap;
        layout.childControlWidth = layout.childControlHeight = true;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = false;
        return (RectTransform)root.transform;
    }

    public static RectTransform Row(Transform parent, string label)
    {
        GameObject root = Rect($"Row {label}", parent);
        LayoutElement size = root.AddComponent<LayoutElement>();
        size.minHeight = LineHeight;
        size.flexibleWidth = 1f;
        Horizontal(root);
        TMP_Text text = Label(root.transform, label);
        text.enableWordWrapping = true;
        text.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;
        return (RectTransform)root.transform;
    }

    public static TMP_Text Row(Transform parent, string label, string value)
    {
        TMP_Text text = Label(Row(parent, label), value, TextSize, TextAlignmentOptions.Right);
        text.gameObject.AddComponent<LayoutElement>().minWidth = text.preferredWidth;
        return text;
    }

    public static RectTransform Section(Transform parent, string title)
    {
        RectTransform space = Column(parent, title);
        space.GetComponent<VerticalLayoutGroup>().padding = new RectOffset(0, 0, Padding, 0);
        RectTransform card = Column(space, "Card");
        card.gameObject.AddComponent<Image>().color = UiPalette.Card;
        AddEdge(card.gameObject);
        card.GetComponent<VerticalLayoutGroup>().padding = new RectOffset(Padding, Padding, (int)Gap, (int)Gap);
        Title(card, title);
        return card;
    }

    public static TMP_Text Title(Transform parent, string title)
    {
        TMP_Text text = Label(parent, title, TitleSize);
        text.name = "Title";
        return text;
    }

    public static RectTransform Column(Transform parent, string name, float spacing = 0f)
    {
        GameObject root = Rect(name, parent);
        root.AddComponent<LayoutElement>().flexibleWidth = 1f;
        VerticalLayoutGroup layout = root.AddComponent<VerticalLayoutGroup>();
        layout.spacing = spacing;
        layout.childControlWidth = layout.childControlHeight = true;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = false;
        return (RectTransform)root.transform;
    }

    public static RectTransform Cell(Transform parent, string name, Color fill)
    {
        GameObject root = Rect(name, parent);
        root.AddComponent<Image>().color = fill;
        AddEdge(root);
        HorizontalLayoutGroup layout = Horizontal(root);
        layout.padding = new RectOffset((int)Gap, (int)Gap, (int)(Gap / 2f), (int)(Gap / 2f));
        layout.spacing = Padding;
        return (RectTransform)root.transform;
    }

    public static Image Picture(Transform parent, Sprite sprite, Color tint, float size)
    {
        Image image = Rect("Picture", parent).AddComponent<Image>();
        image.sprite = sprite;
        image.color = tint;
        image.preserveAspect = true;
        image.raycastTarget = false;
        LayoutElement box = image.gameObject.AddComponent<LayoutElement>();
        box.minWidth = box.preferredWidth = box.minHeight = box.preferredHeight = size;
        return image;
    }

    public static Button[] Tabs(Transform parent, params string[] labels)
    {
        GameObject root = Rect("Tabs", parent);
        Horizontal(root).spacing = -2f * Inset;
        var tabs = new Button[labels.Length];
        for (int i = 0; i < labels.Length; i++) tabs[i] = Button(root.transform, labels[i]);
        return tabs;
    }

    public static void Pick(Button picked, params Button[] others)
    {
        Fill(picked, UiPalette.Yellow);
        foreach (Button other in others) Fill(other, UiPalette.Paper);
    }

    public static void Fill(Button button, Color fill)
    {
        button.targetGraphic.color = fill;
        button.targetGraphic.transform.Find("Shine").GetComponent<Image>().color = Shine(fill);
    }

    public static RectTransform List(Transform parent, string name)
    {
        GameObject root = Rect(name, parent);
        root.AddComponent<LayoutElement>().flexibleHeight = 1f;
        ScrollRect scroll = root.AddComponent<ScrollRect>();
        scroll.horizontal = false;
        scroll.movementType = ScrollRect.MovementType.Clamped;
        scroll.scrollSensitivity = 32f;

        GameObject viewport = Rect("Viewport", root.transform);
        Stretch((RectTransform)viewport.transform);
        viewport.AddComponent<Image>().color = Color.clear;
        viewport.AddComponent<RectMask2D>();

        GameObject content = Rect("Rows", viewport.transform);
        RectTransform rows = (RectTransform)content.transform;
        rows.anchorMin = new Vector2(0f, 1f);
        rows.anchorMax = Vector2.one;
        rows.pivot = new Vector2(.5f, 1f);
        rows.sizeDelta = Vector2.zero;
        VerticalLayoutGroup layout = content.AddComponent<VerticalLayoutGroup>();
        layout.spacing = -2f * Inset;
        layout.childControlWidth = layout.childControlHeight = true;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = false;
        content.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        scroll.viewport = (RectTransform)viewport.transform;
        scroll.content = rows;
        scroll.verticalScrollbar = VerticalScrollbar(root.transform);
        scroll.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHideAndExpandViewport;
        scroll.verticalScrollbarSpacing = Gap;
        return rows;
    }

    public static Scrollbar VerticalScrollbar(Transform list)
    {
        GameObject root = Rect("Scrollbar", list);
        RectTransform rect = (RectTransform)root.transform;
        rect.anchorMin = new Vector2(1f, 0f);
        rect.anchorMax = Vector2.one;
        rect.pivot = new Vector2(1f, .5f);
        rect.sizeDelta = new Vector2(ScrollbarWidth, 0f);
        root.AddComponent<Image>().color = UiPalette.Paper;
        AddEdge(root);

        GameObject track = Rect("Sliding area", root.transform);
        Stretch((RectTransform)track.transform);
        Image handle = Rect("Handle", track.transform).AddComponent<Image>();
        handle.color = UiPalette.Ink;
        Stretch(handle.rectTransform);

        Scrollbar bar = root.AddComponent<Scrollbar>();
        bar.targetGraphic = handle;
        bar.handleRect = handle.rectTransform;
        bar.direction = Scrollbar.Direction.BottomToTop;
        return bar;
    }

    public static TMP_Text Banner(Transform parent, string message, Color fill)
    {
        GameObject root = Rect("Banner", parent);
        root.AddComponent<Image>().color = fill;
        AddEdge(root);
        root.AddComponent<LayoutElement>().minHeight = HeaderHeight;
        TMP_Text text = Label(root.transform, message, TitleSize, TextAlignmentOptions.Center);
        Stretch(text.rectTransform);
        text.margin = new Vector4(Padding, 0f, Padding, 0f);
        return text;
    }

    public static Button Button(Transform parent, string label) =>
        Button(parent, label, UiPalette.Paper);

    public static Button Button(Transform parent, string label, Color fill, float width = 0f,
        float textSize = TextSize)
    {
        GameObject root = Rect($"Button {label}", parent);
        LayoutElement size = root.AddComponent<LayoutElement>();
        size.minHeight = size.preferredHeight = ButtonHeight;
        if (width > 0f) size.minWidth = size.preferredWidth = width;

        Image face = Rect("Face", root.transform).AddComponent<Image>();
        face.color = fill;
        Stretch(face.rectTransform, Inset);
        AddEdge(face.gameObject);

        Image shine = Rect("Shine", face.transform).AddComponent<Image>();
        shine.color = Shine(fill);
        shine.raycastTarget = false;
        Place(shine.rectTransform, new Vector2(0f, 1f), Vector2.one, new Vector2(0f, ShineHeight));

        Button button = root.AddComponent<Button>();
        button.targetGraphic = face;
        button.colors = Tints;

        TMP_Text text = Label(root.transform, label, textSize, TextAlignmentOptions.Center);
        Stretch(text.rectTransform);
        text.margin = new Vector4(Padding, 0f, Padding, 0f);
        if (width <= 0f) size.minWidth = size.preferredWidth = text.preferredWidth + 2f * Padding;
        return button;
    }

    public static void KeepFillWhenDisabled(Button button)
    {
        ColorBlock tints = Tints;
        tints.disabledColor = tints.normalColor;
        button.colors = tints;
    }

    public static TMP_Text Label(Transform parent, string value, float size = TextSize,
        TextAlignmentOptions alignment = TextAlignmentOptions.Left)
    {
        TextMeshProUGUI text = Rect("Label", parent).AddComponent<TextMeshProUGUI>();
        text.font = Font;
        text.text = value;
        text.fontSize = size;
        text.fontStyle = FontStyles.Normal;
        text.color = UiPalette.Ink;
        text.alignment = alignment;
        text.enableAutoSizing = false;
        text.enableWordWrapping = false;
        text.overflowMode = TextOverflowModes.Overflow;
        text.raycastTarget = false;
        return text;
    }

    private static Color Shine(Color fill) => new Color(
        Mathf.Min(1f, fill.r / UiPalette.Paper.r), Mathf.Min(1f, fill.g / UiPalette.Paper.g),
        Mathf.Min(1f, fill.b / UiPalette.Paper.b), fill.a);

    private static ColorBlock Tints => new ColorBlock
    {
        normalColor = Color.white,
        highlightedColor = new Color(.96f, .96f, .96f, 1f),
        pressedColor = new Color(.78f, .78f, .78f, 1f),
        selectedColor = new Color(.96f, .96f, .96f, 1f),
        disabledColor = new Color(.78f, .78f, .78f, .5f),
        colorMultiplier = 1f,
        fadeDuration = .1f
    };

    private static HorizontalLayoutGroup Horizontal(GameObject root)
    {
        HorizontalLayoutGroup layout = root.AddComponent<HorizontalLayoutGroup>();
        layout.spacing = Gap;
        layout.childAlignment = TextAnchor.MiddleLeft;
        layout.childControlWidth = layout.childControlHeight = true;
        layout.childForceExpandWidth = layout.childForceExpandHeight = false;
        return layout;
    }

    public static void Paint(GameObject target, Color fill)
    {
        Image image = target.GetComponent<Image>();
        if (!image) image = target.AddComponent<Image>();
        image.sprite = null;
        image.type = Image.Type.Simple;
        image.color = fill;
        if (!target.GetComponent<Outline>()) AddEdge(target);
    }

    public static void Hairline(GameObject target) => AddEdge(target);

    private static void AddEdge(GameObject target)
    {
        Outline outline = target.AddComponent<Outline>();
        outline.effectColor = UiPalette.Ink;
        outline.effectDistance = new Vector2(Edge, -Edge);
        outline.useGraphicAlpha = false;
    }

    private static GameObject Rect(string name, Transform parent)
    {
        GameObject root = new GameObject(name, typeof(RectTransform));
        root.layer = 5;
        root.transform.SetParent(parent, false);
        return root;
    }

    private static void Stretch(RectTransform rect, float inset = 0f)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.one * inset;
        rect.offsetMax = -Vector2.one * inset;
    }

    private static void Place(RectTransform rect, Vector2 anchorMin, Vector2 anchorMax, Vector2 size)
    {
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.pivot = new Vector2(.5f, 1f);
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = size;
    }
}
