using UnityEngine;
using System;
using System.Collections.Generic;
using System.Linq;

[CreateAssetMenu(menuName = "Dibeblos/GameSetupData")]
public class GameSetup : ScriptableObject
{
    public static readonly string[] StartingHeroes = { "Dibeblos", "Druid", "Welder", "Virus" };
    public static readonly string[] HostageHeroes = { "Developer", "Politician" };
    public const int UnlockEverythingUpgrades = 50;

    public string klass;
    public string weapon;
    public string passiveItem;
    public string passiveItemSlot3;
    public int upgrades = 0;
    [NonSerialized] public string playerId;
    [SerializeField] private List<string> unlockedItems = new List<string>(Loadout.StartingItems);
    [SerializeField] private List<string> unlockedHeroes = new List<string>(StartingHeroes);
    [SerializeField] private List<string> bossKillHeroes = new List<string>();
    [SerializeField] private List<string> discoveredPerks = new List<string>();
    [SerializeField] private List<string> discoveredMobs = new List<string>();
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
    public IReadOnlyList<string> UnlockedHeroes
    {
        get
        {
            EnsureHeroesInitialized();
            return unlockedHeroes;
        }
    }
    public IReadOnlyList<string> BossKillHeroes
    {
        get
        {
            EnsureHeroesInitialized();
            return bossKillHeroes;
        }
    }
    public IReadOnlyList<string> DiscoveredPerks
    {
        get
        {
            EnsureDiscoveriesInitialized();
            return discoveredPerks;
        }
    }
    public IReadOnlyList<string> DiscoveredMobs
    {
        get
        {
            EnsureDiscoveriesInitialized();
            return discoveredMobs;
        }
    }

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
        playerId = Guid.NewGuid().ToString("N");
        LockEverything();
    }

    public void LockEverything()
    {
        upgrades = 0;
        levels = new List<ThingLevel>();
        LockAllItems();
        unlockedHeroes = new List<string>(StartingHeroes);
        bossKillHeroes = new List<string>();
        discoveredPerks = new List<string>();
        discoveredMobs = new List<string>();
    }

    public void UnlockEverything()
    {
        upgrades = UnlockEverythingUpgrades;
        unlockedItems = Loadout.StartingItems.Concat(Loadout.UnlockableItems).ToList();
        unlockedHeroes = StartingHeroes.Concat(HostageHeroes).ToList();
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

    public bool IsHeroUnlocked(string hero)
    {
        EnsureHeroesInitialized();
        return unlockedHeroes.Contains(hero);
    }

    public bool HasKilledBoss(string hero)
    {
        EnsureHeroesInitialized();
        return bossKillHeroes.Contains(hero);
    }

    public string RecordBossKill(string hero, float randomRoll)
    {
        EnsureHeroesInitialized();
        bool newBossKiller = !string.IsNullOrWhiteSpace(hero) && !bossKillHeroes.Contains(hero);
        int lockedHostages = HostageHeroes.Count(value => !unlockedHeroes.Contains(value));
        string freed = null;
        if (lockedHostages == HostageHeroes.Length)
            freed = randomRoll < .5f ? HostageHeroes[0] : HostageHeroes[1];
        else if (lockedHostages == 1 && newBossKiller)
            freed = HostageHeroes.First(value => !unlockedHeroes.Contains(value));

        if (newBossKiller) bossKillHeroes.Add(hero);
        if (!string.IsNullOrEmpty(freed)) unlockedHeroes.Add(freed);
        return freed;
    }

    public void SetHeroProgress(IEnumerable<string> unlocked, IEnumerable<string> bossKillers)
    {
        unlockedHeroes = new List<string>(StartingHeroes);
        if (unlocked != null)
            foreach (string hero in unlocked.Where(IsKnownHero))
                if (!unlockedHeroes.Contains(hero)) unlockedHeroes.Add(hero);
        bossKillHeroes = bossKillers == null
            ? new List<string>()
            : bossKillers.Where(IsKnownHero).Distinct().ToList();
    }

    public bool DiscoverPerk(string perkId)
    {
        EnsureDiscoveriesInitialized();
        if (string.IsNullOrWhiteSpace(perkId) || !CatalogData.IsKnownPerk(perkId) ||
            discoveredPerks.Contains(perkId)) return false;
        discoveredPerks.Add(perkId);
        return true;
    }

    public bool DiscoverMob(string mobName)
    {
        EnsureDiscoveriesInitialized();
        if (string.IsNullOrWhiteSpace(mobName) ||
            !Calibration.Current.mobs.Any(value => value.name == mobName) ||
            discoveredMobs.Contains(mobName)) return false;
        discoveredMobs.Add(mobName);
        return true;
    }

    public void SetDiscoveries(IEnumerable<string> perks, IEnumerable<string> mobs)
    {
        discoveredPerks = perks == null ? new List<string>() : perks
            .Where(CatalogData.IsKnownPerk).Distinct().ToList();
        discoveredMobs = mobs == null ? new List<string>() : mobs
            .Where(name => Calibration.Current.mobs.Any(value => value.name == name))
            .Distinct().ToList();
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

    private void EnsureHeroesInitialized()
    {
        if (unlockedHeroes == null || unlockedHeroes.Count == 0)
            unlockedHeroes = new List<string>(StartingHeroes);
        foreach (string hero in StartingHeroes)
            if (!unlockedHeroes.Contains(hero)) unlockedHeroes.Add(hero);
        if (bossKillHeroes == null) bossKillHeroes = new List<string>();
    }

    private void EnsureDiscoveriesInitialized()
    {
        if (discoveredPerks == null) discoveredPerks = new List<string>();
        if (discoveredMobs == null) discoveredMobs = new List<string>();
    }

    private static bool IsKnownHero(string hero) =>
        Calibration.Current.heroes.Any(value => value.name == hero);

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
            return Calibration.Current.heroes.Any(value => value.name == name) && IsHeroUnlocked(name);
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
