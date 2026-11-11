using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CatalogTests
{
    private readonly List<UnityEngine.Object> objects = new List<UnityEngine.Object>();
    private GameSetup setup;
    private GameHistory history;

    [SetUp]
    public void SetUp()
    {
        PlayerPrefs.DeleteKey(ProgressPersistence.PlayerPrefsKey);
        setup = ScriptableObject.CreateInstance<GameSetup>();
        history = ScriptableObject.CreateInstance<GameHistory>();
        objects.Add(setup);
        objects.Add(history);
    }

    [TearDown]
    public void TearDown()
    {
        PlayerPrefs.DeleteKey(ProgressPersistence.PlayerPrefsKey);
        foreach (UnityEngine.Object value in objects)
            if (value) UnityEngine.Object.DestroyImmediate(value);
        objects.Clear();
    }

    [Test]
    public void BossDropsCurrencyAChestAndACagedHero()
    {
        string boss = Calibration.Current.events.Single(value => value.boss).mob;

        Assert.That(CatalogData.Drops(Calibration.Current.Mob(boss)),
            Is.EqualTo($"{Calibration.Current.currency.bossDrops} currency, chest, caged hero"));
    }

    [Test]
    public void MobsThatDropChestsSaySo()
    {
        foreach (MobCalibration mob in Calibration.Current.mobs)
            Assert.That(CatalogData.Drops(mob).Contains("chest"),
                Is.EqualTo(Calibration.Current.chests.droppedBy.Contains(mob.name) ||
                    Calibration.Current.events.Any(value => value.boss && value.mob == mob.name)), mob.name);
    }

    [Test]
    public void OfferingPerksDiscoversOnlyThePerksInThatOffer()
    {
        var offered = new IPerk[]
        {
            new DamagePerk(1f),
            new HPRegenPerk(1f),
            new FreezeChancePerk(1f, new GameObject("Stats").AddComponent<Stats>())
        };

        Assert.That(CatalogDiscovery.OfferPerks(setup, offered), Is.True);

        CollectionAssert.AreEquivalent(offered.Select(perk => perk.GetType().Name),
            setup.DiscoveredPerks);
        Assert.That(setup.DiscoveredPerks, Does.Not.Contain(typeof(AttackSpeedPerk).Name));
    }

    [Test]
    public void MeetingAMobDiscoversIt()
    {
        Assert.That(CatalogDiscovery.MeetMob(setup, "Leakwalker"), Is.True);
        Assert.That(setup.DiscoveredMobs, Is.EquivalentTo(new[] { "Leakwalker" }));
        Assert.That(CatalogDiscovery.MeetMob(setup, "Leakwalker"), Is.False);
    }

    [Test]
    public void PerkAndMobDiscoveriesSurviveSaveAndLoad()
    {
        setup.DiscoverPerk(typeof(GemPopPerk).Name);
        setup.DiscoverMob("Rogue");
        ProgressPersistence.Save(setup, history);
        setup.ResetProgression();

        Assert.That(ProgressPersistence.Load(setup, history), Is.True);
        Assert.That(setup.DiscoveredPerks, Is.EquivalentTo(new[] { typeof(GemPopPerk).Name }));
        Assert.That(setup.DiscoveredMobs, Is.EquivalentTo(new[] { "Rogue" }));
    }

    [Test]
    public void CatalogLongestRealContentNeverOverflowsOrTruncates()
    {
        foreach (CatalogPerkEntry perk in CatalogData.Perks) setup.DiscoverPerk(perk.id);
        foreach (MobCalibration mob in Calibration.Current.mobs) setup.DiscoverMob(mob.name);

        CatalogView schools = null;
        Assert.DoesNotThrow(() => schools = CreateCatalog(), "Creating the schools catalog failed.");
        Assert.DoesNotThrow(schools.Toggle, "Opening the schools catalog failed.");
        Assert.DoesNotThrow(schools.ShowSchools, "Populating the schools catalog failed.");
        Transform schoolsScreen = schools.transform.Find("Catalog screen");
        Transform schoolsPanel = schoolsScreen.Find("Catalog panel");
        Assert.That(schoolsScreen.GetComponent<Image>().color.a, Is.Zero);
        Assert.That(schoolsScreen.GetComponent<Image>().raycastTarget, Is.False);
        Assert.That(schoolsPanel.GetComponent<RectTransform>().sizeDelta,
            Is.EqualTo(MenuWindowFrame.CatalogSize));
        Assert.That(schoolsPanel.Find("Body/Scroll area/Scrollbar").GetComponent<Scrollbar>(), Is.Not.Null);
        Assert.That(schoolsPanel.Find("Body/Scroll area/Viewport").GetComponent<RectMask2D>(), Is.Not.Null);
        Assert.That(schoolsPanel.GetComponentsInChildren<TMP_Text>(true)
            .Any(text => text.text == "More hero per hero."), Is.False);
        AssertTextFits(schools.transform, "schools and perks");
        AssertHorizontallyContained(schoolsPanel.Find("Body/Scroll area/Viewport/Rows/Schools page"));
        AssertTextInsideWindow(schoolsPanel, "schools and perks");

        schools.Toggle();
        Assert.That(schoolsScreen.gameObject.activeSelf, Is.False,
            "Clicking Catalog a second time should close it.");

        CatalogView mobs = null;
        Assert.DoesNotThrow(() => mobs = CreateCatalog(), "Creating the mobs catalog failed.");
        Assert.DoesNotThrow(mobs.Toggle, "Opening the mobs catalog failed.");
        Assert.DoesNotThrow(mobs.ShowMobs, "Populating the mobs catalog failed.");
        AssertTextFits(mobs.transform, "mobs");
        AssertTextInsideWindow(mobs.transform.Find("Catalog screen/Catalog panel"), "mobs");

        CatalogView weapons = null;
        setup.SetUnlockedItems(Loadout.UnlockableItems);
        Assert.DoesNotThrow(() => weapons = CreateCatalog(), "Creating the weapons catalog failed.");
        Assert.DoesNotThrow(weapons.Toggle, "Opening the weapons catalog failed.");
        Assert.DoesNotThrow(weapons.ShowWeapons, "Populating the weapons catalog failed.");
        TMP_Text[] weaponText = weapons.GetComponentsInChildren<TMP_Text>(true);
        Assert.That(weaponText.Any(text => text.text == Loadout.Bazooka), Is.True,
            "Bazooka title was not added to the weapons catalog.");
        Assert.That(weaponText.Any(text => text.text.Contains("heavy rocket")), Is.True,
            "Bazooka description was not added to the weapons catalog.");
        Transform bazooka = weapons.transform.Find(
            "Catalog screen/Catalog panel/Body/Scroll area/Viewport/Rows/Weapons page/Bazooka");
        Assert.That(bazooka, Is.Not.Null);
        Assert.That(bazooka.GetComponentsInChildren<Image>().Any(image => image.sprite), Is.True,
            "Bazooka catalog entry has no projectile picture.");
        AssertTextFits(weapons.transform, "weapons");
        AssertTextInsideWindow(weapons.transform.Find("Catalog screen/Catalog panel"), "weapons");
    }

    private static void AssertHorizontallyContained(Transform page)
    {
        RectTransform content = (RectTransform)page.parent;
        foreach (Transform row in page)
            foreach (RectTransform cell in row)
            {
                Bounds bounds = RectTransformUtility.CalculateRelativeRectTransformBounds(content, cell);
                Assert.That(bounds.min.x, Is.GreaterThanOrEqualTo(content.rect.xMin - .01f), cell.name);
                Assert.That(bounds.max.x, Is.LessThanOrEqualTo(content.rect.xMax + .01f), cell.name);
            }
    }

    private static void AssertTextInsideWindow(Transform window, string screen)
    {
        RectTransform rect = (RectTransform)window;
        LayoutRebuilder.ForceRebuildLayoutImmediate(rect);
        Canvas.ForceUpdateCanvases();
        foreach (TMP_Text text in window.GetComponentsInChildren<TMP_Text>())
        {
            if (string.IsNullOrWhiteSpace(text.text)) continue;
            text.ForceMeshUpdate(true, true);
            float left = rect.InverseTransformPoint(text.transform.TransformPoint(text.textBounds.min)).x;
            float right = rect.InverseTransformPoint(text.transform.TransformPoint(text.textBounds.max)).x;
            string context = $"{screen}: {text.text}";
            Assert.That(left, Is.GreaterThanOrEqualTo(rect.rect.xMin), context);
            Assert.That(right, Is.LessThanOrEqualTo(rect.rect.xMax), context);
            foreach (Transform sibling in text.transform.parent)
                if (sibling != text.transform && sibling.TryGetComponent(out TMP_Text other))
                    Assert.That(Overlap(text, other), Is.False, $"{context} overlaps {other.text}");
        }
    }

    private static bool Overlap(TMP_Text one, TMP_Text two)
    {
        Vector3 aMin = one.transform.TransformPoint(one.textBounds.min);
        Vector3 aMax = one.transform.TransformPoint(one.textBounds.max);
        Vector3 bMin = two.transform.TransformPoint(two.textBounds.min);
        Vector3 bMax = two.transform.TransformPoint(two.textBounds.max);
        return aMin.x < bMax.x && bMin.x < aMax.x && aMin.y < bMax.y && bMin.y < aMax.y;
    }

    private CatalogView CreateCatalog()
    {
        GameObject root = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas));
        objects.Add(root);
        root.GetComponent<RectTransform>().sizeDelta = new Vector2(800f, 600f);
        return CatalogView.Create(root.transform, setup);
    }

    private static void AssertTextFits(Transform root, string screen)
    {
        LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)root);
        Canvas.ForceUpdateCanvases();
        foreach (TMP_Text text in root.GetComponentsInChildren<TMP_Text>(true))
        {
            if (string.IsNullOrWhiteSpace(text.text)) continue;
            text.ForceMeshUpdate(true, true);
            string context = $"{screen}: {text.transform.name} = {text.text}; " +
                $"rect {text.rectTransform.rect.size}, preferred {text.preferredWidth}x{text.preferredHeight}";
            Assert.That(text.enableAutoSizing, Is.False, context);
            Assert.That(text.overflowMode, Is.EqualTo(TextOverflowModes.Overflow), context);
            Assert.That(text.isTextOverflowing, Is.False, context);
            Assert.That(text.isTextTruncated, Is.False, context);
        }
    }
}
