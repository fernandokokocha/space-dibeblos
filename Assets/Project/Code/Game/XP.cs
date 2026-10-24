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
    private bool leveledUp = false;
    private LevelUp levelUp;

    public event Action<int, float, int> OnXPChanged;
    public event Action OnUpgradesChanged;

    public void Awake()
    {
        levelUp = Instantiate(levelUpPrefab, transform.position, Quaternion.identity).GetComponent<LevelUp>();
        levelUp.Initialize(transform, gameManager);
    }
    public void Add(float amount)
    {
        Stats stats = GetComponent<Stats>();
        amount *= (gameSetup.xpGain / 100) * (stats ? stats.xpGain : 1f);
        xp += amount;
        leveledUp = (xp >= maxXPInLevel);
        if (leveledUp)
        {
            CalculateLevelUp();
        }
        OnXPChanged?.Invoke(level, xp, maxXPInLevel);

        if (leveledUp)
        {
            gameManager.PauseGame();
            levelUp.Show(gameManager);
        }
    }
    public void AddUpgrade(int quantity)
    {
        gameSetup.upgrades += quantity;
        ProgressPersistence.SaveProgression(gameSetup);
        OnUpgradesChanged?.Invoke();
    }
    private void CalculateLevelUp()
    {
        level++;
        xp = 0;
        maxXPInLevel += nextLevelDiff;
    }
}
