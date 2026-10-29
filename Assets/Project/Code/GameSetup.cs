using UnityEngine;
using System;
using System.Collections.Generic;
using System.Linq;

[CreateAssetMenu(menuName = "Dibeblos/GameSetupData")]
public class GameSetup : ScriptableObject
{
    public string klass;
    public string weapon;
    public string passiveItem;
    public string passiveItemSlot3;
    public int upgrades = 0;
    [NonSerialized] public string playerId;
    [SerializeField] private List<string> unlockedItems = new List<string>(Loadout.StartingItems);
    [SerializeField] private List<ThingLevel> levels = new List<ThingLevel>();
    [NonSerialized] private List<string> newUnlocksThisRun;

    private void OnEnable() => newUnlocksThisRun = new List<string>();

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
        newUnlocksThisRun.Clear();
    }

    public void ResetProgression()
    {
        upgrades = 0;
        playerId = Guid.NewGuid().ToString("N");
        levels = new List<ThingLevel>();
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

    public int LevelOf(string kind, string name)
    {
        EnsureLevelsInitialized();
        ThingLevel entry = levels.FirstOrDefault(value => value.kind == kind && value.name == name);
        return entry == null ? Calibration.Current.levels.minimum :
            Mathf.Clamp(entry.level, Calibration.Current.levels.minimum, Calibration.Current.levels.maximum);
    }

    public bool CanLevel(string kind, string name)
    {
        if (kind == HeroLevels.Kind)
            return Calibration.Current.heroes.Any(value => value.name == name);
        if (kind == WeaponLevels.Kind)
            return Calibration.Current.weapons.Any(value => value.name == name) && IsItemUnlocked(name);
        if (kind == ItemLevels.Kind)
            return ItemLevels.IsSupported(name) && IsItemUnlocked(name);
        return false;
    }

    public bool TryLevelUp(string kind, string name)
    {
        if (!CanLevel(kind, name)) return false;
        int current = LevelOf(kind, name);
        if (current >= Calibration.Current.levels.maximum) return false;
        int cost = HeroLevels.CostForLevel(current);
        if (cost <= 0 || upgrades < cost) return false;
        ThingLevel entry = levels.FirstOrDefault(value => value.kind == kind && value.name == name);
        if (entry == null)
        {
            entry = new ThingLevel { kind = kind, name = name, level = current };
            levels.Add(entry);
        }
        entry.level++;
        upgrades -= cost;
        return true;
    }

    public List<ThingLevel> SavedLevels()
    {
        EnsureLevelsInitialized();
        return levels.Select(value => new ThingLevel { kind = value.kind, name = value.name, level = value.level }).ToList();
    }

    public void SetLevels(IEnumerable<ThingLevel> saved)
    {
        levels = saved == null ? new List<ThingLevel>() : saved
            .Where(value => value != null && !string.IsNullOrWhiteSpace(value.kind) && !string.IsNullOrWhiteSpace(value.name))
            .Select(value => new ThingLevel { kind = value.kind, name = value.name,
                level = Mathf.Clamp(value.level, Calibration.Current.levels.minimum, Calibration.Current.levels.maximum) })
            .ToList();
    }

    private void EnsureLevelsInitialized()
    {
        if (levels == null) levels = new List<ThingLevel>();
    }
    public void Setup()
    {
        Calibration.Current.Hero(klass);
    }
}
