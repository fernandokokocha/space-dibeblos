using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MessageManager : MonoBehaviour
{
    public PlayerMovement player;
    public GameObject messagePrefab;
    public GameObject critPrefab;
    public Canvas mainCanvas;
    void Start()
    {
        player.OnAutoAttackToggle += SpawnAutoAttackMessage;
    }
    public void SpawnAutoAttackMessage(bool newValue)
    {
        var message = Instantiate(messagePrefab, player.transform.position, Quaternion.identity, mainCanvas.transform);
        string v = newValue ? "on" : "off";
        message.GetComponent<Message>().Show($"Auto attack {v}");
    }
    public void SpawnDodgeMessage()
    {
        var message = Instantiate(messagePrefab, player.transform.position, Quaternion.identity, mainCanvas.transform);
        message.GetComponent<Message>().Show($"Dodge!");
        GetComponent<AudioSource>().Play();
    }
    public void SpawnCritMessage(Vector3 p)
    {
        Instantiate(critPrefab, p, Quaternion.identity);
    }
}
