using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField]
    Transform player;
     void Start()
    {
        Health playerHealth = player.GetChild(0).GetComponent<Health>();
        playerHealth.OnDeath += GameOver;
    }
    public void GameOver()
    {
        SceneManager.LoadScene("Menu");
    }
}