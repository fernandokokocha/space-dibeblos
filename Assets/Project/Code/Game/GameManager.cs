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
    [NonSerialized] public ChestRewards chestRewards;

    public event Action<bool> OnTogglePause;
    public event Action OnRunLost;

    private XP xp;
    private Health playerHealth;
    private int sourcesOfPause = 0;
    private int upgradesOnStart = 0;
    private bool isEnding;
    private bool victorySecured;
    private RunTelemetryRecorder telemetryRecorder;
    void Start()
    {
        upgradesOnStart = gameSetup.upgrades;

        telemetryRecorder = RunTelemetryRecorder.Begin(
            () => timer ? timer.PrecisePlayTime : Time.timeSinceLevelLoad, gameSetup);
        telemetryRecorder.SetCurrencyCap(Calibration.Current.currency.perRunCap);

        xp = player.GetComponent<XP>();
        playerHealth = player.GetChild(0).GetComponent<Health>();
        playerHealth.OnDeath += GameOver;
    }
    public void GameOver()
    {
        if (victorySecured)
            return;
        FindObjectOfType<BossFightController>()?.RecordPlayerDeath();
        if (!isEnding)
        {
            SoundEffectPlayer.PlayOneShot(gameObject.AddComponent<AudioSource>(), SoundEffect.PlayerDeath);
            OnRunLost?.Invoke();
        }
        EndRun(false, playerHealth ? playerHealth.LastDamageSource : Run.UnknownKiller);
    }
    public void SecureVictory()
    {
        victorySecured = true;
    }
    public void WinGame()
    {
        if (isEnding)
            return;
        EndRun(true, "Nothing — Solbebid got dibeblosed");
    }

    private void EndRun(bool success, string killedBy)
    {
        if (isEnding)
            return;

        isEnding = true;
        Stats finalStats = player ? player.GetComponent<Stats>() : null;
        telemetryRecorder?.RecordFinalArea(finalStats ? finalStats.area : 0f);
        telemetryRecorder?.RecordProjectileCount(finalStats
            ? Weapon.ProjectileCount(finalStats.projectiles, finalStats.magicMirror)
            : 0);
        telemetryRecorder?.RecordFinalFirepower(finalStats ? finalStats.aimWander : 0f,
            gameSetup.klass == "Dibeblos"
                ? HeroLevels.PerkValue("Dibeblos", gameSetup.LevelOf(HeroLevels.Kind, "Dibeblos"))
                : 1f);
        Run run = new Run(DateTime.Now, gameSetup.klass,
            gameSetup.EquippedItems(), xp.level, timer.playTime,
            gameSetup.upgrades - upgradesOnStart, success, killedBy, gameSetup.NewUnlocksThisRun,
            telemetryRecorder?.Finish(), BuildIdentity.Current(),
            ProgressPersistence.EnsurePlayerId(gameSetup),
            gameSetup.LevelOf(HeroLevels.Kind, gameSetup.klass),
            gameSetup.LevelOf(WeaponLevels.Kind, gameSetup.weapon));
        history.runs.Add(run);
        ProgressPersistence.Save(gameSetup, history);
        string submissionId = RunSubmissionQueue.Enqueue(run);
        Time.timeScale = 0f;
        paused = true;
        RunSummaryView summary = RunSummaryView.Show(run, ReturnToMenu, "RETURN TO MENU",
            null, history.runs.Count);
        RunSubmission.SendQueued(this, submissionId, summary.MarkSent);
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
