using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class XP : MonoBehaviour
{
    private int xp = 0;
    private int level = 1;
    private int maxXPInLevel = 4;
    private int nextLevelDiff = 2;

    public event Action<int, int, int> OnXPChanged;

    public void Add(int amount)
    {
        xp += amount;
        if (xp >= maxXPInLevel)
        {
            level++;
            xp = 0;
            maxXPInLevel += nextLevelDiff;
            nextLevelDiff += 2;

            GetComponent<AudioSource>().Play();
        }
        OnXPChanged?.Invoke(level, xp, maxXPInLevel);
    }
}
