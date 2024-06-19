using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    private Transform player;
    private MessageManager messageManager;

    private bool dispatched = false;
    public float range;
    public float speed;
    public float damage;
    public float lifesteal;
    public bool isCrit;
    private float TTL;
    public void Setup(Stats stats, float speed, bool isMainProjectile, bool withEffect, MessageManager messageManager)
    {
        this.messageManager = messageManager;
        TTL = stats.range / speed;
        lifesteal = withEffect ? stats.lifesteal : 0;

        float critChance = withEffect ? stats.critChance : 0;
        isCrit = Random.Range(0f, 1f) < critChance;

        damage = stats.damage;
        if (!isMainProjectile) damage *= stats.projectileDamagePercent;
        if (isCrit) damage *= stats.critMultiplier;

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
            damage = Mathf.Min(damage, mobHealth.currentHP);
            mobHealth.UpdateHP(-damage);

            Health playerHealth = player.transform.GetChild(0).GetComponent<Health>();
            playerHealth.UpdateHP(damage * lifesteal);

            if (isCrit)
            {
                messageManager.SpawnCritMessage(transform.position);
            }

            Destroy(gameObject);
        }
    }
    private IEnumerator DestroyAfter(float TTL)
    {
        yield return new WaitForSeconds(TTL);
        Destroy(gameObject);
    }
}
