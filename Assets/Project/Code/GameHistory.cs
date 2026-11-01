using System.Collections.Generic;
using UnityEngine;
using System;
using System.Linq;

public class Run
{
    public const string UnknownKiller = "Unknown cosmic nonsense";

    public DateTime ended;
    public string klass;
    // Kept for old saves and code which expects the first equipped item.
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

    public Run(DateTime ended, string klass, int level, int secondsSurvived, int upgradesGathered, bool success)
        : this(ended, klass, "N/A", level, secondsSurvived, upgradesGathered, success)
    {
    }

    public Run(DateTime ended, string klass, string item, int level, int secondsSurvived, int upgradesGathered, bool success)
        : this(ended, klass, new[] { item }, level, secondsSurvived, upgradesGathered, success, UnknownKiller)
    {
    }

    public Run(DateTime ended, string klass, IEnumerable<string> items, int level,
        int secondsSurvived, int upgradesGathered, bool success, string killedBy,
        IEnumerable<string> newUnlocks = null, RunTelemetry telemetry = null,
        BuildIdentity build = null, string playerId = null)
        : this(ended, klass, items, level, secondsSurvived, upgradesGathered, success, killedBy,
            newUnlocks, telemetry, build, playerId, 1)
    {
    }

    public Run(DateTime ended, string klass, IEnumerable<string> items, int level,
        int secondsSurvived, int upgradesGathered, bool success, string killedBy,
        IEnumerable<string> newUnlocks, RunTelemetry telemetry,
        BuildIdentity build, string playerId, int heroLevel)
        : this(ended, klass, items, level, secondsSurvived, upgradesGathered, success, killedBy,
            newUnlocks, telemetry, build, playerId, heroLevel, 1)
    {
    }

    public Run(DateTime ended, string klass, IEnumerable<string> items, int level,
        int secondsSurvived, int upgradesGathered, bool success, string killedBy,
        IEnumerable<string> newUnlocks, RunTelemetry telemetry,
        BuildIdentity build, string playerId, int heroLevel, int weaponLevel)
    {
        this.ended = ended;
        this.klass = klass;
        this.items = items == null
            ? new List<string>()
            : items.Where(value => !string.IsNullOrWhiteSpace(value)).ToList();
        item = this.items.Count > 0 ? this.items[0] : "N/A";
        this.level = level;
        this.secondsSurvived = secondsSurvived;
        this.upgradesGathered = upgradesGathered;
        this.success = success;
        this.killedBy = string.IsNullOrWhiteSpace(killedBy) ? UnknownKiller : killedBy;
        this.newUnlocks = newUnlocks == null
            ? new List<string>()
            : newUnlocks.Where(value => !string.IsNullOrWhiteSpace(value)).ToList();
        this.telemetry = telemetry;
        this.build = build;
        this.playerId = playerId;
        this.heroLevel = Mathf.Max(1, heroLevel);
        this.weaponLevel = Mathf.Max(1, weaponLevel);
    }

    public string PlayTime()
    {
        TimeSpan ts = TimeSpan.FromSeconds(secondsSurvived);
        return $"{ts.Minutes}:{ts.Seconds:00}";
    }

    public string ItemsText()
    {
        return items != null && items.Count > 0 ? string.Join(", ", items) : item ?? "N/A";
    }

    public string ItemsWithWeaponLevelText()
    {
        if (items == null || items.Count == 0)
            return $"{item ?? "N/A"} · Level {weaponLevel}";
        return string.Join(", ", items.Select((value, index) =>
        {
            if (index == 0) return $"{value} · Level {weaponLevel}";
            ThingLevel itemLevel = telemetry?.levels?.items?.FirstOrDefault(saved => saved.name == value);
            return itemLevel == null ? value : $"{value} · Level {itemLevel.level}";
        }));
    }

    public string UnlocksText()
    {
        return newUnlocks != null && newUnlocks.Count > 0 ? string.Join(", ", newUnlocks) : "None";
    }

    public string ChestRewardText()
    {
        return telemetry != null && telemetry.chestReward == "+1 currency"
            ? "+1 currency"
            : null;
    }

    public string HeroFreedText() => string.IsNullOrWhiteSpace(telemetry?.heroFreed)
        ? null
        : $"The {telemetry.heroFreed} is free!";

    public string DamageText()
    {
        if (telemetry == null || telemetry.damageDealt == null || telemetry.damageDealt.Count == 0)
            return "None";
        return string.Join(", ", telemetry.damageDealt.Select(value =>
            $"{RunTelemetryNames.Display(value.source)}: {value.value:0.#}"));
    }

    public string KillsText()
    {
        if (telemetry == null || telemetry.kills == null || telemetry.kills.Count == 0)
            return "None";
        return string.Join(", ", telemetry.kills.Select(value => $"{value.source}: {value.count}"));
    }

    public string LevelUpTimesText()
    {
        if (telemetry == null || telemetry.levelUps == null || telemetry.levelUps.Count == 0)
            return "None";
        List<LevelUpTelemetry> levels = telemetry.levelUps.Where(value => !value.isShrine).ToList();
        return levels.Count == 0 ? "None" : string.Join(", ", levels.Select(value =>
            TimeSpan.FromSeconds(value.time).ToString(@"m\:ss")));
    }

    public string ShrinesText()
    {
        if (telemetry == null || telemetry.shrines == null || telemetry.shrines.Count == 0)
            return "None";
        return string.Join(", ", telemetry.shrines.Select(value =>
        {
            string banned = value.bannedSchool ? ", BANNED" : string.Empty;
            string guard = $"{RunTelemetryNames.Display(value.type)} ({value.guardHp:0.#} HP{banned})";
            if (!value.claimed) return guard + ": unclaimed";
            if (value.perkPicked == null) return guard + ": claimed";
            return $"{guard}: {value.perkPicked.name} [{value.perkPicked.rarity}]";
        }));
    }

    public string SchoolsText()
    {
        if (telemetry == null || telemetry.schools == null || telemetry.schools.Count == 0)
            return "None";
        string home = RunTelemetryNames.Display(telemetry.heroHomeSchool);
        return string.Join(", ", telemetry.schools.Select(value =>
        {
            string school = RunTelemetryNames.Display(value.school);
            return school == home ? $"{school} (home)" : school;
        }));
    }

    public string DashesUsedText() => telemetry == null ? "0" : telemetry.dashesUsed.ToString();
    public string RerollsText() => telemetry == null
        ? "0 / +0"
        : $"{telemetry.rerollsUsed} / +{telemetry.rerollsGainedFromPerks}";
    public string SwiftShrineDashesUsedText() => telemetry == null
        ? "0"
        : telemetry.swiftShrineDashesUsed.ToString();
    public string HiccupHitsTakenText() => telemetry == null ? "0" : telemetry.hiccupHitsTaken.ToString();
    public string HiccupDashesUsedText() => telemetry == null ? "0" : telemetry.hiccupDashesUsed.ToString();
    public string ShieldHitsBlockedText() => telemetry == null ? "0" : telemetry.shieldHitsBlocked.ToString();
    public string FeatherAbsorbedText()
    {
        if (telemetry == null || telemetry.damagePrevented == null)
            return "0";
        return telemetry.damagePrevented
            .Where(value => value.source == Loadout.Feather)
            .Sum(value => value.value).ToString("0.#");
    }

    public bool WoreFeather() =>
        (items != null && items.Contains(Loadout.Feather)) || item == Loadout.Feather;
    public string DuckCritsText()
    {
        if (telemetry == null) return "0 (+0 damage)";
        int count = telemetry.forcedCrits == null ? 0 : telemetry.forcedCrits
            .Where(value => value.source == CritResolver.DuckSource).Sum(value => value.count);
        float damage = telemetry.forcedCritBonusDamage == null ? 0f : telemetry.forcedCritBonusDamage
            .Where(value => value.source == CritResolver.DuckSource).Sum(value => value.value);
        return $"{count} (+{damage:0.#} damage)";
    }
    public string FirstHitCritsText()
    {
        if (telemetry == null) return "0 (+0 damage)";
        int count = telemetry.forcedCrits == null ? 0 : telemetry.forcedCrits
            .Where(value => value.source == CritResolver.FirstHitsSource).Sum(value => value.count);
        float damage = telemetry.forcedCritBonusDamage == null ? 0f : telemetry.forcedCritBonusDamage
            .Where(value => value.source == CritResolver.FirstHitsSource).Sum(value => value.value);
        return $"{count} (+{damage:0.#} damage)";
    }
    public string DodgesText()
    {
        if (telemetry == null || telemetry.dodges == null || telemetry.dodges.Count == 0)
            return "None";
        return string.Join(", ", telemetry.dodges.Select(value => $"{value.source}: {value.count}"));
    }
    public string PerkFreezesText() => telemetry == null ? "0" : telemetry.perkFreezes.ToString();
    public string ShockwavesFiredText() => telemetry == null ? "0" : telemetry.shockwavesFired.ToString();
    public string BigShotsFiredText() => telemetry == null ? "0" : telemetry.bigShotsFired.ToString();
    public string CopiesMadeText() => telemetry != null && telemetry.version < 27 && telemetry.copiesMade > 0
        ? telemetry.copiesMade.ToString()
        : null;
    public string MobsTurnedIntoSheepText() => telemetry == null ? "0" : telemetry.mobsTurnedIntoSheep.ToString();
    public string MobsSwitchedText() => telemetry == null ? "0" : telemetry.mobsSwitched.ToString();
    public string SheepKilledText() => telemetry == null ? "0" : telemetry.sheepKilled.ToString();
    public string AreaText() => $"+{(telemetry == null ? 0f : telemetry.area) * 100f:0.#}%";
    public string AimWanderText() => $"±{(telemetry == null ? 0f : telemetry.aimWander):0.##}°";
    public string StandingStillMaximumText() =>
        $"{(telemetry == null ? 1f : Mathf.Max(1f, telemetry.standingStillMaximum)):0.##}×";
    public string DibeblosFullSpeedTimeText()
    {
        float seconds = telemetry == null ? 0f : telemetry.dibeblosFullSpeedSeconds;
        return TimeSpan.FromSeconds(Math.Round(seconds)).ToString(@"m\:ss");
    }
    public string CritHealingText()
    {
        if (telemetry == null || telemetry.healing == null)
            return "0";
        return telemetry.healing
            .Where(value => value.source == PrecisionEffects.CritHealingSource)
            .Sum(value => value.value).ToString("0.#");
    }

    public string GemHealingText()
    {
        if (telemetry == null || telemetry.healing == null)
            return "0";
        return telemetry.healing
            .Where(value => value.source == GreedEffects.GemHealingSource)
            .Sum(value => value.value).ToString("0.#");
    }

    public bool WoreVampireFangs() =>
        (items != null && items.Contains(Loadout.VampireFangs)) || item == Loadout.VampireFangs;

    public string FangsHealingText()
    {
        if (telemetry == null || telemetry.healing == null) return "0";
        return telemetry.healing.Where(value => value.source == Loadout.VampireFangs)
            .Sum(value => value.value).ToString("0.#");
    }

    public string BlockedHealingText()
    {
        if (telemetry == null || telemetry.blockedHealing == null || telemetry.blockedHealing.Count == 0)
            return "None";
        return string.Join(", ", telemetry.blockedHealing.Select(value =>
            $"{value.source}: {value.value:0.#}"));
    }

    public bool WoreGreedyWig()
    {
        return (items != null && items.Contains(Loadout.GreedyWig)) || item == Loadout.GreedyWig;
    }

    public string CooledGemsText()
    {
        return telemetry == null ? "0" : telemetry.hotGemsVanished.ToString();
    }

    public string DoubleGemsDroppedText() =>
        telemetry == null ? "0" : telemetry.doubleXpGemsDropped.ToString();

    public bool CurrencyCapReached()
    {
        return telemetry != null && telemetry.currencyPerRunCap > 0 &&
            telemetry.upgradeGemsDropped - telemetry.bossUpgradeGemsDropped >=
            telemetry.currencyPerRunCap;
    }

    public string UpgradesGatheredText()
    {
        return CurrencyCapReached() ? $"{upgradesGathered} (cap reached)" : upgradesGathered.ToString();
    }

    public string BossLootText()
    {
        if (telemetry == null || telemetry.bossDeathTime < 0f)
            return null;
        return telemetry.bossDropsCollected ? "COLLECTED" : "LEFT IN SPACE";
    }

    public string BossFightText()
    {
        if (telemetry == null || telemetry.bossSpawnTime < 0f)
            return null;
        if (telemetry.bossDeathTime >= 0f)
            return $"Defeated in {FormatDuration(telemetry.bossFightDuration)}";
        if (telemetry.bossHpWhenPlayerDied >= 0f)
            return $"{telemetry.bossHpWhenPlayerDied:0.#} HP left after {FormatDuration(telemetry.bossFightDuration)}";
        return null;
    }

    private static string FormatDuration(float seconds) =>
        TimeSpan.FromSeconds(Math.Max(0, Math.Round(seconds))).ToString(@"m\:ss");
}

public static class RunTelemetryNames
{
    public static string Display(string value)
    {
        if (string.IsNullOrEmpty(value)) return value;
        if (value == "Toughness") return "Bulk";
        if (value == "Toughness Shrine") return "Bulk Shrine";
        if (value == "Toughness Sparks") return "Bulk Sparks";
        return value;
    }
}

[CreateAssetMenu(menuName = "Dibeblos/Game History")]
public class GameHistory : ScriptableObject
{
    public List<Run> runs = new List<Run>();
}
