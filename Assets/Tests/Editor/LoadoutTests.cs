using NUnit.Framework;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class LoadoutTests
{
    [TestCase("Dibeblos", Loadout.Beam, true)]
    [TestCase("Druid", Loadout.Beam, true)]
    [TestCase("Welder", Loadout.DogLauncher, true)]
    [TestCase("Virus", Loadout.DogLauncher, true)]
    [TestCase("Dibeblos", Loadout.Laser, true)]
    [TestCase("Druid", Loadout.Laser, false)]
    [TestCase("Welder", Loadout.Laser, false)]
    [TestCase("Virus", Loadout.Laser, false)]
    [TestCase("Dibeblos", Loadout.PlasmaGrenade, true)]
    [TestCase("Druid", Loadout.PlasmaGrenade, true)]
    [TestCase("Welder", Loadout.PlasmaGrenade, true)]
    [TestCase("Virus", Loadout.PlasmaGrenade, true)]
    public void WeaponAvailability_MatchesHeroRestriction(string hero, string weapon, bool expected)
    {
        Assert.That(Loadout.CanEquip(hero, weapon), Is.EqualTo(expected));
    }

    [Test]
    public void ProgressionAvailability_RequiresUnlockAndStillHonorsDibeblosLaserRestriction()
    {
        GameSetup setup = ScriptableObject.CreateInstance<GameSetup>();
        try
        {
            setup.LockAllItems();
            Assert.That(Loadout.CanEquip("Druid", Loadout.Beam, setup), Is.True);
            Assert.That(Loadout.CanEquip("Druid", Loadout.PlasmaGrenade, setup), Is.False);
            Assert.That(Loadout.CanEquip("Druid", Loadout.Laser, setup), Is.False);
            Assert.That(Loadout.CanEquip("Dibeblos", Loadout.Laser, setup), Is.True);
            setup.UnlockItem(Loadout.PlasmaGrenade);
            Assert.That(Loadout.CanEquip("Druid", Loadout.PlasmaGrenade, setup), Is.True);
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
            Assert.That(setup.bonusRange, Is.Zero);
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
    public void LoadoutPicker_RuntimeLayoutShowsDockAndContainsUpgradeRows()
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
            Assert.That(content.childCount, Is.EqualTo(20));
            Assert.That(content.GetChild(0).name, Is.EqualTo("HERO"));
            Assert.That(content.GetChild(0).GetComponent<RectTransform>().anchoredPosition.y, Is.EqualTo(0));
            Assert.That(System.Array.Exists(content.GetComponentsInChildren<TMP_Text>(), text => text.text == "HP"), Is.True);

            Transform upgrades = instance.transform.Find("Panel Upgrades");
            Assert.That(upgrades.GetComponent<Image>().color, Is.EqualTo(Color.magenta));
            foreach (Transform child in upgrades)
            {
                if (!child.name.StartsWith("Row ")) continue;
                RectTransform row = child.GetComponent<RectTransform>();
                TMP_Text label = child.GetComponentInChildren<TMP_Text>(true);
                Assert.That(label.rectTransform.rect.width, Is.LessThan(row.rect.width), child.name);
                foreach (Button button in child.GetComponentsInChildren<Button>(true))
                    Assert.That(Mathf.Abs(button.GetComponent<RectTransform>().anchoredPosition.x),
                        Is.LessThan(row.rect.width / 2), child.name);
            }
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
    public void LoadoutPicker_ShowsWeaponNamesWithoutDescriptions()
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(
            "Assets/Project/Prefabs/UI/Canvas Pick Hero.prefab");
        GameObject instance = Object.Instantiate(prefab);
        try
        {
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
            Assert.That(System.Array.Exists(labels, label => label.Contains("•")), Is.False);
        }
        finally
        {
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
}
