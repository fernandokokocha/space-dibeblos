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
    private int sourcesOfPause = 0;
    private int upgradesOnStart = 0;
    void Start()
    {
        upgradesOnStart = gameSetup.upgrades;

        xp = player.GetComponent<XP>();
        Health playerHealth = player.GetChild(0).GetComponent<Health>();
        playerHealth.OnDeath += GameOver;
    }
    public void GameOver()
    {
        Run run = new Run(DateTime.Now, gameSetup.klass, gameSetup.weapon, xp.level, timer.playTime, gameSetup.upgrades - upgradesOnStart, false);
        history.runs.Add(run);
        ProgressPersistence.Save(gameSetup, history);
        SceneManager.LoadScene("Menu");
    }
    public void WinGame()
    {
        Run run = new Run(DateTime.Now, gameSetup.klass, gameSetup.weapon, xp.level, timer.playTime, gameSetup.upgrades - upgradesOnStart, true);
        history.runs.Add(run);
        ProgressPersistence.Save(gameSetup, history);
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
