using System;
using System.Collections.Generic;
using System.Linq;

[Serializable]
public class SourceFloat
{
    public string source;
    public float value;
}

[Serializable]
public class SourceCount
{
    public string source;
    public int count;
}

[Serializable]
public class MinuteSample
{
    public int minute;
    public float xp;
    public float damage;
}

[Serializable]
public class PerkOffer
{
    public string name;
    public string rarity;
    public string school;
}

[Serializable]
public class SchoolCommitment
{
    public string school;
    public int level;
}

[Serializable]
public class PerkOfferSet
{
    public float time;
    public List<PerkOffer> offers = new List<PerkOffer>();
}

[Serializable]
public class LevelUpTelemetry
{
    public float time;
    public bool isShrine;
    public string shrine;
    public List<PerkOffer> offers = new List<PerkOffer>();
    public List<PerkOfferSet> rerolls = new List<PerkOfferSet>();
    public PerkOffer picked;
}

[Serializable]
public class ShrineTelemetry
{
    public string type;
    public float guardHp;
    public bool claimed;
    public bool bannedSchool;
    public PerkOffer perkPicked;
}

[Serializable]
public class RunLevelSnapshot
{
    public int currencyOwned;
    public string hero;
    public int heroLevel;
    public string weapon;
    public int weaponLevel;
    public List<ThingLevel> items = new List<ThingLevel>();

    public static RunLevelSnapshot From(GameSetup setup)
    {
        if (!setup) return new RunLevelSnapshot();
        var result = new RunLevelSnapshot
        {
            currencyOwned = setup.upgrades,
            hero = setup.klass,
            heroLevel = setup.LevelOf(HeroLevels.Kind, setup.klass),
            weapon = setup.weapon,
            weaponLevel = setup.LevelOf("weapon", setup.weapon)
        };
        foreach (string item in new[] { setup.passiveItem, setup.passiveItemSlot3 })
            if (!string.IsNullOrWhiteSpace(item))
                result.items.Add(new ThingLevel { kind = "item", name = item,
                    level = setup.LevelOf("item", item) });
        return result;
    }
}

[Serializable]
public class BossEventTelemetry
{
    public string type;
    public float time;
    public float hp;
}

[Serializable]
public class RunTelemetry
{
    public const int CurrentVersion = 35;

    public int version = CurrentVersion;
    public List<SourceFloat> damageDealt = new List<SourceFloat>();
    public List<SourceFloat> damageTaken = new List<SourceFloat>();
    public List<SourceFloat> damagePrevented = new List<SourceFloat>();
    public List<SourceFloat> healing = new List<SourceFloat>();
    public List<SourceFloat> blockedHealing = new List<SourceFloat>();
    public List<SourceCount> kills = new List<SourceCount>();
    public List<SourceCount> dodges = new List<SourceCount>();
    public int xpGemsDropped;
    public int doubleXpGemsDropped;
    public int xpGemsPickedUp;
    public int rerollsUsed;
    public int rerollsGainedFromPerks;
    public int hotGemsVanished;
    public float hotGemXpVanished;
    public int upgradeGemsDropped;
    public int upgradeGemsPickedUp;
    public int bossUpgradeGemsDropped;
    public int bossUpgradeGemsPickedUp;
    public float bossDeathTime = -1f;
    public bool bossDropsCollected;
    public float bossSpawnTime = -1f;
    public float bossFightDuration = -1f;
    public float bossHpWhenPlayerDied = -1f;
    public List<BossEventTelemetry> bossEvents = new List<BossEventTelemetry>();
    public int currencyPerRunCap;
    public List<float> upgradeGemDropTimes = new List<float>();
    public List<SourceCount> chestsOpened = new List<SourceCount>();
    public float chestReadyTime = -1f;
    public float chestDropTime = -1f;
    public string chestDroppedBy;
    public string chestReward;
    public List<SourceCount> shrinesSpawned = new List<SourceCount>();
    public List<SourceCount> shrinesClaimed = new List<SourceCount>();
    public List<ShrineTelemetry> shrines = new List<ShrineTelemetry>();
    public List<string> unlocks = new List<string>();
    public string heroFreed;
    public List<LevelUpTelemetry> levelUps = new List<LevelUpTelemetry>();
    public List<SchoolCommitment> schools = new List<SchoolCommitment>();
    public string heroHomeSchool;
    public string heroBannedSchool;
    public int dashesUsed;
    public int swiftShrineDashesUsed;
    public int hiccupHitsTaken;
    public int hiccupDashesUsed;
    public int perkFreezes;
    public int shockwavesFired;
    public int bigShotsFired;
    // Legacy version <= 26 field. Kept so old run history can still show it.
    public int copiesMade;
    public int mobsTurnedIntoSheep;
    public int mobsSwitched;
    public int sheepKilled;
    public float area;
    public int projectileCount;
    public float aimWander;
    public float standingStillMaximum = 1f;
    public float dibeblosFullSpeedSeconds;
    public int shieldHitsBlocked;
    public List<SourceCount> forcedCrits = new List<SourceCount>();
    public List<SourceFloat> forcedCritBonusDamage = new List<SourceFloat>();
    public List<MinuteSample> minutes = new List<MinuteSample>();
    public RunLevelSnapshot levels = new RunLevelSnapshot();
}

// One recorder is active during a run. Calls only mutate small dictionaries/lists; serialization
// is deliberately deferred until GameManager ends the run.
public class RunTelemetryRecorder
{
    public static RunTelemetryRecorder Active { get; private set; }

    private readonly Func<float> elapsedSeconds;
    private readonly Dictionary<string, float> damageDealt = new Dictionary<string, float>();
    private readonly Dictionary<string, float> damageTaken = new Dictionary<string, float>();
    private readonly Dictionary<string, float> damagePrevented = new Dictionary<string, float>();
    private readonly Dictionary<string, float> healing = new Dictionary<string, float>();
    private readonly Dictionary<string, float> blockedHealing = new Dictionary<string, float>();
    private readonly Dictionary<string, int> kills = new Dictionary<string, int>();
    private readonly Dictionary<string, int> dodges = new Dictionary<string, int>();
    private readonly Dictionary<string, int> chests = new Dictionary<string, int>();
    private readonly Dictionary<string, int> shrinesSpawned = new Dictionary<string, int>();
    private readonly Dictionary<string, int> shrinesClaimed = new Dictionary<string, int>();
    private readonly Dictionary<string, int> forcedCrits = new Dictionary<string, int>();
    private readonly Dictionary<string, float> forcedCritBonusDamage = new Dictionary<string, float>();
    private readonly Dictionary<int, MinuteSample> minutes = new Dictionary<int, MinuteSample>();
    private readonly RunTelemetry result = new RunTelemetry();
    private readonly Queue<float> pendingLevelUpTimes = new Queue<float>();
    private LevelUpTelemetry openLevelUp;

    public RunTelemetryRecorder(Func<float> elapsedSeconds, GameSetup setup = null)
    {
        this.elapsedSeconds = elapsedSeconds ?? (() => 0f);
        result.levels = RunLevelSnapshot.From(setup);
        HeroCalibration hero = setup == null ? null : Calibration.Current.heroes
            .FirstOrDefault(value => value.name == setup.klass);
        if (hero != null)
        {
            result.heroHomeSchool = hero.homeSchool;
            result.heroBannedSchool = hero.bannedSchool;
            result.schools.Add(new SchoolCommitment { school = hero.homeSchool, level = 1 });
        }
    }

    public static RunTelemetryRecorder Begin(Func<float> elapsedSeconds, GameSetup setup)
    {
        Active = new RunTelemetryRecorder(elapsedSeconds, setup);
        return Active;
    }

    public void RecordDamageDealt(string source, float amount)
    {
        Add(damageDealt, source, amount);
        Minute().damage += Math.Max(0f, amount);
    }

    public void RecordDamageTaken(string source, float amount) => Add(damageTaken, source, amount);
    public void RecordDamagePrevented(string source, float amount) => Add(damagePrevented, source, amount);
    public void RecordHealing(string source, float amount) => Add(healing, source, amount);
    public void RecordBlockedHealing(string source, float amount) => Add(blockedHealing, source, amount);
    public void RecordKill(string mobType) => Add(kills, mobType, 1);
    public void RecordDodge(string attacker) => Add(dodges, attacker, 1);
    public void RecordXpGemsDropped(int count) => result.xpGemsDropped += Math.Max(0, count);
    public void RecordDoubleXpGemDropped() => result.doubleXpGemsDropped++;
    public void RecordXpGemPickedUp() => result.xpGemsPickedUp++;
    public void RecordRerollUsed() => result.rerollsUsed++;
    public void RecordRerollsGained(int count) => result.rerollsGainedFromPerks += Math.Max(0, count);
    public void RecordHotGemVanished(float xp)
    {
        result.hotGemsVanished++;
        result.hotGemXpVanished += Math.Max(0f, xp);
    }
    public void SetCurrencyCap(int cap) => result.currencyPerRunCap = Math.Max(0, cap);

    public void RecordUpgradeGemDropped(bool bossDrop = false)
    {
        result.upgradeGemsDropped++;
        result.upgradeGemDropTimes.Add(Now());
        if (bossDrop) result.bossUpgradeGemsDropped++;
    }

    public void RecordUpgradeGemPickedUp(bool bossDrop = false)
    {
        result.upgradeGemsPickedUp++;
        if (bossDrop) result.bossUpgradeGemsPickedUp++;
    }
    public void RecordBossSpawn() => result.bossSpawnTime = Now();
    public void RecordBossEvent(string type, float hp)
    {
        result.bossEvents.Add(new BossEventTelemetry
        {
            type = CleanSource(type),
            time = Now(),
            hp = Math.Max(0f, hp)
        });
    }
    public void RecordBossPlayerDeath(float hp)
    {
        result.bossHpWhenPlayerDied = Math.Max(0f, hp);
        if (result.bossSpawnTime >= 0f)
            result.bossFightDuration = Math.Max(0f, Now() - result.bossSpawnTime);
    }
    public void RecordBossDeath()
    {
        result.bossDeathTime = Now();
        if (result.bossSpawnTime >= 0f)
            result.bossFightDuration = Math.Max(0f, result.bossDeathTime - result.bossSpawnTime);
    }
    public void RecordChestOpened(string source) => Add(chests, source, 1);
    public void RecordChestReady(float readyAt = -1f) =>
        result.chestReadyTime = readyAt >= 0f ? readyAt : Now();
    public void RecordChestDropped(string source)
    {
        result.chestDropTime = Now();
        result.chestDroppedBy = CleanSource(source);
    }
    public void RecordChestReward(string reward) => result.chestReward = reward;
    public void RecordShrineSpawned(ShrineType type, float guardHp)
    {
        Add(shrinesSpawned, type.ToString(), 1);
        result.shrines.Add(new ShrineTelemetry
        {
            type = ShrineSettings.DisplayName(type),
            guardHp = Math.Max(0f, guardHp)
        });
    }
    public void RecordShrineClaimed(ShrineType type, bool bannedSchool = false)
    {
        Add(shrinesClaimed, type.ToString(), 1);
        ShrineTelemetry shrine = result.shrines.LastOrDefault(value =>
            value.type == ShrineSettings.DisplayName(type) && !value.claimed);
        if (shrine != null)
        {
            shrine.claimed = true;
            shrine.bannedSchool = bannedSchool;
        }
    }

    public void RecordUnlock(string item)
    {
        if (!string.IsNullOrWhiteSpace(item) && !result.unlocks.Contains(item)) result.unlocks.Add(item);
        if (!string.IsNullOrWhiteSpace(item)) result.chestReward = item;
    }

    public void RecordHeroFreed(string hero)
    {
        if (!string.IsNullOrWhiteSpace(hero)) result.heroFreed = hero;
    }

    public void RecordXp(float amount)
    {
        Minute().xp += Math.Max(0f, amount);
    }

    public void RecordDash(bool swiftShrine = false)
    {
        result.dashesUsed++;
        if (swiftShrine) result.swiftShrineDashesUsed++;
    }
    public void RecordHiccupHit() => result.hiccupHitsTaken++;
    public void RecordHiccupDash() => result.hiccupDashesUsed++;
    public void RecordPerkFreeze() => result.perkFreezes++;
    public void RecordBlast() => result.shockwavesFired++;
    public void RecordShockwave() => RecordBlast();
    public void RecordBigShot() => result.bigShotsFired++;
    public void RecordMobTurnedIntoSheep() => result.mobsTurnedIntoSheep++;
    public void RecordMobSwitched() => result.mobsSwitched++;
    public void RecordSheepKilled() => result.sheepKilled++;
    public void RecordFinalArea(float area) => result.area = Math.Max(0f, area);
    public void RecordProjectileCount(int count) => result.projectileCount = Math.Max(0, count);
    public void RecordFinalFirepower(float aimWander, float standingStillMaximum)
    {
        result.aimWander = Math.Max(0f, aimWander);
        result.standingStillMaximum = Math.Max(1f, standingStillMaximum);
    }
    public void RecordDibeblosFullSpeedTime(float seconds) =>
        result.dibeblosFullSpeedSeconds += Math.Max(0f, seconds);
    public void RecordShieldBlock() => result.shieldHitsBlocked++;
    public void RecordForcedCrit(string source, float bonusDamage)
    {
        Add(forcedCrits, source, 1);
        Add(forcedCritBonusDamage, source, bonusDamage);
    }

    public void RecordDuckCrit(float bonusDamage) =>
        RecordForcedCrit(CritResolver.DuckSource, bonusDamage);

    public void QueueLevelUps(int count)
    {
        float time = Now();
        for (int i = 0; i < Math.Max(0, count); i++) pendingLevelUpTimes.Enqueue(time);
    }

    public void BeginLevelUp(IEnumerable<IPerk> offers)
    {
        float time = pendingLevelUpTimes.Count > 0 ? pendingLevelUpTimes.Dequeue() : Now();
        openLevelUp = new LevelUpTelemetry { time = time, offers = Offers(offers) };
        result.levelUps.Add(openLevelUp);
    }

    public void BeginShrineLevelUp(ShrineType type, IEnumerable<IPerk> offers)
    {
        openLevelUp = new LevelUpTelemetry
        {
            time = Now(),
            isShrine = true,
            shrine = ShrineSettings.DisplayName(type),
            offers = Offers(offers)
        };
        result.levelUps.Add(openLevelUp);
    }

    public void RecordReroll(IEnumerable<IPerk> offers)
    {
        if (openLevelUp == null) return;
        openLevelUp.rerolls.Add(new PerkOfferSet { time = Now(), offers = Offers(offers) });
    }

    public void RecordPerkPicked(IPerk perk, int level = 1, bool isShrine = false)
    {
        if (openLevelUp == null || perk == null) return;
        openLevelUp.picked = Offer(perk);
        if (isShrine || openLevelUp.isShrine)
        {
            ShrineTelemetry shrine = result.shrines.LastOrDefault(value =>
                value.type == openLevelUp.shrine && value.perkPicked == null);
            if (shrine != null) shrine.perkPicked = openLevelUp.picked;
            openLevelUp = null;
            return;
        }
        string school = perk.school.ToString();
        if (result.schools.Count < 3 && !result.schools.Any(value => value.school == school))
            result.schools.Add(new SchoolCommitment { school = school, level = Math.Max(1, level) });
        openLevelUp = null;
    }

    public RunTelemetry Finish()
    {
        if (result.bossDeathTime >= 0f)
        {
            bool gemsCollected = result.bossUpgradeGemsPickedUp >= result.bossUpgradeGemsDropped;
            bool bossChestDropped = string.Equals(result.chestDroppedBy, "Boss", StringComparison.Ordinal);
            bool bossChestCollected = !bossChestDropped ||
                (chests.TryGetValue("Boss", out int opened) && opened > 0);
            result.bossDropsCollected = gemsCollected && bossChestCollected;
        }
        result.damageDealt = Floats(damageDealt);
        result.damageTaken = Floats(damageTaken);
        result.damagePrevented = Floats(damagePrevented);
        result.healing = Floats(healing);
        result.blockedHealing = Floats(blockedHealing);
        result.kills = Counts(kills);
        result.dodges = Counts(dodges);
        result.chestsOpened = Counts(chests);
        result.shrinesSpawned = Counts(shrinesSpawned);
        result.shrinesClaimed = Counts(shrinesClaimed);
        result.forcedCrits = Counts(forcedCrits);
        result.forcedCritBonusDamage = Floats(forcedCritBonusDamage);
        result.minutes = minutes.OrderBy(pair => pair.Key).Select(pair => pair.Value).ToList();
        if (ReferenceEquals(Active, this)) Active = null;
        return result;
    }

    private MinuteSample Minute()
    {
        int index = Math.Max(0, (int)(Now() / 60f));
        if (!minutes.TryGetValue(index, out MinuteSample sample))
        {
            sample = new MinuteSample { minute = index + 1 };
            minutes[index] = sample;
        }
        return sample;
    }

    private float Now() => Math.Max(0f, elapsedSeconds());

    private static void Add(Dictionary<string, float> values, string source, float amount)
    {
        if (amount <= 0f) return;
        source = CleanSource(source);
        values[source] = values.TryGetValue(source, out float current) ? current + amount : amount;
    }

    private static void Add(Dictionary<string, int> values, string source, int amount)
    {
        if (amount <= 0) return;
        source = CleanSource(source);
        values[source] = values.TryGetValue(source, out int current) ? current + amount : amount;
    }

    private static string CleanSource(string source) =>
        string.IsNullOrWhiteSpace(source) ? "Unknown source" : source;

    private static List<SourceFloat> Floats(Dictionary<string, float> values) => values
        .OrderBy(pair => pair.Key).Select(pair => new SourceFloat { source = pair.Key, value = pair.Value }).ToList();

    private static List<SourceCount> Counts(Dictionary<string, int> values) => values
        .OrderBy(pair => pair.Key).Select(pair => new SourceCount { source = pair.Key, count = pair.Value }).ToList();

    private static List<PerkOffer> Offers(IEnumerable<IPerk> perks) =>
        perks == null ? new List<PerkOffer>() : perks.Where(perk => perk != null).Select(Offer).ToList();

    private static PerkOffer Offer(IPerk perk) => new PerkOffer
    {
        name = perk.name,
        rarity = perk.isSpecial ? "Special" : perk.rarity.ToString(),
        school = perk.school.ToString()
    };
}
