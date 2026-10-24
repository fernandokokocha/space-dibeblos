using System;
using System.Globalization;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class UpgradesPanel : MonoBehaviour
{
    public event Action Changed;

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

    private void Awake()
    {
        EnsureNewRows();
        UpdatePanel();
    }
    void UpdatePanel()
    {
        topText.text = $"Upgrades ({gameSetup.SpentPoints()}/{gameSetup.upgrades})";
        projectilesText.text = $"Max. projectiles: {gameSetup.maxProjectiles}";
        projectilesWEffectText.text = $"Projectiles w/effect: {gameSetup.maxProjectilesLifesteal}";
        luckText.text = $"Luck (rarity): {gameSetup.luck}%";
        pullRangeText.text = $"Pull range: {gameSetup.pullRange}";
        xpGainText.text = $"XP gain: {gameSetup.xpGain}%";
        rerollsText.text = $"Rerolls: {gameSetup.rerolls}";
        maxHPText.text = $"Max HP: +{gameSetup.upgradeHP}";
        movementSpeedText.text = $"Movement speed: +{gameSetup.upgradeMovementSpeed.ToString("0.0", CultureInfo.InvariantCulture)}";
        hpRegenText.text = $"HP regen: {gameSetup.upgradeHpRegen.ToString("0.#", CultureInfo.InvariantCulture)}/min";

        bool limit = gameSetup.SpentPoints() >= gameSetup.upgrades;

        buttonProjPlus.interactable = !limit && (gameSetup.maxProjectiles < GameSetup.MaxProjectilesCap);
        buttonProjMinus.interactable = (gameSetup.maxProjectiles > GameSetup.MaxProjectilesBase);

        buttonProjLifestealPlus.interactable = !limit && (gameSetup.maxProjectilesLifesteal < GameSetup.ProjectilesWithEffectCap);
        buttonProjLifestealMinus.interactable = (gameSetup.maxProjectilesLifesteal > GameSetup.ProjectilesWithEffectBase);

        buttonLuckPlus.interactable = !limit && (gameSetup.luck < GameSetup.LuckCap);
        buttonLuckMinus.interactable = (gameSetup.luck > GameSetup.LuckBase);

        pullRangePlus.interactable = !limit && (gameSetup.pullRange < GameSetup.PullRangeCap);
        pullRangeMinus.interactable = (gameSetup.pullRange > GameSetup.PullRangeBase);

        xpGainPlus.interactable = !limit && (gameSetup.xpGain < GameSetup.XpGainCap);
        xpGainMinus.interactable = (gameSetup.xpGain > GameSetup.XpGainBase);

        rerollsPlus.interactable = !limit && (gameSetup.rerolls < GameSetup.RerollsCap);
        rerollsMinus.interactable = (gameSetup.rerolls > GameSetup.RerollsBase);

        maxHPPlus.interactable = !limit && gameSetup.upgradeHP < GameSetup.UpgradeHpCap;
        maxHPMinus.interactable = gameSetup.upgradeHP > GameSetup.UpgradeHpBase;
        movementSpeedPlus.interactable = !limit && gameSetup.upgradeMovementSpeed < GameSetup.MovementSpeedCap;
        movementSpeedMinus.interactable = gameSetup.upgradeMovementSpeed > GameSetup.MovementSpeedBase;
        hpRegenPlus.interactable = !limit && gameSetup.upgradeHpRegen < GameSetup.HpRegenCap;
        hpRegenMinus.interactable = gameSetup.upgradeHpRegen > GameSetup.HpRegenBase;
    }
    public void IncrementProjectiles()
    {
        gameSetup.maxProjectiles += GameSetup.MaxProjectilesStep;
        SaveAndUpdatePanel();
    }
    public void DecrementProjectiles()
    {
        gameSetup.maxProjectiles -= GameSetup.MaxProjectilesStep;
        while (gameSetup.maxProjectilesLifesteal > gameSetup.maxProjectiles)
        {
            DecrementProjectilesWEffect();
        }
        SaveAndUpdatePanel();
    }
    public void IncrementProjectilesWEffect()
    {
        gameSetup.maxProjectilesLifesteal += GameSetup.ProjectilesWithEffectStep;
        SaveAndUpdatePanel();
    }
    public void DecrementProjectilesWEffect()
    {
        gameSetup.maxProjectilesLifesteal -= GameSetup.ProjectilesWithEffectStep;
        SaveAndUpdatePanel();
    }
    public void IncrementLuck()
    {
        gameSetup.luck += GameSetup.LuckStep;
        SaveAndUpdatePanel();
    }
    public void DecrementLuck()
    {
        gameSetup.luck -= GameSetup.LuckStep;
        SaveAndUpdatePanel();
    }
    public void IncrementPullRange()
    {
        gameSetup.pullRange += GameSetup.PullRangeStep;
        SaveAndUpdatePanel();
    }
    public void DecrementPullRange()
    {
        gameSetup.pullRange -= GameSetup.PullRangeStep;
        SaveAndUpdatePanel();
    }
    public void IncrementXPGain()
    {
        gameSetup.xpGain += GameSetup.XpGainStep;
        SaveAndUpdatePanel();
    }
    public void DecrementXPGain()
    {
        gameSetup.xpGain -= GameSetup.XpGainStep;
        SaveAndUpdatePanel();
    }
    public void IncrementRerolls()
    {
        gameSetup.rerolls += GameSetup.RerollsStep;
        SaveAndUpdatePanel();
    }
    public void DecrementRerolls()
    {
        gameSetup.rerolls -= GameSetup.RerollsStep;
        SaveAndUpdatePanel();
    }

    public void IncrementMaxHP()
    {
        gameSetup.upgradeHP += GameSetup.UpgradeHpStep;
        SaveAndUpdatePanel();
    }

    public void DecrementMaxHP()
    {
        gameSetup.upgradeHP -= GameSetup.UpgradeHpStep;
        SaveAndUpdatePanel();
    }

    public void IncrementMovementSpeed()
    {
        gameSetup.upgradeMovementSpeed += GameSetup.MovementSpeedStep;
        SaveAndUpdatePanel();
    }

    public void DecrementMovementSpeed()
    {
        gameSetup.upgradeMovementSpeed -= GameSetup.MovementSpeedStep;
        SaveAndUpdatePanel();
    }

    public void IncrementHPRegen()
    {
        gameSetup.upgradeHpRegen += GameSetup.HpRegenStep;
        SaveAndUpdatePanel();
    }

    public void DecrementHPRegen()
    {
        gameSetup.upgradeHpRegen -= GameSetup.HpRegenStep;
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
        Changed?.Invoke();
    }
}
