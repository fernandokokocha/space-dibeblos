using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using JetBrains.Annotations;

public class StatsPanel : MonoBehaviour
{
    public GameManager gameManager;
    public Stats stats;
    private bool showStats = false;
    private Transform canvas;
    private TMP_Text rightText;
    void Start()
    {
        canvas = transform.GetChild(0);
        canvas.gameObject.SetActive(false);
        rightText = canvas.Find("Right Text").GetComponent<TMP_Text>();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            ToggleShowStats();
        }
    }
    private void ToggleShowStats()
    {
        showStats = !showStats;

        if (showStats)
        {
            gameManager.PauseGame();
            Show(stats);
        }
        else
        {
            Hide();
            gameManager.ResumeGame();
        }
    }

    public void Show(Stats stats)
    {
        UpdateStats(stats);
        canvas.gameObject.SetActive(true);
    }
    public void Hide()
    {
        canvas.gameObject.SetActive(false);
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
