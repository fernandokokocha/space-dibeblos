using System.Collections;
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

    public void Show(string s)
    {
        text.text = s;
        gameObject.SetActive(true);
        StartCoroutine(DestroyAfter(1));
    }

    public void Show(string s, Color color)
    {
        text.color = color;
        Show(s);
    }

    private IEnumerator DestroyAfter(float TTL)
    {
        yield return new WaitForSeconds(TTL);
        Destroy(gameObject);
    }
}
