using System.Collections.Generic;
using UnityEngine;

public class PerkList
{
    private List<IPerk> perks;
    public PerkList (Stats stats)
    {
        float[] weight = Calibration.Current.perks.weights;
        perks = new List<IPerk> {
            new AttackSpeedPerk(weight[0]), new DamagePerk(weight[1]), new AttackRangePerk(weight[2]),
            new LifeStealPerk(weight[3]), new CritChancePerk(weight[4]), new CritMultiplierPerk(weight[5]),
            new ProjectilesDamagePerk(weight[6]), new ArmorPerk(weight[7]), new HPRegenPerk(weight[8]),
            new ProjectilesPerk(weight[9], stats), new DodgePerk(weight[10], stats)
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
                if (perks[j].picked || perks[j].disabled) continue;
                sumOfWeights += perks[j].weight;
            }
            float rand = Random.Range(0.0f, sumOfWeights);
            int foundIndex = FindPerkIndex(rand);
            perks[foundIndex].picked = true;
            perks[foundIndex].ApplyRarity(RollRarity(luck));

            result.Add(perks[foundIndex]);
        };

        return result;
    }
    private int FindPerkIndex(float rand)
    {
        float acc = 0.0f;
        for (int i = 0; i < perks.Count; i++)
        {
            if (perks[i].picked || perks[i].disabled || perks[i].weight == 0.0f) continue;

            acc += perks[i].weight;
            if (acc >= rand) return i;
        }

        throw new System.InvalidOperationException("No eligible perk found for the rolled weight.");
    }
    public Rarity RollRarity(int luck)
    {
        float r = Random.Range(0f, 100f);
        float luckToR = luck;
        r += luckToR;

        if (r > Calibration.Current.rarity.epicAbove) return Rarity.Epic;
        else if (r > Calibration.Current.rarity.rareAbove) return Rarity.Rare;
        return Rarity.Common;
    }
}
