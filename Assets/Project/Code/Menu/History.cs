using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class History : MonoBehaviour
{
    private static readonly Color Ink = new Color32(32, 25, 54, 255);
    private static readonly Color Line = new Color32(23, 17, 38, 255);
    private static readonly Color Paper = Color.white;
    private static readonly Color Yellow = new Color32(255, 232, 135, 255);
    private static readonly Color Pink = new Color32(240, 166, 195, 255);
    private static readonly Color Win = new Color32(107, 232, 144, 255);
    private static readonly Color Lose = new Color32(215, 141, 148, 255);

    public GameHistory games;
    public GameObject row1;
    public GameObject content;

    private GameObject listPanel;
    private RunSummaryView summary;
    private Action onBack;

    public void Show() => Show(null);

    public void Show(Action back)
    {
        onBack = back;
        Canvas canvas = GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.overrideSorting = true;
        DrawOrder.Put(canvas, DrawOrder.Panels);
        foreach (Transform child in transform)
            child.gameObject.SetActive(false);
        BuildList();
    }

    private void BuildList()
    {
        listPanel = Rect("Run history screen", transform);
        Stretch(listPanel.GetComponent<RectTransform>());
        Image historyOutside = listPanel.AddComponent<Image>();
        historyOutside.color = Color.clear;
        historyOutside.raycastTarget = false;

        GameObject window = Rect("History window", listPanel.transform);
        RectTransform windowRect = window.GetComponent<RectTransform>();
        MenuWindowFrame.Apply(windowRect, MenuWindowFrame.HistorySize);
        window.AddComponent<Image>().color = Paper;
        AddOutline(window, 4f);

        GameObject header = Rect("Header", window.transform);
        RectTransform headerRect = header.GetComponent<RectTransform>();
        headerRect.anchorMin = new Vector2(0f, 1f);
        headerRect.anchorMax = Vector2.one;
        headerRect.pivot = new Vector2(.5f, 1f);
        headerRect.sizeDelta = new Vector2(0f, 74f);
        headerRect.anchoredPosition = Vector2.zero;
        header.AddComponent<Image>().color = Yellow;

        TMP_Text title = Text("RUN HISTORY", header.transform, 31f, Ink,
            TextAlignmentOptions.MidlineLeft);
        title.fontStyle = FontStyles.Bold;
        SetOffsets(title.rectTransform, 20f, 85f, 0f, 0f);

        Button close = Button("×", header.transform, Pink, 50f);
        RectTransform closeRect = close.GetComponent<RectTransform>();
        closeRect.anchorMin = closeRect.anchorMax = new Vector2(1f, .5f);
        closeRect.pivot = new Vector2(1f, .5f);
        closeRect.anchoredPosition = new Vector2(-12f, 0f);
        closeRect.sizeDelta = new Vector2(54f, 50f);
        close.GetComponentInChildren<TMP_Text>().fontSize = 28f;
        close.onClick.AddListener(CloseHistory);

        GameObject viewport = Rect("Viewport", window.transform);
        RectTransform viewportRect = viewport.GetComponent<RectTransform>();
        viewportRect.anchorMin = Vector2.zero;
        viewportRect.anchorMax = Vector2.one;
        viewportRect.offsetMin = new Vector2(22f, 22f);
        viewportRect.offsetMax = new Vector2(-22f, -88f);
        viewport.AddComponent<Image>().color = Paper;
        viewport.AddComponent<RectMask2D>();

        GameObject rows = Rect("Runs", viewport.transform);
        RectTransform rowsRect = rows.GetComponent<RectTransform>();
        rowsRect.anchorMin = new Vector2(0f, 1f);
        rowsRect.anchorMax = Vector2.one;
        rowsRect.pivot = new Vector2(.5f, 1f);
        rowsRect.sizeDelta = Vector2.zero;
        VerticalLayoutGroup layout = rows.AddComponent<VerticalLayoutGroup>();
        layout.spacing = 8f;
        layout.childControlWidth = true;
        layout.childControlHeight = true;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = false;
        ContentSizeFitter fitter = rows.AddComponent<ContentSizeFitter>();
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        if (games.runs.Count == 0)
        {
            GameObject empty = Rect("No runs", rows.transform);
            empty.AddComponent<LayoutElement>().preferredHeight = 80f;
            TMP_Text message = Text("NO RUNS YET · THE MOBS ARE GETTING BORED", empty.transform,
                20f, Ink, TextAlignmentOptions.Center);
            message.fontStyle = FontStyles.Bold;
            Stretch(message.rectTransform, 8f);
        }
        else
        {
            for (int i = games.runs.Count - 1; i >= 0; i--)
                AddRun(rows.transform, games.runs[i], i + 1);
        }

        ScrollRect scroll = window.AddComponent<ScrollRect>();
        scroll.viewport = viewportRect;
        scroll.content = rowsRect;
        scroll.horizontal = false;
        scroll.movementType = ScrollRect.MovementType.Clamped;
        scroll.scrollSensitivity = 32f;
    }

    private void AddRun(Transform parent, Run run, int runNumber)
    {
        Color normal = run.success ? Win : Lose;
        Button button = Button(RunSummaryView.HistoryLabel(runNumber, run), parent,
            normal, 116f);
        button.GetComponent<LayoutElement>().preferredHeight = 116f;
        TMP_Text label = button.GetComponentInChildren<TMP_Text>();
        label.fontSize = 15f;
        label.lineSpacing = -8f;
        label.alignment = TextAlignmentOptions.MidlineLeft;
        SetOffsets(label.rectTransform, 16f, 16f, 8f, 8f);
        ColorBlock colors = button.colors;
        colors.normalColor = normal;
        colors.highlightedColor = Yellow;
        colors.pressedColor = Pink;
        colors.selectedColor = Yellow;
        colors.disabledColor = new Color32(184, 176, 191, 255);
        colors.colorMultiplier = 1f;
        colors.fadeDuration = .08f;
        button.colors = colors;
        button.onClick.AddListener(() => ShowSummary(run, runNumber));
    }

    private void ShowSummary(Run run, int runNumber)
    {
        listPanel.SetActive(false);
        summary = RunSummaryView.Show(run, BackToList, "< HISTORY", transform, runNumber);
        Canvas summaryCanvas = summary.GetComponent<Canvas>();
        DrawOrder.Put(summaryCanvas, DrawOrder.Panels, 10);
        summary.transform.SetAsLastSibling();
    }

    private void BackToList()
    {
        if (summary)
        {
            if (Application.isPlaying) Destroy(summary.gameObject);
            else DestroyImmediate(summary.gameObject);
        }
        listPanel.SetActive(true);
    }

    private void CloseHistory()
    {
        if (onBack != null) onBack();
        else Destroy(gameObject);
    }

    private static Button Button(string label, Transform parent, Color color, float height)
    {
        GameObject root = Rect(label, parent);
        root.AddComponent<Image>().color = color;
        AddOutline(root, 3f);
        LayoutElement element = root.AddComponent<LayoutElement>();
        element.preferredHeight = height;
        Button button = root.AddComponent<Button>();
        button.targetGraphic = root.GetComponent<Image>();
        TMP_Text text = Text(label, root.transform, 18f, Ink, TextAlignmentOptions.Center);
        text.fontStyle = FontStyles.Bold;
        Stretch(text.rectTransform, 8f);
        return button;
    }

    private static TMP_Text Text(string value, Transform parent, float size, Color color,
        TextAlignmentOptions alignment)
    {
        GameObject root = Rect(value, parent);
        TMP_Text text = root.AddComponent<TextMeshProUGUI>();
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

    private static void Stretch(RectTransform rect, float inset = 0f)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.one * inset;
        rect.offsetMax = -Vector2.one * inset;
    }

    private static void SetOffsets(RectTransform rect, float left, float right, float bottom, float top)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = new Vector2(left, bottom);
        rect.offsetMax = new Vector2(-right, -top);
    }

    private static void AddOutline(GameObject target, float width)
    {
        Outline outline = target.AddComponent<Outline>();
        outline.effectColor = Line;
        outline.effectDistance = new Vector2(width, -width);
        outline.useGraphicAlpha = false;
    }
}
