using UnityEngine;

public class Stats : MonoBehaviour
{
    [System.NonSerialized] public string klass = "N/A";

    [System.NonSerialized] public float baseCooldown = 1.0f;
    [System.NonSerialized] public float cooldown = 1.0f;

    [System.NonSerialized] public float baseAttackSpeed = 1.0f;
    [System.NonSerialized] public float attackSpeed = 1.0f;

    [System.NonSerialized] public float baseDamage = 1.0f;
    [System.NonSerialized] public float damage = 1.0f;

    [System.NonSerialized] public int baseProjectiles = 1;
    [System.NonSerialized] public int projectiles = 1;
    [System.NonSerialized] public int maxProjectiles = 5;

    [System.NonSerialized] public float baseLifesteal = 0.0f;
    [System.NonSerialized] public float lifesteal = 0.0f;

    [System.NonSerialized] public float baseRange = 8.0f;
    [System.NonSerialized] public float range = 8.0f;

    [System.NonSerialized] public float baseMovementSpeed = 6.0f;
    [System.NonSerialized] public float movementSpeed = 6.0f;

    [System.NonSerialized] public float critChance = 0f;
    [System.NonSerialized] public float baseCritChance = 0f;

    [System.NonSerialized] public float critMultiplier = 2f;
    [System.NonSerialized] public float baseCritMultiplier = 2f;

    [System.NonSerialized] public float critKnockback;
    [System.NonSerialized] public bool critKillPopUnlocked;
    [System.NonSerialized] public bool critKillPopAvailable;

    [System.NonSerialized] public float dodge = 0f;
    [System.NonSerialized] public float baseDodge = 0f;
    [System.NonSerialized] public int closeCallRanks;

    [System.NonSerialized] public int baseHP = 3;

    [System.NonSerialized] public float baseHpRegenPerMinute = 0f;
    [System.NonSerialized] public float hpRegenPerMinute = 0f;

    [System.NonSerialized] public float basePullGemsRange = 6;
    [System.NonSerialized] public float pullGemsRange = 6;

    [System.NonSerialized] public int armor = 0;
    [System.NonSerialized] public int baseArmor = 0;
    [System.NonSerialized] public float damageReduction = 0f;
    [System.NonSerialized] public float baseDamageReduction = 0f;

    [System.NonSerialized] public int luck = 0;
    [System.NonSerialized] public int baseLuck = 0;

    [System.NonSerialized] public float xpGain = 1;
    [System.NonSerialized] public float baseXpGain = 1;

    [System.NonSerialized] public float currencyDropChanceMultiplier = 1f;
    [System.NonSerialized] public int currencyCapBonus;
    [System.NonSerialized] public bool greedCurrencyUnlocked;

    [System.NonSerialized] public float bigMobDamage = 0f;
    [System.NonSerialized] public float baseBigMobDamage = 0f;

    [System.NonSerialized] public float freezeChance = 0f;
    [System.NonSerialized] public float nearbyMobSlow = 0f;
    [System.NonSerialized] public bool shockwaveUnlocked;

    [System.NonSerialized] public bool dashUnlocked;
    [System.NonSerialized] public int dashRanks;
    [System.NonSerialized] public float dashDistance;
    [System.NonSerialized] public float dashRecharge;

    [System.NonSerialized] public int rerollsLeft = 0;

    [System.NonSerialized] public float incomingDamageMultiplier = 1f;
    [System.NonSerialized] public float thorns = 0f;
    [System.NonSerialized] public bool magicMirror;
    [System.NonSerialized] public bool plotArmorAvailable;

    private void Awake()
    {
        PlayerCalibration values = Calibration.Current.player;
        baseDamage = damage = values.damage;
        baseProjectiles = projectiles = values.projectiles;
        maxProjectiles = values.maxProjectiles;
        baseRange = range = values.range;
        baseMovementSpeed = movementSpeed = values.movementSpeed;
        baseCritMultiplier = critMultiplier = values.critMultiplier;
        baseHP = values.hp;
        basePullGemsRange = pullGemsRange = values.pullRange;
    }

    public void Setup(GameSetup gameSetup)
    {
        klass = gameSetup.klass;

        baseHP += gameSetup.bonusHP + gameSetup.upgradeHP;

        baseMovementSpeed += gameSetup.bonusMS + gameSetup.upgradeMovementSpeed;
        movementSpeed = baseMovementSpeed;

        baseHpRegenPerMinute += gameSetup.upgradeHpRegen;
        hpRegenPerMinute = baseHpRegenPerMinute;

        armor += gameSetup.bonusArmor;
        damageReduction = Rules.ArmorToDamageReduction(armor);

        dodge += gameSetup.bonusDodge;

        range += gameSetup.bonusRange;

        basePullGemsRange = pullGemsRange = gameSetup.pullRange;

        baseLuck = luck = gameSetup.luck;

        rerollsLeft = gameSetup.rerolls;

        ApplyPassive(gameSetup.passiveItem);
        if (gameSetup.passiveItemSlot3 != gameSetup.passiveItem)
            ApplyPassive(gameSetup.passiveItemSlot3);
    }

    public float DamageAgainst(float amount, Mob mob)
    {
        if (!mob) return amount;
        string mobName = mob.definition ? mob.definition.displayName : mob.gameObject.name;
        return DamageAgainst(amount, bigMobDamage, mobName, mob.isBoss);
    }

    public static float DamageAgainst(float amount, float bonus, string mobName, bool isBoss)
    {
        bool receivesBonus = isBoss || mobName == "Brute" || mobName == "Charger";
        return receivesBonus ? amount * (1f + bonus) : amount;
    }

    private void ApplyPassive(string passiveItem)
    {
        switch (passiveItem)
        {
            case Loadout.ArmorPlate:
                armor += Calibration.Current.passives.armorPlateArmor;
                damageReduction = Rules.ArmorToDamageReduction(armor);
                break;
            case Loadout.Thorns:
                thorns = Calibration.Current.passives.thorns;
                break;
            case Loadout.MagicMirror:
                magicMirror = true;
                break;
            case Loadout.PlotArmor:
                plotArmorAvailable = true;
                break;
            case Loadout.GreedyWig:
                baseHP = Mathf.Max(1, baseHP - Calibration.Current.passives.greedyWigHp);
                xpGain *= Calibration.Current.passives.greedyWigXp;
                break;
            case Loadout.GlassCannon:
                baseDamage *= Calibration.Current.passives.glassCannonDamage;
                damage *= Calibration.Current.passives.glassCannonDamage;
                incomingDamageMultiplier *= Calibration.Current.passives.glassCannonIncomingDamage;
                break;
        }
    }
}
