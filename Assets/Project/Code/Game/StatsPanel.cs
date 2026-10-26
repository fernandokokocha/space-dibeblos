using System.Globalization;
using UnityEngine;
using TMPro;

public class StatsPanel : MonoBehaviour
{
    public Canvas canvas;
    public TMP_Text topTextRun;
    public TMP_Text rightTextRun;
    public TMP_Text topTextUpgrades;
    public TMP_Text bottomTextUpgrades;
    void Awake()
    {
        canvas.worldCamera = Camera.main;
        canvas.gameObject.SetActive(false);
    }
    public void Show(Stats stats, XP xp, Health health, GameSetup gameSetup)
    {
        UpdateStats(stats, xp, health);
        UpdateUpgrades(gameSetup);
        canvas.gameObject.SetActive(true);
    }
    public void Hide()
    {
        canvas.gameObject.SetActive(false);
        Destroy(gameObject);
    }
    private void UpdateStats(Stats stats, XP xp, Health health)
    {
        topTextRun.text = $"{stats.klass} lvl {xp.level}";

        rightTextRun.text = $"{xp.xp}/{xp.maxXPInLevel}\r\n";
        rightTextRun.text += $"{health.currentHP.ToString("0.0", CultureInfo.InvariantCulture)}/{health.maxHP.ToString("0.#", CultureInfo.InvariantCulture)}\r\n";
        rightTextRun.text += $"{AddStatPerMinute(stats.hpRegenPerMinute, stats.baseHpRegenPerMinute)}\r\n";
        rightTextRun.text += $"{AddStatFloat(stats.movementSpeed, stats.baseMovementSpeed)}\r\n";
        rightTextRun.text += $"{AddStatInt(stats.armor, stats.baseArmor)} (-{(stats.damageReduction * 100).ToString("n0")}% dmg taken)\r\n";
        rightTextRun.text += $"{AddStatPercent(stats.dodge, stats.baseDodge)}\r\n";
        rightTextRun.text += $"{AddStatInt(stats.luck, stats.baseLuck)}\r\n";
        rightTextRun.text += $"{AddStatPercent(stats.xpGain, stats.baseXpGain)}\r\n";
        rightTextRun.text += $"{AddStatFloat(stats.pullGemsRange, stats.basePullGemsRange)}\r\n";
        rightTextRun.text += "\r\n";
        rightTextRun.text += "\r\n";
        rightTextRun.text += $"{AddStatFloat(stats.attackSpeed, stats.baseAttackSpeed)}\r\n";
        rightTextRun.text += $"{AddStatFloat(stats.damage, stats.baseDamage)}\r\n";
        rightTextRun.text += $"{AddStatPercent(stats.bigMobDamage, stats.baseBigMobDamage)}\r\n";
        rightTextRun.text += $"{AddStatInt(stats.range, stats.baseRange)}\r\n";
        rightTextRun.text += $"{AddStatInt(stats.projectiles, stats.baseProjectiles)}\r\n";
        rightTextRun.text += "\r\n";
        rightTextRun.text += "\r\n";
        rightTextRun.text += $"{AddStatPercent(stats.lifesteal, stats.baseLifesteal)}\r\n";
        rightTextRun.text += $"{AddStatPercent(stats.critChance, stats.baseCritChance)}\r\n";
        rightTextRun.text += $"{AddStatPercent(stats.critMultiplier, stats.baseCritMultiplier)}\r\n";
    }
    private void UpdateUpgrades(GameSetup gameSetup)
    {
        topTextUpgrades.text = $"Upgrades ({gameSetup.SpentPoints()}/{gameSetup.upgrades})";
        topTextUpgrades.fontSize = 28f;

        bottomTextUpgrades.text = $"Luck (rarity): {gameSetup.luck}%\r\n";
        bottomTextUpgrades.text += $"Pull range: {gameSetup.pullRange}\r\n";
        bottomTextUpgrades.text += $"XP gain: {gameSetup.xpGain}%\r\n";
        bottomTextUpgrades.text += $"Rerolls: {gameSetup.rerolls}\r\n";
        bottomTextUpgrades.text += $"Max HP: +{gameSetup.upgradeHP}\r\n";
        bottomTextUpgrades.text += $"Movement speed: +{gameSetup.upgradeMovementSpeed.ToString("0.0", CultureInfo.InvariantCulture)}\r\n";
        bottomTextUpgrades.text += $"HP regen: {gameSetup.upgradeHpRegen.ToString("0.#", CultureInfo.InvariantCulture)}/min";
        bottomTextUpgrades.fontSize = 20f;
        bottomTextUpgrades.lineSpacing = 0f;
    }
    private string AddStatFloat(float value, float baseValue)
    {
        string result = $"{value.ToString("n2")}";
        if (value > baseValue) result += $" (<color=green>+{(value - baseValue).ToString("n2")}</color>)";
        else if (value < baseValue) result += $" (<color=red>{(value - baseValue).ToString("n2")}</color>)";
        return result;
    }
    private string AddStatInt(float value, float baseValue, float max = -1001f)
    {
        int iValue = (int)value;
        int iBase = (int)baseValue;
        string result = $"{iValue}";
        if (iValue > iBase) result += $" (<color=green>+{(iValue - iBase)}</color>)";
        else if (iValue < iBase) result += $" (<color=red>{(iValue - iBase)}</color>)";

        if (max > -1000f)
        {
            int iMax = (int)max;
            result += $" (MAX: {iMax})";
        }
        return result;
    }
    private string AddStatPercent(float value, float baseValue)
    {
        int pValue = (int)((value + 0.001) * 100);
        int pBase = (int)((baseValue + 0.001) * 100);
        string result = $"{pValue.ToString("n0")}%";
        if (pValue > pBase) result += $" (<color=green>+{(pValue - pBase).ToString("n0")}%</color>)";
        else if (pValue < pBase) result += $" (<color=red>{(pValue - pBase).ToString("n0")}%</color>)";
        else if (pValue < pBase) result += $" (<color=red>{(pValue - pBase).ToString("n0")}%</color>)";
        return result;
    }
    private string AddStatPerMinute(float value, float baseValue)
    {
        int iValue = (int)value;
        int iBase = (int)baseValue;
        string result = $"{iValue}/min";
        if (iValue > iBase) result += $" (<color=green>+{iValue - iBase}</color>)";
        else if (iValue < iBase) result += $" (<color=red>{iValue - iBase}</color>)";
        return result;
    }
}
