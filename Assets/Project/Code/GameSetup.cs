using UnityEngine;
using System;
using System.Collections.Generic;
using System.Linq;

[CreateAssetMenu(menuName = "Dibeblos/GameSetupData")]
public class GameSetup : ScriptableObject
{
    public const int MaxProjectilesBase = 3;
    public const int MaxProjectilesStep = 1;
    public const int MaxProjectilesCap = 12;
    public const int ProjectilesWithEffectBase = 1;
    public const int ProjectilesWithEffectStep = 1;
    public const int ProjectilesWithEffectCap = 12;
    public const int LuckBase = 0;
    public const int LuckStep = 3;
    public const int LuckCap = 30;
    public const int PullRangeBase = 6;
    public const int PullRangeStep = 1;
    public const int PullRangeCap = 25;
    public const int XpGainBase = 100;
    public const int XpGainStep = 10;
    public const int XpGainCap = 150;
    public const int RerollsBase = 0;
    public const int RerollsStep = 1;
    public const int RerollsCap = 10;
    public const int UpgradeHpBase = 0;
    public const int UpgradeHpStep = 1;
    public const int UpgradeHpCap = 3;
    public const float MovementSpeedBase = 0f;
    public const float MovementSpeedStep = .5f;
    public const float MovementSpeedCap = 1.5f;
    public const float HpRegenBase = 0f;
    public const float HpRegenStep = 1f;
    public const float HpRegenCap = 3f;

    public string klass;
    public string weapon;
    public string passiveItem;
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

    public void Clear()
    {
        klass = "N/A";
        weapon = null;
        passiveItem = null;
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
        if (!Loadout.IsKnownItem(item) || item == Loadout.Laser || unlockedItems.Contains(item))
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
                if (item != Loadout.Laser && !unlockedItems.Contains(item))
                    unlockedItems.Add(item);
        newUnlocksThisRun.Clear();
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
        switch (klass)
        {
            case "Druid":
                bonusMS = 3;
                break;
            case "Welder":
                bonusHP = 3;
                bonusArmor = 20;
                break;
            case "Virus":
                bonusDodge = 0.5f;
                break;
        }
    }
}
