using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class MenuManager : MonoBehaviour
{
    [SerializeField] new public AudioSource audio;
    public void OnPlayClick()
    {
        StartCoroutine(HandlePlayClick());
    }
    public void OnQuitClick()
    {
        StartCoroutine(HandleQuitClick());
    }
    public IEnumerator HandlePlayClick()
    {
        audio.Play();
        yield return new WaitForSeconds(audio.clip.length);
        SceneManager.LoadScene("Game");
        yield return null;
    }
    public IEnumerator HandleQuitClick()
    {
        audio.Play();
        yield return new WaitForSeconds(audio.clip.length);
        Application.Quit();
        yield return null;
    }
}