using UnityEngine;
using UnityEngine.SceneManagement;
using System;
public class GameManager : MonoBehaviour
{
    [SerializeField] Transform player;
    public GameHistory history;
    public GameSetup gameSetup;
    public Timer timer;
    public bool paused = false;

    public event Action<bool> OnTogglePause;

    private XP xp;
    private Health playerHealth;
    private int sourcesOfPause = 0;
    private int upgradesOnStart = 0;
    private bool isEnding;
    void Start()
    {
        upgradesOnStart = gameSetup.upgrades;

        xp = player.GetComponent<XP>();
        playerHealth = player.GetChild(0).GetComponent<Health>();
        playerHealth.OnDeath += GameOver;
    }
    public void GameOver()
    {
        EndRun(false, playerHealth ? playerHealth.LastDamageSource : Run.UnknownKiller);
    }
    public void WinGame()
    {
        EndRun(true, "Nothing — Solbebid got dibeblosed");
    }

    private void EndRun(bool success, string killedBy)
    {
        if (isEnding)
            return;

        isEnding = true;
        Run run = new Run(DateTime.Now, gameSetup.klass,
            new[] { gameSetup.weapon, gameSetup.passiveItem }, xp.level, timer.playTime,
            gameSetup.upgrades - upgradesOnStart, success, killedBy);
        history.runs.Add(run);
        ProgressPersistence.Save(gameSetup, history);
        Time.timeScale = 0f;
        paused = true;
        RunSummaryView.Show(run, ReturnToMenu, "RETURN TO MENU");
    }

    private void ReturnToMenu()
    {
        Time.timeScale = 1f;
        paused = false;
        sourcesOfPause = 0;
        SceneManager.LoadScene("Menu");
    }

    public void PauseGame()
    {
        sourcesOfPause++;
        if (sourcesOfPause == 1)
        {
            Time.timeScale = 0;
            paused = true;
            OnTogglePause?.Invoke(true);
        }
    }

    public void ResumeGame()
    {
        sourcesOfPause--;
        if (sourcesOfPause == 0)
        {
            Time.timeScale = 1;
            paused = false;
            OnTogglePause?.Invoke(false);
        }
    }
}
