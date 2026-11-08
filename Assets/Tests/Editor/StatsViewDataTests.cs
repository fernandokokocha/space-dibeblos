using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class StatsViewDataTests
{
    [Test]
    public void WizardAndStartOfRunProduceTheSameLinesAndNumbers()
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

            StatsViewData wizard = StatsViewData.ForLoadout(setup, setup.klass, setup.weapon,
                setup.passiveItem, setup.passiveItemSlot3);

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

            CollectionAssert.AreEqual(wizard.Lines().ToArray(), run.Lines().ToArray());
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

    private static string Value(StatsViewData data, string label) =>
        data.Sections.SelectMany(section => section.Rows).Single(row => row.Label == label).Value;
}
