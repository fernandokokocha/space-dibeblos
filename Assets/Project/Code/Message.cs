using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Message : MonoBehaviour
{
    public Transform player;
    private TMP_Text text;
    void Awake()
    {
        gameObject.SetActive(false);
        text = GetComponent<TMP_Text>();
    }

    public void Show(bool newValue)
    {
        string v = newValue ? "on" : "off";
        text.text = $"Auto attack {v}";
        gameObject.SetActive(true);
        StartCoroutine(DestroyAfter(1));
    }

    private IEnumerator DestroyAfter(float TTL)
    {
        yield return new WaitForSeconds(TTL);
        Destroy(gameObject);
    }
}
