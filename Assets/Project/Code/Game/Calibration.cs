using System;
using System.Linq;
using UnityEngine;

[Serializable]
public sealed class CalibrationData
{
    public PlayerCalibration player;
    public HeroCalibration[] heroes;
    public HeroLevelStatCalibration heroLevelStats;
    public HostageHeroCalibration hostageHeroes;
    public XpCalibration xp;
    public RarityCalibration rarity;
    public PerkCalibration perks;
    public DashCalibration dash;
    public PassiveCalibration passives;
    public MobCalibration[] mobs;
    public WeaponCalibration[] weapons;
    public RunPhaseCalibration[] phases;
    public RunEventCalibration[] events;
    public BossCalibration boss;
    public ShrineCalibration shrines;
    public ChestCalibration chests;
    public CurrencyCalibration currency;
    public LevelCalibration levels;
    public ChargerCalibration charger;
    public SpitterCalibration spitter;
    public BalanceTargetCalibration balanceTargets;

    public MobCalibration Mob(string name) => Required(mobs, value => value.name == name, "mob", name);
    public WeaponCalibration Weapon(string name) => Required(weapons, value => value.name == name, "weapon", name);
    public HeroCalibration Hero(string name) => Required(heroes, value => value.name == name, "hero", name);

    private static T Required<T>(T[] values, Func<T, bool> predicate, string kind, string name) where T : class
    {
        T value = values == null ? default : values.FirstOrDefault(predicate);
        if (value == null)
            throw new InvalidOperationException($"Calibration has no {kind} named '{name}'.");
        return value;
    }
}

[Serializable] public sealed class PlayerCalibration { public int hp; public float movementSpeed, damage, range, critChance, critMultiplier, pullRange, invulnerability, projectileFanDegrees, projectileMaxFanDegrees; public int projectiles; }
[Serializable] public sealed class HeroLevelStatCalibration { public float Dibeblos, Druid, Welder, Virus, Developer, Politician; }
[Serializable]
public sealed class HeroCalibration
{
    public string name, homeSchool, bannedSchool, jokeLine, heroPerkText;
    public float homeSchoolBonus, hitboxScale, standingStillRampSeconds,
        standingStillMaxAttackSpeedMultiplier, standingStillModelFraction, fullSpeedGlowScale,
        standingStillMaxAttackSpeedMultiplierAtLevel5,
        fullSpeedGlowAlpha, polymorphInterval, polymorphRadius, polymorphDuration,
        polymorphMaxDuration, polymorphIntervalAtLevel5,
        polymorphVisualDuration, sheepWanderSpeed, shieldRechargeSeconds, shieldVisualRadius,
        shieldVisualWidth, shieldRechargeSecondsAtLevel5, dashRechargeAtLevel5,
        duckModelShotShare, duckDamageBonus, duckDamageBonusAtLevel5,
        duckSpriteScale, duckOffsetY, duckHopDuration, duckHopHeight,
        switchChance, switchDuration, switchDurationAtLevel5, switchedTintStrength, switchedMarkerOffsetY,
        switchedMarkerScale;
    public int fullSpeedGlowRed, fullSpeedGlowGreen, fullSpeedGlowBlue,
        switchedTintRed, switchedTintGreen, switchedTintBlue;

    public PerkSchool HomeSchool => ParseSchool(homeSchool, "home");
    public PerkSchool BannedSchool => ParseSchool(bannedSchool, "banned");

    private PerkSchool ParseSchool(string value, string kind)
    {
        if (string.Equals(value, "Toughness", StringComparison.OrdinalIgnoreCase))
            return PerkSchool.Bulk;
        if (Enum.TryParse(value, out PerkSchool school)) return school;
        throw new InvalidOperationException($"Hero '{name}' has invalid {kind} school '{value}'.");
    }
}
[Serializable]
public sealed class HostageHeroCalibration
{
    public float triggerRadius, heroScale, hopDuration, hopHeight, bannerDuration,
        cageWidth, cageHeight, barWidth;
    public int bars;
}
[Serializable] public sealed class XpCalibration { public int firstLevel, perLevel; }
[Serializable] public sealed class RarityCalibration { public float rareAbove, epicAbove; public int rareMultiplier, epicMultiplier; }
[Serializable] public sealed class PerkCalibration { public float attackSpeed, damage, range, maxRange, firepowerRangeDamage, firepowerRangeAimWander, knockback, maxKnockback, bigShotDamageBonus, bigShotVisualScale, bigShotBrightness, critChance, maxCritChance, critMultiplier, critPopDamageFraction, critPopRadius, critPopVisualDuration, critHealMaxHpSharePerLevel, critHealPopupInterval, critHealPopupMinimum, armor, hpRegen, bulkBurnRadius, bulkBurnMaxHpMultiplier, bulkBurnDuration, bulkSparkLifetime, bulkSparkSpeed, bulkSparkSize, maxHp, dodge, maxDodge, movementSpeed, maxMovementSpeedBonus, rerollsPerPick, gemPopDamagePerPick, gemPopRadius, doubleGemPopMultiplier, doubleGemChancePerPick, maxDoubleGemChance, doubleGemVisualScale, gemHealingMaxHpShare, freezeChance, maxFreezeChance, freezeDuration, frozenDamageMultiplier, area, slowAuraRadius, slowAuraPerPick, maxSlowAura, slowAuraVisualAlpha, shockwaveInterval, shockwaveRadius, shockwavePush, shockwaveVisualDuration, shockwavePushDuration, shockwaveDamagePerMob, shieldPopMaxHpMultiplier, shieldPopRadius, shieldPopPush, closeCallMovementSpeedBaseMultiplier, closeCallMovementSpeedMultiplierPerPick, closeCallVisualDuration, closeCallZapStartWidth, closeCallZapEndWidth; public int bigShotInterval, gemHealingBaseThreshold, gemHealingThresholdReduction, gemHealingMinimumThreshold, specialLevelInterval, bulkSparkCount, shockwaveDamageMobCap; public float[] weights, gemPopMobsInRadius; }
[Serializable] public sealed class DashCalibration { public float distance, duration, recharge, indicatorOffsetX, indicatorOffsetY, indicatorWidth, indicatorHeight, indicatorDotSize, indicatorDotGap; }
[Serializable]
public sealed class PassiveCalibration
{
    public int plotArmorSavesAtLevel1, plotArmorSavesAtLevel3,
        plotArmorSavesAtLevel5, plotArmorSecondSaveLevel, hotGemRed, hotGemGreen, hotGemBlue, hotGemSteamCount,
        hotGemSteamRed, hotGemSteamGreen, hotGemSteamBlue, hotGemSteamAlpha,
        petRockCountAtLevel1, petRockCountAtLevel3, petRockCountAtLevel5,
        petRockSecondRockLevel;
    public float featherMaxHitMaxHpFraction, featherDashDistanceMultiplier,
        vampireFangsLifestealAtLevel1, vampireFangsLifestealAtLevel5,
        greedyWigXp, magicMirrorDamageMultiplierAtLevel1,
        magicMirrorDamageMultiplierAtLevel5, hotGemLifetimeAtLevel1, hotGemLifetimeAtLevel5,
        hotGemBlinkDuration, hotGemBlinkHz,
        hotGemGlowScale, hotGemGlowAlpha, hotGemSteamDuration, hotGemSteamSpeed,
        hotGemSteamSize, hotGemSteamRadius, petRockOrbitRadius, petRockLapDuration,
        petRockHitCooldown, petRockDamageMultiplier, petRockKnockback, petRockHitRadius,
        petRockVisualDiameter, petRockBonkVolume, petRockBonkPitchMin,
        petRockBonkPitchMax;
    public float[] petRockMobsInRing;
}
[Serializable] public sealed class MobCalibration { public string name; public float hp, speed, damage, contactCooldown, gemChance, upgradeGemChance; public int gemsPerDrop; public bool upgradeReplacesGems; }
[Serializable]
public sealed class WeaponCalibration
{
    public string name;
    public float speed, range, cooldown, piercingFactor, secondaryHitDamage,
        fetchRadius, blastRadius, blastDuration, critChanceBonusAtLevel1,
        critChanceBonusAtLevel5, piercingFactorAtLevel1, piercingFactorAtLevel5,
        cooldownAtLevel1, cooldownAtLevel5,
        secondaryHitDamageMultiplierAtLevel1, secondaryHitDamageMultiplierAtLevel5,
        fetchAreaThreshold, damageMultiplier, knockbackAtLevel1, knockbackAtLevel5;
    public int pierce, fetchTypicalMobs, fetchTypicalMobsWithArea;
    public bool piercing;
}
[Serializable] public sealed class RunEnemyCalibration { public string mob; public int weight, groupSize; public float groupSpread; }
[Serializable] public sealed class RunPhaseCalibration { public string title; public float start, end, spawnInterval; public bool continuesAfterEnd; public int populationTarget; public RunEnemyCalibration[] enemies; }
[Serializable] public sealed class RunEventCalibration { public string label, mob; public float time; public int count; public bool boss; }
[Serializable]
public sealed class BossCalibration
{
    public float projectileSpeed, projectileRange, projectileDamage, cooldown;
    public int projectiles;
    public float musicFadeStart, musicFadeEnd, victoryLap;
    public float[] eventHpThresholds;
    public float slamWarningDuration, slamRadius, slamDamage;
    public float tantrumCooldown, tantrumDuration;
    public float tantrumBulletScale, tantrumAuraRadius, rushWindup, rushSpeed, rushDamage, rushHitRadius;
    public float eventAnnouncementDuration, eventResultDuration, cameraShakeDuration,
        cameraShakeMagnitude, lastGaspHpThreshold, lastGaspWarningDuration,
        lastGaspSpeedMultiplier, hiccupWarningDuration, hiccupDuration,
        hiccupMovingDuration, hiccupStuckDuration, hiccupBarOffsetY, hiccupBarWidth,
        hiccupBarHeight, hiccupBubbleOffsetY, hiccupBubbleFontSize;
    public int hiccupTintRed, hiccupTintGreen, hiccupTintBlue;
}
[Serializable] public sealed class ShrineGuardCalibration { public string mob; public float times; }
[Serializable] public sealed class ShrineCalibration
{
    public float[] spawnTimes, typeWeights;
    public ShrineGuardCalibration[] guardHp;
    public float spawnDistanceScreens, guardRange, guardDamage, guardWarningDuration,
        guardFireInterval, guardInitialDelay, guardProjectileSpeed, guardProjectileRange,
        guardProjectileSize,
        frenzyAttackSpeedMultiplier, frenzyDuration, freezeDuration;
    public int bulkShieldBlocks, swiftDashCharges;
}
[Serializable] public sealed class ChestCalibration { public float readyAfter, readyGrowth; public string[] droppedBy; }
[Serializable] public sealed class CurrencyCalibration { public int perRunCap, bossDrops; public float guaranteeAfter, secondDropAfter; }
[Serializable]
public sealed class LevelCalibration
{
    public int minimum, maximum, rerollsPerRun;
    public int[] costs, weaponProjectileLevels;
    public float weaponDamageMultiplierAtLevel1, weaponDamageMultiplierAtLevel5,
        featherMaxHitMaxHpFractionAtLevel5;
}
[Serializable] public sealed class ChargerCalibration { public float approachSpeed, triggerDistance, approachCooldown, warningDuration, chargeSpeed, chargeDistance, recoveryDuration; }
[Serializable] public sealed class SpitterCalibration { public float movementSpeed, minimumRange, preferredRange, maximumRange, warningDuration, shotCooldown, initialCooldown, projectileSpeed, projectileRange, projectileDamage; }
[Serializable] public sealed class BalanceTargetCalibration { public float[] levelAtTenMinutes, secondsBetweenLevels, damageToSupply, bossSeconds; }

public static class Calibration
{
    private const string ResourceName = "calibration";
    private static CalibrationData current;

    public static CalibrationData Current => current ?? (current = LoadRequired());

    public static CalibrationData LoadRequired()
    {
        TextAsset asset = Resources.Load<TextAsset>(ResourceName);
        if (!asset)
            throw new InvalidOperationException("Required balance calibration file Resources/calibration.json is missing.");
        try
        {
            CalibrationData data = JsonUtility.FromJson<CalibrationData>(asset.text);
            if (data == null || data.player == null || data.heroes == null || data.heroes.Length == 0 ||
                data.hostageHeroes == null || data.xp == null || data.rarity == null || data.perks == null || data.perks.weights == null || data.dash == null ||
                data.passives == null || data.mobs == null || data.mobs.Length == 0 ||
                data.weapons == null || data.weapons.Length == 0 || data.phases == null || data.phases.Length == 0 ||
                data.events == null || data.boss == null || data.shrines == null || data.chests == null || data.currency == null ||
                data.levels == null || data.levels.costs == null || data.levels.weaponProjectileLevels == null || data.charger == null || data.spitter == null || data.balanceTargets == null)
                throw new InvalidOperationException("required sections are missing");
            return data;
        }
        catch (Exception exception)
        {
            throw new InvalidOperationException("Resources/calibration.json is broken: " + exception.Message, exception);
        }
    }

    public static void Reload() => current = LoadRequired();
}
