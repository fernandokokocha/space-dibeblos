using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PerkList
{
    private List<IPerk> perks;
    private List<IPerk> normalPerks;
    private List<IPerk> specialPerks;
    public PerkList (Stats stats)
    {
        float[] weight = Calibration.Current.perks.weights;
        perks = new List<IPerk> {
            new AttackSpeedPerk(weight[0]), new DamagePerk(weight[1]), new AttackRangePerk(weight[2]),
            new LifeStealPerk(weight[3]), new CritChancePerk(weight[4]), new CritMultiplierPerk(weight[5]),
            new ArmorPerk(weight[6]), new HPRegenPerk(weight[7]),
            new ProjectilesPerk(weight[8], stats), new DodgePerk(weight[9], stats),
            new MaxHpPerk(weight[8]),
            new MovementSpeedPerk(weight[10]), new XpGainPerk(weight[11]),
            new PullRangePerk(weight[12]), new LuckPerk(weight[13]),
            new GreedCurrencyPerk(weight[13]),
            new BigMobDamagePerk(weight[14]), new DashPerk(weight[15], stats),
            new FreezeChancePerk(weight[2]), new SlowAuraPerk(weight[2]),
            new ShockwavePerk(weight[2]), new CritKnockbackPerk(weight[4]),
            new CritKillPopPerk(weight[4]), new CloseCallPerk(weight[9], stats)
        };
        normalPerks = perks.Where(perk => !perk.isSpecial).ToList();
        specialPerks = perks.Where(perk => perk.isSpecial).ToList();
        foreach (IPerk perk in perks)
            perk.DisableIfNeeded(stats);
    }
    public List<IPerk> RollPerks(int howMany, int luck)
    {
        return RollPerks(howMany, luck, 1, new PerkSchool[0], null);
    }

    public List<IPerk> RollPerks(int howMany, int luck, int level,
        IEnumerable<PerkSchool> committedSchools, System.Random random)
    {
        List<PerkSchool> held = committedSchools == null
            ? new List<PerkSchool>()
            : committedSchools.Distinct().Take(3).ToList();

        if (level > 0 && level % Calibration.Current.perks.specialLevelInterval == 0)
        {
            List<IPerk> eligibleSpecials = specialPerks
                .Where(perk => held.Contains(perk.school) && !perk.disabled)
                .ToList();
            if (eligibleSpecials.Count > 0)
                return RollSpecials(howMany, eligibleSpecials, random);
        }

        return RollNormalPerks(howMany, luck, held, random);
    }

    private List<IPerk> RollNormalPerks(int howMany, int luck, List<PerkSchool> held,
        System.Random random)
    {
        List<IPerk> result = new List<IPerk>();
        for (int j = 0; j < perks.Count; j++)
            perks[j].picked = false;

        foreach (PerkSchool school in held.Take(howMany))
        {
            IPerk reserved = PickWeighted(normalPerks.Where(perk => perk.school == school), random);
            if (reserved != null)
            {
                reserved.picked = true;
                reserved.ApplyRarity(RollRarity(luck, random));
                result.Add(reserved);
            }
        }

        IEnumerable<IPerk> allowed = held.Count >= 3
            ? normalPerks.Where(perk => held.Contains(perk.school))
            : normalPerks.Where(perk => !held.Contains(perk.school));
        while (result.Count < howMany)
        {
            IPerk picked = PickWeighted(allowed, random);
            if (picked == null) break;
            picked.picked = true;
            picked.ApplyRarity(RollRarity(luck, random));
            result.Add(picked);
        }

        return result;
    }

    private List<IPerk> RollSpecials(int howMany, List<IPerk> eligible, System.Random random)
    {
        List<IPerk> result = new List<IPerk>();
        List<IPerk> remaining = new List<IPerk>(eligible);
        while (result.Count < howMany && remaining.Count > 0)
        {
            int index = NextIndex(remaining.Count, random);
            IPerk perk = remaining[index];
            remaining.RemoveAt(index);
            perk.ApplyRarity(Rarity.Common);
            result.Add(perk);
        }
        return result;
    }

    private IPerk PickWeighted(IEnumerable<IPerk> source, System.Random random)
    {
        List<IPerk> eligible = source.Where(perk => !perk.picked && !perk.disabled && perk.weight > 0f).ToList();
        float total = eligible.Sum(perk => perk.weight);
        if (total <= 0f) return null;
        float roll = NextFloat(total, random);
        float current = 0f;
        foreach (IPerk perk in eligible)
        {
            current += perk.weight;
            if (current >= roll) return perk;
        }
        return eligible[eligible.Count - 1];
    }

    private static float NextFloat(float max, System.Random random) => random == null
        ? Random.Range(0f, max)
        : (float)(random.NextDouble() * max);

    private static int NextIndex(int count, System.Random random) => random == null
        ? Random.Range(0, count)
        : random.Next(count);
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
        return RollRarity(luck, null);
    }

    private Rarity RollRarity(int luck, System.Random random)
    {
        float r = NextFloat(100f, random);
        float luckToR = luck;
        r += luckToR;

        if (r > Calibration.Current.rarity.epicAbove) return Rarity.Epic;
        else if (r > Calibration.Current.rarity.rareAbove) return Rarity.Rare;
        return Rarity.Common;
    }
}
