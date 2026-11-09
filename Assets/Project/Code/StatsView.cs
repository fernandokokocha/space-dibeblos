using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class StatsView : MonoBehaviour
{
    private static readonly Color Ink = new Color32(41, 35, 49, 255);
    private static readonly Color Night = new Color32(32, 42, 66, 255);
    private static readonly Color Paper = new Color32(249, 246, 238, 255);
    private static readonly Color Yellow = new Color32(245, 211, 102, 255);
    private static readonly Color Pink = new Color32(238, 169, 190, 255);
    private static readonly Color Muted = new Color32(92, 83, 108, 255);

    private RectTransform content;
    private Action close;

    public static StatsView Create(Transform parent, Action onClose = null)
    {
        GameObject root = Rect("Shared stats view", parent, Vector2.zero, Vector2.zero);
        RectTransform rect = root.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        StatsView view = root.AddComponent<StatsView>();
        view.close = onClose;
        view.Build();
        return view;
    }

    public void Render(StatsViewData data)
    {
        for (int i = content.childCount - 1; i >= 0; i--)
        {
            GameObject child = content.GetChild(i).gameObject;
            if (Application.isPlaying) Destroy(child);
            else DestroyImmediate(child);
        }

        foreach (StatsViewSection section in data.Sections)
        {
            AddHeader(section.Heading);
            foreach (StatsViewRow row in section.Rows)
                AddRow(row);
        }
        Canvas.ForceUpdateCanvases();
    }

    private void Build()
    {
        gameObject.AddComponent<Image>().color = Night;
        GameObject window = Rect("Stats window", transform, Vector2.zero, Vector2.zero);
        RectTransform windowRect = window.GetComponent<RectTransform>();
        windowRect.anchorMin = new Vector2(.04f, .04f);
        windowRect.anchorMax = new Vector2(.96f, .96f);
        windowRect.offsetMin = windowRect.offsetMax = Vector2.zero;
        Image paper = window.AddComponent<Image>();
        paper.color = Paper;
        AddOutline(window, 4f);

        GameObject title = Rect("Title", window.transform, Vector2.zero, new Vector2(0, 72));
        RectTransform titleRect = title.GetComponent<RectTransform>();
        titleRect.anchorMin = new Vector2(0, 1);
        titleRect.anchorMax = Vector2.one;
        titleRect.pivot = new Vector2(.5f, 1);
        titleRect.anchoredPosition = Vector2.zero;
        title.AddComponent<Image>().color = Paper;
        TMP_Text heading = Text("RUN STATS", title.transform, 34, Ink, TextAlignmentOptions.MidlineLeft);
        Stretch(heading.rectTransform, 24, 90, 0, 0);
        heading.fontStyle = FontStyles.Bold;

        Button closeButton = Button("×", title.transform, Pink);
        RectTransform closeRect = closeButton.GetComponent<RectTransform>();
        closeRect.anchorMin = closeRect.anchorMax = new Vector2(1, .5f);
        closeRect.pivot = new Vector2(1, .5f);
        closeRect.anchoredPosition = new Vector2(-12, 0);
        closeRect.sizeDelta = new Vector2(54, 48);
        closeButton.onClick.AddListener(Close);

        GameObject viewport = Rect("Viewport", window.transform, Vector2.zero, Vector2.zero);
        RectTransform viewportRect = viewport.GetComponent<RectTransform>();
        viewportRect.anchorMin = Vector2.zero;
        viewportRect.anchorMax = Vector2.one;
        viewportRect.offsetMin = new Vector2(20, 20);
        viewportRect.offsetMax = new Vector2(-20, -74);
        viewport.AddComponent<Image>().color = Paper;
        viewport.AddComponent<RectMask2D>();

        GameObject contentObject = Rect("Sections", viewport.transform, Vector2.zero, Vector2.zero);
        content = contentObject.GetComponent<RectTransform>();
        content.anchorMin = new Vector2(0, 1);
        content.anchorMax = new Vector2(1, 1);
        content.pivot = new Vector2(.5f, 1);
        content.sizeDelta = Vector2.zero;
        VerticalLayoutGroup layout = contentObject.AddComponent<VerticalLayoutGroup>();
        layout.spacing = 0;
        layout.childControlHeight = true;
        layout.childControlWidth = true;
        layout.childForceExpandHeight = false;
        ContentSizeFitter fitter = contentObject.AddComponent<ContentSizeFitter>();
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        ScrollRect scroll = window.AddComponent<ScrollRect>();
        scroll.viewport = viewportRect;
        scroll.content = content;
        scroll.horizontal = false;
        scroll.movementType = ScrollRect.MovementType.Clamped;
        scroll.scrollSensitivity = 32;
    }

    private void AddHeader(string value)
    {
        GameObject header = Rect(value, content, Vector2.zero, new Vector2(0, 54));
        header.AddComponent<Image>().color = Yellow;
        AddOutline(header, 3f);
        LayoutElement element = header.AddComponent<LayoutElement>();
        element.preferredHeight = 54;
        TMP_Text text = Text(value.ToUpperInvariant(), header.transform, 24, Ink,
            TextAlignmentOptions.MidlineLeft);
        Stretch(text.rectTransform, 16, 16, 0, 0);
        text.fontStyle = FontStyles.Bold;
    }

    private void AddRow(StatsViewRow row)
    {
        GameObject line = Rect(row.Label, content, Vector2.zero, new Vector2(0, 50));
        line.AddComponent<Image>().color = Paper;
        LayoutElement element = line.AddComponent<LayoutElement>();
        element.preferredHeight = 50;

        TMP_Text label = Text(row.Label.ToUpperInvariant(), line.transform, 18, Muted,
            TextAlignmentOptions.MidlineLeft);
        label.fontStyle = FontStyles.Bold;
        RectTransform labelRect = label.rectTransform;
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = new Vector2(.43f, 1);
        labelRect.offsetMin = new Vector2(16, 1);
        labelRect.offsetMax = new Vector2(-8, -1);

        TMP_Text value = Text(row.Value, line.transform, 19, Ink, TextAlignmentOptions.MidlineLeft);
        value.fontStyle = FontStyles.Bold;
        RectTransform valueRect = value.rectTransform;
        valueRect.anchorMin = new Vector2(.43f, 0);
        valueRect.anchorMax = Vector2.one;
        valueRect.offsetMin = new Vector2(8, 1);
        valueRect.offsetMax = new Vector2(-16, -1);
        AreaIconText.Apply(value, row.ShowsAreaIcon);
    }

    private void Close()
    {
        if (close != null) close();
        else gameObject.SetActive(false);
    }

    private static Button Button(string label, Transform parent, Color color)
    {
        GameObject buttonObject = Rect(label, parent, Vector2.zero, new Vector2(54, 48));
        buttonObject.AddComponent<Image>().color = color;
        AddOutline(buttonObject, 3f);
        Button button = buttonObject.AddComponent<Button>();
        TMP_Text text = Text(label, button.transform, 30, Ink, TextAlignmentOptions.Center);
        Stretch(text.rectTransform, 0, 0, 0, 0);
        text.fontStyle = FontStyles.Bold;
        return button;
    }

    private static TMP_Text Text(string value, Transform parent, float size, Color color,
        TextAlignmentOptions alignment)
    {
        GameObject textObject = Rect(value, parent, Vector2.zero, Vector2.zero);
        TMP_Text text = textObject.AddComponent<TextMeshProUGUI>();
        text.text = value;
        text.fontSize = size;
        text.color = color;
        text.alignment = alignment;
        text.enableAutoSizing = false;
        text.enableWordWrapping = false;
        text.overflowMode = TextOverflowModes.Overflow;
        return text;
    }

    private static GameObject Rect(string name, Transform parent, Vector2 position, Vector2 size)
    {
        GameObject result = new GameObject(name, typeof(RectTransform));
        result.layer = 5;
        result.transform.SetParent(parent, false);
        RectTransform rect = result.GetComponent<RectTransform>();
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        return result;
    }

    private static void Stretch(RectTransform rect, float left, float right, float bottom, float top)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = new Vector2(left, bottom);
        rect.offsetMax = new Vector2(-right, -top);
    }

    private static void AddOutline(GameObject target, float width)
    {
        Outline outline = target.AddComponent<Outline>();
        outline.effectColor = Ink;
        outline.effectDistance = new Vector2(width, -width);
        outline.useGraphicAlpha = false;
    }
}
