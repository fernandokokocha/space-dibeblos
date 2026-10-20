using System.Collections;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    private Transform player;
    private MessageManager messageManager;

    public float range;
    public float speed;
    public float damage;
    public float lifesteal;
    public bool isCrit;
    public bool hasPiercing;
    public int piercingsLeft;
    public float piercingFactor = 0.9f;
    private float TTL;
    private bool isMainProjectile;
    private bool withEffect;
    private Stats stats;
    private float baseDamage;
    public void Setup(Stats stats, float speed, bool isMainProjectile, bool withEffect, bool hasPiercing, MessageManager messageManager)
    {
        this.isMainProjectile = isMainProjectile;
        this.withEffect = withEffect;
        this.messageManager = messageManager;
        this.stats = stats;
        TTL = stats.range / speed;
        lifesteal = withEffect ? stats.lifesteal : 0;

        this.hasPiercing = withEffect && hasPiercing;
        TrailRenderer tr = GetComponent<TrailRenderer>();
        if (tr)
        {
            tr.enabled = hasPiercing;
        }
        this.piercingsLeft = hasPiercing ? 2 : 0;

        CalcDamage(stats.damage);

        player = GameObject.FindWithTag("Player").transform;
        StartCoroutine(DestroyAfter(TTL));
    }
    void OnTriggerEnter2D(Collider2D collider)
    {
        if (piercingsLeft < 0) return;
        if (collider.gameObject.tag == "MobsToPlayer")
        {
            piercingsLeft--;

            Health mobHealth = collider.gameObject.transform.parent.GetChild(0).GetComponent<Health>();
            float damageDealt = Mathf.Min(damage, mobHealth.currentHP);
            mobHealth.DealDamage(-damageDealt);

            Health playerHealth = player.transform.GetChild(0).GetComponent<Health>();
            playerHealth.Heal(damageDealt * lifesteal);

            if (isCrit)
            {
                messageManager.SpawnCritMessage(transform.position);
            }

            if (piercingsLeft >= 0)
            {
                ApplyPiercingDamage();
            }
            else
            {
                Destroy(gameObject);
            }
        }
    }
    private void CalcDamage(float damage)
    {
        baseDamage = damage;
        float critChance = withEffect ? stats.critChance : 0;
        isCrit = Random.Range(0f, 1f) < critChance;

        this.damage = damage;
        if (!isMainProjectile) this.damage *= stats.projectileDamagePercent;
        if (isCrit) this.damage *= stats.critMultiplier;
    }
    private void ApplyPiercingDamage()
    {
        CalcDamage(baseDamage * piercingFactor);
    }
    private IEnumerator DestroyAfter(float TTL)
    {
        yield return new WaitForSeconds(TTL);
        Destroy(gameObject);
    }
}
