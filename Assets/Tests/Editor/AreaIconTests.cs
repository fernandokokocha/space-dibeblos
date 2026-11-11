using System;
using System.IO;
using System.Linq;
using NUnit.Framework;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class AreaIconTests
{
    [Test]
    public void EveryAreaEffectHasExactlyOneUiMapping()
    {
        AreaEffect[] runtimeEffects = (AreaEffect[])Enum.GetValues(typeof(AreaEffect));
        CollectionAssert.AreEquivalent(runtimeEffects,
            AreaScaling.Effects.Select(value => value.Effect));
        Assert.That(AreaScaling.Effects.Select(value => value.Effect).Distinct().Count(),
            Is.EqualTo(runtimeEffects.Length));

        CollectionAssert.AreEquivalent(new[]
        {
            typeof(ShockwavePerk), typeof(SlowAuraPerk), typeof(CritKillPopPerk),
            typeof(GemPopPerk)
        }, AreaScaling.Effects.Where(value => value.Surface == AreaUiSurface.Perk)
            .Select(value => value.PerkType));
        CollectionAssert.AreEquivalent(new[] { "Druid", "Welder" },
            AreaScaling.Effects.Where(value => value.Surface == AreaUiSurface.Hero)
                .Select(value => value.Name));
        CollectionAssert.AreEquivalent(new[]
        {
            Loadout.PlasmaGrenade, Loadout.DogLauncher, Loadout.PetRock
        }, AreaScaling.Effects.Where(value => value.Surface == AreaUiSurface.Loadout)
            .Select(value => value.Name));
    }

    [Test]
    public void AreaIconIsRegenerableAndImportedAsASprite()
    {
        Assert.That(File.Exists("Assets/Project/Resources/UI/generate_area_icon.rb"), Is.True);
        Assert.That(Resources.Load<Sprite>("UI/area"), Is.Not.Null);
    }

    [Test]
    public void PerkCardsShowAreaIconOnlyForAreaScaledEffects_AndLongestTextFits()
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(
            "Assets/Project/Prefabs/UI/Canvas LevelUp.prefab");
        GameObject instance = UnityEngine.Object.Instantiate(prefab);
        GameObject player = new GameObject("Stats");
        try
        {
            Stats stats = player.AddComponent<Stats>();
            PerkButton button = instance.transform.Find("Choice 1").GetComponent<PerkButton>();
            IPerk[] scaled =
            {
                new ShockwavePerk(1f), new SlowAuraPerk(1f, stats),
                new CritKillPopPerk(1f, stats), new GemPopPerk(1f, stats)
            };
            foreach (IPerk perk in scaled)
            {
                button.Decorate(perk, stats, _ => { });
                AssertIcon(button.transform.Find("Desc"), true, perk.GetType().Name);
                AssertTextFits(button.transform.Find("Desc").GetComponent<TMP_Text>());
            }

            button.Decorate(new DamagePerk(1f), stats, _ => { });
            AssertIcon(button.transform.Find("Desc"), false, "Damage");
            button.Decorate(new DodgePerk(1f, stats), stats, _ => { });
            AssertIcon(button.transform.Find("Desc"), false, "Dodge");
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(player);
            UnityEngine.Object.DestroyImmediate(instance);
        }
    }

    [Test]
    public void PickerShowsIconsOnExactlyTheAreaScaledHeroesWeaponsAndItems_AndTextFits()
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(
            "Assets/Project/Prefabs/UI/Canvas Pick Hero.prefab");
        GameObject instance = UnityEngine.Object.Instantiate(prefab);
        UpgradesPanel upgrades = instance.transform.Find("Panel Upgrades").GetComponent<UpgradesPanel>();
        GameSetup setup = UnityEngine.Object.Instantiate(upgrades.gameSetup);
        upgrades.gameSetup = setup;
        try
        {
            setup.UnlockEverything();
            instance.GetComponent<PickHero>().Setup(null);
            Canvas.ForceUpdateCanvases();

            AssertPickerGroup(instance.transform, "Panel Class/Viewport/Cards", new[]
            {
                "Druid", "Welder"
            });
            AssertPickerGroup(instance.transform, "Weapon step/Viewport/Cards", new[]
            {
                Loadout.DogLauncher, Loadout.PlasmaGrenade
            });
            AssertPickerGroup(instance.transform, "Items step/Viewport/Cards", new[]
            {
                Loadout.PetRock
            });
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(setup);
            UnityEngine.Object.DestroyImmediate(instance);
        }
    }

    [Test]
    public void TabStatsRowsCarryTheSameAreaMappingsIntoVisibleIcons()
    {
        GameSetup setup = ScriptableObject.CreateInstance<GameSetup>();
        GameObject player = new GameObject("Player");
        GameObject canvasObject = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas));
        try
        {
            canvasObject.GetComponent<RectTransform>().sizeDelta = new Vector2(1920f, 1080f);
            setup.klass = "Druid";
            setup.weapon = Loadout.DogLauncher;
            setup.passiveItem = Loadout.PetRock;
            Stats stats = player.AddComponent<Stats>();
            stats.Setup(setup);
            StatsViewData data = StatsViewData.ForRun(stats, 99, null, setup);

            Assert.That(Row(data, "Hero · Druid").ShowsAreaIcon, Is.True);
            Assert.That(Row(data, "Weapon · Dog Launcher").ShowsAreaIcon, Is.True);
            Assert.That(Row(data, "Item · Pet Rock").ShowsAreaIcon, Is.True);
            Assert.That(Row(data, "Damage").ShowsAreaIcon, Is.False);

            StatsView view = StatsView.Create(canvasObject.transform);
            view.Render(data);
            AreaIconText[] icons = view.GetComponentsInChildren<AreaIconText>(true);
            Assert.That(icons.Count(icon => icon.transform.Find("Area icon").gameObject.activeSelf),
                Is.EqualTo(3));
            foreach (TMP_Text text in view.GetComponentsInChildren<TMP_Text>(true))
                if (!string.IsNullOrWhiteSpace(text.text)) AssertTextFits(text);
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(canvasObject);
            UnityEngine.Object.DestroyImmediate(player);
            UnityEngine.Object.DestroyImmediate(setup);
        }
    }

    private static StatsViewRow Row(StatsViewData data, string label) => data.Sections
        .SelectMany(section => section.Rows).Single(row => row.Label == label);

    private static void AssertPickerGroup(Transform picker, string rootPath, string[] expected)
    {
        Transform cards = picker.Find(rootPath);
        foreach (Transform card in cards)
        {
            TMP_Text effect = card.Find("About text/Effect")?.GetComponent<TMP_Text>();
            if (!effect || !effect.gameObject.activeSelf || string.IsNullOrWhiteSpace(effect.text)) continue;
            string name = card.name.Substring("Button ".Length);
            AssertIcon(effect.transform, expected.Contains(name), name);
            AssertTextFits(effect);
        }
    }

    private static void AssertIcon(Transform text, bool expected, string context)
    {
        Transform icon = text.Find("Area icon");
        Assert.That(icon, Is.Not.Null, context);
        Assert.That(icon.gameObject.activeSelf, Is.EqualTo(expected), context);
        if (expected) Assert.That(icon.GetComponent<Image>().sprite, Is.Not.Null, context);
    }

    private static void AssertTextFits(TMP_Text text)
    {
        text.ForceMeshUpdate(true, true);
        Assert.That(text.enableAutoSizing, Is.False, text.text);
        Assert.That(text.isTextOverflowing, Is.False, text.text);
        Assert.That(text.isTextTruncated, Is.False, text.text);
    }
}
