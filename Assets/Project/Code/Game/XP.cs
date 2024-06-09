using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class XP : MonoBehaviour
{
    public GameManager gameManager;
    public GameObject levelUpPrefab;
    public GameSetup gameSetup;

    private int xp = 0;
    private int level = 1;
    private int maxXPInLevel = 2;
    private int nextLevelDiff = 1;
    private bool leveledUp = false;
    private LevelUp levelUp;

    public event Action<int, int, int> OnXPChanged;
    public event Action OnLevelUp;
    public event Action OnUpgradesChanged;

    public void Add(int amount)
    {
        xp += amount;
        leveledUp = (xp >= maxXPInLevel);
        if (leveledUp)
        {
            CalculateLevelUp();
        }
        OnXPChanged?.Invoke(level, xp, maxXPInLevel);

        if (leveledUp)
        {
            OnLevelUp?.Invoke();
            levelUp = Instantiate(levelUpPrefab, transform.position, Quaternion.identity).GetComponent<LevelUp>();
            levelUp.Show(transform, gameManager);
        }
    }
    public void AddUpgrade(int quantity)
    {
        gameSetup.upgrades += quantity;
        OnUpgradesChanged?.Invoke();
    }
    private void CalculateLevelUp()
    {
        level++;
        xp = 0;
        maxXPInLevel += nextLevelDiff;
    }
}
