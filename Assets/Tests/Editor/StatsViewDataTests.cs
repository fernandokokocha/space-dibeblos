using System.Globalization;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class StatsViewDataTests
{
    [Test]
    public void RunStatsKeepTheSharedSectionsAndNumbers()
    {
        GameSetup setup = ScriptableObject.CreateInstance<GameSetup>();
        GameObject player = new GameObject("Player");
        GameObject healthObject = new GameObject("Health");
        try
        {
            setup.klass = "Welder";
            setup.weapon = Loadout.Laser;
            setup.passiveItem = Loadout.VampireFangs;
            setup.passiveItemSlot3 = Loadout.PetRock;

            Stats stats = player.AddComponent<Stats>();
            stats.Setup(setup);
            WeaponCalibration weapon = Calibration.Current.Weapon(setup.weapon);
            Weapon.ApplyWeaponStats(stats, weapon.range,
                WeaponLevels.Cooldown(setup.weapon,
                    setup.LevelOf(WeaponLevels.Kind, setup.weapon)));
            Health health = healthObject.AddComponent<Health>();
            health.transform.SetParent(player.transform);
            health.stats = stats;
            health.SetMaxHP(stats.baseHP);

            StatsViewData run = StatsViewData.ForRun(stats, 1, health, setup);

            CollectionAssert.AreEqual(new[]
            {
                "Run now", "Hero: Welder", "Weapon: Laser", "Run bonuses", "Items"
            }, run.Sections.Select(section => section.Heading).ToArray());
            Assert.That(Value(run, "Hit points"),
                Is.EqualTo(stats.baseHP.ToString("0.##", CultureInfo.InvariantCulture)));
            Assert.That(Value(run, "Range"),
                Is.EqualTo(weapon.range.ToString("0.##", CultureInfo.InvariantCulture)));
        }
        finally
        {
            Object.DestroyImmediate(player);
            Object.DestroyImmediate(setup);
        }
    }

    [Test]
    public void LiveRunDataReflectsLevelUpChanges()
    {
        GameSetup setup = ScriptableObject.CreateInstance<GameSetup>();
        GameObject player = new GameObject("Player");
        GameObject healthObject = new GameObject("Health");
        try
        {
            setup.klass = "Druid";
            setup.weapon = Loadout.Beam;
            Stats stats = player.AddComponent<Stats>();
            stats.Setup(setup);
            WeaponCalibration weapon = Calibration.Current.Weapon(setup.weapon);
            Weapon.ApplyWeaponStats(stats, weapon.range, weapon.cooldown);
            Health health = healthObject.AddComponent<Health>();
            health.transform.SetParent(player.transform);
            health.stats = stats;
            health.SetMaxHP(stats.baseHP);

            StatsViewData before = StatsViewData.ForRun(stats, 1, health, setup);
            stats.damage += 7f;
            stats.projectiles += 2;
            StatsViewData after = StatsViewData.ForRun(stats, 3, health, setup);

            Assert.That(Value(after, "Level"), Is.EqualTo("3"));
            Assert.That(Value(after, "Damage"), Is.Not.EqualTo(Value(before, "Damage")));
            Assert.That(Value(after, "Projectiles"), Is.EqualTo("3"));
        }
        finally
        {
            Object.DestroyImmediate(player);
            Object.DestroyImmediate(setup);
        }
    }

    [Test]
    public void TabStatsListExactlyTheCurrentSchoolsBeforeAndAfterANewSchoolPick()
    {
        GameSetup setup = ScriptableObject.CreateInstance<GameSetup>();
        GameObject player = new GameObject("Player");
        try
        {
            setup.klass = "Druid";
            setup.weapon = Loadout.Beam;
            Stats stats = player.AddComponent<Stats>();
            stats.Setup(setup);
            var commitments = new SchoolCommitments(PerkSchool.Control);

            StatsViewData before = StatsViewData.ForRun(stats, 1, null, setup,
                commitments.Schools);
            commitments.RecordPick(PerkSchool.Greed, false);
            StatsViewData after = StatsViewData.ForRun(stats, 2, null, setup,
                commitments.Schools);

            CollectionAssert.AreEqual(new[] { "Control" }, SchoolValues(before));
            CollectionAssert.AreEqual(new[] { "Control", "Greed" }, SchoolValues(after));
        }
        finally
        {
            Object.DestroyImmediate(player);
            Object.DestroyImmediate(setup);
        }
    }

    [Test]
    public void CurrentSchoolsAreHiddenUntilTheTabStatsPanelOpens()
    {
        GameSetup setup = ScriptableObject.CreateInstance<GameSetup>();
        GameObject player = new GameObject("Player");
        GameObject panelObject = new GameObject("Stats panel", typeof(RectTransform),
            typeof(Canvas));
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
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
                .Invoke(panel, null);

            Assert.That(panelObject.activeSelf, Is.False,
                "The TAB stats canvas must start hidden during normal play.");
            panel.Show(stats, null, null, setup);

            Assert.That(panelObject.activeSelf, Is.True);
            Assert.That(panelObject.GetComponentsInChildren<TMPro.TMP_Text>()
                .Any(text => text.text == "Current schools"), Is.True);
            Assert.That(panelObject.GetComponentsInChildren<TMPro.TMP_Text>()
                .Any(text => text.text == "Control"), Is.True);
        }
        finally
        {
            Object.DestroyImmediate(panelObject);
            Object.DestroyImmediate(player);
            Object.DestroyImmediate(setup);
        }
    }

    private static string[] SchoolValues(StatsViewData data) => data.Sections
        .Single(section => section.Heading == "Current schools")
        .Rows.Select(row => row.Value).ToArray();

    private static string Value(StatsViewData data, string label) =>
        data.Sections.SelectMany(section => section.Rows).Single(row => row.Label == label).Value;
}
