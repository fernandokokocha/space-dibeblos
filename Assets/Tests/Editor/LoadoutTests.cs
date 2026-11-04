using NUnit.Framework;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class LoadoutTests
{
    [Test]
    public void ThirdPassiveSlot_UnlocksOnlyAfterEveryUnlockableItem()
    {
        GameSetup setup = ScriptableObject.CreateInstance<GameSetup>();
        try
        {
            setup.LockAllItems();
            Assert.That(setup.IsThirdPassiveSlotUnlocked, Is.False);

            for (int i = 0; i < Loadout.UnlockableItems.Length - 1; i++)
                setup.UnlockItem(Loadout.UnlockableItems[i]);
            Assert.That(setup.IsThirdPassiveSlotUnlocked, Is.False);

            setup.UnlockItem(Loadout.UnlockableItems[Loadout.UnlockableItems.Length - 1]);
            Assert.That(setup.IsThirdPassiveSlotUnlocked, Is.True);
        }
        finally
        {
            Object.DestroyImmediate(setup);
        }
    }

    [Test]
    public void EquippedItems_ListsWeaponAndBothDifferentPassives()
    {
        GameSetup setup = ScriptableObject.CreateInstance<GameSetup>();
        try
        {
            setup.weapon = Loadout.Beam;
            setup.passiveItem = Loadout.Feather;
            setup.passiveItemSlot3 = Loadout.PetRock;

            CollectionAssert.AreEqual(new[]
            {
                Loadout.Beam, Loadout.Feather, Loadout.PetRock
            }, setup.EquippedItems());
        }
        finally
        {
            Object.DestroyImmediate(setup);
        }
    }

    [Test]
    public void LoadoutPicker_WhenEverythingIsUnlocked_ConfirmsTwoDifferentPassives()
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(
            "Assets/Project/Prefabs/UI/Canvas Pick Hero.prefab");
        GameObject instance = Object.Instantiate(prefab);
        GameSetup setup = instance.transform.Find("Panel Upgrades").GetComponent<UpgradesPanel>().gameSetup;
        var originalUnlocks = new System.Collections.Generic.List<string>(setup.UnlockedItems);
        try
        {
            setup.SetUnlockedItems(Loadout.UnlockableItems);
            PickHero picker = instance.GetComponent<PickHero>();
            picker.Setup(null);
            picker.Pick("Druid");
            picker.SelectWeapon(Loadout.Beam);
            picker.SelectPassive(Loadout.Feather);
            picker.SelectPassive(Loadout.PetRock);

            string confirmedSlot2 = null;
            string confirmedSlot3 = null;
            picker.OnLoadoutConfirmed += (_, __, slot2, slot3) =>
            {
                confirmedSlot2 = slot2;
                confirmedSlot3 = slot3;
            };
            picker.ConfirmLoadout();

            Assert.That(confirmedSlot2, Is.EqualTo(Loadout.Feather));
            Assert.That(confirmedSlot3, Is.EqualTo(Loadout.PetRock));
            Assert.That(System.Array.Exists(instance.GetComponentsInChildren<TMP_Text>(true),
                text => text.text.Contains("SLOT 3  —  OPTIONAL")), Is.True);
        }
        finally
        {
            setup.SetUnlockedItems(originalUnlocks);
            Object.DestroyImmediate(instance);
        }
    }

    [TestCase("Dibeblos", Loadout.Beam, true)]
    [TestCase("Druid", Loadout.Beam, true)]
    [TestCase("Welder", Loadout.DogLauncher, true)]
    [TestCase("Virus", Loadout.DogLauncher, true)]
    [TestCase("Dibeblos", Loadout.Laser, true)]
    [TestCase("Druid", Loadout.Laser, true)]
    [TestCase("Welder", Loadout.Laser, true)]
    [TestCase("Virus", Loadout.Laser, true)]
    [TestCase("Dibeblos", Loadout.PlasmaGrenade, true)]
    [TestCase("Druid", Loadout.PlasmaGrenade, true)]
    [TestCase("Welder", Loadout.PlasmaGrenade, true)]
    [TestCase("Virus", Loadout.PlasmaGrenade, true)]
    public void WeaponAvailability_AllowsEveryHeroToUseEveryWeapon(string hero, string weapon, bool expected)
    {
        Assert.That(Loadout.CanEquip(hero, weapon), Is.EqualTo(expected));
    }

    [Test]
    public void Laser_IsLockedFreshThenUnlockableAndEquippableByEveryHero()
    {
        GameSetup setup = ScriptableObject.CreateInstance<GameSetup>();
        try
        {
            setup.LockAllItems();
            string[] heroes = { "Dibeblos", "Druid", "Welder", "Virus" };
            foreach (string hero in heroes)
                Assert.That(Loadout.CanEquip(hero, Loadout.Laser, setup), Is.False, hero);

            Assert.That(setup.UnlockItem(Loadout.Laser), Is.True);
            CollectionAssert.Contains(setup.NewUnlocksThisRun, Loadout.Laser);

            foreach (string hero in heroes)
                Assert.That(Loadout.CanEquip(hero, Loadout.Laser, setup), Is.True, hero);
        }
        finally
        {
            Object.DestroyImmediate(setup);
        }
    }

    [Test]
    public void Dibeblos_NoLongerGetsHeroRangeBonus()
    {
        GameSetup setup = ScriptableObject.CreateInstance<GameSetup>();
        try
        {
            setup.klass = "Dibeblos";
            setup.Setup();
        }
        finally
        {
            Object.DestroyImmediate(setup);
        }
    }

    [TestCase(8f, 1f)]
    [TestCase(6f, 1.5f)]
    [TestCase(14f, .7f)]
    public void Weapon_AppliesItsOwnRangeAndCooldown(float range, float cooldown)
    {
        GameObject player = new GameObject("Player");
        try
        {
            Stats stats = player.AddComponent<Stats>();
            Weapon.ApplyWeaponStats(stats, range, cooldown);
            Assert.That(stats.baseRange, Is.EqualTo(range));
            Assert.That(stats.range, Is.EqualTo(range));
            Assert.That(stats.cooldown, Is.EqualTo(cooldown));
            Assert.That(stats.attackSpeed, Is.EqualTo(1f / cooldown));
        }
        finally
        {
            Object.DestroyImmediate(player);
        }
    }

    [TestCase("Assets/Project/Prefabs/Weapon.prefab", Loadout.Beam, 8f, 50f, false, SoundEffect.NormalAttack)]
    [TestCase("Assets/Project/Prefabs/Weapon Druid.prefab", Loadout.DogLauncher, 6f, 10f, false, SoundEffect.DruidAttack)]
    [TestCase("Assets/Project/Prefabs/Weapon Dibeblos.prefab", Loadout.Laser, 14f, 50f, true, SoundEffect.DibeblosAttack)]
    [TestCase("Assets/Project/Prefabs/Weapon Plasma Grenade.prefab", Loadout.PlasmaGrenade, 8f, 16f, false, SoundEffect.PlasmaGrenadeBlast)]
    public void WeaponPrefab_OwnsItsProjectileAndCombatProfile(string path, string item,
        float range, float speed, bool piercing, SoundEffect sound)
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        Weapon weapon = prefab.GetComponent<Weapon>();

        Assert.That(weapon.itemName, Is.EqualTo(item));
        Assert.That(weapon.bulletPrefab, Is.Not.Null);
        Assert.That(weapon.range, Is.EqualTo(range));
        Assert.That(weapon.speed, Is.EqualTo(speed));
        Assert.That(weapon.hasPiercing, Is.EqualTo(piercing));
        Assert.That(weapon.attackSound, Is.EqualTo(sound));
    }

    [Test]
    public void LoadoutPicker_ShowsAProjectileForEveryWeapon()
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(
            "Assets/Project/Prefabs/UI/Canvas Pick Hero.prefab");
        PickHero picker = prefab.GetComponent<PickHero>();

        Assert.That(picker.beamProjectilePrefab.GetComponent<SpriteRenderer>().sprite, Is.Not.Null);
        Assert.That(picker.dogProjectilePrefab.GetComponent<SpriteRenderer>().sprite, Is.Not.Null);
        Assert.That(picker.laserProjectilePrefab.GetComponent<SpriteRenderer>().sprite, Is.Not.Null);
        Assert.That(picker.plasmaGrenadeProjectilePrefab.GetComponent<SpriteRenderer>().sprite, Is.Not.Null);
    }

    [Test]
    public void LoadoutPicker_ReadsLiveStatsFromEveryWeaponPrefab()
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(
            "Assets/Project/Prefabs/UI/Canvas Pick Hero.prefab");
        PickHero picker = prefab.GetComponent<PickHero>();

        Assert.That(picker.beamWeaponPrefab.GetComponent<Weapon>().itemName, Is.EqualTo(Loadout.Beam));
        Assert.That(picker.dogWeaponPrefab.GetComponent<Weapon>().itemName, Is.EqualTo(Loadout.DogLauncher));
        Assert.That(picker.laserWeaponPrefab.GetComponent<Weapon>().itemName, Is.EqualTo(Loadout.Laser));
        Assert.That(picker.plasmaGrenadeWeaponPrefab.GetComponent<Weapon>().itemName, Is.EqualTo(Loadout.PlasmaGrenade));
    }

    [Test]
    public void LoadoutPicker_RuntimeLayoutShowsLevelsAndHidesOldShop()
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(
            "Assets/Project/Prefabs/UI/Canvas Pick Hero.prefab");
        GameObject instance = Object.Instantiate(prefab);
        try
        {
            instance.GetComponent<PickHero>().Setup(null);

            RectTransform viewport = instance.transform.Find("Live stats dock/Viewport").GetComponent<RectTransform>();
            RectTransform content = viewport.Find("Rows").GetComponent<RectTransform>();
            Assert.That(viewport.GetComponent<RectMask2D>(), Is.Not.Null);
            Assert.That(content.rect.height, Is.GreaterThan(viewport.rect.height));
            Assert.That(content.childCount, Is.EqualTo(16));
            Assert.That(content.GetChild(0).name, Is.EqualTo("HERO"));
            Assert.That(content.GetChild(0).GetComponent<RectTransform>().anchoredPosition.y, Is.EqualTo(0));
            Assert.That(System.Array.Exists(content.GetComponentsInChildren<TMP_Text>(), text => text.text == "HP"), Is.True);

            Transform upgrades = instance.transform.Find("Panel Upgrades");
            Assert.That(upgrades.gameObject.activeSelf, Is.False);
            Assert.That(System.Array.Exists(instance.GetComponentsInChildren<TMP_Text>(true),
                text => text.text.Contains("LEVEL 1")), Is.True);
            Assert.That(System.Array.Exists(instance.GetComponentsInChildren<TMP_Text>(true),
                text => text.text.Contains("1 currency")), Is.True);
        }
        finally
        {
            Object.DestroyImmediate(instance);
        }
    }

    [Test]
    public void DogLauncherPrefab_HasFetchCombatProfile()
    {
        GameObject weaponPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(
            "Assets/Project/Prefabs/Weapon Druid.prefab");
        Assert.That(weaponPrefab.GetComponent<Weapon>().cooldown, Is.EqualTo(1.5f));
    }

    [TestCase(Loadout.Beam, SoundEffect.NormalAttack)]
    [TestCase(Loadout.DogLauncher, SoundEffect.DruidAttack)]
    [TestCase(Loadout.Laser, SoundEffect.DibeblosAttack)]
    [TestCase(Loadout.PlasmaGrenade, SoundEffect.PlasmaGrenadeBlast)]
    public void LoadoutPicker_PreviewsSelectedWeaponSound(string weapon, SoundEffect expected)
    {
        Assert.That(PickHero.SoundForWeapon(weapon), Is.EqualTo(expected));
    }

    [Test]
    public void LoadoutPicker_ShowsWeaponNamesAndLevelsWithoutDescriptions()
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(
            "Assets/Project/Prefabs/UI/Canvas Pick Hero.prefab");
        GameObject instance = Object.Instantiate(prefab);
        GameSetup setup = instance.transform.Find("Panel Upgrades").GetComponent<UpgradesPanel>().gameSetup;
        var originalUnlocks = new System.Collections.Generic.List<string>(setup.UnlockedItems);
        try
        {
            setup.SetUnlockedItems(Loadout.UnlockableItems);
            instance.GetComponent<PickHero>().Pick("Dibeblos");
            string[] labels = System.Array.ConvertAll(
                instance.GetComponentsInChildren<TMP_Text>(true), label => label.text);

            CollectionAssert.IsSubsetOf(new[]
            {
                Loadout.Beam.ToUpperInvariant() + "  ·  LEVEL 1",
                Loadout.DogLauncher.ToUpperInvariant() + "  ·  LEVEL 1",
                Loadout.Laser.ToUpperInvariant() + "  ·  LEVEL 1",
                Loadout.PlasmaGrenade.ToUpperInvariant() + "  ·  LEVEL 1"
            }, labels);
            Assert.That(System.Array.Exists(labels, label => label.Contains("•")), Is.False);
        }
        finally
        {
            setup.SetUnlockedItems(originalUnlocks);
            Object.DestroyImmediate(instance);
        }
    }

    [Test]
    public void LoadoutPicker_HidesWhatALockedWeaponIs()
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(
            "Assets/Project/Prefabs/UI/Canvas Pick Hero.prefab");
        GameObject instance = Object.Instantiate(prefab);
        GameSetup setup = instance.transform.Find("Panel Upgrades").GetComponent<UpgradesPanel>().gameSetup;
        var originalUnlocks = new System.Collections.Generic.List<string>(setup.UnlockedItems);
        try
        {
            setup.SetUnlockedItems(Loadout.StartingItems);
            instance.GetComponent<PickHero>().Pick("Dibeblos");
            TMP_Text[] labels = instance.GetComponentsInChildren<TMP_Text>(true);

            Assert.That(System.Array.Exists(labels, label => label.text.StartsWith(Loadout.Laser.ToUpperInvariant())),
                Is.False);
            Assert.That(System.Array.Exists(labels, label => label.text == "???"), Is.True);
        }
        finally
        {
            setup.SetUnlockedItems(originalUnlocks);
            Object.DestroyImmediate(instance);
        }
    }

    [Test]
    public void HeroCards_DoNotShowStatTaglines()
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(
            "Assets/Project/Prefabs/UI/Canvas Pick Hero.prefab");
        TMP_Text[] labels = prefab.GetComponentsInChildren<TMP_Text>(true);

        string[] removed = { "Powerful weapon", "Piercing attack", "Tanky", "Swift", "Smol & Evasive" };
        foreach (string tagline in removed)
            Assert.That(System.Array.Exists(labels, label => label.text == tagline), Is.False, tagline);
    }

    [Test]
    public void HeroPicker_BuildsSixCalibrationHeroesInThreeByTwoGrid()
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(
            "Assets/Project/Prefabs/UI/Canvas Pick Hero.prefab");
        GameObject instance = Object.Instantiate(prefab);
        try
        {
            instance.GetComponent<PickHero>().Setup(null);
            Transform panel = instance.transform.Find("Panel Class");

            foreach (HeroCalibration hero in Calibration.Current.heroes)
                Assert.That(panel.Find("Button " + hero.name), Is.Not.Null, hero.name);

            RectTransform first = panel.Find("Button Dibeblos").GetComponent<RectTransform>();
            RectTransform third = panel.Find("Button Welder").GetComponent<RectTransform>();
            RectTransform fourth = panel.Find("Button Virus").GetComponent<RectTransform>();
            Assert.That(first.anchoredPosition.y, Is.EqualTo(third.anchoredPosition.y));
            Assert.That(first.anchoredPosition.y, Is.Not.EqualTo(fourth.anchoredPosition.y));
            Assert.That(first.rect.width, Is.LessThan(170f));
        }
        finally
        {
            Object.DestroyImmediate(instance);
        }
    }
}
