using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class StatsPanel : MonoBehaviour
{
    public Canvas canvas;
    public TMP_Text rightText;
    void Awake()
    {
        canvas.worldCamera = Camera.main;
        canvas.gameObject.SetActive(false);
    }
    public void Show(Stats stats)
    {
        UpdateStats(stats);
        canvas.gameObject.SetActive(true);
    }
    public void Hide()
    {
        canvas.gameObject.SetActive(false);
        Destroy(gameObject);
    }

    private void UpdateStats(Stats stats)
    {
        rightText.text = $"{stats.klass}\r\n";
        rightText.text += $"{stats.baseHP}\r\n";
        AddStatFloat(stats.attackSpeed, stats.baseAttackSpeed);
        AddStatFloat(stats.damage, stats.baseDamage);
        AddStatPercent(stats.lifesteal, stats.baseLifesteal);
        AddStatInt(stats.range, stats.baseRange);
        AddStatInt(stats.projectiles, stats.baseProjectiles, stats.maxProjectiles);
        AddStatFloat(stats.movementSpeed, stats.baseMovementSpeed);
        AddStatFloat(stats.pullGemsRange, stats.basePullGemsRange);
    }
    private void AddStatFloat(float value, float baseValue)
    {
        rightText.text += $"{value.ToString("n2")}";
        if (value > baseValue) rightText.text += $" (<color=green>+{(value - baseValue).ToString("n2")}</color>)";
        else if (value < baseValue) rightText.text += $" (<color=red>{(value - baseValue).ToString("n2")}</color>)";
        rightText.text += "\r\n";
    }
    private void AddStatInt(float value, float baseValue, float max = -1001f)
    {
        int iValue = (int)value;
        int iBase = (int)baseValue;
        rightText.text += $"{iValue}";
        if (iValue > iBase) rightText.text += $" (<color=green>+{(iValue - iBase)}</color>)";
        else if (iValue < iBase) rightText.text += $" (<color=red>{(iValue - iBase)}</color>)";

        if (max > -1000f)
        {
            int iMax = (int)max;
            rightText.text += $" (MAX: {iMax})";
        }
        rightText.text += "\r\n";
    }
    private void AddStatPercent(float value, float baseValue)
    {
        int pValue = (int)(value * 100);
        int pBase = (int)(baseValue * 100);
        rightText.text += $"{pValue.ToString("n0")}%";
        if (pValue > pBase) rightText.text += $" (<color=green>+{(pValue - pBase).ToString("n0")}%</color>)";
        else if (pValue < pBase) rightText.text += $" (<color=red>{(pValue - pBase).ToString("n0")}%</color>)";
        rightText.text += "\r\n";
    }
}
