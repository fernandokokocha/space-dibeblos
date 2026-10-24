using System;
using UnityEngine;

public class Health : MonoBehaviour
{
    public float maxHP;
    public float currentHP;
    public Stats stats;
    public MessageManager messageManager;
    [Min(0f)] public float deathDelay;
    [Min(0f)] public float playerInvulnerabilityDuration = 0.45f;

    public event Action<float> OnHPChanged;
    public event Action OnDeath;
    public event Action OnDamageTaken;
    public event Action OnDamageDodged;

    private bool isDead;
    private float invulnerableUntil;

    public string LastDamageSource { get; private set; } = Run.UnknownKiller;

    void Update()
    {
        ApplyRegeneration(Time.deltaTime);
    }

    public void SetMaxHP(float hp)
    {
        maxHP = currentHP = hp;
        OnHPChanged?.Invoke(currentHP);
    }

    public bool Heal(float diff)
    {
        currentHP = Mathf.Clamp(currentHP + diff, 0.0f, maxHP);
        OnHPChanged?.Invoke(currentHP);

        return true;
    }

    public void ApplyRegeneration(float elapsedSeconds)
    {
        if (isDead || !stats || elapsedSeconds <= 0f || stats.hpRegenPerMinute <= 0f)
            return;

        Heal(stats.hpRegenPerMinute / 60f * elapsedSeconds);
    }

    public bool DealDamage(float diff, Health source = null)
    {
        if (diff == 0.0f || isDead)
            return false;

        // dodge can work only on player and Stats and MessageManager are attached only to player
        // also only when diff is negative - we don't show dodge / play sound when lifesteal
        if (stats)
        {
            if (Time.time < invulnerableUntil)
                return false;

            float r = UnityEngine.Random.Range(0f, 1f);
            if (r < stats.dodge)
            {
                // dodge
                if (messageManager)
                    messageManager.SpawnDodgeMessage();
                OnDamageDodged?.Invoke();
                return false;
            }

            // Incoming modifiers and armor apply to the player only.
            diff *= stats.incomingDamageMultiplier * (1f - stats.damageReduction);
            invulnerableUntil = Time.time + playerInvulnerabilityDuration;
        }

        float previousHP = currentHP;
        float nextHP = Mathf.Clamp(currentHP + diff, 0.0f, maxHP);
        if (stats && diff < 0f && nextHP <= 0f && stats.plotArmorAvailable)
        {
            stats.plotArmorAvailable = false;
            nextHP = 1f;
            if (messageManager) messageManager.SpawnPlotArmorMessage();
        }

        currentHP = nextHP;
        OnHPChanged?.Invoke(currentHP);
        if (diff < 0f)
        {
            OnDamageTaken?.Invoke();
            float damageTaken = previousHP - currentHP;
            if (source && damageTaken > 0f)
                LastDamageSource = DescribeDamageSource(source);
            if (stats && source && source != this && damageTaken > 0f && stats.thorns > 0f)
                source.DealDamage(-damageTaken * stats.thorns);
        }

        if (currentHP <= 0.0f)
        {
            isDead = true;
            OnDeath?.Invoke();
            if (Application.isPlaying)
                Destroy(transform.parent.gameObject, deathDelay);
        }

        return true;
    }

    public static string DescribeDamageSource(Health source)
    {
        if (!source)
            return Run.UnknownKiller;

        Mob mob = source.GetComponentInParent<Mob>();
        if (mob && mob.definition && !string.IsNullOrWhiteSpace(mob.definition.displayName))
            return mob.definition.displayName;

        Transform owner = source.transform.parent;
        return owner && !string.IsNullOrWhiteSpace(owner.name) ? owner.name : Run.UnknownKiller;
    }
}
