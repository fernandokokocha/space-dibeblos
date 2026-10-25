using System;
using System.Collections.Generic;
using UnityEngine;

public enum ShrineType
{
    Magnet,
    FreeLevel,
    Frenzy,
    Freeze,
    Bomb
}

// Every shrine tuning value lives here so the whole feature can be balanced from one place.
public static class ShrineSettings
{
    public const float FirstSpawnTime = 180f;
    public const float SpawnInterval = 120f;
    public const int SpawnCount = 4;
    public const float SpawnDistanceScreens = 1.5f;
    public const float BannerDuration = 3f;
    public const float RewardTextDuration = 2f;
    public const float SpentFadeDelay = 3.5f;
    public const float SpentFadeDuration = 1.5f;

    public const float GuardHP = 5f;
    public const float GuardRange = 8f;
    public const float GuardDamage = 0.6f;
    public const float GuardWarningDuration = 0.85f;
    public const float GuardFireInterval = 2.4f;
    public const float GuardInitialDelay = 1.2f;
    public const float GuardProjectileSpeed = 6f;
    public const float GuardProjectileRange = 15f;

    public const float FrenzyAttackSpeedMultiplier = 2f;
    public const float FrenzyDuration = 10f;
    public const float FreezeDuration = 5f;
    public const int FreeLevelsGranted = 1;
    public const string BombDamageSource = "Shrine Bomb";
}

public static class ShrineSchedule
{
    public static int SpawnIndexAt(float elapsed)
    {
        if (elapsed < ShrineSettings.FirstSpawnTime)
            return -1;

        int index = Mathf.FloorToInt((elapsed - ShrineSettings.FirstSpawnTime) / ShrineSettings.SpawnInterval);
        return Mathf.Min(index, ShrineSettings.SpawnCount - 1);
    }
}

public sealed class ShrineTypeDeck
{
    private readonly List<ShrineType> remaining = new List<ShrineType>
    {
        ShrineType.Magnet,
        ShrineType.FreeLevel,
        ShrineType.Frenzy,
        ShrineType.Freeze,
        ShrineType.Bomb
    };

    public ShrineType Draw(int roll)
    {
        if (remaining.Count == 0)
            throw new InvalidOperationException("Every shrine type has already appeared this run.");

        int index = Mathf.Abs(roll == int.MinValue ? 0 : roll) % remaining.Count;
        ShrineType result = remaining[index];
        remaining.RemoveAt(index);
        return result;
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

    public static int ApplyFreeLevel(ref int level)
    {
        level += ShrineSettings.FreeLevelsGranted;
        return ShrineSettings.FreeLevelsGranted;
    }

    public static float AttackCooldown(float normalCooldown, bool frenzyActive)
    {
        return frenzyActive
            ? normalCooldown / ShrineSettings.FrenzyAttackSpeedMultiplier
            : normalCooldown;
    }

    public static bool IsFrozen(float now, float frozenUntil) => now < frozenUntil;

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
