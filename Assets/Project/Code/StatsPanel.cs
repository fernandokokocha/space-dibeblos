using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class StatsPanel : MonoBehaviour
{
    private TMP_Text rightText;
    void Start()
    {
        gameObject.SetActive(false);
        rightText = transform.Find("Right Text").GetComponent<TMP_Text>();
    }

    public void Show(Stats stats)
    {
        UpdateStats(stats);
        gameObject.SetActive(true);
    }
    public void Hide()
    {
        gameObject.SetActive(false);
    }

    private void UpdateStats(Stats stats)
    {
        rightText.text = "";
        rightText.text += $"Dibeblos\r\n";
        AddStatFloat(stats.attackSpeed, stats.baseAttackSpeed);
        AddStatInt(stats.damage, stats.baseDamage);
        AddStatFloat(stats.lifesteal, stats.baseLifesteal);
        AddStatInt(stats.range, stats.baseRange);
        AddStatInt(stats.projectiles, stats.baseProjectiles);
        AddStatInt(stats.movementSpeed, stats.baseMovementSpeed);
    }

    private void AddStatFloat(float value, float baseValue)
    {
        rightText.text += $"{value.ToString("n2")}";
        if (value != baseValue) rightText.text += $" (<color=green>+{(value - baseValue).ToString("n2")}</color>)";
        rightText.text += "\r\n";
    }
    private void AddStatInt(float value, float baseValue)
    {
        rightText.text += $"{value}";
        if (value != baseValue) rightText.text += $" (<color=green>+{(value - baseValue)}</color>)";
        rightText.text += "\r\n";
    }
}
