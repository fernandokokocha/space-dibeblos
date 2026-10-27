using UnityEngine;

public static class GreedEffects
{
    public const string GemHealingSource = "Gem healing";

    public static int HealingThreshold(int rank)
    {
        PerkCalibration perks = Calibration.Current.perks;
        int reductions = Mathf.Max(0, rank - 1);
        return Mathf.Max(perks.gemHealingMinimumThreshold,
            perks.gemHealingBaseThreshold - reductions * perks.gemHealingThresholdReduction);
    }

    public static bool OnGemPickedUp(Stats stats)
    {
        if (!stats || stats.gemHealingRanks <= 0)
            return false;

        stats.gemsTowardsHealing++;
        int threshold = HealingThreshold(stats.gemHealingRanks);
        if (stats.gemsTowardsHealing < threshold)
            return false;

        stats.gemsTowardsHealing -= threshold;
        Health health = stats.GetComponentInChildren<Health>();
        if (!health || health.currentHP >= health.maxHP)
            return false;

        float before = health.currentHP;
        health.Heal(Calibration.Current.perks.gemHealingAmount, GemHealingSource);
        if (health.currentHP <= before)
            return false;

        if (health.messageManager)
            health.messageManager.SpawnHealingMessage(Calibration.Current.perks.gemHealingAmount);
        return true;
    }
}
