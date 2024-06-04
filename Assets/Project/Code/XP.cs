using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using Unity.VisualScripting.Antlr3.Runtime.Misc;

public class XP : MonoBehaviour
{
    public GameManager gameManager;
    public GameObject levelUpPrefab;
    public Transform mainUI;

    private int xp = 0;
    private int level = 1;
    private int maxXPInLevel = 2;
    private int nextLevelDiff = 2;
    private bool leveledUp = false;
    private LevelUp levelUp;

    public event Action<int, int, int> OnXPChanged;
    public event Action OnLevelUp;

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
            levelUp = Instantiate(levelUpPrefab, transform.position, Quaternion.identity, mainUI).GetComponent<LevelUp>();
            levelUp.Show(transform, gameManager);
        }
    }

    private void CalculateLevelUp()
    {
        level++;
        xp = 0;
        maxXPInLevel += nextLevelDiff;
    }
}
