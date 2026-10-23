using System.Globalization;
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

    public TMP_Text maxHPText;
    public Button maxHPMinus;
    public Button maxHPPlus;

    public TMP_Text movementSpeedText;
    public Button movementSpeedMinus;
    public Button movementSpeedPlus;

    public TMP_Text hpRegenText;
    public Button hpRegenMinus;
    public Button hpRegenPlus;

    private int projectilesMin = 3;
    private int projectilesMax = 12;

    private int projectilesWEffectMin = 1;
    private int projectilesWEffectMax = 12;

    private int luckMin = 0;
    private int luckMax = 30;

    private int pullRangeMin = 6;
    private int pullRangeMax = 25;

    private int xpGainMin = 100;
    private int xpGainMax = 150;

    private int rerollsMin = 0;
    private int rerollsMax = 10;

    private const int LuckStep = 3;
    private const int XPGainStep = 10;
    private const int StrongUpgradeMax = 3;
    private const float MovementSpeedStep = 0.5f;

    private void Awake()
    {
        EnsureNewRows();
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
        maxHPText.text = $"Max HP: +{gameSetup.upgradeHP}";
        movementSpeedText.text = $"Movement speed: +{gameSetup.upgradeMovementSpeed.ToString("0.0", CultureInfo.InvariantCulture)}";
        hpRegenText.text = $"HP regen: {gameSetup.upgradeHpRegen.ToString("0.#", CultureInfo.InvariantCulture)}/min";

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

        maxHPPlus.interactable = !limit && gameSetup.upgradeHP < StrongUpgradeMax;
        maxHPMinus.interactable = gameSetup.upgradeHP > 0;
        movementSpeedPlus.interactable = !limit && gameSetup.upgradeMovementSpeed < StrongUpgradeMax * MovementSpeedStep;
        movementSpeedMinus.interactable = gameSetup.upgradeMovementSpeed > 0;
        hpRegenPlus.interactable = !limit && gameSetup.upgradeHpRegen < StrongUpgradeMax;
        hpRegenMinus.interactable = gameSetup.upgradeHpRegen > 0;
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
        gameSetup.luck += LuckStep;
        gameSetup.upgradesPicked++;
        SaveAndUpdatePanel();
    }
    public void DecrementLuck()
    {
        gameSetup.luck -= LuckStep;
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
        gameSetup.xpGain += XPGainStep;
        gameSetup.upgradesPicked++;
        SaveAndUpdatePanel();
    }
    public void DecrementXPGain()
    {
        gameSetup.xpGain -= XPGainStep;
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

    public void IncrementMaxHP()
    {
        gameSetup.upgradeHP++;
        gameSetup.upgradesPicked++;
        SaveAndUpdatePanel();
    }

    public void DecrementMaxHP()
    {
        gameSetup.upgradeHP--;
        gameSetup.upgradesPicked--;
        SaveAndUpdatePanel();
    }

    public void IncrementMovementSpeed()
    {
        gameSetup.upgradeMovementSpeed += MovementSpeedStep;
        gameSetup.upgradesPicked++;
        SaveAndUpdatePanel();
    }

    public void DecrementMovementSpeed()
    {
        gameSetup.upgradeMovementSpeed -= MovementSpeedStep;
        gameSetup.upgradesPicked--;
        SaveAndUpdatePanel();
    }

    public void IncrementHPRegen()
    {
        gameSetup.upgradeHpRegen++;
        gameSetup.upgradesPicked++;
        SaveAndUpdatePanel();
    }

    public void DecrementHPRegen()
    {
        gameSetup.upgradeHpRegen--;
        gameSetup.upgradesPicked--;
        SaveAndUpdatePanel();
    }

    private void EnsureNewRows()
    {
        if (maxHPText)
            return;

        CreateRow("Row max HP", -340f, IncrementMaxHP, DecrementMaxHP, out maxHPText, out maxHPMinus, out maxHPPlus);
        CreateRow("Row movement speed", -380f, IncrementMovementSpeed, DecrementMovementSpeed, out movementSpeedText, out movementSpeedMinus, out movementSpeedPlus);
        CreateRow("Row HP regen", -420f, IncrementHPRegen, DecrementHPRegen, out hpRegenText, out hpRegenMinus, out hpRegenPlus);
    }

    private void CreateRow(string rowName, float y, UnityEngine.Events.UnityAction increment,
        UnityEngine.Events.UnityAction decrement, out TMP_Text text, out Button minus, out Button plus)
    {
        Transform row = Instantiate(rerollsText.transform.parent, transform);
        row.name = rowName;
        RectTransform rowRect = row.GetComponent<RectTransform>();
        rowRect.anchoredPosition = new Vector2(rowRect.anchoredPosition.x, y);

        text = row.GetComponentInChildren<TMP_Text>();
        Button[] buttons = row.GetComponentsInChildren<Button>();
        minus = buttons[0].transform.localPosition.x < buttons[1].transform.localPosition.x ? buttons[0] : buttons[1];
        plus = minus == buttons[0] ? buttons[1] : buttons[0];
        minus.onClick = new Button.ButtonClickedEvent();
        plus.onClick = new Button.ButtonClickedEvent();
        minus.onClick.AddListener(decrement);
        plus.onClick.AddListener(increment);
    }

    private void SaveAndUpdatePanel()
    {
        ProgressPersistence.SaveProgression(gameSetup);
        UpdatePanel();
    }
}
