using System.Linq;
using UnityEngine;

public class Stats : MonoBehaviour
{
    [System.NonSerialized] public string klass = "N/A";

    [System.NonSerialized] public float baseCooldown = 1.0f;
    [System.NonSerialized] public float cooldown = 1.0f;

    [System.NonSerialized] public float baseAttackSpeed = 1.0f;
    [System.NonSerialized] public float attackSpeed = 1.0f;
    [System.NonSerialized] public float heroAttackSpeedMultiplier = 1.0f;

    [System.NonSerialized] public float baseDamage = 1.0f;
    [System.NonSerialized] public float damage = 1.0f;
    [System.NonSerialized] public float bigShotBonus;
    [System.NonSerialized] public int shotsFired;

    [System.NonSerialized] public int baseProjectiles = 1;
    [System.NonSerialized] public int projectiles = 1;
    [System.NonSerialized] public float projectileFanDegrees = 20f;
    [System.NonSerialized] public float aimWander;
    [System.NonSerialized] public float knockback;

    [System.NonSerialized] public float baseLifesteal = 0.0f;
    [System.NonSerialized] public float lifesteal = 0.0f;

    [System.NonSerialized] public float baseRange = 8.0f;
    [System.NonSerialized] public float range = 8.0f;

    [System.NonSerialized] public float baseMovementSpeed = 6.0f;
    [System.NonSerialized] public float movementSpeed = 6.0f;

    [System.NonSerialized] public float critChance = 0f;
    [System.NonSerialized] public float baseCritChance = 0f;
    [System.NonSerialized] public float weaponCritChanceBonus;

    [System.NonSerialized] public float critMultiplier = 2f;
    [System.NonSerialized] public float baseCritMultiplier = 2f;

    [System.NonSerialized] public float critKillPopDamageShare;
    [System.NonSerialized] public int critHealingRanks;

    [System.NonSerialized] public float dodge = 0f;
    [System.NonSerialized] public float baseDodge = 0f;
    [System.NonSerialized] public int closeCallRanks;
    [System.NonSerialized] public float closeCallStrengthMultiplier = 1f;

    [System.NonSerialized] public float baseHP = 3;

    [System.NonSerialized] public float baseHpRegenPerMinute = 0f;
    [System.NonSerialized] public float hpRegenPerMinute = 0f;

    [System.NonSerialized] public float basePullGemsRange = 6;
    [System.NonSerialized] public float pullGemsRange = 6;

    [System.NonSerialized] public int armor = 0;
    [System.NonSerialized] public int baseArmor = 0;
    [System.NonSerialized] public float damageReduction = 0f;
    [System.NonSerialized] public float baseDamageReduction = 0f;

    [System.NonSerialized] public float doubleGemChance;
    [System.NonSerialized] public float gemPopDamage;

    [System.NonSerialized] public int gemHealingRanks;
    [System.NonSerialized] public int gemsTowardsHealing;

    [System.NonSerialized] public float freezeChance = 0f;
    [System.NonSerialized] public float area = 0f;
    [System.NonSerialized] public float baseArea = 0f;
    [System.NonSerialized] public float nearbyMobSlow = 0f;
    [System.NonSerialized] public bool shockwaveUnlocked;
    [System.NonSerialized] public bool bulkBurnUnlocked;
    [System.NonSerialized] public float shockwaveStrengthMultiplier = 1f;
    [System.NonSerialized] public float bulkBurnStrengthMultiplier = 1f;

    [System.NonSerialized] public bool dashUnlocked;
    [System.NonSerialized] public float dashDistance;
    [System.NonSerialized] public float dashRecharge;

    [System.NonSerialized] public int rerollsLeft = 0;

    [System.NonSerialized] public float incomingDamageMultiplier = 1f;
    [System.NonSerialized] public bool feather;
    [System.NonSerialized] public float featherMaxHitMaxHpFraction;
    [System.NonSerialized] public float dashDistanceMultiplier = 1f;
    [System.NonSerialized] public bool vampireFangs;
    [System.NonSerialized] public bool magicMirror;
    [System.NonSerialized] public float magicMirrorDamageMultiplier = 1f;
    [System.NonSerialized] public bool greedyWig;
    [System.NonSerialized] public float hotGemLifetime;
    [System.NonSerialized] public bool plotArmorAvailable;
    [System.NonSerialized] public int plotArmorSavesRemaining;
    [System.NonSerialized] public bool petRock;
    [System.NonSerialized] public int petRockCount;

    private void Awake()
    {
        InitializeFromCalibration();
    }

    public void InitializeFromCalibration()
    {
        PlayerCalibration values = Calibration.Current.player;
        baseDamage = damage = values.damage;
        baseProjectiles = projectiles = values.projectiles;
        aimWander = 0f;
        knockback = 0f;
        baseRange = range = values.range;
        baseMovementSpeed = movementSpeed = values.movementSpeed;
        baseCritChance = critChance = values.critChance;
        baseCritMultiplier = critMultiplier = values.critMultiplier;
        baseHP = values.hp;
        basePullGemsRange = pullGemsRange = values.pullRange;
        featherMaxHitMaxHpFraction = Calibration.Current.passives.featherMaxHitMaxHpFraction;
    }

    public void Setup(GameSetup gameSetup)
    {
        klass = gameSetup.klass;

        HeroCalibration hero = Calibration.Current.heroes.FirstOrDefault(value => value.name == klass);
        int heroLevel = gameSetup.LevelOf(HeroLevels.Kind, klass);
        HeroLevels.ApplyHomeStat(this, klass, heroLevel);
        projectiles = WeaponLevels.ProjectileCount(gameSetup.weapon,
            gameSetup.LevelOf(WeaponLevels.Kind, gameSetup.weapon));
        projectileFanDegrees = Calibration.Current.player.projectileFanDegrees;
        weaponCritChanceBonus = gameSetup.weapon == Loadout.Beam
            ? WeaponLevels.TraitValue(gameSetup.weapon,
                gameSetup.LevelOf(WeaponLevels.Kind, gameSetup.weapon))
            : 0f;

        movementSpeed = baseMovementSpeed;
        hpRegenPerMinute = baseHpRegenPerMinute;

        damageReduction = Rules.ArmorToDamageReduction(armor);

        rerollsLeft = Calibration.Current.levels.rerollsPerRun;

        dashUnlocked = klass == "Virus";
        dashDistance = dashUnlocked ? Calibration.Current.dash.distance : 0f;
        dashRecharge = dashUnlocked ? HeroLevels.PerkValue("Virus", gameSetup.LevelOf(HeroLevels.Kind, "Virus")) : 0f;

        ApplyPassive(gameSetup.passiveItem, gameSetup);
        if (gameSetup.passiveItemSlot3 != gameSetup.passiveItem)
            ApplyPassive(gameSetup.passiveItemSlot3, gameSetup);
    }

    private void ApplyPassive(string passiveItem, GameSetup gameSetup)
    {
        switch (passiveItem)
        {
            case Loadout.Feather:
                feather = true;
                featherMaxHitMaxHpFraction = ItemLevels.Value(passiveItem,
                    gameSetup.LevelOf(ItemLevels.Kind, passiveItem));
                dashDistanceMultiplier = Calibration.Current.passives.featherDashDistanceMultiplier;
                break;
            case Loadout.VampireFangs:
                vampireFangs = true;
                lifesteal = ItemLevels.Value(passiveItem,
                    gameSetup.LevelOf(ItemLevels.Kind, passiveItem));
                break;
            case Loadout.MagicMirror:
                magicMirror = true;
                magicMirrorDamageMultiplier = ItemLevels.Value(passiveItem,
                    gameSetup.LevelOf(ItemLevels.Kind, passiveItem));
                break;
            case Loadout.PlotArmor:
                plotArmorSavesRemaining += ItemLevels.PlotArmorSaves(
                    gameSetup.LevelOf(ItemLevels.Kind, passiveItem));
                plotArmorAvailable = plotArmorSavesRemaining > 0;
                break;
            case Loadout.GreedyWig:
                greedyWig = true;
                hotGemLifetime = ItemLevels.Value(passiveItem,
                    gameSetup.LevelOf(ItemLevels.Kind, passiveItem));
                break;
            case Loadout.PetRock:
                petRock = true;
                petRockCount += ItemLevels.PetRockCount(
                    gameSetup.LevelOf(ItemLevels.Kind, passiveItem));
                break;
        }
    }
}
