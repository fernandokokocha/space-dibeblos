using System.Reflection;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MetaUpgradeTests
{
    [Test]
    public void SpentPoints_DerivesEachUpgradeAndTheirSumFromValues()
    {
        GameSetup setup = ScriptableObject.CreateInstance<GameSetup>();

        setup.maxProjectiles = 6;
        Assert.That(setup.SpentPoints(), Is.EqualTo(3));
        setup.maxProjectilesLifesteal = 3;
        Assert.That(setup.SpentPoints(), Is.EqualTo(5));
        setup.luck = 9;
        Assert.That(setup.SpentPoints(), Is.EqualTo(8));
        setup.pullRange = 14;
        Assert.That(setup.SpentPoints(), Is.EqualTo(16));
        setup.xpGain = 120;
        Assert.That(setup.SpentPoints(), Is.EqualTo(18));
        setup.rerolls = 2;
        Assert.That(setup.SpentPoints(), Is.EqualTo(20));
        setup.upgradeHP = 3;
        Assert.That(setup.SpentPoints(), Is.EqualTo(23));
        setup.upgradeMovementSpeed = 1.5f;
        Assert.That(setup.SpentPoints(), Is.EqualTo(26));
        setup.upgradeHpRegen = 2;
        Assert.That(setup.SpentPoints(), Is.EqualTo(28));

        Object.DestroyImmediate(setup);
    }

    [Test]
    public void StatsSetup_StacksMetaUpgradesOnHeroBonuses()
    {
        GameObject owner = new GameObject("stats test");
        Stats stats = owner.AddComponent<Stats>();
        GameSetup setup = ScriptableObject.CreateInstance<GameSetup>();
        setup.klass = "Welder";
        setup.Setup();
        setup.upgradeHP = 3;
        setup.upgradeMovementSpeed = 1.5f;
        setup.upgradeHpRegen = 3;

        stats.Setup(setup);

        Assert.That(stats.baseHP, Is.EqualTo(9));
        Assert.That(stats.movementSpeed, Is.EqualTo(7.5f));
        Assert.That(stats.baseMovementSpeed, Is.EqualTo(7.5f));
        Assert.That(stats.hpRegenPerMinute, Is.EqualTo(3f));
        Assert.That(stats.baseHpRegenPerMinute, Is.EqualTo(3f));
        Object.DestroyImmediate(owner);
        Object.DestroyImmediate(setup);
    }

    [Test]
    public void StatsSetup_DruidMovementUpgradeReachesTenPointFive()
    {
        GameObject owner = new GameObject("stats test");
        Stats stats = owner.AddComponent<Stats>();
        GameSetup setup = ScriptableObject.CreateInstance<GameSetup>();
        setup.klass = "Druid";
        setup.Setup();
        setup.upgradeMovementSpeed = 1.5f;

        stats.Setup(setup);

        Assert.That(stats.movementSpeed, Is.EqualTo(10.5f));
        Assert.That(stats.baseMovementSpeed, Is.EqualTo(10.5f));
        Object.DestroyImmediate(owner);
        Object.DestroyImmediate(setup);
    }

    [Test]
    public void UpgradePanel_UsesNewStepsCapsAndDisablesSpendingWithoutPoints()
    {
        PlayerPrefs.DeleteKey(ProgressPersistence.PlayerPrefsKey);
        GameObject instance = new GameObject("upgrade panel test");
        instance.SetActive(false);
        UpgradesPanel panel = instance.AddComponent<UpgradesPanel>();
        GameSetup setup = ScriptableObject.CreateInstance<GameSetup>();
        panel.gameSetup = setup;
        SetUpControls(panel, instance.transform);
        instance.SetActive(true);
        setup.upgrades = 20;
        Refresh(panel);

        panel.IncrementLuck();
        panel.IncrementXPGain();
        panel.IncrementMaxHP();
        panel.IncrementMovementSpeed();
        panel.IncrementHPRegen();

        Assert.That(setup.luck, Is.EqualTo(3));
        Assert.That(setup.xpGain, Is.EqualTo(110));
        Assert.That(setup.upgradeHP, Is.EqualTo(1));
        Assert.That(setup.upgradeMovementSpeed, Is.EqualTo(.5f));
        Assert.That(setup.upgradeHpRegen, Is.EqualTo(1));

        int spent = setup.SpentPoints();
        panel.IncrementRerolls();
        panel.DecrementRerolls();
        Assert.That(setup.SpentPoints(), Is.EqualTo(spent));

        setup.luck = 30;
        setup.xpGain = 150;
        setup.upgradeHP = 3;
        setup.upgradeMovementSpeed = 1.5f;
        setup.upgradeHpRegen = 3;
        Refresh(panel);
        Assert.That(panel.buttonLuckPlus.interactable, Is.False);
        Assert.That(panel.xpGainPlus.interactable, Is.False);
        Assert.That(panel.maxHPPlus.interactable, Is.False);
        Assert.That(panel.movementSpeedPlus.interactable, Is.False);
        Assert.That(panel.hpRegenPlus.interactable, Is.False);

        setup.ResetProgression();
        setup.upgrades = 2;
        setup.maxProjectiles = 5;
        Refresh(panel);
        Assert.That(panel.buttonLuckPlus.interactable, Is.False);
        Assert.That(panel.xpGainPlus.interactable, Is.False);
        Assert.That(panel.maxHPPlus.interactable, Is.False);

        Object.DestroyImmediate(instance);
        Object.DestroyImmediate(setup);
        PlayerPrefs.DeleteKey(ProgressPersistence.PlayerPrefsKey);
    }

    private static void Refresh(UpgradesPanel panel)
    {
        typeof(UpgradesPanel).GetMethod("UpdatePanel", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(panel, null);
    }

    private static void SetUpControls(UpgradesPanel panel, Transform parent)
    {
        panel.topText = Text(parent);
        panel.projectilesText = Text(parent);
        panel.projectilesWEffectText = Text(parent);
        panel.luckText = Text(parent);
        panel.pullRangeText = Text(parent);
        panel.xpGainText = Text(parent);
        panel.rerollsText = Text(parent);
        panel.maxHPText = Text(parent);
        panel.movementSpeedText = Text(parent);
        panel.hpRegenText = Text(parent);

        panel.buttonProjMinus = CreateButton(parent);
        panel.buttonProjPlus = CreateButton(parent);
        panel.buttonProjLifestealMinus = CreateButton(parent);
        panel.buttonProjLifestealPlus = CreateButton(parent);
        panel.buttonLuckMinus = CreateButton(parent);
        panel.buttonLuckPlus = CreateButton(parent);
        panel.pullRangeMinus = CreateButton(parent);
        panel.pullRangePlus = CreateButton(parent);
        panel.xpGainMinus = CreateButton(parent);
        panel.xpGainPlus = CreateButton(parent);
        panel.rerollsMinus = CreateButton(parent);
        panel.rerollsPlus = CreateButton(parent);
        panel.maxHPMinus = CreateButton(parent);
        panel.maxHPPlus = CreateButton(parent);
        panel.movementSpeedMinus = CreateButton(parent);
        panel.movementSpeedPlus = CreateButton(parent);
        panel.hpRegenMinus = CreateButton(parent);
        panel.hpRegenPlus = CreateButton(parent);
    }

    private static TMP_Text Text(Transform parent)
    {
        GameObject child = new GameObject("text");
        child.transform.SetParent(parent);
        return child.AddComponent<TextMeshProUGUI>();
    }

    private static Button CreateButton(Transform parent)
    {
        GameObject child = new GameObject("button");
        child.transform.SetParent(parent);
        return child.AddComponent<Button>();
    }
}
