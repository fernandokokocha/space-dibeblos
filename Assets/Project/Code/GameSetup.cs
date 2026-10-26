using UnityEngine;
using System;
using System.Collections.Generic;
using System.Linq;

[CreateAssetMenu(menuName = "Dibeblos/GameSetupData")]
public class GameSetup : ScriptableObject
{
    private static UpgradeCalibration Upgrade(string name) => Calibration.Current.Upgrade(name);
    public static int MaxProjectilesBase => Mathf.RoundToInt(Upgrade("maxProjectiles").baseValue);
    public static int MaxProjectilesStep => Mathf.RoundToInt(Upgrade("maxProjectiles").step);
    public static int MaxProjectilesCap => Mathf.RoundToInt(Upgrade("maxProjectiles").cap);
    public static int ProjectilesWithEffectBase => Mathf.RoundToInt(Upgrade("projectilesWithEffect").baseValue);
    public static int ProjectilesWithEffectStep => Mathf.RoundToInt(Upgrade("projectilesWithEffect").step);
    public static int ProjectilesWithEffectCap => Mathf.RoundToInt(Upgrade("projectilesWithEffect").cap);
    public static int LuckBase => Mathf.RoundToInt(Upgrade("luck").baseValue);
    public static int LuckStep => Mathf.RoundToInt(Upgrade("luck").step);
    public static int LuckCap => Mathf.RoundToInt(Upgrade("luck").cap);
    public static int PullRangeBase => Mathf.RoundToInt(Upgrade("pullRange").baseValue);
    public static int PullRangeStep => Mathf.RoundToInt(Upgrade("pullRange").step);
    public static int PullRangeCap => Mathf.RoundToInt(Upgrade("pullRange").cap);
    public static int XpGainBase => Mathf.RoundToInt(Upgrade("xpGain").baseValue);
    public static int XpGainStep => Mathf.RoundToInt(Upgrade("xpGain").step);
    public static int XpGainCap => Mathf.RoundToInt(Upgrade("xpGain").cap);
    public static int RerollsBase => Mathf.RoundToInt(Upgrade("rerolls").baseValue);
    public static int RerollsStep => Mathf.RoundToInt(Upgrade("rerolls").step);
    public static int RerollsCap => Mathf.RoundToInt(Upgrade("rerolls").cap);
    public static int UpgradeHpBase => Mathf.RoundToInt(Upgrade("hp").baseValue);
    public static int UpgradeHpStep => Mathf.RoundToInt(Upgrade("hp").step);
    public static int UpgradeHpCap => Mathf.RoundToInt(Upgrade("hp").cap);
    public static float MovementSpeedBase => Upgrade("movementSpeed").baseValue;
    public static float MovementSpeedStep => Upgrade("movementSpeed").step;
    public static float MovementSpeedCap => Upgrade("movementSpeed").cap;
    public static float HpRegenBase => Upgrade("hpRegen").baseValue;
    public static float HpRegenStep => Upgrade("hpRegen").step;
    public static float HpRegenCap => Upgrade("hpRegen").cap;

    public string klass;
    public string weapon;
    public string passiveItem;
    public string passiveItemSlot3;
    public int bonusHP = 0;
    public float bonusMS = 0;
    public float bonusRange = 0;
    public int bonusArmor = 0;
    public float bonusDodge = 0;
    public int upgrades = 0;
    public int maxProjectiles = MaxProjectilesBase;
    public int maxProjectilesLifesteal = ProjectilesWithEffectBase;
    public int luck = LuckBase;
    public int pullRange = PullRangeBase;
    public float xpGain = XpGainBase;
    public int rerolls = RerollsBase;
    public int upgradeHP = UpgradeHpBase;
    public float upgradeMovementSpeed = MovementSpeedBase;
    public float upgradeHpRegen = HpRegenBase;
    [NonSerialized] public string playerId;
    [SerializeField] private List<string> unlockedItems = new List<string>(Loadout.StartingItems);
    [NonSerialized] private readonly List<string> newUnlocksThisRun = new List<string>();

    public IReadOnlyList<string> UnlockedItems
    {
        get
        {
            EnsureUnlocksInitialized();
            return unlockedItems;
        }
    }

    public IReadOnlyList<string> NewUnlocksThisRun => newUnlocksThisRun;

    public bool IsThirdPassiveSlotUnlocked
    {
        get
        {
            EnsureUnlocksInitialized();
            return Loadout.UnlockableItems.All(unlockedItems.Contains);
        }
    }

    public void Clear()
    {
        klass = "N/A";
        weapon = null;
        passiveItem = null;
        passiveItemSlot3 = null;
        bonusHP = 0;
        bonusMS = 0;
        bonusRange = 0;
        bonusArmor = 0;
        bonusDodge = 0;
        newUnlocksThisRun.Clear();
    }

    public void ResetProgression()
    {
        upgrades = 0;
        playerId = Guid.NewGuid().ToString("N");
        ResetUpgradeValues();
        LockAllItems();
    }

    public bool IsItemUnlocked(string item)
    {
        EnsureUnlocksInitialized();
        return unlockedItems.Contains(item);
    }

    public bool UnlockItem(string item)
    {
        EnsureUnlocksInitialized();
        if (!Loadout.IsKnownItem(item) || unlockedItems.Contains(item))
            return false;

        unlockedItems.Add(item);
        newUnlocksThisRun.Add(item);
        return true;
    }

    public void LockAllItems()
    {
        unlockedItems = new List<string>(Loadout.StartingItems);
        newUnlocksThisRun.Clear();
    }

    public void SetUnlockedItems(IEnumerable<string> items)
    {
        unlockedItems = new List<string>(Loadout.StartingItems);
        if (items != null)
            foreach (string item in items.Where(Loadout.IsKnownItem))
                if (!unlockedItems.Contains(item))
                    unlockedItems.Add(item);
        newUnlocksThisRun.Clear();
    }

    public List<string> EquippedItems()
    {
        var items = new List<string>();
        AddEquipped(items, weapon);
        AddEquipped(items, passiveItem);
        AddEquipped(items, passiveItemSlot3);
        return items;
    }

    private static void AddEquipped(List<string> items, string item)
    {
        if (!string.IsNullOrWhiteSpace(item) && !items.Contains(item))
            items.Add(item);
    }

    private void EnsureUnlocksInitialized()
    {
        if (unlockedItems == null || unlockedItems.Count == 0)
            unlockedItems = new List<string>(Loadout.StartingItems);
        foreach (string startingItem in Loadout.StartingItems)
            if (!unlockedItems.Contains(startingItem))
                unlockedItems.Add(startingItem);
    }

    public void ResetUpgradeValues()
    {
        maxProjectiles = MaxProjectilesBase;
        maxProjectilesLifesteal = ProjectilesWithEffectBase;
        luck = LuckBase;
        pullRange = PullRangeBase;
        xpGain = XpGainBase;
        rerolls = RerollsBase;
        upgradeHP = UpgradeHpBase;
        upgradeMovementSpeed = MovementSpeedBase;
        upgradeHpRegen = HpRegenBase;
    }

    public int SpentPoints()
    {
        return Points(maxProjectiles, MaxProjectilesBase, MaxProjectilesStep) +
            Points(maxProjectilesLifesteal, ProjectilesWithEffectBase, ProjectilesWithEffectStep) +
            Points(luck, LuckBase, LuckStep) +
            Points(pullRange, PullRangeBase, PullRangeStep) +
            Points(xpGain, XpGainBase, XpGainStep) +
            Points(rerolls, RerollsBase, RerollsStep) +
            Points(upgradeHP, UpgradeHpBase, UpgradeHpStep) +
            Points(upgradeMovementSpeed, MovementSpeedBase, MovementSpeedStep) +
            Points(upgradeHpRegen, HpRegenBase, HpRegenStep);
    }

    private static int Points(float value, float baseValue, float step)
    {
        return Mathf.Max(0, Mathf.RoundToInt((value - baseValue) / step));
    }
    public void Setup()
    {
        HeroCalibration hero = Calibration.Current.Hero(klass);
        bonusHP = hero.hpBonus;
        bonusMS = hero.movementSpeedBonus;
        bonusRange = hero.rangeBonus;
        bonusArmor = hero.armorBonus;
        bonusDodge = hero.dodgeBonus;
    }
}
