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
    private Stats stats;
    private float baseDamage;
    private float uncriticalDamage;
    private bool isDog;
    private int biteIndex;
    private Transform fetchTarget;
    private readonly HashSet<Transform> bittenMobs = new HashSet<Transform>();
    private float lifetimeRemaining;
    private string damageSource = Loadout.Beam;
    private int weaponLevel = 1;
    private bool isBigShot;
    public void Setup(Stats stats, float speed, bool isMainProjectile, bool hasPiercing,
        MessageManager messageManager, string weaponName = null, float damageMultiplier = 1f,
        int weaponLevel = 1, bool isBigShot = false)
    {
        weaponName = weaponName ?? (hasPiercing ? Loadout.Laser : Loadout.Beam);
        this.messageManager = messageManager;
        this.stats = stats;
        isDog = weaponName == Loadout.DogLauncher;
        damageSource = weaponName;
        this.weaponLevel = weaponLevel;
        this.isBigShot = isBigShot;
        TTL = stats.range / speed;
        lifesteal = stats.lifesteal;

        this.hasPiercing = hasPiercing;
        WeaponCalibration weapon = Calibration.Current.Weapon(weaponName);
        this.piercingsLeft = this.hasPiercing ? weapon.pierce : 0;
        piercingFactor = weapon.piercingFactor;

        CalcDamage(stats.damage * damageMultiplier * BigShot.DamageMultiplier(stats, isBigShot));
        ProjectileVisuals.Apply(gameObject, weaponName, isMainProjectile, isBigShot);

        player = GameObject.FindWithTag("Player").transform;
        RestartLifetime(TTL);
    }
    void Update()
    {
        if (TickLifetime(Time.deltaTime))
        {
            if (isDog && biteIndex > 0)
                DogFetch.FinishFetch();
            else
                Destroy(gameObject);
        }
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
            CritResult crit = CritResolver.Resolve(mob, isCrit, uncriticalDamage,
                stats.critMultiplier, stats.guaranteedFirstCritHits);
            float hitDamage = crit.damage;
            float hpBeforeHit = mobHealth.currentHP;
            float damageDealt = Mathf.Min(hitDamage, hpBeforeHit);
            mobHealth.DealDamage(-damageDealt, null, damageSource);
            CritResolver.RecordForcedCritBonus(crit, hpBeforeHit, mob.GetComponent<Mob>());
            PrecisionEffects.AfterHit(stats, mob, crit.isCrit, mobHealth.currentHP <= 0f, hitDamage);
            if (mobHealth.currentHP > 0f)
                ControlEffects.TryFreeze(stats, mob.GetComponent<Mob>());
            BigShot.ApplyKnockback(mob, player.position, isBigShot);

            Health playerHealth = player.transform.GetChild(0).GetComponent<Health>();
            playerHealth.Heal(damageDealt * lifesteal, Loadout.VampireFangs);

            if (crit.isCrit)
            {
                messageManager.SpawnCritMessage(transform.position);
            }

            if (isDog)
            {
                DogFetch.ApplyKnockback(mob, player.position);
                if (biteIndex == 0)
                {
                    float fetchRadius = DogFetch.FetchRadiusForArea(stats ? stats.area : 0f);
                    fetchTarget = DogFetch.FindNextMob(transform.position, mob, fetchRadius);
                    if (fetchTarget)
                    {
                        biteIndex = 1;
                        CalcDamage(DogFetch.DamageForBite(baseDamage, biteIndex, weaponLevel));
                        Rigidbody2D rb = GetComponent<Rigidbody2D>();
                        rb.velocity = (fetchTarget.position - transform.position).normalized * speed;
                        RestartLifetime(fetchRadius / speed);
                        DogFetch.BeginFetch(gameObject);
                        return;
                    }
                }

                if (biteIndex > 0)
                    DogFetch.FinishFetch();
                else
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
        uncriticalDamage = damage;
        isCrit = Random.Range(0f, 1f) <
            WeaponLevels.CritChance(damageSource, weaponLevel, stats.critChance);

        this.damage = damage;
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

    private void OnDestroy()
    {
        if (isDog) DogFetch.CancelFetch(gameObject);
    }
}
