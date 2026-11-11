using System;
using System.Collections.Generic;
using UnityEngine;

public enum ShrineType
{
    Firepower,
    Precision,
    Control,
    Greed,
    Bulk,
    Swift
}

// Every shrine tuning value lives here so the whole feature can be balanced from one place.
public static class ShrineSettings
{
    public static float[] SpawnTimes => Calibration.Current.shrines.spawnTimes;
    public static float[] TypeWeights => Calibration.Current.shrines.typeWeights;
    public static int SpawnCount => SpawnTimes == null ? 0 : SpawnTimes.Length;
    public static float SpawnDistanceScreens => Calibration.Current.shrines.spawnDistanceScreens;
    public const float BannerDuration = 3f;
    public const float RewardTextDuration = 2f;
    public const float SpentFadeDelay = 3.5f;
    public const float SpentFadeDuration = 1.5f;

    public static ShrineGuardCalibration Guard(int index) => Calibration.Current.shrines.guardHp[index];
    public static float GuardHP(int index)
    {
        ShrineGuardCalibration guard = Guard(index);
        return Calibration.Current.Mob(guard.mob).hp * guard.times;
    }
    public static float GuardRange => Calibration.Current.shrines.guardRange;
    public static float GuardDamage => Calibration.Current.shrines.guardDamage;
    public static float GuardWarningDuration => Calibration.Current.shrines.guardWarningDuration;
    public static float GuardFireInterval => Calibration.Current.shrines.guardFireInterval;
    public static float GuardInitialDelay => Calibration.Current.shrines.guardInitialDelay;
    public static float GuardProjectileSpeed => Calibration.Current.shrines.guardProjectileSpeed;
    public static float GuardProjectileRange => Calibration.Current.shrines.guardProjectileRange;
    public static float GuardProjectileSize => Calibration.Current.shrines.guardProjectileSize;

    public static float FrenzyAttackSpeedMultiplier => Calibration.Current.shrines.frenzyAttackSpeedMultiplier;
    public static float FrenzyDuration => Calibration.Current.shrines.frenzyDuration;
    public static float FreezeDuration => Calibration.Current.shrines.freezeDuration;
    public static int BulkShieldBlocks => Calibration.Current.shrines.bulkShieldBlocks;
    public static int SwiftDashCharges => Calibration.Current.shrines.swiftDashCharges;
    public const string BombDamageSource = "Precision Shrine";

    public static PerkSchool School(ShrineType type)
    {
        switch (type)
        {
            case ShrineType.Firepower: return PerkSchool.Firepower;
            case ShrineType.Precision: return PerkSchool.Precision;
            case ShrineType.Control: return PerkSchool.Control;
            case ShrineType.Bulk: return PerkSchool.Bulk;
            case ShrineType.Swift: return PerkSchool.Swift;
            default: return PerkSchool.Greed;
        }
    }
    public static string DisplayName(ShrineType type) => type + " Shrine";
    public static string BannerName(ShrineType type)
    {
        switch (type)
        {
            case ShrineType.Firepower: return "FRENZY";
            case ShrineType.Precision: return "BOMB";
            case ShrineType.Control: return "FREEZE";
            case ShrineType.Greed: return "MAGNET";
            case ShrineType.Bulk: return "SHIELD";
            default: return "DASH";
        }
    }
    public static SoundEffect? RewardSound(ShrineType type) =>
        type == ShrineType.Precision ? SoundEffect.ShrineBomb : (SoundEffect?)null;
    public static string LevelUpSubtitle(ShrineType type) =>
        $"Free {School(type)} perk. Doesn't lock the school.";
    public static string RewardMessage(ShrineType type) => type == ShrineType.Bulk
        ? "BULK SHRINE!\nFull heal + a shield that blocks one hit and pops"
        : DisplayName(type).ToUpperInvariant() + "!";
}

public static class ShrineSchedule
{
    public static int SpawnIndexAt(float elapsed)
    {
        int result = -1;
        for (int i = 0; i < ShrineSettings.SpawnCount; i++)
        {
            if (elapsed < ShrineSettings.SpawnTimes[i]) break;
            result = i;
        }
        return result;
    }
}

public sealed class ShrineTypeRoller
{
    private readonly float[] weights;
    private readonly float totalWeight;

    public ShrineTypeRoller(float[] weights)
    {
        int typeCount = Enum.GetValues(typeof(ShrineType)).Length;
        if (weights == null || weights.Length != typeCount)
            throw new ArgumentException($"Shrines need exactly {typeCount} type weights.", nameof(weights));

        this.weights = new float[typeCount];
        for (int i = 0; i < typeCount; i++)
        {
            this.weights[i] = Mathf.Max(0f, weights[i]);
            totalWeight += this.weights[i];
        }
        if (totalWeight <= 0f)
            throw new ArgumentException("At least one shrine type weight must be positive.", nameof(weights));
    }

    public ShrineType Roll(double roll)
    {
        float target = Mathf.Clamp01((float)roll) * totalWeight;
        float cumulative = 0f;
        for (int i = 0; i < weights.Length; i++)
        {
            cumulative += weights[i];
            if (target < cumulative) return (ShrineType)i;
        }
        return (ShrineType)(weights.Length - 1);
    }
}

public static class ShrineEffects
{
    public static int Magnetize(IEnumerable<GemXP> gems, Transform player)
    {
        if (gems == null || !player)
            return 0;

        int count = 0;
        foreach (GemXP gem in gems)
        {
            if (!gem) continue;
            gem.Magnetize(player);
            count++;
        }
        return count;
    }

    public static float AttackCooldown(float normalCooldown, bool frenzyActive)
    {
        return frenzyActive
            ? normalCooldown / ShrineSettings.FrenzyAttackSpeedMultiplier
            : normalCooldown;
    }

    public static bool IsFrozen(float now, float frozenUntil) => now < frozenUntil;

    public static void GrantBulk(Health health)
    {
        if (!health) return;

        health.Heal(health.maxHP, ShrineSettings.DisplayName(ShrineType.Bulk));
        PlayerShield shield = health.GetComponentInParent<PlayerShield>();
        if (shield)
        {
            shield.GrantOneShotBlocks(ShrineSettings.BulkShieldBlocks);
            return;
        }

        Transform shieldOwner = health.transform.parent ? health.transform.parent : health.transform;
        shield = shieldOwner.gameObject.AddComponent<PlayerShield>();
        shield.Initialize(health, 0f);
        shield.GrantOneShotBlocks(Mathf.Max(0, ShrineSettings.BulkShieldBlocks - 1));
    }

    public static float Detonate(IEnumerable<Health> targets)
    {
        if (targets == null)
            return 0f;

        float total = 0f;
        foreach (Health health in targets)
        {
            if (!health || health.currentHP <= 0f) continue;
            float damage = health.currentHP;
            health.DealDamage(-damage, null, ShrineSettings.BombDamageSource);
            total += damage;
        }
        return total;
    }
}

public static class ShrineEffectRuntime
{
    private static float frenzyUntil;
    private static float frozenUntil;

    public static bool FrenzyActive => Time.time < frenzyUntil;
    public static bool IsFrozen => ShrineEffects.IsFrozen(Time.time, frozenUntil);
    public static float FrenzySecondsLeft => Mathf.Max(0f, frenzyUntil - Time.time);
    public static float FreezeSecondsLeft => Mathf.Max(0f, frozenUntil - Time.time);

    public static void StartFrenzy() => frenzyUntil = Mathf.Max(frenzyUntil, Time.time + ShrineSettings.FrenzyDuration);
    public static void StartFreeze() => frozenUntil = Mathf.Max(frozenUntil, Time.time + ShrineSettings.FreezeDuration);

    public static void Reset()
    {
        frenzyUntil = 0f;
        frozenUntil = 0f;
    }
}
