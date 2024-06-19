using System.Collections;
using System.Collections.Generic;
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
        UpdateUpgrades(stats, gameSetup);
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
        rightTextRun.text += $"{health.currentHP}/{health.maxHP}\r\n";
        rightTextRun.text += $"{stats.movementSpeed}\r\n";
        AddStatPercent(stats.dodge, stats.baseDodge);
        rightTextRun.text += "\r\n";
        rightTextRun.text += "\r\n";
        AddStatFloat(stats.attackSpeed, stats.baseAttackSpeed);
        AddStatFloat(stats.damage, stats.baseDamage);
        AddStatInt(stats.range, stats.baseRange);
        AddStatInt(stats.projectiles, stats.baseProjectiles);
        AddStatPercent(stats.projectileDamagePercent, stats.baseProjectileDamagePercent);
        rightTextRun.text += "\r\n";
        rightTextRun.text += "\r\n";
        AddStatPercent(stats.lifesteal, stats.baseLifesteal);
        AddStatPercent(stats.critChance, stats.baseCritChance);
        AddStatPercent(stats.critMultiplier, stats.baseCritMultiplier);
    }
    private void UpdateUpgrades(Stats stats, GameSetup gameSetup)
    {
        topTextUpgrades.text = $"Upgrades ({gameSetup.upgradesPicked}/{gameSetup.upgrades})";

        bottomTextUpgrades.text = $"Max. projectiles: {gameSetup.maxProjectiles}\r\n";
        bottomTextUpgrades.text += $"Projectiles w/effect: {gameSetup.maxProjectilesLifesteal}\r\n";
        bottomTextUpgrades.text += $"Luck (rarity): {gameSetup.luck}%\r\n";
        bottomTextUpgrades.text += $"Pull range: {gameSetup.pullRange}\r\n";
        bottomTextUpgrades.text += $"XP gain: {gameSetup.xpGain}%\r\n";
    }
    private void AddStatFloat(float value, float baseValue)
    {
        rightTextRun.text += $"{value.ToString("n2")}";
        if (value > baseValue) rightTextRun.text += $" (<color=green>+{(value - baseValue).ToString("n2")}</color>)";
        else if (value < baseValue) rightTextRun.text += $" (<color=red>{(value - baseValue).ToString("n2")}</color>)";
        rightTextRun.text += "\r\n";
    }
    private void AddStatInt(float value, float baseValue, float max = -1001f)
    {
        int iValue = (int)value;
        int iBase = (int)baseValue;
        rightTextRun.text += $"{iValue}";
        if (iValue > iBase) rightTextRun.text += $" (<color=green>+{(iValue - iBase)}</color>)";
        else if (iValue < iBase) rightTextRun.text += $" (<color=red>{(iValue - iBase)}</color>)";

        if (max > -1000f)
        {
            int iMax = (int)max;
            rightTextRun.text += $" (MAX: {iMax})";
        }
        rightTextRun.text += "\r\n";
    }
    private void AddStatPercent(float value, float baseValue)
    {
        int pValue = (int)((value + 0.001) * 100);
        int pBase = (int)((baseValue + 0.001) * 100);
        rightTextRun.text += $"{pValue.ToString("n0")}%";
        if (pValue > pBase) rightTextRun.text += $" (<color=green>+{(pValue - pBase).ToString("n0")}%</color>)";
        else if (pValue < pBase) rightTextRun.text += $" (<color=red>{(pValue - pBase).ToString("n0")}%</color>)";
        rightTextRun.text += "\r\n";
    }
}
