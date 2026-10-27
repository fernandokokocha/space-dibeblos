public static class CurrencyDrops
{
    public static bool ShouldDrop(MobCalibration mob, float roll, int droppedSoFar,
        float runTime, CurrencyCalibration currency, float chanceMultiplier = 1f,
        int capBonus = 0)
    {
        if (mob == null || currency == null || mob.upgradeGemChance <= 0f)
            return false;
        if (droppedSoFar >= currency.perRunCap + System.Math.Max(0, capBonus))
            return false;
        if (droppedSoFar == 0 && runTime >= currency.guaranteeAfter)
            return true;
        return roll < mob.upgradeGemChance * System.Math.Max(0f, chanceMultiplier);
    }

    public static int BossDropCount(int droppedSoFar, CurrencyCalibration currency)
    {
        return currency == null ? 0 : currency.bossDrops;
    }
}
