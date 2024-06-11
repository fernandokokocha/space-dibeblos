using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Crit : MonoBehaviour
{
    void Start()
    {
        StartCoroutine(DestroyAfter(0.5f));
    }

    private IEnumerator DestroyAfter(float TTL)
    {
        yield return new WaitForSeconds(TTL);
        Destroy(gameObject);
    }
}
