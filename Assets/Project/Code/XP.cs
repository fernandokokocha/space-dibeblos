using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class XP : MonoBehaviour
{
    public GameManager gameManager;

    private int xp = 0;
    private int level = 1;
    private int maxXPInLevel = 2;
    private int nextLevelDiff = 1;
    private bool leveledUp = false;

    public event Action<int, int, int> OnXPChanged;
    public event Action OnLevelUp;

    public void Add(int amount)
    {
        xp += amount;
        leveledUp = (xp >= maxXPInLevel);
        if (leveledUp)
        {
            LevelUp();
        }
        OnXPChanged?.Invoke(level, xp, maxXPInLevel);

        if (leveledUp)
        {
            OnLevelUp?.Invoke();
        }
    }

    private void LevelUp()
    {
        level++;
        xp = 0;
        maxXPInLevel += nextLevelDiff;
        nextLevelDiff += 2;

        GetComponent<AudioSource>().Play();
    }
}
