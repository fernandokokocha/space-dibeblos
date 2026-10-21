using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class UpgradesPanel : MonoBehaviour
{
    public GameSetup gameSetup;
    public TMP_Text topText;

    public TMP_Text projectilesText;
    public Button buttonProjMinus;
    public Button buttonProjPlus;

    public TMP_Text projectilesWEffectText;
    public Button buttonProjLifestealMinus;
    public Button buttonProjLifestealPlus;

    public TMP_Text luckText;
    public Button buttonLuckMinus;
    public Button buttonLuckPlus;

    public TMP_Text pullRangeText;
    public Button pullRangeMinus;
    public Button pullRangePlus;

    public TMP_Text xpGainText;
    public Button xpGainMinus;
    public Button xpGainPlus;

    public TMP_Text rerollsText;
    public Button rerollsMinus;
    public Button rerollsPlus;

    private int projectilesMin = 3;
    private int projectilesMax = 12;

    private int projectilesWEffectMin = 1;
    private int projectilesWEffectMax = 12;

    private int luckMin = 0;
    private int luckMax = 30;

    private int pullRangeMin = 6;
    private int pullRangeMax = 25;

    private int xpGainMin = 100;
    private int xpGainMax = 200;

    private int rerollsMin = 0;
    private int rerollsMax = 10;

    private void Awake()
    {
        UpdatePanel();
    }
    void UpdatePanel()
    {
        topText.text = $"Upgrades ({gameSetup.upgradesPicked}/{gameSetup.upgrades})";
        projectilesText.text = $"Max. projectiles: {gameSetup.maxProjectiles}";
        projectilesWEffectText.text = $"Projectiles w/effect: {gameSetup.maxProjectilesLifesteal}";
        luckText.text = $"Luck (rarity): {gameSetup.luck}%";
        pullRangeText.text = $"Pull range: {gameSetup.pullRange}";
        xpGainText.text = $"XP gain: {gameSetup.xpGain}%";
        rerollsText.text = $"Rerolls: {gameSetup.rerolls}";

        bool limit = gameSetup.upgradesPicked >= gameSetup.upgrades;

        buttonProjPlus.interactable = !limit && (gameSetup.maxProjectiles < projectilesMax);
        buttonProjMinus.interactable = (gameSetup.maxProjectiles > projectilesMin);

        buttonProjLifestealPlus.interactable = !limit && (gameSetup.maxProjectilesLifesteal < projectilesWEffectMax);
        buttonProjLifestealMinus.interactable = (gameSetup.maxProjectilesLifesteal > projectilesWEffectMin);

        buttonLuckPlus.interactable = !limit && (gameSetup.luck < luckMax);
        buttonLuckMinus.interactable = (gameSetup.luck > luckMin);

        pullRangePlus.interactable = !limit && (gameSetup.pullRange < pullRangeMax);
        pullRangeMinus.interactable = (gameSetup.pullRange > pullRangeMin);

        xpGainPlus.interactable = !limit && (gameSetup.xpGain < xpGainMax);
        xpGainMinus.interactable = (gameSetup.xpGain > xpGainMin);

        rerollsPlus.interactable = !limit && (gameSetup.rerolls < rerollsMax);
        rerollsMinus.interactable = (gameSetup.rerolls > rerollsMin);
    }
    public void IncrementProjectiles()
    {
        gameSetup.maxProjectiles++;
        gameSetup.upgradesPicked++;
        SaveAndUpdatePanel();
    }
    public void DecrementProjectiles()
    {
        gameSetup.maxProjectiles--;
        gameSetup.upgradesPicked--;
        while (gameSetup.maxProjectilesLifesteal > gameSetup.maxProjectiles)
        {
            DecrementProjectilesWEffect();
        }
        SaveAndUpdatePanel();
    }
    public void IncrementProjectilesWEffect()
    {
        gameSetup.maxProjectilesLifesteal++;
        gameSetup.upgradesPicked++;
        SaveAndUpdatePanel();
    }
    public void DecrementProjectilesWEffect()
    {
        gameSetup.maxProjectilesLifesteal--;
        gameSetup.upgradesPicked--;
        SaveAndUpdatePanel();
    }
    public void IncrementLuck()
    {
        gameSetup.luck++;
        gameSetup.upgradesPicked++;
        SaveAndUpdatePanel();
    }
    public void DecrementLuck()
    {
        gameSetup.luck--;
        gameSetup.upgradesPicked--;
        SaveAndUpdatePanel();
    }
    public void IncrementPullRange()
    {
        gameSetup.pullRange++;
        gameSetup.upgradesPicked++;
        SaveAndUpdatePanel();
    }
    public void DecrementPullRange()
    {
        gameSetup.pullRange--;
        gameSetup.upgradesPicked--;
        SaveAndUpdatePanel();
    }
    public void IncrementXPGain()
    {
        gameSetup.xpGain++;
        gameSetup.upgradesPicked++;
        SaveAndUpdatePanel();
    }
    public void DecrementXPGain()
    {
        gameSetup.xpGain--;
        gameSetup.upgradesPicked--;
        SaveAndUpdatePanel();
    }
    public void IncrementRerolls()
    {
        gameSetup.rerolls++;
        gameSetup.upgradesPicked++;
        SaveAndUpdatePanel();
    }
    public void DecrementRerolls()
    {
        gameSetup.rerolls--;
        gameSetup.upgradesPicked--;
        SaveAndUpdatePanel();
    }

    private void SaveAndUpdatePanel()
    {
        ProgressPersistence.SaveProgression(gameSetup);
        UpdatePanel();
    }
}
