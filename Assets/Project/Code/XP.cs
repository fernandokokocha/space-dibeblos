using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class XP : MonoBehaviour
{
    private float xp = 0;

    public void Add(float amount)
    {
        xp += amount;
    }
}
