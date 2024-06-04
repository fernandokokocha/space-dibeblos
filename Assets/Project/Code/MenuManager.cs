using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class MenuManager : MonoBehaviour
{
    [SerializeField] public AudioSource audio;
    public GameObject pickHeroPrefab;

    private  PickHero pickHero;
    [SerializeField] private GameSetup gameSetup;

    public void OnPlayClick()
    {
        audio.Play();
        gameSetup.Clear();
        pickHero = Instantiate(pickHeroPrefab, transform.position, Quaternion.identity).GetComponent<PickHero>();
        pickHero.OnHeroPicked += StartGame;
    }
    public void OnQuitClick()
    {
        StartCoroutine(HandleQuitClick());
    }
    public void StartGame(string klass)
    {
        gameSetup.klass = klass;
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