using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class UpgradesPanel : MonoBehaviour
{
    public GameSetup gameSetup;
    public TMP_Text topText;
    public TMP_Text projectilesText;
    public Button buttonPlus;
    public Button buttonMinus;

    private int upgradesTotal;
    private int upgradesPicked;
    private int projectilesCount;
    private int projectilesMax = 12;
    private int projectilesMin = 6;
    private void Awake()
    {
        upgradesTotal = gameSetup.upgrades;
        projectilesCount = gameSetup.maxProjectiles;
        upgradesPicked = gameSetup.maxProjectiles - projectilesMin;
        UpdatePanel();
    }
    void UpdatePanel()
    {
        topText.text = $"Upgrades ({upgradesPicked}/{upgradesTotal})";
        projectilesText.text = $"Max. projectiles: {projectilesCount}";

        bool limit = upgradesPicked >= upgradesTotal;

        buttonPlus.interactable = !limit && (projectilesCount < projectilesMax);
        buttonMinus.interactable = (projectilesCount > projectilesMin);
    }
    public void IncrementProjectiles()
    {
        projectilesCount++;
        gameSetup.maxProjectiles++;
        upgradesPicked++;
        UpdatePanel();
    }
    public void DecrementProjectiles()
    {
        projectilesCount--;
        gameSetup.maxProjectiles--;
        upgradesPicked--;
        UpdatePanel();
    }
}
