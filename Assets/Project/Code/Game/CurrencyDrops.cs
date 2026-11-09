public static class CurrencyDrops
{
    public static bool ShouldDrop(MobCalibration mob, float roll, int droppedSoFar,
        float runTime, CurrencyCalibration currency)
    {
        if (mob == null || currency == null || mob.upgradeGemChance <= 0f)
            return false;
        if (droppedSoFar >= currency.perRunCap)
            return false;
        if (droppedSoFar > 0 && runTime < currency.secondDropAfter)
            return false;
        if (droppedSoFar == 0 && runTime >= currency.guaranteeAfter)
            return true;
        return roll < mob.upgradeGemChance;
    }

    public static int BossDropCount(int droppedSoFar, CurrencyCalibration currency)
    {
        return currency == null ? 0 : currency.bossDrops;
    }
}
