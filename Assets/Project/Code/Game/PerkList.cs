using System.Collections.Generic;
using UnityEngine;

public class PerkList
{
    private List<IPerk> perks;
    public PerkList (Stats stats)
    {
        perks = new List<IPerk> {
            new AttackSpeedPerk(1.0f),
            new DamagePerk(1.0f),
            new AttackRangePerk(1.0f),
            new LifeStealPerk(1.0f),
            new CritChancePerk(1.0f),
            new CritMultiplierPerk(1.0f),
            new ProjectilesDamagePerk(1.0f),
            new ArmorPerk(1.0f),
            new ProjectilesPerk(1.0f, stats),
            new DodgePerk(1.0f, stats)
        };
    }
    public List<IPerk> RollPerks(int howMany, int luck)
    {
        List<IPerk> result = new();
        for (int j = 0; j < perks.Count; j++)
        {
            perks[j].picked = false;
        }

        for (int i = 0; i < howMany; i++)
        {
            float sumOfWeights = 0.0f;
            for (int j = 0; j < perks.Count; j++)
            {
                Debug.Log($"{j} {perks[j].name} {perks[j].picked} {perks[j].disabled}");
                if (perks[j].picked || perks[j].disabled) continue;
                sumOfWeights += perks[j].weight;
            }
            float rand = Random.Range(0.0f, sumOfWeights);
            float acc = 0.0f;
            int foundIndex = -1;
            int testIndex = 0;
            while (foundIndex == -1)
            {
                if (perks[testIndex].picked || perks[testIndex].disabled || perks[testIndex].weight == 0.0f)
                {
                    testIndex++;
                    continue;
                }

                acc += perks[testIndex].weight;
                if (acc > rand)
                {
                    foundIndex = testIndex;
                }
                testIndex++;
            }
            perks[foundIndex].picked = true;
            perks[foundIndex].ApplyRarity(RollRarity(luck));

            result.Add(perks[foundIndex]);
        };

        return result;
    }
    public Rarity RollRarity(int luck)
    {
        float r = Random.Range(0f, 100f);
        float luckToR = luck;
        r += luckToR;

        if (r > 95f) return Rarity.Epic;
        else if (r > 80f) return Rarity.Rare;
        return Rarity.Common;
    }
}
