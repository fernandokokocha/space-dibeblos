using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

[DefaultExecutionOrder(-1000)]
public class RunDirector : MonoBehaviour
{
    [Serializable]
    public class EnemyWeight
    {
        public GameObject prefab;
        [Min(1)] public int weight = 1;
        [Min(1)] public int groupSize = 1;
        [Min(0f)] public float groupSpread;
    }

    [Serializable]
    public class Phase
    {
        public string title;
        [Min(0f)] public float startTime;
        [Min(0f)] public float endTime = 120f;
        public bool continuesAfterEnd;
        [Min(0)] public int populationTarget = 10;
        [Min(0.1f)] public float spawnInterval = 1f;
        public EnemyWeight[] enemies;
    }

    [Serializable]
    public class ScheduledEvent
    {
        public string label;
        [Min(0f)] public float time;
        public GameObject prefab;
        [Min(1)] public int count = 1;
        public bool isBoss;
    }

    [Serializable]
    public class HeroMusic
    {
        public string hero;
        public AudioClip[] songs;
    }

    public Transform mobsContainer;
    public Transform gemsXPContainer;
    public Transform gemsUpgradeContainer;
    public Transform player;
    public GameSetup gameSetup;
    public DibeblosCamera dibeblosCamera;
    public GameManager gameManager;
    public Timer timer;
    public AudioSource mainAudioSource;
    [Min(0f)] public float bossMusicFadeStart = 590f;
    [Min(0f)] public float bossMusicFadeEnd = 595f;
    public HeroMusic[] heroMusic;
    public Canvas ui;
    public GameObject healthBarBossPrefab;
    public GameObject developerAppearancePrefab;
    public GameObject politicianAppearancePrefab;
    public Phase[] phases;
    public ScheduledEvent[] events;

    private readonly HashSet<Mob> livingMobs = new HashSet<Mob>();
    private bool[] firedEvents;
    private float spawnCooldown;
    private int index;
    private AudioClip[] heroSongs = Array.Empty<AudioClip>();
    private int song;
    private AudioSource bossMusic;
    private bool runLost;
    private int regularUpgradeGemsDropped;
    private Stats playerStats;
    private ChestRewards chestRewards;
    private VictoryLap victoryLap;
    private TMP_Text victoryLapCountdown;

    private void Awake()
    {
        Calibration.Reload();
        ApplyCalibration(Calibration.Current);
    }

    private void Start()
    {
        playerStats = player ? player.GetComponent<Stats>() : null;
        chestRewards = gameObject.GetComponent<ChestRewards>();
        if (!chestRewards)
            chestRewards = gameObject.AddComponent<ChestRewards>();
        chestRewards.Initialize(gameSetup, gameManager, player);
        gameManager.chestRewards = chestRewards;
        firedEvents = new bool[events == null ? 0 : events.Length];
        spawnCooldown = 0f;
        ShrineManager shrineManager = gameObject.GetComponent<ShrineManager>();
        if (!shrineManager)
            shrineManager = gameObject.AddComponent<ShrineManager>();
        HeroCalibration hero = gameSetup ? Calibration.Current.Hero(gameSetup.klass) : null;
        shrineManager.Initialize(player, mobsContainer, gemsXPContainer, timer, ui,
            ShrineGuardPrefabs(), hero);
        gameManager.OnRunLost += StopMusic;
        StartMainMusic();
    }

    public void ApplyCalibration(CalibrationData data)
    {
        var prefabs = new Dictionary<string, GameObject>();
        if (phases != null)
            foreach (Phase phase in phases)
                if (phase.enemies != null)
                    foreach (EnemyWeight enemy in phase.enemies)
                        AddPrefab(prefabs, enemy.prefab);
        if (events != null)
            foreach (ScheduledEvent scheduled in events)
                AddPrefab(prefabs, scheduled.prefab);

        phases = Array.ConvertAll(data.phases, source => new Phase
        {
            title = source.title,
            startTime = source.start,
            endTime = source.end,
            continuesAfterEnd = source.continuesAfterEnd,
            populationTarget = source.populationTarget,
            spawnInterval = source.spawnInterval,
            enemies = Array.ConvertAll(source.enemies, enemy => new EnemyWeight
            {
                prefab = prefabs[enemy.mob], weight = enemy.weight,
                groupSize = enemy.groupSize, groupSpread = enemy.groupSpread
            })
        });
        events = Array.ConvertAll(data.events, source => new ScheduledEvent
        {
            label = source.label, time = source.time, prefab = prefabs[source.mob],
            count = source.count, isBoss = source.boss
        });
        bossMusicFadeStart = data.boss.musicFadeStart;
        bossMusicFadeEnd = data.boss.musicFadeEnd;
    }

    private static void AddPrefab(Dictionary<string, GameObject> prefabs, GameObject prefab)
    {
        if (!prefab) return;
        Mob mob = prefab.GetComponent<Mob>();
        if (mob && mob.definition)
            prefabs[mob.definition.displayName] = prefab;
    }

    private GameObject[] ShrineGuardPrefabs()
    {
        var prefabs = new List<GameObject>();
        if (phases == null)
            return prefabs.ToArray();

        foreach (Phase phase in phases)
        {
            if (phase.enemies == null) continue;
            foreach (EnemyWeight enemy in phase.enemies)
                if (enemy.prefab && !prefabs.Contains(enemy.prefab))
                    prefabs.Add(enemy.prefab);
        }
        if (events != null)
            foreach (ScheduledEvent scheduled in events)
                if (scheduled.prefab && !prefabs.Contains(scheduled.prefab))
                    prefabs.Add(scheduled.prefab);
        return prefabs.ToArray();
    }

    private void Update()
    {
        float elapsed = timer ? timer.PrecisePlayTime : Time.timeSinceLevelLoad;
        if (victoryLap != null)
        {
            UpdateVictoryLap(elapsed);
            return;
        }
        chestRewards?.UpdateSchedule(elapsed);
        UpdateMainMusic(elapsed);
        FireDueEvents(elapsed);

        int phaseIndex = PhaseAt(phases, elapsed);
        if (phaseIndex < 0)
            return;

        spawnCooldown -= Time.deltaTime;
        if (spawnCooldown > 0f)
            return;

        Phase phase = phases[phaseIndex];
        spawnCooldown = Mathf.Max(0.1f, phase.spawnInterval);
        SpawnTowardTarget(phase);
    }

    private void SpawnTowardTarget(Phase phase)
    {
        if (phase.enemies == null || phase.enemies.Length == 0)
            return;

        int[] weights = new int[phase.enemies.Length];
        int totalWeight = 0;
        for (int i = 0; i < phase.enemies.Length; i++)
        {
            weights[i] = Mathf.Max(0, phase.enemies[i].weight);
            totalWeight += weights[i];
        }
        if (totalWeight <= 0)
            return;

        EnemyWeight choice = phase.enemies[WeightedIndex(weights, UnityEngine.Random.Range(0, totalWeight))];
        int count = SpawnCount(livingMobs.Count, phase.populationTarget, choice.groupSize);
        Vector3 origin = dibeblosCamera.GetOffCameraPoint();
        for (int i = 0; i < count; i++)
        {
            Vector3 position = origin + (Vector3)MobController.CalculateGroupOffset(i, count, choice.groupSpread);
            SpawnMob(choice.prefab, position, false);
        }
    }

    private void FireDueEvents(float elapsed)
    {
        if (events == null)
            return;

        if (firedEvents == null || firedEvents.Length != events.Length)
            firedEvents = new bool[events.Length];

        for (int i = 0; i < events.Length; i++)
        {
            if (firedEvents[i] || elapsed < events[i].time)
                continue;

            firedEvents[i] = true;
            ScheduledEvent scheduled = events[i];
            int count = Mathf.Max(1, scheduled.count);
            for (int member = 0; member < count; member++)
            {
                Mob mob = SpawnMob(scheduled.prefab, dibeblosCamera.GetOffCameraPoint(), scheduled.isBoss);
                if (scheduled.isBoss && mob)
                    SetupBoss(mob);
            }
        }
    }

    private Mob SpawnMob(GameObject prefab, Vector3 position, bool isBoss)
    {
        if (!prefab)
            return null;

        GameObject instance = Instantiate(prefab, position, Quaternion.identity, mobsContainer);
        Mob mob = instance.GetComponent<Mob>();
        if (!mob)
        {
            Destroy(instance);
            return null;
        }

        instance.name = mob.definition ? $"{mob.definition.displayName} {index++}" : $"Mob {index++}";
        if (mob.definition && CatalogDiscovery.MeetMob(gameSetup, mob.definition.displayName))
            ProgressPersistence.SaveProgression(gameSetup);
        mob.player = player;
        mob.gemsXPContainer = gemsXPContainer;
        mob.gemsUpgradeContainer = gemsUpgradeContainer;
        mob.dibeblosCamera = dibeblosCamera;
        MobCalibration mobCalibration = mob.definition
            ? Calibration.Current.Mob(mob.definition.displayName)
            : null;
        mob.upgradeDropsOnDeath = isBoss
            ? (Func<float, int>)(_ => CurrencyDrops.BossDropCount(
                regularUpgradeGemsDropped, Calibration.Current.currency))
            : roll => DecideRegularUpgradeDrop(mobCalibration, roll);
        livingMobs.Add(mob);
        mob.SetOnDeath(() => livingMobs.Remove(mob));
        if (!isBoss && mob.definition)
        {
            string mobName = mob.definition.displayName;
            mob.SetOnDeath(() =>
            {
                chestRewards.TryDropFromMob(mobName, mob.transform.position);
            });
        }
        return mob;
    }

    private int DecideRegularUpgradeDrop(MobCalibration mob, float roll)
    {
        float elapsed = timer ? timer.PrecisePlayTime : Time.timeSinceLevelLoad;
        if (!CurrencyDrops.ShouldDrop(mob, roll, regularUpgradeGemsDropped,
                elapsed, Calibration.Current.currency))
            return 0;

        regularUpgradeGemsDropped++;
        return 1;
    }

    private void StartMainMusic()
    {
        if (!mainAudioSource)
            return;

        heroSongs = Shuffled(HeroSongs(heroMusic, gameSetup.klass), n => UnityEngine.Random.Range(0, n));
        if (heroSongs.Length > 0)
        {
            song = 0;
            mainAudioSource.loop = false;
            mainAudioSource.clip = heroSongs[song];
        }
        mainAudioSource.Play();
    }

    private void UpdateMainMusic(float elapsed)
    {
        if (!mainAudioSource)
            return;

        if (ShouldStartNextSong(heroSongs.Length, mainAudioSource.isPlaying, elapsed, bossMusicFadeEnd, runLost))
        {
            song = NextSong(song, heroSongs.Length);
            mainAudioSource.clip = heroSongs[song];
            mainAudioSource.Play();
        }

        mainAudioSource.volume = MainMusicVolume(elapsed, bossMusicFadeStart, bossMusicFadeEnd);
        if (elapsed >= bossMusicFadeEnd && mainAudioSource.isPlaying)
            mainAudioSource.Stop();
    }

    private void StopMusic()
    {
        runLost = true;
        if (mainAudioSource) mainAudioSource.Stop();
        if (bossMusic) bossMusic.Stop();
    }

    public static bool ShouldStartNextSong(int songCount, bool playing, float elapsed, float bossMusicFadeEnd, bool runLost) =>
        songCount > 0 && !playing && elapsed < bossMusicFadeEnd && !runLost;

    private void SetupBoss(Mob boss)
    {
        bossMusic = boss.GetComponent<AudioSource>();
        boss.isBoss = true;
        BossFightController fight = boss.gameObject.AddComponent<BossFightController>();
        fight.Initialize(boss, player);
        boss.SetOnDeath(() =>
        {
            Vector3 deathPosition = boss.transform.position;
            BeginVictoryLap(boss, deathPosition);
        });

        GameObject bar = Instantiate(healthBarBossPrefab, Vector3.zero, Quaternion.identity, ui.transform);
        bar.GetComponent<HealthBarBoss>().Setup(boss.myHealth);
        RectTransform rect = bar.GetComponent<RectTransform>();
        rect.anchoredPosition = new Vector2(0, -70);
        rect.localPosition = new Vector3(rect.localPosition.x, rect.localPosition.y, 0);
        rect.localScale = new Vector3(40, 40, 1);

        HealthBar smallBar = boss.myHealth.GetComponent<HealthBar>();
        if (smallBar)
            smallBar.enabled = false;
        if (boss.myHealth.transform.childCount > 1)
        {
            Destroy(boss.myHealth.transform.GetChild(0).gameObject);
            Destroy(boss.myHealth.transform.GetChild(1).gameObject);
        }
    }

    private void BeginVictoryLap(Mob boss, Vector3 deathPosition)
    {
        if (victoryLap != null)
            return;

        float elapsed = timer ? timer.PrecisePlayTime : Time.timeSinceLevelLoad;
        victoryLap = new VictoryLap(elapsed, Calibration.Current.boss.victoryLap);
        gameManager.SecureVictory();
        RunTelemetryRecorder.Active?.RecordBossDeath();
        string freedHero = gameSetup.RecordBossKill(gameSetup.klass, UnityEngine.Random.value);
        if (HostageCage.ShouldDrop(freedHero))
        {
            RunTelemetryRecorder.Active?.RecordHeroFreed(freedHero);
            HostageCage.Spawn(mobsContainer, deathPosition, player,
                freedHero == "Developer" ? developerAppearancePrefab : politicianAppearancePrefab,
                freedHero, ui ? ui.transform : null);
        }

        IEnumerable<Mob> allMobs = mobsContainer
            ? (IEnumerable<Mob>)mobsContainer.GetComponentsInChildren<Mob>()
            : livingMobs;
        ClearOtherMobs(allMobs, boss, mob => mob.RemoveWithoutDrops());
        livingMobs.Clear();

        chestRewards.TryDropFromBoss(deathPosition, null);
        victoryLapCountdown = CreateVictoryLapCountdown();
        UpdateVictoryLap(elapsed);
    }

    private void UpdateVictoryLap(float elapsed)
    {
        float remaining = victoryLap.Remaining(elapsed);
        if (victoryLapCountdown)
            victoryLapCountdown.text = $"VICTORY LAP — GRAB THE LOOT!  {Mathf.CeilToInt(remaining)}";

        if (!victoryLap.IsComplete(elapsed))
            return;

        if (victoryLapCountdown)
            Destroy(victoryLapCountdown.gameObject);
        victoryLapCountdown = null;
        gameManager.WinGame();
    }

    private TMP_Text CreateVictoryLapCountdown()
    {
        if (!ui)
            return null;

        GameObject labelObject = new GameObject("Victory Lap Countdown", typeof(RectTransform),
            typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        labelObject.transform.SetParent(ui.transform, false);
        RectTransform rect = labelObject.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(.5f, 1f);
        rect.anchoredPosition = new Vector2(0f, -96f);
        rect.sizeDelta = new Vector2(620f, 54f);
        TMP_Text label = labelObject.GetComponent<TMP_Text>();
        label.alignment = TextAlignmentOptions.Center;
        label.color = new Color32(255, 224, 71, 255);
        label.fontSize = 28f;
        label.fontStyle = FontStyles.Bold;
        label.outlineWidth = .2f;
        label.outlineColor = new Color32(30, 16, 48, 255);
        return label;
    }

    public static int ClearOtherMobs(IEnumerable<Mob> mobs, Mob boss, Action<Mob> removeWithoutDrops)
    {
        if (mobs == null || removeWithoutDrops == null)
            return 0;

        int removed = 0;
        foreach (Mob mob in new List<Mob>(mobs))
        {
            if (!mob || mob == boss)
                continue;
            removeWithoutDrops(mob);
            removed++;
        }
        return removed;
    }

    public static int PhaseAt(Phase[] schedule, float elapsed)
    {
        if (schedule == null)
            return -1;
        for (int i = 0; i < schedule.Length; i++)
            if (elapsed >= schedule[i].startTime &&
                (schedule[i].continuesAfterEnd || elapsed < schedule[i].endTime))
                return i;
        return -1;
    }

    public static float MainMusicVolume(float elapsed, float fadeStart, float fadeEnd)
    {
        if (fadeEnd <= fadeStart)
            return elapsed < fadeStart ? 1f : 0f;

        return 1f - Mathf.InverseLerp(fadeStart, fadeEnd, elapsed);
    }

    public static AudioClip[] HeroSongs(HeroMusic[] music, string hero)
    {
        foreach (HeroMusic entry in music)
            if (entry.hero == hero)
                return entry.songs;
        return Array.Empty<AudioClip>();
    }

    public static T[] Shuffled<T>(T[] items, Func<int, int> roll)
    {
        T[] shuffled = (T[])items.Clone();
        for (int i = shuffled.Length - 1; i > 0; i--)
        {
            int j = roll(i + 1);
            (shuffled[i], shuffled[j]) = (shuffled[j], shuffled[i]);
        }
        return shuffled;
    }

    public static int NextSong(int current, int count)
    {
        return (current + 1) % count;
    }

    public static int WeightedIndex(int[] weights, int roll)
    {
        if (weights == null || weights.Length == 0)
            return -1;
        int cursor = Mathf.Max(0, roll);
        for (int i = 0; i < weights.Length; i++)
        {
            cursor -= Mathf.Max(0, weights[i]);
            if (cursor < 0)
                return i;
        }
        return weights.Length - 1;
    }

    public static int SpawnCount(int living, int target, int groupSize)
    {
        return Mathf.Min(Mathf.Max(0, target - Mathf.Max(0, living)), Mathf.Max(1, groupSize));
    }

}
