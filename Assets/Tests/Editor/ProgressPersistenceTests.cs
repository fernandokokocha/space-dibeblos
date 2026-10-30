using System;
using NUnit.Framework;
using UnityEngine;

public class ProgressPersistenceTests
{
    private GameSetup setup;
    private GameHistory history;

    [SetUp] public void SetUp()
    {
        PlayerPrefs.DeleteKey(ProgressPersistence.PlayerPrefsKey);
        setup = ScriptableObject.CreateInstance<GameSetup>();
        history = ScriptableObject.CreateInstance<GameHistory>();
    }

    [TearDown] public void TearDown()
    {
        PlayerPrefs.DeleteKey(ProgressPersistence.PlayerPrefsKey);
        UnityEngine.Object.DestroyImmediate(setup);
        UnityEngine.Object.DestroyImmediate(history);
    }

    [Test]
    public void SaveAndLoadRestoresCurrencyLevelsUnlocksAndHistory()
    {
        setup.upgrades = 10;
        Assert.That(setup.TryLevelUp(HeroLevels.Kind, "Welder"), Is.True);
        setup.UnlockItem(Loadout.Laser);
        Assert.That(setup.TryLevelUp(WeaponLevels.Kind, Loadout.Laser), Is.True);
        history.runs.Add(new Run(DateTime.UtcNow, "Welder", new[] { Loadout.Beam }, 3, 20,
            1, false, "Blob", null, null, null, "player", 2, 4));
        ProgressPersistence.Save(setup, history);
        setup.ResetProgression();
        history.runs.Clear();

        Assert.That(ProgressPersistence.Load(setup, history), Is.True);
        Assert.That(setup.upgrades, Is.EqualTo(8));
        Assert.That(setup.LevelOf(HeroLevels.Kind, "Welder"), Is.EqualTo(2));
        Assert.That(setup.LevelOf(WeaponLevels.Kind, Loadout.Laser), Is.EqualTo(2));
        Assert.That(setup.IsItemUnlocked(Loadout.Laser), Is.True);
        Assert.That(history.runs[0].heroLevel, Is.EqualTo(2));
        Assert.That(history.runs[0].weaponLevel, Is.EqualTo(4));
    }

    [Test]
    public void OldShopCurrencyIsReturnedOnceAndOldUpgradeFieldsDisappear()
    {
        PlayerPrefs.SetString(ProgressPersistence.PlayerPrefsKey,
            "{\"version\":9,\"progression\":{\"upgrades\":12,\"luck\":9,\"pullRange\":14," +
            "\"xpGain\":120,\"rerolls\":2,\"upgradeHP\":3,\"upgradeMovementSpeed\":1.5," +
            "\"upgradeHpRegen\":2},\"runs\":[]}");

        Assert.That(ProgressPersistence.Load(setup, history), Is.True);
        Assert.That(setup.upgrades, Is.EqualTo(12));
        string migrated = PlayerPrefs.GetString(ProgressPersistence.PlayerPrefsKey);
        Assert.That(migrated, Does.Contain("\"version\":15"));
        Assert.That(migrated, Does.Not.Contain("upgradeHP"));

        setup.upgrades = 9;
        ProgressPersistence.SaveProgression(setup);
        Assert.That(ProgressPersistence.Load(setup, history), Is.True);
        Assert.That(setup.upgrades, Is.EqualTo(9), "a second load must not refund again");
    }

    [Test]
    public void MissingSaveStartsAtLevelOneWithOnlyStartingItems()
    {
        Assert.That(ProgressPersistence.Load(setup, history), Is.False);
        Assert.That(setup.LevelOf(HeroLevels.Kind, "Dibeblos"), Is.EqualTo(1));
        CollectionAssert.AreEquivalent(Loadout.StartingItems, setup.UnlockedItems);
    }

    [Test]
    public void OldRunWithToughnessLoadsAndDisplaysAsBulk()
    {
        PlayerPrefs.SetString(ProgressPersistence.PlayerPrefsKey,
            "{\"version\":15,\"progression\":{\"upgrades\":0},\"runs\":[{" +
            "\"ended\":\"2026-10-29T12:00:00.0000000Z\",\"klass\":\"Welder\"," +
            "\"items\":[\"Beam\"],\"telemetry\":{\"version\":26," +
            "\"heroHomeSchool\":\"Toughness\",\"schools\":[{" +
            "\"school\":\"Toughness\",\"level\":1}]}}]}");

        Assert.That(ProgressPersistence.Load(setup, history), Is.True);
        Assert.That(history.runs, Has.Count.EqualTo(1));
        Assert.That(history.runs[0].SchoolsText(), Is.EqualTo("Bulk (home)"));
    }

    [Test]
    public void ArmorPlateSave_MigratesUnlockToFeather_ClearsOnlyItsEquippedSlot_AndKeepsSlotThreeOpen()
    {
        setup.passiveItem = "Armor Plate";
        setup.passiveItemSlot3 = "Glass Cannon";
        PlayerPrefs.SetString(ProgressPersistence.PlayerPrefsKey,
            "{\"version\":11,\"progression\":{\"upgrades\":0,\"unlockedItems\":[" +
            "\"Beam\",\"Dog Launcher\",\"Laser\",\"Plasma Grenade\",\"Armor Plate\"," +
            "\"Thorns\",\"Magic Mirror\",\"Plot Armor\",\"Greedy Wig\",\"Glass Cannon\"]},\"runs\":[]}");

        Assert.That(ProgressPersistence.Load(setup, history), Is.True);

        Assert.That(setup.IsItemUnlocked(Loadout.Feather), Is.True);
        Assert.That(Loadout.IsKnownItem("Armor Plate"), Is.False);
        Assert.That(setup.passiveItem, Is.Null);
        Assert.That(setup.passiveItemSlot3, Is.Null);
        Assert.That(setup.IsThirdPassiveSlotUnlocked, Is.True);
    }

    [Test]
    public void ThornsSave_MigratesUnlockToVampireFangs_AndClearsEquippedSlot()
    {
        setup.passiveItem = "Thorns";
        setup.passiveItemSlot3 = Loadout.PlotArmor;
        PlayerPrefs.SetString(ProgressPersistence.PlayerPrefsKey,
            "{\"version\":13,\"progression\":{\"upgrades\":0,\"unlockedItems\":[" +
            "\"Beam\",\"Dog Launcher\",\"Thorns\",\"Plot Armor\"]},\"runs\":[]}");

        Assert.That(ProgressPersistence.Load(setup, history), Is.True);

        Assert.That(setup.IsItemUnlocked(Loadout.VampireFangs), Is.True);
        Assert.That(setup.UnlockedItems, Does.Not.Contain("Thorns"));
        Assert.That(Loadout.IsKnownItem("Thorns"), Is.False);
        Assert.That(setup.passiveItem, Is.Null);
        Assert.That(setup.passiveItemSlot3, Is.EqualTo(Loadout.PlotArmor));
    }

    [Test]
    public void GlassCannonSave_MigratesUnlockToPetRock_AndClearsEquippedSlot()
    {
        setup.passiveItem = "Glass Cannon";
        setup.passiveItemSlot3 = Loadout.PlotArmor;
        PlayerPrefs.SetString(ProgressPersistence.PlayerPrefsKey,
            "{\"version\":14,\"progression\":{\"upgrades\":0,\"unlockedItems\":[" +
            "\"Beam\",\"Dog Launcher\",\"Glass Cannon\",\"Plot Armor\"]},\"runs\":[]}");

        Assert.That(ProgressPersistence.Load(setup, history), Is.True);

        Assert.That(setup.IsItemUnlocked(Loadout.PetRock), Is.True);
        Assert.That(setup.UnlockedItems, Does.Not.Contain("Glass Cannon"));
        Assert.That(Loadout.IsKnownItem("Glass Cannon"), Is.False);
        Assert.That(setup.passiveItem, Is.Null);
        Assert.That(setup.passiveItemSlot3, Is.EqualTo(Loadout.PlotArmor));
    }
}
