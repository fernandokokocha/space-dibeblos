using UnityEngine;
using UnityEngine.SceneManagement;
using System;
public class GameManager : MonoBehaviour
{
    [SerializeField] Transform player;

    public event Action<bool> OnTogglePause;

    private bool paused = false;
    private int sourcesOfPause = 0;
    void Start()
    {
        Health playerHealth = player.GetChild(0).GetComponent<Health>();
        playerHealth.OnDeath += GameOver;
    }
    public void GameOver()
    {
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