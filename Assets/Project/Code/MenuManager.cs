using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public void LoadScene(string sceneName)
    {

        SceneManager.LoadScene(sceneName);
    }
    public void QuitGame(string sceneName)
    {
        Application.Quit();
    }
}