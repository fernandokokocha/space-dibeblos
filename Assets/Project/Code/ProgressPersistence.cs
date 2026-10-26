using System;
using System.Collections.Generic;
using UnityEngine;

public static class ProgressPersistence
{
    public const string PlayerPrefsKey = "space-dibeblos.save";
    public const int MaxRunHistory = 50;

    private const int CurrentVersion = 8;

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
        public int maxProjectiles;
        public int maxProjectilesLifesteal;
        public int luck;
        public int pullRange;
        public float xpGain;
        public int rerolls;
        public int upgradeHP;
        public float upgradeMovementSpeed;
        public float upgradeHpRegen;
        public List<string> unlockedItems;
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
    }

    public static bool Load(GameSetup gameSetup, GameHistory history)
    {
        if (!TryRead(out SaveData data))
        {
            Reset(gameSetup, history);
            return false;
        }

        int loadedVersion = data.version;
        if (loadedVersion == 1)
            MigrateToVersion2(data.progression);
        if (loadedVersion < 5)
            data.progression.unlockedItems = new List<string>(Loadout.StartingItems);
        if (loadedVersion < 8 && data.progression.unlockedItems != null)
            data.progression.unlockedItems.RemoveAll(item => item == Loadout.Laser);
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
                savedRun.playerId));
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
            maxProjectiles = gameSetup.maxProjectiles,
            maxProjectilesLifesteal = gameSetup.maxProjectilesLifesteal,
            luck = gameSetup.luck,
            pullRange = gameSetup.pullRange,
            xpGain = gameSetup.xpGain,
            rerolls = gameSetup.rerolls,
            upgradeHP = gameSetup.upgradeHP,
            upgradeMovementSpeed = gameSetup.upgradeMovementSpeed,
            upgradeHpRegen = gameSetup.upgradeHpRegen,
            unlockedItems = new List<string>(gameSetup.UnlockedItems),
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
            playerId = run.playerId
        };
    }

    private static void ApplyProgression(ProgressionData data, GameSetup gameSetup)
    {
        gameSetup.upgrades = Math.Max(0, data.upgrades);
        gameSetup.maxProjectiles = Snap(data.maxProjectiles, GameSetup.MaxProjectilesBase,
            GameSetup.MaxProjectilesStep, GameSetup.MaxProjectilesCap);
        gameSetup.maxProjectilesLifesteal = Snap(data.maxProjectilesLifesteal,
            GameSetup.ProjectilesWithEffectBase, GameSetup.ProjectilesWithEffectStep,
            GameSetup.ProjectilesWithEffectCap);
        gameSetup.luck = Snap(data.luck, GameSetup.LuckBase, GameSetup.LuckStep, GameSetup.LuckCap);
        gameSetup.pullRange = Snap(data.pullRange, GameSetup.PullRangeBase,
            GameSetup.PullRangeStep, GameSetup.PullRangeCap);
        gameSetup.xpGain = Snap(data.xpGain, GameSetup.XpGainBase,
            GameSetup.XpGainStep, GameSetup.XpGainCap);
        gameSetup.rerolls = Snap(data.rerolls, GameSetup.RerollsBase,
            GameSetup.RerollsStep, GameSetup.RerollsCap);
        gameSetup.upgradeHP = Snap(data.upgradeHP, GameSetup.UpgradeHpBase,
            GameSetup.UpgradeHpStep, GameSetup.UpgradeHpCap);
        gameSetup.upgradeMovementSpeed = Snap(data.upgradeMovementSpeed,
            GameSetup.MovementSpeedBase, GameSetup.MovementSpeedStep, GameSetup.MovementSpeedCap);
        gameSetup.upgradeHpRegen = Snap(data.upgradeHpRegen,
            GameSetup.HpRegenBase, GameSetup.HpRegenStep, GameSetup.HpRegenCap);
        gameSetup.SetUnlockedItems(data.unlockedItems);
        gameSetup.playerId = string.IsNullOrWhiteSpace(data.playerId)
            ? Guid.NewGuid().ToString("N")
            : data.playerId;

        if (gameSetup.SpentPoints() > gameSetup.upgrades)
            gameSetup.ResetUpgradeValues();
    }

    private static int Snap(int value, int baseValue, int step, int cap)
    {
        int clamped = Mathf.Clamp(value, baseValue, cap);
        return baseValue + Mathf.RoundToInt((clamped - baseValue) / (float)step) * step;
    }

    private static float Snap(float value, float baseValue, float step, float cap)
    {
        float clamped = Mathf.Clamp(value, baseValue, cap);
        return baseValue + Mathf.RoundToInt((clamped - baseValue) / step) * step;
    }

    private static void MigrateToVersion2(ProgressionData data)
    {
        data.luck = GameSetup.LuckBase;
        data.xpGain = GameSetup.XpGainBase;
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
