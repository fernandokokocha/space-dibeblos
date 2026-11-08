using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class MainMenuView : MonoBehaviour
{
    private static readonly Color Night = new Color32(18, 22, 40, 255);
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
        settings.AddComponent<Image>().color = Night;

        GameObject window = Rect("Settings window", settings.transform);
        Place(window.GetComponent<RectTransform>(), Vector2.one * .5f, Vector2.one * .5f,
            Vector2.zero, new Vector2(460f, 270f), Vector2.one * .5f);
        window.AddComponent<Image>().color = Paper;
        AddOutline(window, 4f);

        TMP_Text eyebrow = Text("SPACE DIBEBLOS", window.transform, 13f, Ink,
            TextAlignmentOptions.TopLeft);
        eyebrow.fontStyle = FontStyles.Bold;
        Place(eyebrow.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
            new Vector2(24f, -24f), new Vector2(300f, 24f), new Vector2(0f, 1f));
        TMP_Text heading = Text("SETTINGS", window.transform, 34f, Ink,
            TextAlignmentOptions.TopLeft);
        heading.fontStyle = FontStyles.Bold;
        Place(heading.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
            new Vector2(24f, -52f), new Vector2(300f, 48f), new Vector2(0f, 1f));

        Button sound = Button("", window.transform, Yellow, 62f);
        Place(sound.GetComponent<RectTransform>(), new Vector2(.5f, .5f), new Vector2(.5f, .5f),
            new Vector2(-82f, -8f), new Vector2(260f, 62f), Vector2.one * .5f);
        soundStatus = sound.GetComponentInChildren<TMP_Text>();
        soundStatus.fontSize = 22f;
        sound.onClick.AddListener(ToggleSound);

        Button back = Button("< BACK", window.transform, Pink, 48f);
        Place(back.GetComponent<RectTransform>(), new Vector2(.5f, 0f), new Vector2(.5f, 0f),
            new Vector2(-82f, 18f), new Vector2(260f, 48f), new Vector2(.5f, 0f));
        back.onClick.AddListener(CloseSettings);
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

    public void OpenSettings()
    {
        transform.SetAsLastSibling();
        settings.SetActive(true);
        UpdateSoundStatus();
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
