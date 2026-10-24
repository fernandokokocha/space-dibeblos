using NUnit.Framework;
using UnityEngine;

public class MenuStatsBreakdownTests
{
    [Test]
    public void WelderBreakdown_SeparatesBaseUpgradeAndHeroSources()
    {
        GameSetup setup = ScriptableObject.CreateInstance<GameSetup>();
        try
        {
            setup.upgradeHP = 2;
            setup.upgradeMovementSpeed = .5f;
            setup.upgradeHpRegen = 1f;

            MenuStatsSnapshot snapshot = MenuStatsBreakdown.Build(setup, "Welder", null);

            Assert.That(snapshot.Hero.HitPoints.Total, Is.EqualTo(8f));
            Assert.That(snapshot.Hero.HitPoints.Base, Is.EqualTo(3f));
            Assert.That(snapshot.Hero.HitPoints.Upgrades, Is.EqualTo(2f));
            Assert.That(snapshot.Hero.HitPoints.Hero, Is.EqualTo(3f));
            Assert.That(snapshot.Hero.MoveSpeed.Total, Is.EqualTo(6.5f));
            Assert.That(snapshot.Hero.Armor.Total, Is.EqualTo(20f));
            Assert.That(snapshot.Hero.DamageReduction, Is.EqualTo(Rules.ArmorToDamageReduction(20)));
        }
        finally
        {
            Object.DestroyImmediate(setup);
        }
    }

    [Test]
    public void VirusBreakdown_ReportsSmallerHitboxAndDodge()
    {
        GameSetup setup = ScriptableObject.CreateInstance<GameSetup>();
        try
        {
            MenuStatsSnapshot snapshot = MenuStatsBreakdown.Build(setup, "Virus", null);

            Assert.That(snapshot.Hero.Dodge.Total, Is.EqualTo(.5f));
            Assert.That(snapshot.Hero.Hitbox.Total, Is.EqualTo(.5f));
            Assert.That(snapshot.Hero.Hitbox.Hero, Is.EqualTo(-.5f));
        }
        finally
        {
            Object.DestroyImmediate(setup);
        }
    }

    [Test]
    public void WeaponBreakdown_ReadsRangeAndCooldownFromWeaponComponent()
    {
        GameObject owner = new GameObject("weapon stats source");
        GameSetup setup = ScriptableObject.CreateInstance<GameSetup>();
        try
        {
            Weapon weapon = owner.AddComponent<Weapon>();
            weapon.itemName = Loadout.PlasmaGrenade;
            weapon.range = 12.5f;
            weapon.cooldown = 2.25f;

            MenuStatsSnapshot snapshot = MenuStatsBreakdown.Build(setup, "Druid", weapon);

            Assert.That(snapshot.Weapon.Name, Is.EqualTo(Loadout.PlasmaGrenade));
            Assert.That(snapshot.Weapon.Range.Total, Is.EqualTo(12.5f));
            Assert.That(snapshot.Weapon.Cooldown.Total, Is.EqualTo(2.25f));
            Assert.That(snapshot.Weapon.Effect, Is.EqualTo("blast on landing"));
        }
        finally
        {
            Object.DestroyImmediate(owner);
            Object.DestroyImmediate(setup);
        }
    }

    [Test]
    public void UpgradeBreakdown_UsesCurrentProgressionValues()
    {
        GameSetup setup = ScriptableObject.CreateInstance<GameSetup>();
        try
        {
            setup.maxProjectiles = 7;
            setup.maxProjectilesLifesteal = 4;
            setup.luck = 12;
            setup.pullRange = 11;
            setup.xpGain = 130;
            setup.rerolls = 3;

            MenuStatsSnapshot snapshot = MenuStatsBreakdown.Build(setup, "Dibeblos", null);

            Assert.That(snapshot.Upgrades.MaxProjectiles.Total, Is.EqualTo(7));
            Assert.That(snapshot.Upgrades.MaxProjectiles.Upgrades, Is.EqualTo(4));
            Assert.That(snapshot.Upgrades.ProjectilesWithEffect.Total, Is.EqualTo(4));
            Assert.That(snapshot.Upgrades.Luck.Total, Is.EqualTo(12));
            Assert.That(snapshot.Upgrades.PullRange.Total, Is.EqualTo(11));
            Assert.That(snapshot.Upgrades.XpGain.Total, Is.EqualTo(130));
            Assert.That(snapshot.Upgrades.Rerolls.Total, Is.EqualTo(3));
        }
        finally
        {
            Object.DestroyImmediate(setup);
        }
    }
}
