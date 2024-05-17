using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEditor.Animations;

public class Message : MonoBehaviour
{
    public Transform player;
    private TMP_Text text;
    private AnimatorController ac;
    void Start()
    {
        gameObject.SetActive(false);
        player.GetComponent<PlayerMovement>().OnAutoAttackToggle += ShowMessage;
        text = GetComponent<TMP_Text>();
    }

    void ShowMessage(bool newValue)
    {
        gameObject.SetActive(true);
        string v = newValue ? "on" : "off";
        text.text = $"Auto attack {v}";
        // TODO: reset animation & reset disabling
        StartCoroutine(DisableAfter(1));
    }

    private IEnumerator DisableAfter(float TTL)
    {
        yield return new WaitForSeconds(TTL);
        gameObject.SetActive(false);
    }
}
