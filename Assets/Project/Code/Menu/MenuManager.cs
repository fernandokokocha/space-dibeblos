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
    private bool gameSetupOpen = false;
    private bool historyOpen = false;
    public void Start()
    {
        gameSetupOpen = false;
        historyOpen = false;
        ProgressPersistence.Load(gameSetup, gameHistory);
        gameSetup.Clear();
        Canvas canvas = FindObjectOfType<Canvas>();
        settingsView = MainMenuView.CreateSettingsOverlay(canvas.transform);
        MenuLayout.Apply(canvas.transform, settingsView.ToggleSettings);
        MenuEyes.Create(canvas.transform);
    }

    public void OnPlayClick()
    {
        SoundEffectPlayer.PlayOneShot(audio, SoundEffect.MenuClick);
        gameSetupOpen = !gameSetupOpen;
        if (historyOpen) historyOpen = false;
        UpdateWindows();
    }
    public void OnHistoryClick()
    {
        SoundEffectPlayer.PlayOneShot(audio, SoundEffect.MenuClick);
        historyOpen = !historyOpen;
        if (gameSetupOpen) gameSetupOpen = false;
        UpdateWindows();

    }
    private void UpdateWindows()
    {
        if (gameSetupOpen)
        {
            pickHero = Instantiate(pickHeroPrefab, transform.position, Quaternion.identity).GetComponent<PickHero>();
            pickHero.Setup(audio);
            pickHero.OnLoadoutConfirmed += StartGame;
            pickHero.OnBackRequested += OnPlayClick;
        }
        else
        {
            if (pickHero) Destroy(pickHero.gameObject);
        }

        if (historyOpen)
        {
            history = Instantiate(historyPrefab, transform.position, Quaternion.identity).GetComponent<History>();
            history.Show(OnHistoryClick);
        }
        else
        {
            if (history) Destroy(history.gameObject);
        }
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
    private static readonly float[] ButtonY = { 30f, -30f, -90f, -150f, -210f };

    public static void Apply(Transform canvas, UnityAction openSettings)
    {
        Transform backdrop = canvas.Find("Backdrop");
        if (!backdrop)
            throw new MissingReferenceException("Menu Canvas must contain its Backdrop panel.");

        Button play = RequiredButton(backdrop, "Button Play");
        Button history = RequiredButton(backdrop, "Button History");
        Button quit = RequiredButton(backdrop, "Button Quit");
        Button catalog = CloneButton(history, "Button Catalog", "Catalog");
        Button settings = CloneButton(history, "Button Settings", "Settings");
        settings.onClick.AddListener(openSettings);

        Button[] buttons = { play, catalog, history, settings, quit };
        for (int i = 0; i < buttons.Length; i++)
        {
            RectTransform rect = buttons[i].GetComponent<RectTransform>();
            rect.anchoredPosition = new Vector2(170f, ButtonY[i]);
            buttons[i].transform.SetSiblingIndex(i + 1);
        }

        RectTransform panel = (RectTransform)backdrop;
        panel.anchorMin = panel.anchorMax = new Vector2(0f, .5f);
        panel.pivot = new Vector2(.5f, .5f);
        panel.anchoredPosition = new Vector2(170f, 0f);
        panel.sizeDelta = new Vector2(340f, 600f);

        RectTransform logo = RequiredRect(backdrop, "SD logo");
        logo.anchorMin = logo.anchorMax = new Vector2(.5f, 1f);
        logo.pivot = new Vector2(.5f, .5f);
        logo.anchoredPosition = new Vector2(0f, -120f);
        logo.sizeDelta = new Vector2(100f, 100f);
        logo.localScale = Vector3.one * 2.26f;

        RectTransform version = RequiredRect(backdrop, "Version");
        version.anchorMin = version.anchorMax = Vector2.zero;
        version.pivot = Vector2.zero;
        version.anchoredPosition = new Vector2(20f, 18f);
        version.sizeDelta = new Vector2(210f, 36f);
        TMP_Text versionText = version.GetComponent<TMP_Text>();
        versionText.alignment = TextAlignmentOptions.MidlineLeft;
        versionText.enableWordWrapping = false;

        RectTransform badge = RequiredRect(backdrop, "DS image");
        badge.anchorMin = badge.anchorMax = Vector2.zero;
        badge.pivot = Vector2.zero;
        badge.anchoredPosition = new Vector2(260f, 16f);
        badge.sizeDelta = new Vector2(100f, 100f);
        badge.localScale = Vector3.one * .6f;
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
}
