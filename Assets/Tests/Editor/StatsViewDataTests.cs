using System;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StatsViewDataTests
{
    [Test]
    public void FreshRunDoesNotMentionItemsOrUnequippedThings()
    {
        WithRun((setup, stats) =>
        {
            StatsViewData data = StatsViewData.ForRun(stats, 1, null, setup);
            string text = string.Join("\n", data.Lines());

            Assert.That(text, Does.Not.Contain("Item").IgnoreCase);
            foreach (string locked in Loadout.UnlockableItems)
                Assert.That(text, Does.Not.Contain(locked), locked);
            Assert.That(data.Sections.Select(section => section.Heading),
                Does.Not.Contain("Items"));
        });
    }

    [Test]
    public void EquippedItemsJoinTheCurrentUpgradesWithTheirBoughtLevelsAndEffects()
    {
        WithRun((setup, stats) =>
        {
            setup.passiveItem = Loadout.VampireFangs;
            setup.SetLevels(new[]
            {
                new ThingLevel { kind = HeroLevels.Kind, name = setup.klass, level = 3 },
                new ThingLevel { kind = WeaponLevels.Kind, name = setup.weapon, level = 4 },
                new ThingLevel { kind = ItemLevels.Kind, name = setup.passiveItem, level = 5 }
            });
            stats.Setup(setup);

            StatsViewData data = StatsViewData.ForRun(stats, 1, null, setup);
            StatsViewSection upgrades = data.Sections.Single(section => section.Heading == "Upgrades");
            Assert.That(Value(upgrades, "Hero · Druid"), Is.EqualTo("Level 3"));
            Assert.That(Value(upgrades, "Weapon · Beam"), Is.EqualTo("Level 4"));
            Assert.That(Value(upgrades, "Item · Vampire Fangs"), Is.EqualTo("Level 5"));
            Assert.That(upgrades.Rows.Select(row => row.Detail), Has.All.Not.Empty);
            Assert.That(string.Join("\n", upgrades.Rows.Select(row => row.Value + " " + row.Detail)),
                Does.Not.Contain("Level 6"), "The panel must not preview the next level.");
        });
    }

    [Test]
    public void SchoolsAreOneRowInRunNowInsteadOfTheirOwnSection()
    {
        WithRun((setup, stats) =>
        {
            var schools = new[] { PerkSchool.Control, PerkSchool.Greed };
            StatsViewData data = StatsViewData.ForRun(stats, 7, null, setup, schools);

            Assert.That(data.Sections.Select(section => section.Heading),
                Does.Not.Contain("Current schools"));
            StatsViewSection runNow = data.Sections.Single(section => section.Heading == "Run now");
            Assert.That(Value(runNow, "Level"), Is.EqualTo("7"));
            Assert.That(Value(runNow, "Schools"), Is.EqualTo("Control, Greed"));
        });
    }

    [Test]
    public void LiveRunDataReflectsLevelUpChanges()
    {
        WithRun((setup, stats) =>
        {
            StatsViewData before = StatsViewData.ForRun(stats, 1, null, setup);
            stats.damage += 7f;
            stats.projectiles += 2;
            StatsViewData after = StatsViewData.ForRun(stats, 3, null, setup);

            Assert.That(Value(after.Sections.Single(section => section.Heading == "Run now"), "Level"),
                Is.EqualTo("3"));
            Assert.That(RowValue(after, "Damage"), Is.Not.EqualTo(RowValue(before, "Damage")));
            Assert.That(RowValue(after, "Projectiles"), Is.EqualTo("3"));
        });
    }

    [Test]
    public void SchoolsStayHiddenUntilTabStatsOpensThenAppearInRunNow()
    {
        GameSetup setup = ScriptableObject.CreateInstance<GameSetup>();
        GameObject player = new GameObject("Player");
        GameObject panelObject = new GameObject("Stats panel", typeof(RectTransform), typeof(Canvas));
        panelObject.SetActive(false);
        try
        {
            setup.klass = "Druid";
            setup.weapon = Loadout.Beam;
            Stats stats = player.AddComponent<Stats>();
            stats.Setup(setup);
            CurrentSchools current = player.AddComponent<CurrentSchools>();
            current.Initialize(new SchoolCommitments(PerkSchool.Control));

            StatsPanel panel = panelObject.AddComponent<StatsPanel>();
            panel.canvas = panelObject.GetComponent<Canvas>();
            typeof(StatsPanel).GetMethod("Awake",
                BindingFlags.Instance | BindingFlags.NonPublic).Invoke(panel, null);

            Assert.That(panelObject.activeSelf, Is.False);
            panel.Show(stats, null, null, setup);

            Assert.That(panelObject.activeSelf, Is.True);
            Assert.That(panelObject.GetComponentsInChildren<TMP_Text>()
                .Any(text => text.text == "Current schools"), Is.False);
            Assert.That(panelObject.GetComponentsInChildren<TMP_Text>()
                .Any(text => text.text == "Schools"), Is.True);
            Assert.That(panelObject.GetComponentsInChildren<TMP_Text>()
                .Any(text => text.text == "Control"), Is.True);
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(panelObject);
            UnityEngine.Object.DestroyImmediate(player);
            UnityEngine.Object.DestroyImmediate(setup);
        }
    }

    [Test]
    public void EveryStatsFieldChangedByAPerkHasAMarkedRow()
    {
        WithRun((setup, source) =>
        {
            foreach (IPerk template in new PerkList(source).AllPerks)
            {
                GameObject player = new GameObject("Stats for " + template.GetType().Name);
                try
                {
                    Stats stats = player.AddComponent<Stats>();
                    stats.Setup(setup);
                    IPerk perk = new PerkList(stats).AllPerks
                        .Single(value => value.GetType() == template.GetType());
                    var before = typeof(Stats).GetFields(BindingFlags.Instance | BindingFlags.Public)
                        .ToDictionary(field => field.Name, field => field.GetValue(stats));

                    perk.callback(stats, perk);
                    string[] changed = typeof(Stats).GetFields(BindingFlags.Instance | BindingFlags.Public)
                        .Where(field => !Equals(before[field.Name], field.GetValue(stats)))
                        .Select(field => field.Name).ToArray();
                    string[] represented = StatsViewData.ForRun(stats, 1, null, setup).Sections
                        .SelectMany(section => section.Rows)
                        .SelectMany(row => row.StatsFields).Distinct().ToArray();

                    Assert.That(changed, Is.Not.Empty, perk.GetType().Name);
                    foreach (string field in changed)
                        Assert.That(represented, Does.Contain(field),
                            $"{perk.GetType().Name} changes Stats.{field}, but the stats window has no row for it.");
                }
                finally
                {
                    UnityEngine.Object.DestroyImmediate(player);
                }
            }
        });
    }

    [Test]
    public void AreaIconsMarkEveryAndOnlyAreaScaledRows()
    {
        WithRun((setup, stats) =>
        {
            setup.passiveItem = Loadout.PetRock;
            stats.Setup(setup);
            stats.critKillPopDamageShare = .25f;
            stats.gemPopDamage = 12f;
            stats.nearbyMobSlow = .2f;
            stats.shockwaveUnlocked = true;

            StatsViewData data = StatsViewData.ForRun(stats, 1, null, setup);
            string[] marked = data.Sections.SelectMany(section => section.Rows)
                .Where(row => row.ShowsAreaIcon).Select(row => row.Label).ToArray();

            CollectionAssert.AreEquivalent(new[]
            {
                "Hero · Druid", "Item · Pet Rock", "Crit kill pop", "Gem pop",
                "Slow aura", "Shockwave"
            }, marked);
        });
    }

    [Test]
    public void LongestRealStatsContentNeverOverflowsOrTruncates()
    {
        GameObject canvas = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas));
        try
        {
            ((RectTransform)canvas.transform).sizeDelta = new Vector2(800f, 600f);
            StatsView view = StatsView.Create(canvas.transform);
            view.Render(WindowPreview.LongestStats());
            LayoutRebuilder.ForceRebuildLayoutImmediate(
                view.GetComponentInChildren<ScrollRect>().content);
            Canvas.ForceUpdateCanvases();

            foreach (TMP_Text text in view.GetComponentsInChildren<TMP_Text>(true))
            {
                if (string.IsNullOrWhiteSpace(text.text)) continue;
                text.ForceMeshUpdate(true, true);
                string context = $"{text.name} = {text.text}; rect {text.rectTransform.rect.size}";
                Assert.That(text.isTextOverflowing, Is.False, context);
                Assert.That(text.isTextTruncated, Is.False, context);
            }
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(canvas);
        }
    }

    [Test]
    public void EveryHeroAndWeaponAtTopLevelLaysOutWithoutOverlappingText()
    {
        string[] items = Loadout.PassiveItems;
        HeroCalibration[] heroes = Calibration.Current.heroes;
        WeaponCalibration[] weapons = Calibration.Current.weapons;
        for (int h = 0; h < heroes.Length; h++)
        for (int w = 0; w < weapons.Length; w++)
        {
            string firstItem = items[(h + w) % items.Length];
            string secondItem = items[(h + w + 1) % items.Length];
            WithRun((setup, stats) =>
            {
                setup.klass = heroes[h].name;
                setup.weapon = weapons[w].name;
                setup.passiveItem = firstItem;
                setup.passiveItemSlot3 = secondItem;
                setup.SetLevels(new[]
                {
                    new ThingLevel { kind = HeroLevels.Kind, name = setup.klass, level = 5 },
                    new ThingLevel { kind = WeaponLevels.Kind, name = setup.weapon, level = 5 },
                    new ThingLevel { kind = ItemLevels.Kind, name = firstItem, level = 5 },
                    new ThingLevel { kind = ItemLevels.Kind, name = secondItem, level = 5 }
                });
                stats.Setup(setup);
                AssertTabStatsHaveNoOverlappingText(stats, setup);
            });
        }
    }

    private static void AssertTabStatsHaveNoOverlappingText(Stats stats, GameSetup setup)
    {
        GameObject panelObject = new GameObject("Stats panel", typeof(RectTransform), typeof(Canvas));
        try
        {
            ((RectTransform)panelObject.transform).sizeDelta = new Vector2(800f, 600f);
            StatsPanel panel = panelObject.AddComponent<StatsPanel>();
            panel.canvas = panelObject.GetComponent<Canvas>();
            typeof(StatsPanel).GetMethod("Awake",
                BindingFlags.Instance | BindingFlags.NonPublic).Invoke(panel, null);
            panel.Show(stats, null, null, setup);
            Canvas.ForceUpdateCanvases();
            AssertNoTextOverlaps(panelObject.GetComponentInChildren<StatsView>(),
                $"{setup.klass} · {setup.weapon}");
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(panelObject);
        }
    }

    private static void AssertNoTextOverlaps(StatsView view, string context)
    {
        var drawn = view.GetComponentsInChildren<TMP_Text>()
            .Where(text => !string.IsNullOrWhiteSpace(text.text))
            .Select(text =>
            {
                text.ForceMeshUpdate(true, true);
                Bounds bounds = text.textBounds;
                Vector3 min = text.transform.TransformPoint(bounds.min);
                Vector3 max = text.transform.TransformPoint(bounds.max);
                return (text, rect: Rect.MinMaxRect(min.x, min.y, max.x, max.y));
            }).ToArray();
        for (int i = 0; i < drawn.Length; i++)
        for (int j = i + 1; j < drawn.Length; j++)
        {
            Rect a = drawn[i].rect;
            Rect b = drawn[j].rect;
            bool overlaps = a.xMin < b.xMax - 1f && b.xMin < a.xMax - 1f &&
                a.yMin < b.yMax - 1f && b.yMin < a.yMax - 1f;
            Assert.That(overlaps, Is.False,
                $"{context}: \"{drawn[i].text.text}\" overlaps \"{drawn[j].text.text}\"");
        }
    }

    private static void WithRun(Action<GameSetup, Stats> assertion)
    {
        GameSetup setup = ScriptableObject.CreateInstance<GameSetup>();
        GameObject player = new GameObject("Player");
        try
        {
            setup.klass = "Druid";
            setup.weapon = Loadout.Beam;
            Stats stats = player.AddComponent<Stats>();
            stats.Setup(setup);
            assertion(setup, stats);
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(player);
            UnityEngine.Object.DestroyImmediate(setup);
        }
    }

    private static string Value(StatsViewSection section, string label) =>
        section.Rows.Single(row => row.Label == label).Value;

    private static string RowValue(StatsViewData data, string label) => data.Sections
        .SelectMany(section => section.Rows).Single(row => row.Label == label).Value;
}
