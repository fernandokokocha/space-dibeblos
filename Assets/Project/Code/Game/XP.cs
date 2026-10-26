using UnityEngine;
using System;

public class XP : MonoBehaviour
{
    public GameManager gameManager;
    public GameObject levelUpPrefab;
    public GameSetup gameSetup;

    public int level = 1;
    public float xp = 0;
    public int maxXPInLevel = 2;
    private int nextLevelDiff = 1;
    private LevelUp levelUp;

    public event Action<int, float, int> OnXPChanged;
    public event Action OnUpgradesChanged;

    public void Awake()
    {
        maxXPInLevel = Calibration.Current.xp.firstLevel;
        nextLevelDiff = Calibration.Current.xp.perLevel;
        levelUp = Instantiate(levelUpPrefab, transform.position, Quaternion.identity).GetComponent<LevelUp>();
        levelUp.Initialize(transform, gameManager);
    }
    public void Add(float amount)
    {
        Stats stats = GetComponent<Stats>();
        amount *= (gameSetup.xpGain / 100) * (stats ? stats.xpGain : 1f);
        xp += amount;
        RunTelemetryRecorder.Active?.RecordXp(amount);
        int levelsGained = CalculateLevelUps(ref level, ref xp, ref maxXPInLevel, nextLevelDiff);
        RunTelemetryRecorder.Active?.QueueLevelUps(levelsGained);
        OnXPChanged?.Invoke(level, xp, maxXPInLevel);

        levelUp.EnqueueChoices(level - levelsGained + 1, levelsGained);
    }
    public void AddUpgrade(int quantity)
    {
        gameSetup.upgrades += quantity;
        ProgressPersistence.SaveProgression(gameSetup);
        OnUpgradesChanged?.Invoke();
    }
    public void GrantFreeLevelUp()
    {
        int choices = ShrineEffects.ApplyFreeLevel(ref level);
        RunTelemetryRecorder.Active?.QueueLevelUps(choices);
        OnXPChanged?.Invoke(level, xp, maxXPInLevel);
        levelUp.EnqueueChoices(level - choices + 1, choices);
    }
    public static int CalculateLevelUps(ref int level, ref float xp, ref int maxXPInLevel, int nextLevelDiff)
    {
        int levelsGained = 0;
        while (xp >= maxXPInLevel)
        {
            xp -= maxXPInLevel;
            level++;
            levelsGained++;
            maxXPInLevel += nextLevelDiff;
        }

        return levelsGained;
    }
}
