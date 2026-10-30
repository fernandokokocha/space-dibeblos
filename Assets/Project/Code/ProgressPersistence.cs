using System;
using System.Collections.Generic;
using UnityEngine;

public static class ProgressPersistence
{
    public const string PlayerPrefsKey = "space-dibeblos.save";
    public const int MaxRunHistory = 50;

    private const int CurrentVersion = 15;
    private const string LegacyArmorPlate = "Armor Plate";
    private const string LegacyThorns = "Thorns";
    private const string LegacyGlassCannon = "Glass Cannon";

    [Serializable]
    private class SaveData
    {
        public int version;
        public ProgressionData progression;
        public List<RunData> runs;
    }

    [Serializable]
    private class ProgressionData
    {
        public int upgrades;
        public List<ThingLevel> levels;
        public List<string> unlockedItems;
        public List<string> unlockedHeroes;
        public List<string> bossKillHeroes;
        public string playerId;
    }

    [Serializable]
    private class RunData
    {
        public string ended;
        public string klass;
        public string item;
        public List<string> items;
        public int level;
        public int secondsSurvived;
        public int upgradesGathered;
        public bool success;
        public string killedBy;
        public List<string> newUnlocks;
        public RunTelemetry telemetry;
        public BuildIdentity build;
        public string playerId;
        public int heroLevel;
        public int weaponLevel;
    }

    public static bool Load(GameSetup gameSetup, GameHistory history)
    {
        if (!TryRead(out SaveData data))
        {
            Reset(gameSetup, history);
            return false;
        }

        int loadedVersion = data.version;
        if (loadedVersion < 5)
            data.progression.unlockedItems = new List<string>(Loadout.StartingItems);
        if (loadedVersion < 8 && data.progression.unlockedItems != null)
            data.progression.unlockedItems.RemoveAll(item => item == Loadout.Laser);
        if (loadedVersion < 12 && data.progression.unlockedItems != null &&
            data.progression.unlockedItems.RemoveAll(item => item == LegacyArmorPlate) > 0 &&
            !data.progression.unlockedItems.Contains(Loadout.Feather))
            data.progression.unlockedItems.Add(Loadout.Feather);
        if (loadedVersion < 13)
            MigrateHostageHeroes(data);
        if (loadedVersion < 14)
            MigrateVampireFangs(data.progression);
        MigratePetRock(data.progression);
        ClearRetiredEquippedItem(gameSetup);
        ApplyProgression(data.progression, gameSetup);
        history.runs.Clear();

        int firstRun = Math.Max(0, data.runs.Count - MaxRunHistory);
        for (int i = firstRun; i < data.runs.Count; i++)
        {
            RunData savedRun = data.runs[i];
            if (savedRun == null || !DateTime.TryParse(
                    savedRun.ended,
                    null,
                    System.Globalization.DateTimeStyles.RoundtripKind,
                    out DateTime ended))
            {
                continue;
            }

            List<string> items = savedRun.items;
            if (items == null || items.Count == 0)
                items = new List<string> { savedRun.item ?? "N/A" };

            history.runs.Add(new Run(
                ended,
                savedRun.klass ?? "N/A",
                items,
                savedRun.level,
                savedRun.secondsSurvived,
                savedRun.upgradesGathered,
                savedRun.success,
                savedRun.killedBy ?? Run.UnknownKiller,
                savedRun.newUnlocks,
                savedRun.telemetry,
                savedRun.build,
                savedRun.playerId,
                savedRun.heroLevel,
                savedRun.weaponLevel));
        }

        data.progression = ToData(gameSetup);
        Write(data);

        return true;
    }

    public static void Save(GameSetup gameSetup, GameHistory history)
    {
        SaveData data = CreateSaveData(gameSetup);
        int firstRun = Math.Max(0, history.runs.Count - MaxRunHistory);
        for (int i = firstRun; i < history.runs.Count; i++)
        {
            data.runs.Add(ToData(history.runs[i]));
        }

        Write(data);
    }

    public static void SaveProgression(GameSetup gameSetup)
    {
        SaveData data;
        if (!TryRead(out data))
        {
            data = CreateSaveData(gameSetup);
        }
        else
        {
            data.progression = ToData(gameSetup);
        }

        Write(data);
    }

    private static bool TryRead(out SaveData data)
    {
        data = null;
        string json = PlayerPrefs.GetString(PlayerPrefsKey, string.Empty);
        if (string.IsNullOrWhiteSpace(json))
        {
            return false;
        }

        try
        {
            data = JsonUtility.FromJson<SaveData>(json);
            return data != null &&
                   data.version >= 1 && data.version <= CurrentVersion &&
                   data.progression != null &&
                   data.runs != null;
        }
        catch (Exception exception)
        {
            Debug.LogWarning($"Could not read saved progress; clean defaults will be used. {exception.Message}");
            data = null;
            return false;
        }
    }

    private static SaveData CreateSaveData(GameSetup gameSetup)
    {
        return new SaveData
        {
            version = CurrentVersion,
            progression = ToData(gameSetup),
            runs = new List<RunData>()
        };
    }

    private static ProgressionData ToData(GameSetup gameSetup)
    {
        return new ProgressionData
        {
            upgrades = gameSetup.upgrades,
            levels = gameSetup.SavedLevels(),
            unlockedItems = new List<string>(gameSetup.UnlockedItems),
            unlockedHeroes = new List<string>(gameSetup.UnlockedHeroes),
            bossKillHeroes = new List<string>(gameSetup.BossKillHeroes),
            playerId = EnsurePlayerId(gameSetup)
        };
    }

    private static RunData ToData(Run run)
    {
        return new RunData
        {
            ended = run.ended.ToString("O"),
            klass = run.klass,
            item = run.item,
            items = run.items == null ? new List<string>() : new List<string>(run.items),
            level = run.level,
            secondsSurvived = run.secondsSurvived,
            upgradesGathered = run.upgradesGathered,
            success = run.success,
            killedBy = run.killedBy,
            newUnlocks = run.newUnlocks == null ? new List<string>() : new List<string>(run.newUnlocks),
            telemetry = run.telemetry,
            build = run.build,
            playerId = run.playerId,
            heroLevel = run.heroLevel,
            weaponLevel = run.weaponLevel
        };
    }

    private static void ApplyProgression(ProgressionData data, GameSetup gameSetup)
    {
        gameSetup.upgrades = Math.Max(0, data.upgrades);
        gameSetup.SetLevels(data.levels);
        gameSetup.SetUnlockedItems(data.unlockedItems);
        gameSetup.SetHeroProgress(data.unlockedHeroes, data.bossKillHeroes);
        gameSetup.playerId = string.IsNullOrWhiteSpace(data.playerId)
            ? Guid.NewGuid().ToString("N")
            : data.playerId;
    }

    private static void MigrateHostageHeroes(SaveData data)
    {
        data.progression.unlockedHeroes = new List<string>(GameSetup.StartingHeroes);
        data.progression.bossKillHeroes = new List<string>();
        foreach (RunData run in data.runs)
        {
            bool killedBoss = run != null && (run.success ||
                (run.telemetry != null && run.telemetry.bossDeathTime >= 0f));
            if (!killedBoss || string.IsNullOrWhiteSpace(run.klass)) continue;
            if (!data.progression.bossKillHeroes.Contains(run.klass))
                data.progression.bossKillHeroes.Add(run.klass);
        }
        if (data.progression.bossKillHeroes.Count > 0)
        {
            string freed = GameSetup.HostageHeroes[UnityEngine.Random.Range(0, GameSetup.HostageHeroes.Length)];
            data.progression.unlockedHeroes.Add(freed);
        }
    }

    private static void ClearRetiredEquippedItem(GameSetup gameSetup)
    {
        if (gameSetup.passiveItem == LegacyArmorPlate)
            gameSetup.passiveItem = null;
        if (gameSetup.passiveItemSlot3 == LegacyArmorPlate)
            gameSetup.passiveItemSlot3 = null;
        if (gameSetup.passiveItem == LegacyThorns)
            gameSetup.passiveItem = null;
        if (gameSetup.passiveItemSlot3 == LegacyThorns)
            gameSetup.passiveItemSlot3 = null;
        if (gameSetup.passiveItem == LegacyGlassCannon)
            gameSetup.passiveItem = null;
        if (gameSetup.passiveItemSlot3 == LegacyGlassCannon)
            gameSetup.passiveItemSlot3 = null;
    }

    private static void MigrateVampireFangs(ProgressionData data)
    {
        if (data?.unlockedItems == null) return;
        bool hadThorns = data.unlockedItems.RemoveAll(item => item == LegacyThorns) > 0;
        if (hadThorns && !data.unlockedItems.Contains(Loadout.VampireFangs))
            data.unlockedItems.Add(Loadout.VampireFangs);
    }

    private static void MigratePetRock(ProgressionData data)
    {
        if (data?.unlockedItems == null) return;
        bool hadGlassCannon = data.unlockedItems.RemoveAll(item => item == LegacyGlassCannon) > 0;
        if (hadGlassCannon && !data.unlockedItems.Contains(Loadout.PetRock))
            data.unlockedItems.Add(Loadout.PetRock);
    }

    private static void Reset(GameSetup gameSetup, GameHistory history)
    {
        gameSetup.ResetProgression();
        history.runs.Clear();
    }

    public static string EnsurePlayerId(GameSetup gameSetup)
    {
        if (string.IsNullOrWhiteSpace(gameSetup.playerId))
            gameSetup.playerId = Guid.NewGuid().ToString("N");
        return gameSetup.playerId;
    }

    private static void Write(SaveData data)
    {
        data.version = CurrentVersion;
        data.runs = data.runs ?? new List<RunData>();
        if (data.runs.Count > MaxRunHistory)
        {
            data.runs.RemoveRange(0, data.runs.Count - MaxRunHistory);
        }

        PlayerPrefs.SetString(PlayerPrefsKey, JsonUtility.ToJson(data));
        PlayerPrefs.Save();
    }
}
