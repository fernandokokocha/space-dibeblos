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
    public event Action OnDamageBlocked;
    public event Action<Health> OnDamageDodged;

    private bool isDead;
    private float invulnerableUntil;
    private PlayerShield shield;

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

    public bool Heal(float diff, string source = "Unknown healing")
    {
        if (diff > 0f && stats && stats.vampireFangs && source != Loadout.VampireFangs)
        {
            RunTelemetryRecorder.Active?.RecordBlockedHealing(source,
                Mathf.Min(diff, Mathf.Max(0f, maxHP - currentHP)));
            return false;
        }

        float previousHP = currentHP;
        currentHP = Mathf.Clamp(currentHP + diff, 0.0f, maxHP);
        OnHPChanged?.Invoke(currentHP);

        float healed = currentHP - previousHP;
        if (healed > 0f)
            RunTelemetryRecorder.Active?.RecordHealing(source, healed);

        return true;
    }

    // Shields live outside Health, but blocked hits still need to notify hit-driven perks.
    public void NotifyDamageBlocked()
    {
        if (!isDead)
            OnDamageBlocked?.Invoke();
    }

    public void AttachShield(PlayerShield playerShield) => shield = playerShield;

    public void DetachShield(PlayerShield playerShield)
    {
        if (shield == playerShield) shield = null;
    }

    public void ApplyRegeneration(float elapsedSeconds)
    {
        if (isDead || !stats || elapsedSeconds <= 0f || stats.hpRegenPerMinute <= 0f)
            return;

        Heal(stats.hpRegenPerMinute / 60f * elapsedSeconds, "HP regeneration");
    }

    public bool DealDamage(float diff, Health source = null, string damageSource = null)
    {
        if (diff == 0.0f || isDead)
            return false;

        // dodge can work only on player and Stats and MessageManager are attached only to player
        // also only when diff is negative - we don't show dodge / play sound when lifesteal
        if (stats)
        {
            if (Time.time < invulnerableUntil)
                return false;

            if (diff < 0f && shield && shield.TryBlockHit())
            {
                invulnerableUntil = Time.time + playerInvulnerabilityDuration;
                RunTelemetryRecorder.Active?.RecordShieldBlock();
                NotifyDamageBlocked();
                return false;
            }

            float r = UnityEngine.Random.Range(0f, 1f);
            if (r < stats.dodge)
            {
                // dodge
                if (messageManager)
                    messageManager.SpawnDodgeMessage();
                RunTelemetryRecorder.Active?.RecordDodge(DescribeDamageSource(source));
                OnDamageDodged?.Invoke(source);
                CloseCallEffects.Trigger(stats, transform.position, source);
                return false;
            }

            // Incoming modifiers and armor apply to the player only.
            diff *= stats.incomingDamageMultiplier * (1f - stats.damageReduction);
            if (diff < 0f && stats.feather)
            {
                float damageBeforeFeather = -diff;
                float featherFraction = stats.featherMaxHitMaxHpFraction > 0f
                    ? stats.featherMaxHitMaxHpFraction
                    : Calibration.Current.passives.featherMaxHitMaxHpFraction;
                float maximumHit = maxHP * featherFraction;
                float damageAfterFeather = Mathf.Min(damageBeforeFeather, maximumHit);
                RunTelemetryRecorder.Active?.RecordDamagePrevented(
                    Loadout.Feather, damageBeforeFeather - damageAfterFeather);
                diff = -damageAfterFeather;
            }
            invulnerableUntil = Time.time + playerInvulnerabilityDuration;
        }

        Mob targetMob = GetComponentInParent<Mob>();
        if (diff < 0f && PoliticianSwitchRuntime.Protects(targetMob) && !source)
            return false;
        if (diff < 0f && targetMob)
            diff *= targetMob.DamageTakenMultiplier;

        float previousHP = currentHP;
        float nextHP = Mathf.Clamp(currentHP + diff, 0.0f, maxHP);
        if (stats && diff < 0f && nextHP <= 0f && stats.plotArmorAvailable)
        {
            if (stats.plotArmorSavesRemaining > 0)
                stats.plotArmorSavesRemaining--;
            stats.plotArmorAvailable = stats.plotArmorSavesRemaining > 0;
            nextHP = 1f;
            if (messageManager) messageManager.SpawnPlotArmorMessage();
        }

        currentHP = nextHP;
        OnHPChanged?.Invoke(currentHP);
        if (diff < 0f)
        {
            OnDamageTaken?.Invoke();
            float damageTaken = previousHP - currentHP;
            string resolvedDamageSource = string.IsNullOrWhiteSpace(damageSource)
                ? DescribeDamageSource(source)
                : damageSource;
            if (source && damageTaken > 0f)
                LastDamageSource = resolvedDamageSource;
            if (damageTaken > 0f)
            {
                if (stats)
                    RunTelemetryRecorder.Active?.RecordDamageTaken(resolvedDamageSource, damageTaken);
                else if (!string.IsNullOrWhiteSpace(damageSource))
                    RunTelemetryRecorder.Active?.RecordDamageDealt(damageSource, damageTaken);
            }
        }

        if (currentHP <= 0.0f)
        {
            isDead = true;
            Mob mob = GetComponentInParent<Mob>();
            if (mob)
            {
                string killSource = LastDamageSource == PoliticianSwitchRuntime.DamageSource
                    ? PoliticianSwitchRuntime.DamageSource
                    : MobName(mob);
                RunTelemetryRecorder.Active?.RecordKill(killSource);
                if (mob.IsSheep)
                    RunTelemetryRecorder.Active?.RecordSheepKilled();
            }
            OnDeath?.Invoke();
            if (Application.isPlaying)
                Destroy(transform.parent.gameObject, deathDelay);
        }

        return true;
    }

    private static string MobName(Mob mob)
    {
        return mob.definition && !string.IsNullOrWhiteSpace(mob.definition.displayName)
            ? mob.definition.displayName
            : mob.gameObject.name;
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
