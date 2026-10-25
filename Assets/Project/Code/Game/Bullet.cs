using System.Collections.Generic;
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
    private bool isDog;
    private int biteIndex;
    private Transform fetchTarget;
    private readonly HashSet<Transform> bittenMobs = new HashSet<Transform>();
    private float lifetimeRemaining;
    private string damageSource = Loadout.Beam;
    public void Setup(Stats stats, float speed, bool isMainProjectile, bool withEffect, bool hasPiercing,
        MessageManager messageManager, string weaponName = null, float damageMultiplier = 1f)
    {
        weaponName = weaponName ?? (hasPiercing ? Loadout.Laser : Loadout.Beam);
        this.isMainProjectile = isMainProjectile;
        this.withEffect = withEffect;
        this.messageManager = messageManager;
        this.stats = stats;
        isDog = weaponName == Loadout.DogLauncher;
        damageSource = weaponName;
        TTL = stats.range / speed;
        lifesteal = withEffect ? stats.lifesteal : 0;

        this.hasPiercing = hasPiercing;
        WeaponCalibration weapon = Calibration.Current.Weapon(weaponName);
        this.piercingsLeft = this.hasPiercing ? weapon.pierce : 0;
        piercingFactor = weapon.piercingFactor;

        CalcDamage(stats.damage * damageMultiplier);
        ProjectileVisuals.Apply(gameObject, weaponName, isMainProjectile);

        player = GameObject.FindWithTag("Player").transform;
        RestartLifetime(TTL);
    }
    void Update()
    {
        if (TickLifetime(Time.deltaTime))
            Destroy(gameObject);
    }
    void OnTriggerEnter2D(Collider2D collider)
    {
        if (!isDog && piercingsLeft < 0) return;
        if (collider.gameObject.tag == "MobsToPlayer")
        {
            Transform mob = collider.transform.parent ? collider.transform.parent : collider.transform;
            if (bittenMobs.Contains(mob) || (biteIndex > 0 && mob != fetchTarget))
                return;

            piercingsLeft--;

            Health mobHealth = mob.GetComponentInChildren<Health>();
            if (!mobHealth)
                return;

            bittenMobs.Add(mob);
            float damageDealt = Mathf.Min(damage, mobHealth.currentHP);
            mobHealth.DealDamage(-damageDealt, null, damageSource);

            Health playerHealth = player.transform.GetChild(0).GetComponent<Health>();
            playerHealth.Heal(damageDealt * lifesteal, damageSource);

            if (isCrit)
            {
                messageManager.SpawnCritMessage(transform.position);
            }

            if (isDog)
            {
                DogFetch.ApplyKnockback(mob, player.position);
                if (biteIndex == 0)
                {
                    fetchTarget = DogFetch.FindNextMob(transform.position, mob);
                    if (fetchTarget)
                    {
                        biteIndex = 1;
                        CalcDamage(DogFetch.DamageForBite(baseDamage, biteIndex));
                        Rigidbody2D rb = GetComponent<Rigidbody2D>();
                        rb.velocity = (fetchTarget.position - transform.position).normalized * speed;
                        RestartLifetime(DogFetch.FetchRadius / speed);
                        return;
                    }
                }

                Destroy(gameObject);
            }
            else if (piercingsLeft >= 0)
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
    public bool TickLifetime(float elapsedSeconds)
    {
        lifetimeRemaining -= Mathf.Max(0f, elapsedSeconds);
        return lifetimeRemaining <= 0f;
    }

    private void RestartLifetime(float seconds)
    {
        lifetimeRemaining = Mathf.Max(0f, seconds);
    }
}
