using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    private Transform player;

    private bool dispatched = false;
    public float range;
    public float speed;
    public float damage;
    public float lifesteal;
    private float TTL;
    public void Setup(Stats stats, float speed, bool withEffect)
    {
        TTL = stats.range / speed;
        damage = stats.damage;
        lifesteal = withEffect ? stats.lifesteal : 0;
        player = GameObject.FindWithTag("Player").transform;
        StartCoroutine(DestroyAfter(TTL));
    }
    void OnTriggerEnter2D(Collider2D collider)
    {
        if (dispatched) return;
        if (collider.gameObject.tag == "MobsToPlayer")
        {
            dispatched = true;
            
            Health mobHealth = collider.gameObject.transform.parent.GetChild(0).GetComponent<Health>();
            mobHealth.UpdateHP(-damage);

            Health playerHealth = player.transform.GetChild(0).GetComponent<Health>();
            playerHealth.UpdateHP(damage * lifesteal);

            Destroy(gameObject);
        }
    }
    private IEnumerator DestroyAfter(float TTL)
    {
        yield return new WaitForSeconds(TTL);
        Destroy(gameObject);
    }
}
