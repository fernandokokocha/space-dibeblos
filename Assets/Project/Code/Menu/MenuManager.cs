using UnityEngine;
using UnityEngine.SceneManagement;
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
    private bool gameSetupOpen = false;
    private bool historyOpen = false;
    public void Start()
    {
        gameSetupOpen = false;
        historyOpen = false;
        ProgressPersistence.Load(gameSetup, gameHistory);
        gameSetup.Clear();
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
        }
        else
        {
            if (pickHero) Destroy(pickHero.gameObject);
        }

        if (historyOpen)
        {
            history = Instantiate(historyPrefab, transform.position, Quaternion.identity).GetComponent<History>();
            history.Show();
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
