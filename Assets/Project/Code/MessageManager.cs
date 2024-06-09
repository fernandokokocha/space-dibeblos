using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MessageManager : MonoBehaviour
{
    public PlayerMovement player;
    public GameObject messagePrefab;
    public Canvas mainCanvas;
    void Start()
    {
        player.OnAutoAttackToggle += SpawnAutoAttackMessage;
    }

    void SpawnAutoAttackMessage(bool newValue)
    {
        Quaternion rotation = Quaternion.identity;
        var message = Instantiate(messagePrefab, player.transform.position, rotation, mainCanvas.transform);
        message.GetComponent<Message>().Show(newValue);
    }
}
