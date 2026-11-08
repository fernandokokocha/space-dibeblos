using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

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
        ArrangeOriginalMenu(canvas.transform);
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

    private void ArrangeOriginalMenu(Transform canvas)
    {
        Button play = canvas.Find("Button Play").GetComponent<Button>();
        Button historyButton = canvas.Find("Button History").GetComponent<Button>();
        Button quit = canvas.Find("Button Quit").GetComponent<Button>();

        Button catalog = CloneButton(historyButton, "Button Catalog", "Catalog");
        catalog.interactable = false;
        ColorBlock catalogColors = catalog.colors;
        catalogColors.disabledColor = catalogColors.normalColor;
        catalog.colors = catalogColors;

        Button settings = CloneButton(historyButton, "Button Settings", "Settings");
        settings.onClick.AddListener(settingsView.OpenSettings);

        Position(play, 95f);
        Position(catalog, 25f);
        Position(historyButton, -45f);
        Position(settings, -115f);
        Position(quit, -185f);
    }

    private Button CloneButton(Button source, string objectName, string label)
    {
        GameObject clone = Instantiate(source.gameObject, source.transform.parent);
        clone.name = objectName;
        Button button = clone.GetComponent<Button>();
        button.onClick = new Button.ButtonClickedEvent();
        clone.GetComponentInChildren<TMPro.TMP_Text>().text = label;
        return button;
    }

    private static void Position(Button button, float y)
    {
        RectTransform rect = button.GetComponent<RectTransform>();
        rect.anchoredPosition = new Vector2(rect.anchoredPosition.x, y);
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
