using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PerkList
{
    private List<IPerk> perks;
    private List<IPerk> normalPerks;
    private List<IPerk> specialPerks;
    private readonly PerkSchool? homeSchool;
    private readonly PerkSchool? bannedSchool;
    public PerkList(Stats stats, HeroCalibration hero = null)
    {
        float[] weight = Calibration.Current.perks.weights;
        perks = new List<IPerk> {
            new AttackSpeedPerk(weight[0]), new DamagePerk(weight[1]),
            new LeftoverDamagePerk(weight[1], stats), new AttackRangePerk(weight[2]),
            new CritChancePerk(weight[3]), new CritMultiplierPerk(weight[4]),
            new ArmorPerk(weight[5]), new HPRegenPerk(weight[6]),
            new ToughnessBurnPerk(weight[5]),
            new ProjectilesPerk(weight[7], stats), new DodgePerk(weight[8], stats),
            new MaxHpPerk(weight[7]),
            new MovementSpeedPerk(weight[9]), new SwiftCopyPerk(weight[8], stats),
            new XpGainPerk(weight[10]),
            new PullRangePerk(weight[11]), new LuckPerk(weight[12]),
            new GemHealingPerk(weight[10], stats),
            new FreezeChancePerk(weight[2]), new SlowAuraPerk(weight[2]),
            new ShockwavePerk(weight[2]), new CritKillPopPerk(weight[3], stats),
            new CloseCallPerk(weight[8], stats), new CritHealingPerk(weight[3], stats)
        };
        normalPerks = perks.Where(perk => !perk.isSpecial).ToList();
        specialPerks = perks.Where(perk => perk.isSpecial).ToList();
        if (hero == null)
            hero = Calibration.Current.heroes.FirstOrDefault(value => value.name == stats.klass);
        if (hero != null)
        {
            homeSchool = hero.HomeSchool;
            bannedSchool = hero.BannedSchool;
            foreach (IPerk perk in perks.Where(perk => perk.school == homeSchool.Value))
                perk.strengthMultiplier = 1f + hero.homeSchoolBonus;
        }
        foreach (IPerk perk in perks)
        {
            perk.DisableIfNeeded(stats);
            if (stats.vampireFangs && (perk is HPRegenPerk || perk is CritHealingPerk ||
                perk is GemHealingPerk))
                perk.disabled = true;
        }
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
            : committedSchools.Where(school => !bannedSchool.HasValue || school != bannedSchool.Value)
                .Distinct().ToList();
        if (homeSchool.HasValue)
        {
            held.Remove(homeSchool.Value);
            held.Insert(0, homeSchool.Value);
        }
        held = held.Take(3).ToList();

        if (level > 0 && level % Calibration.Current.perks.specialLevelInterval == 0)
        {
            List<IPerk> eligibleSpecials = specialPerks
                .Where(perk => held.Contains(perk.school) && !perk.disabled &&
                    (!bannedSchool.HasValue || perk.school != bannedSchool.Value))
                .ToList();
            if (eligibleSpecials.Count > 0)
                return RollSpecials(howMany, eligibleSpecials, random);
        }

        return RollNormalPerks(howMany, luck, held, random);
    }

    public List<IPerk> RollShrinePerks(PerkSchool school, System.Random random = null)
    {
        List<IPerk> remaining = normalPerks
            .Where(perk => perk.school == school && !perk.disabled)
            .ToList();
        var result = new List<IPerk>();
        while (remaining.Count > 0)
        {
            int index = NextIndex(remaining.Count, random);
            IPerk perk = remaining[index];
            remaining.RemoveAt(index);
            Rarity rarity = RollRarity(0, random);
            perk.ApplyRarity(rarity < Rarity.Rare ? Rarity.Rare : rarity);
            result.Add(perk);
        }
        return result;
    }

    private List<IPerk> RollNormalPerks(int howMany, int luck, List<PerkSchool> held,
        System.Random random)
    {
        List<IPerk> result = new List<IPerk>();
        for (int j = 0; j < perks.Count; j++)
            perks[j].picked = false;

        foreach (PerkSchool school in held.Take(howMany))
        {
            IPerk reserved = PickWeighted(normalPerks.Where(perk => perk.school == school &&
                (!bannedSchool.HasValue || perk.school != bannedSchool.Value)), random);
            if (reserved != null)
            {
                reserved.picked = true;
                reserved.ApplyRarity(RollRarity(luck, random));
                result.Add(reserved);
            }
        }

        IEnumerable<IPerk> allowed = held.Count >= 3
            ? normalPerks.Where(perk => held.Contains(perk.school) &&
                (!bannedSchool.HasValue || perk.school != bannedSchool.Value))
            : normalPerks.Where(perk => !held.Contains(perk.school) &&
                (!bannedSchool.HasValue || perk.school != bannedSchool.Value));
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
