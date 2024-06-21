using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Dibeblos/GameSetupData")]
public class GameSetup : ScriptableObject
{
    public string klass;
    public int bonusHP = 0;
    public float bonusMS = 0;
    public float bonusRange = 0;
    public int bonusArmor = 0;
    public float bonusDodge = 0;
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
        bonusMS = 0;
        bonusRange = 0;
        bonusArmor = 0;
        bonusDodge = 0;
    }
    public void Setup()
    {
        switch (klass)
        {
            case "Dibeblos":
                bonusRange = 6;
                break;
            case "Druid":
                bonusMS = 5;
                break;
            case "Welder":
                bonusHP = 6;
                bonusArmor = 20;
                break;
            case "Virus":
                bonusDodge = 0.5f;
                break;
        }
    }
}
