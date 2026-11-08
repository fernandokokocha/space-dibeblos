using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class MainMenuView : MonoBehaviour
{
    private static readonly Color Night = new Color32(18, 22, 40, 255);
    private static readonly Color Ink = new Color32(32, 25, 54, 255);
    private static readonly Color Line = new Color32(23, 17, 38, 255);
    private static readonly Color Paper = Color.white;
    private static readonly Color Blue = new Color32(92, 218, 255, 255);
    private static readonly Color Yellow = new Color32(255, 232, 135, 255);
    private static readonly Color Pink = new Color32(240, 166, 195, 255);

    private Action play;
    private Action history;
    private GameObject hub;
    private GameObject settings;
    private TMP_Text soundStatus;
    private TMP_Text footer;

    public static MainMenuView Create(Transform parent, Action onPlay, Action onHistory)
    {
        GameObject root = Rect("Quad main menu", parent);
        RectTransform rect = root.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        MainMenuView view = root.AddComponent<MainMenuView>();
        view.play = onPlay;
        view.history = onHistory;
        view.Build();
        return view;
    }

    public void SetVisible(bool value) => gameObject.SetActive(value);

    private void Build()
    {
        gameObject.AddComponent<Image>().color = Night;
        hub = Rect("Hub", transform);
        Stretch(hub.GetComponent<RectTransform>());

        TMP_Text space = Text("SPACE", hub.transform, 18f, Color.white,
            TextAlignmentOptions.BottomLeft);
        Place(space.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
            new Vector2(42f, -80f), new Vector2(235f, 26f), new Vector2(0f, 1f));
        space.fontStyle = FontStyles.Bold;
        space.characterSpacing = 12f;

        TMP_Text title = Text("QUAD\nBEBLOS", hub.transform, 58f, Color.white,
            TextAlignmentOptions.TopLeft);
        Place(title.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
            new Vector2(42f, -82f), new Vector2(270f, 128f), new Vector2(0f, 1f));
        title.fontStyle = FontStyles.Bold;
        title.lineSpacing = -18f;

        Transform buttons = Rect("Destinations", hub.transform).transform;
        Place((RectTransform)buttons, new Vector2(0f, 1f), new Vector2(0f, 1f),
            new Vector2(42f, -222f), new Vector2(235f, 270f), new Vector2(0f, 1f));
        VerticalLayoutGroup layout = buttons.gameObject.AddComponent<VerticalLayoutGroup>();
        layout.spacing = 8f;
        layout.childControlHeight = true;
        layout.childControlWidth = true;
        layout.childForceExpandHeight = false;
        layout.childForceExpandWidth = true;

        Button playButton = Button("PLAY", buttons, Blue, 54f);
        playButton.GetComponent<LayoutElement>().preferredHeight = 54f;
        playButton.GetComponentInChildren<TMP_Text>().fontSize = 27f;
        playButton.onClick.AddListener(() => play());

        Button catalog = Button("CATALOG", buttons, Paper, 38f);
        ColorBlock catalogColors = catalog.colors;
        catalogColors.disabledColor = Paper;
        catalog.colors = catalogColors;
        catalog.interactable = false;
        Button historyButton = Button("RUN HISTORY", buttons, Paper, 38f);
        historyButton.onClick.AddListener(() => history());
        Button settingsButton = Button("SETTINGS", buttons, Paper, 38f);
        settingsButton.onClick.AddListener(OpenSettings);
        Button quitButton = Button("QUIT", buttons, Paper, 38f);
        quitButton.onClick.AddListener(() => StartCoroutine(QuitAfterClick()));

        footer = Text(string.Empty, hub.transform, 12f, Color.white,
            TextAlignmentOptions.BottomLeft);
        footer.fontStyle = FontStyles.Bold;
        Place(footer.rectTransform, Vector2.zero, Vector2.zero, new Vector2(12f, 10f),
            new Vector2(360f, 28f), Vector2.zero);
        UpdateFooter();
        BuildSettings();
    }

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

        TMP_Text eyebrow = Text("SPACE QUADBEBLOS", window.transform, 13f, Ink,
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

    private void OpenSettings()
    {
        hub.SetActive(false);
        settings.SetActive(true);
        UpdateSoundStatus();
    }

    private void CloseSettings()
    {
        settings.SetActive(false);
        hub.SetActive(true);
        UpdateFooter();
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

    private void UpdateFooter()
    {
        footer.text = $"v {Application.version}  ·  SOUND {(AudioListener.volume > 0f ? "ON" : "OFF")}";
    }

    private System.Collections.IEnumerator QuitAfterClick()
    {
        yield return null;
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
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
