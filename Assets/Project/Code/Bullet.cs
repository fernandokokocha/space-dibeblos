using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    private bool dispatched = false;
    private float TTL = 2.0f;
    private void Start()
    {
        StartCoroutine(DestroyAfterTTL());
    }
    void OnTriggerEnter2D(Collider2D collider)
    {
        if (dispatched) return;
        if (collider.gameObject.tag == "Mob")
        {
            dispatched = true;
            Health health = collider.gameObject.transform.GetChild(0).GetComponent<Health>();
            health.UpdateHP(-1.0f);
            Destroy(gameObject);
        }
    }
    private IEnumerator DestroyAfterTTL()
    {
        yield return new WaitForSeconds(TTL);
        Destroy(gameObject);
    }
}
