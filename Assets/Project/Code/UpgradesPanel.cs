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
    public Button buttonProjPlus;
    public Button buttonProjMinus;

    public TMP_Text projectilesWEffectText;
    public Button buttonProjLifestealPlus;
    public Button buttonProjLifestealMinus;

    public TMP_Text luckText;
    public Button buttonLuckPlus;
    public Button buttonLuckMinus;

    private int upgradesTotal;
    private int upgradesPicked;

    private int projectilesCount;
    private int projectilesMin = 3;
    private int projectilesMax = 12;

    private int projectilesWEffect;
    private int projectilesWEffectMin = 1;
    private int projectilesWEffectMax = 12;

    private int luck;
    private int luckMin = 0;
    private int luckMax = 500;

    private void Awake()
    {
        upgradesTotal = gameSetup.upgrades;
        projectilesCount = gameSetup.maxProjectiles;
        projectilesWEffect = gameSetup.maxProjectilesLifesteal;
        luck = gameSetup.luck;
        upgradesPicked = (gameSetup.maxProjectiles - projectilesMin) +
            (gameSetup.maxProjectilesLifesteal - projectilesWEffectMin) +
            (gameSetup.luck - luckMin);
        UpdatePanel();
    }
    void UpdatePanel()
    {
        topText.text = $"Upgrades ({upgradesPicked}/{upgradesTotal})";
        projectilesText.text = $"Max. projectiles: {projectilesCount}";
        projectilesWEffectText.text = $"Projectiles w/effect: {projectilesWEffect}";
        luckText.text = $"Luck (rariry): {luck / 10},{luck % 10}%";

        bool limit = upgradesPicked >= upgradesTotal;

        buttonProjPlus.interactable = !limit && (projectilesCount < projectilesMax);
        buttonProjMinus.interactable = (projectilesCount > projectilesMin);

        projectilesWEffectMax = projectilesCount;
        buttonProjLifestealPlus.interactable = !limit && (projectilesWEffect < projectilesWEffectMax);
        buttonProjLifestealMinus.interactable = (projectilesWEffect > projectilesWEffectMin);

        buttonLuckPlus.interactable = !limit && (luck < luckMax);
        buttonLuckMinus.interactable = (luck > luckMin);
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
        while (projectilesWEffect > projectilesCount)
        {
            DecrementProjectilesWEffect();
        }
        UpdatePanel();
    }
    public void IncrementProjectilesWEffect()
    {
        projectilesWEffect++;
        gameSetup.maxProjectilesLifesteal++;
        upgradesPicked++;
        UpdatePanel();
    }
    public void DecrementProjectilesWEffect()
    {
        projectilesWEffect--;
        gameSetup.maxProjectilesLifesteal--;
        upgradesPicked--;
        UpdatePanel();
    }
    public void IncrementLuck()
    {
        luck++;
        gameSetup.luck++;
        upgradesPicked++;
        UpdatePanel();
    }
    public void DecrementLuck()
    {
        luck--;
        gameSetup.luck--;
        upgradesPicked--;
        UpdatePanel();
    }
}
