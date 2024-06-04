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
        AddStatFloat(stats.lifesteal, stats.baseLifesteal);
        AddStatFloat(stats.range, stats.baseRange);
        AddStatFloat(stats.projectiles, stats.baseProjectiles);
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
    private void AddStatInt(float value, float baseValue)
    {
        rightText.text += $"{value}";
        if (value > baseValue) rightText.text += $" (<color=green>+{(value - baseValue)}</color>)";
        else if (value < baseValue) rightText.text += $" (<color=red>{(value - baseValue)}</color>)";
        rightText.text += "\r\n";
    }
}
