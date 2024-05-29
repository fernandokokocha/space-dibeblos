using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class MenuManager : MonoBehaviour
{
    [SerializeField] public AudioSource audio;
    [SerializeField] private GameSetup gameSetup;

    public GameObject pickHero;

    public void OnPlayClick()
    {
        audio.Play();
        gameSetup.Clear();
        pickHero.SetActive(true);
    }
    public void OnQuitClick()
    {
        StartCoroutine(HandleQuitClick());
    }
    public void OnStartGame(string klass)
    {
        gameSetup.klass = klass;
        gameSetup.bonusHP = klass == "Dibeblos" ? 4 : 0;
        gameSetup.bonusDamage = klass == "Dibeblos" ? 0.5f : 0;
        gameSetup.bonusMS = klass == "Dibeblos" ? 0 : 3;
        gameSetup.bonusRange = klass == "Dibeblos" ? 0 : -3;
        StartCoroutine(HandlePlayClick());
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