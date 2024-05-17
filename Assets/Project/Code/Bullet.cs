using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    private bool dispatched = false;
    public float range;
    public float speed;
    private float TTL;
    public void Setup(float range, float speed)
    {
        TTL = range / speed;
        StartCoroutine(DestroyAfter(TTL));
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
    private IEnumerator DestroyAfter(float TTL)
    {
        yield return new WaitForSeconds(TTL);
        Destroy(gameObject);
    }
}
