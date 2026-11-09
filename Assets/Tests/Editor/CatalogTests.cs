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
        Assert.That(schoolsPanel.Find("Scroll area/Scrollbar").GetComponent<Scrollbar>(), Is.Not.Null);
        Assert.That(schoolsPanel.Find("Scroll area/Viewport").GetComponent<RectMask2D>(), Is.Not.Null);
        Assert.That(schoolsPanel.GetComponentsInChildren<TMP_Text>(true)
            .Any(text => text.text == "More hero per hero."), Is.False);
        AssertTextFits(schools.transform, "schools and perks");
        AssertHorizontallyContained(schoolsPanel.Find("Scroll area/Viewport/Content/Schools page"));

        schools.Toggle();
        Assert.That(schoolsScreen.gameObject.activeSelf, Is.False,
            "Clicking Catalog a second time should close it.");

        CatalogView mobs = null;
        Assert.DoesNotThrow(() => mobs = CreateCatalog(), "Creating the mobs catalog failed.");
        Assert.DoesNotThrow(mobs.Toggle, "Opening the mobs catalog failed.");
        Assert.DoesNotThrow(mobs.ShowMobs, "Populating the mobs catalog failed.");
        AssertTextFits(mobs.transform, "mobs");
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
