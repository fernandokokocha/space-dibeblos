using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class MainMenuView : MonoBehaviour
{
    private static readonly Color Ink = new Color32(32, 25, 54, 255);
    private static readonly Color Line = new Color32(23, 17, 38, 255);
    private static readonly Color Paper = Color.white;
    private static readonly Color Yellow = new Color32(255, 232, 135, 255);
    private static readonly Color Pink = new Color32(240, 166, 195, 255);

    private GameObject settings;
    private TMP_Text soundStatus;

    private void BuildSettings()
    {
        settings = Rect("Settings", transform);
        Stretch(settings.GetComponent<RectTransform>());
        Image settingsOutside = settings.AddComponent<Image>();
        settingsOutside.color = Color.clear;
        settingsOutside.raycastTarget = false;

        GameObject window = Rect("Settings window", settings.transform);
        MenuWindowFrame.Apply(window.GetComponent<RectTransform>(), MenuWindowFrame.SettingsSize);
        window.AddComponent<Image>().color = Paper;
        AddOutline(window, 4f);

        GameObject header = Rect("Header", window.transform);
        Place(header.GetComponent<RectTransform>(), new Vector2(0f, 1f), Vector2.one,
            Vector2.zero, new Vector2(0f, 74f), new Vector2(.5f, 1f));
        header.AddComponent<Image>().color = Yellow;

        TMP_Text heading = Text("SETTINGS", header.transform, 31f, Ink,
            TextAlignmentOptions.MidlineLeft);
        heading.fontStyle = FontStyles.Bold;
        heading.rectTransform.anchorMin = Vector2.zero;
        heading.rectTransform.anchorMax = Vector2.one;
        heading.rectTransform.offsetMin = new Vector2(20f, 0f);
        heading.rectTransform.offsetMax = new Vector2(-85f, 0f);

        Button close = Button("×", header.transform, Pink, 50f);
        Place(close.GetComponent<RectTransform>(), new Vector2(1f, .5f),
            new Vector2(1f, .5f), new Vector2(-12f, 0f), new Vector2(54f, 50f),
            new Vector2(1f, .5f));
        close.GetComponentInChildren<TMP_Text>().fontSize = 28f;
        close.onClick.AddListener(CloseSettings);

        Button sound = Button("", window.transform, Yellow, 62f);
        Place(sound.GetComponent<RectTransform>(), new Vector2(.5f, .5f), new Vector2(.5f, .5f),
            new Vector2(0f, -18f), new Vector2(320f, 62f), Vector2.one * .5f);
        soundStatus = sound.GetComponentInChildren<TMP_Text>();
        soundStatus.fontSize = 22f;
        sound.onClick.AddListener(ToggleSound);

        settings.SetActive(false);
    }

    public static MainMenuView CreateSettingsOverlay(Transform parent)
    {
        GameObject root = Rect("Menu settings overlay", parent);
        RectTransform rect = root.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        MainMenuView view = root.AddComponent<MainMenuView>();
        view.BuildSettings();
        return view;
    }

    public void ToggleSettings()
    {
        bool open = !settings.activeSelf;
        settings.SetActive(open);
        if (open)
        {
            transform.SetAsLastSibling();
            UpdateSoundStatus();
        }
    }

    private void CloseSettings()
    {
        settings.SetActive(false);
    }

    private void ToggleSound()
    {
        AudioListener.volume = AudioListener.volume > 0f ? 0f : 1f;
        UpdateSoundStatus();
    }

    private void UpdateSoundStatus()
    {
        soundStatus.text = AudioListener.volume > 0f ? "SOUND  ON" : "SOUND  OFF";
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
        TMP_Text text = Text(label, root.transform, 19f, Ink, TextAlignmentOptions.Center);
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
        GameObject root = new GameObject(name, typeof(RectTransform));
        root.layer = 5;
        root.transform.SetParent(parent, false);
        return root;
    }

    private static void AddOutline(GameObject target, float width)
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

public static class MenuWindowFrame
{
    public static readonly Vector2 SettingsSize = new Vector2(420f, 280f);
    public static readonly Vector2 HistorySize = new Vector2(430f, 420f);
    public static readonly Vector2 SummarySize = new Vector2(450f, 470f);
    public static readonly Vector2 CatalogSize = new Vector2(450f, 510f);
    public static readonly Vector2 Center = new Vector2(170f, 0f);

    public static void Apply(RectTransform rect, Vector2 size)
    {
        rect.anchorMin = rect.anchorMax = rect.pivot = Vector2.one * .5f;
        rect.anchoredPosition = Center;
        rect.sizeDelta = size;
    }
}
