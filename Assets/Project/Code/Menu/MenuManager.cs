using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

public class MenuManager : MonoBehaviour
{
    [SerializeField] public AudioSource audio;
    public GameObject pickHeroPrefab;
    public GameObject historyPrefab;

    [SerializeField] private GameSetup gameSetup;
    [SerializeField] private GameHistory gameHistory;
    private PickHero pickHero;
    private History history;
    private MainMenuView settingsView;
    private CatalogView catalogView;
    private UnityAction togglePlay;
    private UnityAction toggleHistory;

    public void Start()
    {
        ProgressPersistence.Load(gameSetup, gameHistory);
        gameSetup.Clear();
        Canvas canvas = FindObjectOfType<Canvas>();
        settingsView = MainMenuView.CreateSettingsOverlay(canvas.transform);
        catalogView = CatalogView.Create(canvas.transform, gameSetup);
        MenuWindows windows = new MenuWindows();
        togglePlay = windows.Toggle(() => pickHero, OpenPickHero, ClosePickHero);
        toggleHistory = windows.Toggle(() => history, OpenHistory, CloseHistory);
        UnityAction toggleCatalog = windows.Toggle(() => catalogView.IsOpen, catalogView.Open, catalogView.Close);
        UnityAction toggleSettings = windows.Toggle(() => settingsView.IsOpen, settingsView.Open,
            settingsView.Close);
        MenuLayout.Apply(canvas.transform, toggleCatalog, toggleSettings);
        MenuBackgroundCover.Attach(GameObject.Find("Background")?.GetComponent<SpriteRenderer>(),
            Camera.main);
    }

    public void OnPlayClick()
    {
        SoundEffectPlayer.PlayOneShot(audio, SoundEffect.MenuClick);
        togglePlay();
    }

    public void OnHistoryClick()
    {
        SoundEffectPlayer.PlayOneShot(audio, SoundEffect.MenuClick);
        toggleHistory();
    }

    private void OpenPickHero()
    {
        pickHero = Instantiate(pickHeroPrefab, transform.position, Quaternion.identity).GetComponent<PickHero>();
        pickHero.Setup(audio);
        pickHero.OnLoadoutConfirmed += StartGame;
        pickHero.OnBackRequested += OnPlayClick;
    }

    private void ClosePickHero()
    {
        if (pickHero) Destroy(pickHero.gameObject);
        pickHero = null;
    }

    private void OpenHistory()
    {
        history = Instantiate(historyPrefab, transform.position, Quaternion.identity).GetComponent<History>();
        history.Show(OnHistoryClick);
    }

    private void CloseHistory()
    {
        if (history) Destroy(history.gameObject);
        history = null;
    }

    public void OnQuitClick()
    {
        StartCoroutine(DeferQuit());
    }
    public void StartGame(string klass, string weapon, string passiveItem, string passiveItemSlot3)
    {
        gameSetup.klass = klass;
        gameSetup.weapon = weapon;
        gameSetup.passiveItem = passiveItem;
        gameSetup.passiveItemSlot3 = passiveItemSlot3;
        StartCoroutine(DeferPlay());
    }
    public IEnumerator DeferPlay()
    {
        float duration = SoundEffectPlayer.PlayOneShot(audio, SoundEffect.MenuClick);
        yield return new WaitForSeconds(duration);
        SceneManager.LoadScene("Game");
        yield return null;
    }
    public IEnumerator DeferQuit()
    {
        float duration = SoundEffectPlayer.PlayOneShot(audio, SoundEffect.MenuClick);
        yield return new WaitForSeconds(duration);
        QuitApplication();
        yield return null;
    }

    private static void QuitApplication()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}

public static class MenuLayout
{
    public static readonly string[] Entries = { "Play", "Catalog", "History", "Settings", "Quit" };
    public const float ColumnWidth = 300f;
    public static readonly Vector2 ButtonSize = new Vector2(226f, 42f);
    public static readonly Vector2 GameLogoSize = new Vector2(204f, 170f);
    public static readonly Rect GameLogoArt = new Rect(0f, .08f, .95f, .79f);
    public static readonly Vector2 SoftwareLogoSize = new Vector2(110f, 110f);
    public static readonly Vector2 VersionSize = new Vector2(260f, 28f);

    public static void Apply(Transform canvas, UnityAction openCatalog, UnityAction openSettings)
    {
        Transform backdrop = canvas.Find("Backdrop");
        if (!backdrop)
            throw new MissingReferenceException("Menu Canvas must contain its Backdrop panel.");

        Button play = RequiredButton(backdrop, "Button Play");
        Button history = RequiredButton(backdrop, "Button History");
        Button quit = RequiredButton(backdrop, "Button Quit");
        Button catalog = CloneButton(history, "Button Catalog", "Catalog");
        catalog.onClick.AddListener(openCatalog);
        Button settings = CloneButton(history, "Button Settings", "Settings");
        settings.onClick.AddListener(openSettings);

        RectTransform panel = (RectTransform)backdrop;
        panel.anchorMin = new Vector2(0f, 0f);
        panel.anchorMax = new Vector2(0f, 1f);
        panel.pivot = new Vector2(0f, .5f);
        panel.anchoredPosition = Vector2.zero;
        panel.sizeDelta = new Vector2(ColumnWidth, 0f);

        VerticalLayoutGroup layout = backdrop.GetComponent<VerticalLayoutGroup>() ??
            backdrop.gameObject.AddComponent<VerticalLayoutGroup>();
        layout.padding = new RectOffset(8, 8, 8, 8);
        layout.spacing = 8f;
        layout.childAlignment = TextAnchor.UpperCenter;
        layout.childControlWidth = false;
        layout.childControlHeight = true;
        layout.childForceExpandWidth = false;
        layout.childForceExpandHeight = false;

        RectTransform logo = RequiredRect(backdrop, "SD logo");
        ConfigureItem(logo, GameLogoSize, 0);
        logo.GetComponent<RawImage>().uvRect = GameLogoArt;

        Button[] buttons = { play, catalog, history, settings, quit };
        for (int i = 0; i < buttons.Length; i++)
        {
            RectTransform rect = buttons[i].GetComponent<RectTransform>();
            ConfigureItem(rect, ButtonSize, i + 1);
        }

        RectTransform spacer = new GameObject("Flexible space", typeof(RectTransform),
            typeof(LayoutElement)).GetComponent<RectTransform>();
        spacer.SetParent(backdrop, false);
        spacer.SetSiblingIndex(6);
        spacer.GetComponent<LayoutElement>().flexibleHeight = 1f;

        RectTransform badge = RequiredRect(backdrop, "DS image");
        ConfigureItem(badge, SoftwareLogoSize, 7);

        RectTransform version = RequiredRect(backdrop, "Version");
        ConfigureItem(version, VersionSize, 8);
        TMP_Text versionText = version.GetComponent<TMP_Text>();
        versionText.alignment = TextAlignmentOptions.Center;
        versionText.enableWordWrapping = false;

        LayoutRebuilder.ForceRebuildLayoutImmediate(panel);
    }

    public static string[] VisibleEntries(Transform canvas) => canvas.Find("Backdrop")
        .GetComponentsInChildren<Button>(true)
        .OrderByDescending(button => button.GetComponent<RectTransform>().anchoredPosition.y)
        .Select(button => button.GetComponentInChildren<TMP_Text>().text)
        .ToArray();

    private static Button CloneButton(Button source, string objectName, string label)
    {
        GameObject clone = Object.Instantiate(source.gameObject, source.transform.parent);
        clone.name = objectName;
        Button button = clone.GetComponent<Button>();
        button.onClick = new Button.ButtonClickedEvent();
        clone.GetComponentInChildren<TMP_Text>().text = label;
        return button;
    }

    private static Button RequiredButton(Transform parent, string name)
    {
        Transform child = parent.Find(name);
        if (!child || !child.TryGetComponent(out Button button))
            throw new MissingReferenceException($"Menu Backdrop must contain {name}.");
        return button;
    }

    private static RectTransform RequiredRect(Transform parent, string name)
    {
        Transform child = parent.Find(name);
        if (!(child is RectTransform rect))
            throw new MissingReferenceException($"Menu Backdrop must contain {name}.");
        return rect;
    }

    private static void ConfigureItem(RectTransform rect, Vector2 size, int sibling)
    {
        rect.localScale = Vector3.one;
        rect.sizeDelta = size;
        rect.SetSiblingIndex(sibling);
        LayoutElement element = rect.GetComponent<LayoutElement>() ??
            rect.gameObject.AddComponent<LayoutElement>();
        element.minWidth = element.preferredWidth = size.x;
        element.minHeight = element.preferredHeight = size.y;
        element.flexibleWidth = element.flexibleHeight = 0f;
    }
}

public sealed class MenuBackgroundCover : MonoBehaviour
{
    private SpriteRenderer background;
    private Camera targetCamera;
    private float lastAspect = -1f;
    private float lastOrthographicSize = -1f;

    public static float ScaleFor(Vector2 artworkSize, Vector2 viewportSize)
    {
        if (artworkSize.x <= 0f || artworkSize.y <= 0f ||
            viewportSize.x <= 0f || viewportSize.y <= 0f) return 1f;
        return Mathf.Max(viewportSize.x / artworkSize.x, viewportSize.y / artworkSize.y);
    }

    public static void Attach(SpriteRenderer background, Camera camera)
    {
        if (!background || !background.sprite || !camera) return;
        MenuBackgroundCover cover = background.GetComponent<MenuBackgroundCover>() ??
            background.gameObject.AddComponent<MenuBackgroundCover>();
        cover.background = background;
        cover.targetCamera = camera;
        cover.Fit();
    }

    private void LateUpdate()
    {
        if (!targetCamera || (Mathf.Approximately(lastAspect, targetCamera.aspect) &&
            Mathf.Approximately(lastOrthographicSize, targetCamera.orthographicSize))) return;
        Fit();
    }

    private void Fit()
    {
        if (!background || !background.sprite || !targetCamera) return;
        float viewHeight = targetCamera.orthographicSize * 2f;
        Vector2 viewport = new Vector2(viewHeight * targetCamera.aspect, viewHeight);
        Vector2 artwork = background.sprite.bounds.size;
        float scale = ScaleFor(artwork, viewport);
        background.transform.localScale = new Vector3(scale, scale, 1f);
        Vector3 position = background.transform.position;
        background.transform.position = new Vector3(0f, 0f, position.z);
        lastAspect = targetCamera.aspect;
        lastOrthographicSize = targetCamera.orthographicSize;
    }
}
