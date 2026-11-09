using System.Linq;
using NUnit.Framework;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class LoadoutTests
{
    [Test]
    public void LoadoutPicker_AddsItemsStepOnlyAfterFirstPassiveUnlock()
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(
            "Assets/Project/Prefabs/UI/Canvas Pick Hero.prefab");
        GameObject instance = Object.Instantiate(prefab);
        GameSetup setup = instance.transform.Find("Panel Upgrades").GetComponent<UpgradesPanel>().gameSetup;
        var originalUnlocks = new System.Collections.Generic.List<string>(setup.UnlockedItems);
        try
        {
            setup.LockAllItems();
            PickHero picker = instance.GetComponent<PickHero>();
            picker.Setup(null);

            Transform itemsStep = instance.transform.Find("Items step");
            Assert.That(itemsStep.gameObject.activeSelf, Is.False);
            Assert.That(instance.transform.Find("Loadout footer/Item slots").gameObject.activeSelf, Is.False);
            Transform lockedWeapon = instance.transform.Find("Weapon step/Viewport/Cards/Button Laser");
            Assert.That(lockedWeapon.gameObject.activeSelf, Is.True);
            Assert.That(lockedWeapon.Find("About text/Name").GetComponent<TMP_Text>().text, Is.EqualTo("???"));
            Assert.That(lockedWeapon.Find("Model box/Question").gameObject.activeSelf, Is.True);
            Assert.That(lockedWeapon.Find("Model box/Projectile").gameObject.activeSelf, Is.False);

            Assert.That(setup.UnlockItem(Loadout.Feather), Is.True);
            picker.Pick("Dibeblos");

            Assert.That(itemsStep.gameObject.activeSelf, Is.True);
            Assert.That(instance.transform.Find("Loadout footer/Item slots").gameObject.activeSelf, Is.True);
            Assert.That(itemsStep.Find("Viewport/Cards/Button Feather").gameObject.activeSelf, Is.True);
            Assert.That(itemsStep.Find("Viewport/Cards").childCount, Is.EqualTo(Loadout.PassiveItems.Length));
            Transform lockedItem = itemsStep.Find("Viewport/Cards/Button Pet Rock");
            Assert.That(lockedItem.gameObject.activeSelf, Is.True);
            Assert.That(lockedItem.Find("About text/Name").GetComponent<TMP_Text>().text, Is.EqualTo("???"));
            Assert.That(lockedItem.Find("Model box/Icon").gameObject.activeSelf, Is.False);
            Assert.That(lockedItem.Find("Model box/Question").gameObject.activeSelf, Is.True);
            Assert.That(lockedItem.Find("Lock").GetComponentInChildren<TMP_Text>().text,
                Is.EqualTo("FOUND IN A CHEST"));
        }
        finally
        {
            setup.SetUnlockedItems(originalUnlocks);
            Object.DestroyImmediate(instance);
        }
    }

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
                text => text.text == "ITEM SLOTS  2 / 2"), Is.True);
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
    public void LoadoutPicker_HasNoHeaderOrStatsViewAndHidesOldShop()
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(
            "Assets/Project/Prefabs/UI/Canvas Pick Hero.prefab");
        GameObject instance = Object.Instantiate(prefab);
        try
        {
            instance.GetComponent<PickHero>().Setup(null);

            CanvasScaler scaler = instance.GetComponent<CanvasScaler>();
            Assert.That(scaler.referenceResolution, Is.EqualTo(new Vector2(1920f, 1080f)));

            Assert.That(instance.transform.Find("Shared stats view"), Is.Null);
            Assert.That(instance.transform.Find("Loadout header"), Is.Null);

            Transform upgrades = instance.transform.Find("Panel Upgrades");
            Assert.That(upgrades.gameObject.activeSelf, Is.False);
            Assert.That(System.Array.Exists(instance.GetComponentsInChildren<TMP_Text>(true),
                text => text.text == "VIEW STATS"), Is.False);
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
    public void LoadoutPicker_UsesMenuClickWhenHeroIsPicked()
    {
        Assert.That(PickHero.SoundForHeroPick(), Is.EqualTo(SoundEffect.MenuClick));
    }

    [Test]
    public void LoadoutPicker_SeparatesWeaponNameEffectLevelAndUpgradeButton()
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
                Loadout.Beam.ToUpperInvariant(),
                Loadout.DogLauncher.ToUpperInvariant(),
                Loadout.Laser.ToUpperInvariant(),
                Loadout.PlasmaGrenade.ToUpperInvariant()
            }, labels);
            Transform laser = instance.transform.Find("Weapon step/Viewport/Cards/Button Laser");
            Assert.That(laser.Find("About text/Name").GetComponent<TMP_Text>().text, Is.EqualTo("LASER"));
            Assert.That(laser.Find("About text/Effect").GetComponent<TMP_Text>().text, Does.Contain("Pierces"));
            Assert.That(laser.Find("Level strip/NOW").GetComponentInChildren<TMP_Text>().text,
                Does.StartWith("Lvl 1/5 ·"));
            Assert.That(laser.Find("Level strip/Level up Laser").GetComponentInChildren<TMP_Text>().text,
                Is.EqualTo("+ 1"));
            Assert.That(laser.Find("Level strip/Level up Laser/Currency icon"), Is.Not.Null);
            Assert.That(laser.Find("Level strip/NEXT/Upgrade effect").GetComponent<TMP_Text>().text,
                Does.StartWith("Next: 2 ·"));

            Transform beam = instance.transform.Find("Weapon step/Viewport/Cards/Button Beam");
            Assert.That(beam.Find("Level strip/NOW").GetComponentInChildren<TMP_Text>().text,
                Is.EqualTo("Lvl 1/5 · no bonus yet"));
        }
        finally
        {
            setup.SetUnlockedItems(originalUnlocks);
            Object.DestroyImmediate(instance);
        }
    }

    [Test]
    public void LoadoutPicker_ShowsLockedWeaponCardWithoutRevealingWhatItIs()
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
            Transform laser = instance.transform.Find("Weapon step/Viewport/Cards/Button Laser");

            Assert.That(System.Array.Exists(labels, label => label.text.StartsWith(Loadout.Laser.ToUpperInvariant())),
                Is.False);
            Assert.That(System.Array.Exists(labels, label => label.text == "???"), Is.True);
            Assert.That(laser.gameObject.activeSelf, Is.True);
            Assert.That(laser.Find("About text/Effect").GetComponent<TMP_Text>().text, Is.Empty);
            Assert.That(laser.Find("Model box/Projectile").gameObject.activeSelf, Is.False);
            Assert.That(laser.Find("Model box/Question").gameObject.activeSelf, Is.True);
            Assert.That(laser.Find("Lock").GetComponentInChildren<TMP_Text>().text,
                Is.EqualTo("FOUND IN A CHEST"));
            Assert.That(laser.Find("Level strip").gameObject.activeSelf, Is.False);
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
    public void HeroPicker_BuildsSixCalibrationHeroesInReadableScrollableColumn()
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(
            "Assets/Project/Prefabs/UI/Canvas Pick Hero.prefab");
        GameObject instance = Object.Instantiate(prefab);
        try
        {
            instance.GetComponent<PickHero>().Setup(null);
            Transform panel = instance.transform.Find("Panel Class");
            Transform cards = panel.Find("Viewport/Cards");

            foreach (HeroCalibration hero in Calibration.Current.heroes)
                Assert.That(cards.Find("Button " + hero.name), Is.Not.Null, hero.name);

            RectTransform first = cards.Find("Button Dibeblos").GetComponent<RectTransform>();
            RectTransform second = cards.Find("Button Druid").GetComponent<RectTransform>();
            Assert.That(first.anchoredPosition.y, Is.GreaterThan(second.anchoredPosition.y));
            Assert.That(first.rect.width, Is.GreaterThan(200f));
            ScrollRect scroll = panel.GetComponent<ScrollRect>();
            Assert.That(scroll.verticalScrollbar, Is.Not.Null);
            Assert.That(scroll.verticalScrollbarVisibility,
                Is.EqualTo(ScrollRect.ScrollbarVisibility.Permanent));

            Transform druid = cards.Find("Button Druid");
            Assert.That(druid.Find("About text/Effect").GetComponent<TMP_Text>().text, Does.Contain("sheep"));
            Transform schools = druid.Find("About text/Schools");
            Assert.That(schools.Find("Home school chip/Home school").GetComponent<TMP_Text>().text,
                Is.EqualTo("CONTROL"));
            Assert.That(schools.Find("Banned school chip/Banned school").GetComponent<TMP_Text>().text,
                Is.EqualTo("FIREPOWER"));
            Assert.That(druid.Find("About text/Title/Joke").GetComponent<TMP_Text>().text,
                Is.EqualTo("Hates violence."));
            Assert.That(schools.Find("Joke"), Is.Null);
            Assert.That(schools.Find("HOME").GetComponent<TMP_Text>().text, Is.EqualTo("HOME"));
            Assert.That(schools.Find("BANNED").GetComponent<TMP_Text>().text, Is.EqualTo("BANNED"));
            Assert.That(schools.Find("HOME").GetComponent<TMP_Text>().fontSize, Is.EqualTo(14f));
            Assert.That(schools.Find("Home school chip/Home school").GetComponent<TMP_Text>().fontSize,
                Is.EqualTo(14f));
            foreach (string path in new[]
            {
                "HOME", "Home school chip/Home school", "BANNED", "Banned school chip/Banned school"
            })
            {
                TMP_Text text = schools.Find(path).GetComponent<TMP_Text>();
                Assert.That(text.enableWordWrapping, Is.False, path);
                Assert.That(text.rectTransform.rect.width, Is.GreaterThanOrEqualTo(text.preferredWidth), path);
            }
            Assert.That(System.Array.Exists(schools.GetComponentsInChildren<TMP_Text>(true),
                text => text.text.Contains("+50%")), Is.False);
            Assert.That(druid.Find("Level strip/NEXT").GetComponentInChildren<TMP_Text>().text,
                Does.Contain("sheep"));
        }
        finally
        {
            Object.DestroyImmediate(instance);
        }
    }

    [Test]
    public void HeroAndWeaponColumns_AreEqualAndTheirLongListsCanScroll()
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
            Canvas.ForceUpdateCanvases();

            RectTransform heroes = instance.transform.Find("Panel Class").GetComponent<RectTransform>();
            RectTransform weapons = instance.transform.Find("Weapon step").GetComponent<RectTransform>();
            Assert.That(heroes.rect.size, Is.EqualTo(weapons.rect.size));

            foreach (RectTransform column in new[] { heroes, weapons })
            {
                ScrollRect scroll = column.GetComponent<ScrollRect>();
                Assert.That(scroll.vertical, Is.True);
                Assert.That(scroll.content.rect.height, Is.GreaterThan(scroll.viewport.rect.height));
                Assert.That(scroll.verticalScrollbar, Is.Not.Null);
                Assert.That(scroll.verticalScrollbar.gameObject.activeSelf, Is.True);
                Assert.That(scroll.content.GetComponentInChildren<UnityEngine.EventSystems.EventTrigger>(),
                    Is.Null, "card event triggers must not swallow drag gestures");
            }

            RectTransform heroPreview = heroes.Find("Viewport/Cards/Button Dibeblos/Model box")
                .GetComponent<RectTransform>();
            RectTransform weaponPreview = weapons.Find("Viewport/Cards/Button Beam/Model box")
                .GetComponent<RectTransform>();
            Assert.That(heroPreview.anchoredPosition.x, Is.EqualTo(weaponPreview.anchoredPosition.x));
            Assert.That(heroPreview.anchoredPosition.y, Is.EqualTo(weaponPreview.anchoredPosition.y));
            Assert.That(heroPreview.rect.size, Is.EqualTo(weaponPreview.rect.size));
            RectTransform heroArtwork = heroPreview.Find("Pic").GetComponent<RectTransform>();
            Assert.That(heroArtwork.GetComponent<RawImage>().texture.filterMode, Is.EqualTo(FilterMode.Point));
            RectTransform druidArtwork = heroes.Find("Viewport/Cards/Button Druid/Model box/Pic")
                .GetComponent<RectTransform>();
            RectTransform virusArtwork = heroes.Find("Viewport/Cards/Button Virus/Model box/Pic")
                .GetComponent<RectTransform>();
            float druidHeight = druidArtwork.rect.height * druidArtwork.localScale.y;
            float virusHeight = virusArtwork.rect.height * virusArtwork.localScale.y;
            Assert.That(virusHeight, Is.LessThan(druidHeight * .7f));
            Assert.That(heroArtwork.rect.height * heroArtwork.localScale.y,
                Is.GreaterThan(heroPreview.rect.height), "Dibeblos margins should be clipped by the model box");
            Assert.That(heroPreview.GetComponent<RectMask2D>(), Is.Not.Null);

            Transform pickedHero = heroes.Find("Viewport/Cards/Button Druid");
            Transform pickedWeapon = weapons.Find("Viewport/Cards/Button Beam");
            Assert.That(pickedHero.GetComponent<Outline>().effectDistance,
                Is.EqualTo(new Vector2(8f, -8f)));
            Assert.That(pickedWeapon.GetComponent<Outline>().effectDistance,
                Is.EqualTo(new Vector2(8f, -8f)));
            Assert.That(heroes.Find("Viewport/Cards/Button Dibeblos").GetComponent<Outline>().effectDistance,
                Is.EqualTo(new Vector2(3f, -3f)));
            Assert.That(pickedHero.Find("About text/Title/Name").GetComponent<TMP_Text>().fontSize,
                Is.EqualTo(24f));
            Assert.That(pickedHero.Find("About text/Title/Name").GetComponent<TMP_Text>().enableAutoSizing,
                Is.False);
            Assert.That(pickedHero.Find("About text/Effect").GetComponent<TMP_Text>().fontSize, Is.EqualTo(20f));
            Assert.That(pickedHero.Find("About text/Effect").GetComponent<TMP_Text>().enableAutoSizing, Is.False);

            Assert.That(System.Array.Exists(instance.GetComponentsInChildren<TMP_Text>(true),
                text => text.text == "PICK YOUR LOADOUT"), Is.False);
            Assert.That(System.Array.Exists(instance.GetComponentsInChildren<TMP_Text>(true),
                text => text.text == "SELECTED"), Is.False);
        }
        finally
        {
            setup.SetUnlockedItems(originalUnlocks);
            Object.DestroyImmediate(instance);
        }
    }

    [Test]
    public void LoadoutPicker_AllCardKindsIncludingLockedCardsHaveTheSameHeight()
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(
            "Assets/Project/Prefabs/UI/Canvas Pick Hero.prefab");
        GameObject instance = Object.Instantiate(prefab);
        GameSetup setup = instance.transform.Find("Panel Upgrades").GetComponent<UpgradesPanel>().gameSetup;
        var originalUnlocks = new System.Collections.Generic.List<string>(setup.UnlockedItems);
        try
        {
            setup.LockAllItems();
            setup.UnlockItem(Loadout.Feather);
            instance.GetComponent<PickHero>().Setup(null);

            float expected = instance.transform.Find("Panel Class/Viewport/Cards/Button Dibeblos")
                .GetComponent<RectTransform>().rect.height;
            Assert.That(expected, Is.GreaterThanOrEqualTo(198f));
            string[] paths =
            {
                "Panel Class/Viewport/Cards/Button Developer",
                "Weapon step/Viewport/Cards/Button Beam",
                "Weapon step/Viewport/Cards/Button Laser",
                "Items step/Viewport/Cards/Button Feather",
                "Items step/Viewport/Cards/Button Pet Rock"
            };
            foreach (string path in paths)
                Assert.That(instance.transform.Find(path).GetComponent<RectTransform>().rect.height,
                    Is.EqualTo(expected), path);
        }
        finally
        {
            setup.SetUnlockedItems(originalUnlocks);
            Object.DestroyImmediate(instance);
        }
    }

    [Test]
    public void LoadoutPicker_PutsCurrencyAndConditionalItemSlotsInTheFooter()
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(
            "Assets/Project/Prefabs/UI/Canvas Pick Hero.prefab");
        GameObject instance = Object.Instantiate(prefab);
        GameSetup setup = instance.transform.Find("Panel Upgrades").GetComponent<UpgradesPanel>().gameSetup;
        var originalUnlocks = new System.Collections.Generic.List<string>(setup.UnlockedItems);
        try
        {
            instance.GetComponent<PickHero>().Setup(null);
            Transform footer = instance.transform.Find("Loadout footer");
            Assert.That(footer.Find("Currency"), Is.Not.Null);
            Assert.That(footer.Find("Item slots").gameObject.activeSelf,
                Is.EqualTo(PickHero.HasUnlockedItemsStep(
                    instance.transform.Find("Panel Upgrades").GetComponent<UpgradesPanel>().gameSetup)));
            Assert.That(footer.Find("START RUN").GetComponent<Outline>(), Is.Not.Null);
            Assert.That(footer.GetComponent<RectTransform>().rect.size,
                Is.EqualTo(new Vector2(1828f, 84f)));
            Assert.That(footer.Find("Picked chips/Picked Druid"), Is.Not.Null);
            Assert.That(footer.Find("Picked chips/Picked Beam"), Is.Not.Null);

            PickHero picker = instance.GetComponent<PickHero>();
            setup.UnlockItem(Loadout.DogLauncher);
            picker.SelectWeapon(Loadout.DogLauncher);
            TMP_Text dog = footer.Find("Picked chips/Picked Dog Launcher").GetComponentInChildren<TMP_Text>();
            Assert.That(dog.enableWordWrapping, Is.False);
            Assert.That(dog.rectTransform.rect.width, Is.GreaterThanOrEqualTo(dog.preferredWidth));

            RectTransform beam = instance.transform.Find(
                "Weapon step/Viewport/Cards/Button Beam/Model box/Projectile").GetComponent<RectTransform>();
            Assert.That(beam.rect.width, Is.EqualTo(beam.rect.height));
            Assert.That(beam.rect.size, Is.EqualTo(new Vector2(64f, 64f)));
            Assert.That(beam.GetComponent<Outline>(), Is.Not.Null);
        }
        finally
        {
            setup.SetUnlockedItems(originalUnlocks);
            Object.DestroyImmediate(instance);
        }
    }

    [Test]
    public void LoadoutPicker_NeverOverflowsOrTruncatesCardAndFooterText()
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(
            "Assets/Project/Prefabs/UI/Canvas Pick Hero.prefab");
        GameObject instance = Object.Instantiate(prefab);
        UpgradesPanel upgrades = instance.transform.Find("Panel Upgrades").GetComponent<UpgradesPanel>();
        GameSetup setup = Object.Instantiate(upgrades.gameSetup);
        upgrades.gameSetup = setup;
        try
        {
            setup.UnlockEverything();
            PickHero picker = instance.GetComponent<PickHero>();
            picker.Setup(null);
            picker.SelectWeapon(Loadout.DogLauncher);
            picker.SelectPassive(Loadout.VampireFangs);
            picker.SelectPassive(Loadout.MagicMirror);
            Canvas.ForceUpdateCanvases();
            AssertWizardTextFits(instance.transform, "unlocked");
            AssertCardStackLayout(instance.transform);

            setup.LockEverything();
            picker.Pick("Dibeblos");
            Canvas.ForceUpdateCanvases();
            AssertWizardTextFits(instance.transform, "locked");
        }
        finally
        {
            Object.DestroyImmediate(setup);
            Object.DestroyImmediate(instance);
        }
    }

    private static void AssertWizardTextFits(Transform wizard, string state)
    {
        string[] roots =
        {
            "Panel Class/Viewport/Cards", "Weapon step/Viewport/Cards",
            "Items step/Viewport/Cards", "Loadout footer"
        };
        foreach (string rootPath in roots)
        {
            Transform root = wizard.Find(rootPath);
            Assert.That(root, Is.Not.Null, rootPath);
            foreach (TMP_Text text in root.GetComponentsInChildren<TMP_Text>(true))
            {
                if (string.IsNullOrWhiteSpace(text.text)) continue;
                text.ForceMeshUpdate(true, true);
                string context = $"{state}: {rootPath}/{text.transform.name} = {text.text}; " +
                    $"rect {text.rectTransform.rect.size}, preferred {text.preferredWidth}x{text.preferredHeight}";
                Assert.That(text.enableAutoSizing, Is.False, context);
                Assert.That(text.overflowMode, Is.EqualTo(TextOverflowModes.Overflow), context);
                Assert.That(text.isTextOverflowing, Is.False, context);
                Assert.That(text.isTextTruncated, Is.False, context);
            }
        }
    }

    private static void AssertCardStackLayout(Transform wizard)
    {
        string[] roots =
        {
            "Panel Class/Viewport/Cards", "Weapon step/Viewport/Cards", "Items step/Viewport/Cards"
        };
        float? cardHeight = null;
        float tallestContent = 0f;
        foreach (string rootPath in roots)
        {
            Transform cards = wizard.Find(rootPath);
            ScrollRect column = cards.GetComponentInParent<ScrollRect>();
            foreach (RectTransform card in cards)
            {
                if (!card.gameObject.activeSelf) continue;
                if (!cardHeight.HasValue) cardHeight = card.rect.height;
                Assert.That(card.rect.height, Is.EqualTo(cardHeight.Value).Within(.1f), card.name);
                Assert.That(card.rect.width,
                    Is.EqualTo(column.GetComponent<RectTransform>().rect.width - 70f).Within(.1f), card.name);
                Assert.That(card.rect.width, Is.GreaterThan(500f), card.name);

                RectTransform stack = card.Find("About text") as RectTransform;
                RectTransform model = card.Find("Model box") as RectTransform;
                LayoutRebuilder.ForceRebuildLayoutImmediate(stack);
                Vector3[] stackCorners = new Vector3[4];
                Vector3[] modelCorners = new Vector3[4];
                stack.GetWorldCorners(stackCorners);
                model.GetWorldCorners(modelCorners);
                float stackTop = card.InverseTransformPoint(stackCorners[1]).y;
                float modelTop = card.InverseTransformPoint(modelCorners[1]).y;
                Assert.That(stackTop, Is.EqualTo(modelTop).Within(.1f), card.name);
                tallestContent = Mathf.Max(tallestContent,
                    Mathf.Max(stack.rect.height, model.rect.height));

                TMP_Text description = stack.Find("Effect")?.GetComponent<TMP_Text>();
                if (description && description.gameObject.activeSelf &&
                    !string.IsNullOrWhiteSpace(description.text))
                {
                    Assert.That(description.GetComponent<LayoutElement>(), Is.Null, card.name);
                    description.ForceMeshUpdate();
                    float renderedLinesHeight = 0f;
                    for (int line = 0; line < description.textInfo.lineCount; line++)
                        renderedLinesHeight += description.textInfo.lineInfo[line].lineHeight;
                    Assert.That(description.rectTransform.rect.height,
                        Is.EqualTo(renderedLinesHeight).Within(1.5f), card.name + "/Effect");
                }

                RectTransform previous = null;
                foreach (RectTransform child in stack)
                {
                    if (!child.gameObject.activeSelf) continue;
                    if (previous)
                    {
                        Vector3[] previousCorners = new Vector3[4];
                        Vector3[] childCorners = new Vector3[4];
                        previous.GetWorldCorners(previousCorners);
                        child.GetWorldCorners(childCorners);
                        float previousBottom = stack.InverseTransformPoint(previousCorners[0]).y;
                        float childTop = stack.InverseTransformPoint(childCorners[1]).y;
                        Assert.That(previousBottom - childTop,
                            Is.EqualTo(4f).Within(.2f), card.name + "/" + child.name);
                    }
                    previous = child;
                }

            }
        }
        Assert.That(cardHeight.Value,
            Is.EqualTo(Mathf.Ceil(12f + tallestContent + 10f + 76f)).Within(.1f));

        foreach (string rootPath in roots)
        {
            foreach (RectTransform card in wizard.Find(rootPath))
            {
                if (!card.gameObject.activeSelf) continue;
                RectTransform stack = card.Find("About text") as RectTransform;
                RectTransform model = card.Find("Model box") as RectTransform;
                RectTransform level = card.Find("Level strip") as RectTransform;
                float contentHeight = Mathf.Max(stack.rect.height, model.rect.height);
                Vector3[] stackCorners = new Vector3[4];
                Vector3[] modelCorners = new Vector3[4];
                Vector3[] levelCorners = new Vector3[4];
                stack.GetWorldCorners(stackCorners);
                model.GetWorldCorners(modelCorners);
                level.GetWorldCorners(levelCorners);
                float contentBottom = Mathf.Min(
                    card.InverseTransformPoint(stackCorners[0]).y,
                    card.InverseTransformPoint(modelCorners[0]).y);
                float levelTop = card.InverseTransformPoint(levelCorners[1]).y;
                float requiredSharedHeightSlack = tallestContent - contentHeight;
                Assert.That(contentBottom - levelTop,
                    Is.EqualTo(10f + requiredSharedHeightSlack).Within(1.1f), card.name);
            }
        }
    }

    [Test]
    public void LoadoutPicker_MaxLevelShowsNowAndMaxWithoutNext()
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(
            "Assets/Project/Prefabs/UI/Canvas Pick Hero.prefab");
        GameObject instance = Object.Instantiate(prefab);
        GameSetup setup = instance.transform.Find("Panel Upgrades").GetComponent<UpgradesPanel>().gameSetup;
        var originalLevels = setup.SavedLevels();
        try
        {
            setup.SetLevels(new[]
            {
                new ThingLevel { kind = HeroLevels.Kind, name = "Dibeblos", level = 5 }
            });
            instance.GetComponent<PickHero>().Setup(null);
            Transform strip = instance.transform.Find(
                "Panel Class/Viewport/Cards/Button Dibeblos/Level strip");

            Assert.That(strip.gameObject.activeSelf, Is.True);
            Assert.That(strip.Find("NOW").GetComponentInChildren<TMP_Text>().text,
                Does.StartWith("Lvl 5/5 ·"));
            Assert.That(strip.Find("NEXT").gameObject.activeSelf, Is.True);
            Assert.That(strip.Find("NEXT").GetComponentInChildren<TMP_Text>().text,
                Is.EqualTo("Fully upgraded"));
            Assert.That(strip.Find("NOW").GetComponent<Image>().color,
                Is.EqualTo((Color)new Color32(251, 231, 239, 255)));
            Assert.That(strip.Find("NEXT").GetComponent<Image>().color,
                Is.EqualTo((Color)new Color32(239, 191, 209, 255)));
            Assert.That(strip.Find("Level up Dibeblos").GetComponentInChildren<TMP_Text>().text,
                Is.EqualTo("MAX"));
        }
        finally
        {
            setup.SetLevels(originalLevels);
            Object.DestroyImmediate(instance);
        }
    }


    [Test]
    public void LoadoutPicker_LongestHeroLevelDescriptionsFitTheirButtons()
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(
            "Assets/Project/Prefabs/UI/Canvas Pick Hero.prefab");
        GameObject instance = Object.Instantiate(prefab);
        GameSetup setup = instance.transform.Find("Panel Upgrades").GetComponent<UpgradesPanel>().gameSetup;
        var originalLevels = setup.SavedLevels();
        try
        {
            setup.UnlockEverything();
            setup.SetLevels(Calibration.Current.heroes.Select(hero =>
                new ThingLevel { kind = HeroLevels.Kind, name = hero.name, level = 4 }));
            instance.GetComponent<PickHero>().Setup(null);
            Canvas.ForceUpdateCanvases();

            Transform cards = instance.transform.Find("Panel Class/Viewport/Cards");
            int descriptionsChecked = 0;
            foreach (TMP_Text text in cards.GetComponentsInChildren<TMP_Text>(true))
            {
                if (!text.text.StartsWith("Next: 5 ·")) continue;
                descriptionsChecked++;
                text.ForceMeshUpdate(true, true);
                Assert.That(text.enableAutoSizing, Is.False, text.text);
                Assert.That(text.overflowMode, Is.EqualTo(TextOverflowModes.Overflow), text.text);
                Assert.That(text.isTextOverflowing, Is.False, text.text);
                Assert.That(text.isTextTruncated, Is.False, text.text);
            }
            Assert.That(descriptionsChecked, Is.EqualTo(Calibration.Current.heroes.Length));
        }
        finally
        {
            setup.SetLevels(originalLevels);
            Object.DestroyImmediate(instance);
        }
    }
}
