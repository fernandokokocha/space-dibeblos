using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Dibeblos/GameSetupData")]
public class GameSetup : ScriptableObject
{
    public string klass;
    public int bonusHP = 0;
    public float bonusDamage = 0;
    public float bonusAS = 0;
    public float bonusMS = 0;
    public float bonusRange = 0;
    public int upgrades = 0;
    public int upgradesPicked = 0;
    public int maxProjectiles = 1;
    public int maxProjectilesLifesteal = 1;
    public int luck = 0;
    public int pullRange = 6;
    public float xpGain = 1;
    public int rerolls = 0;

    public void Clear()
    {
        klass = "N/A";
        bonusHP = 0;
        bonusDamage = 0;
        bonusAS = 0;
        bonusMS = 0;
        bonusRange = 0;
    }
    public void Setup()
    {
        bonusHP = klass == "Dibeblos" ? 4 : 0;
        bonusMS = klass == "Dibeblos" ? 0 : 4;
        bonusRange = klass == "Dibeblos" ? 0 : -4;
    }
}
