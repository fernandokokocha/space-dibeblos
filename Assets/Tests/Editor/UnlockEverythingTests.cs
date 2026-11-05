using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class UnlockEverythingTests
{
    private GameSetup setup;

    [SetUp]
    public void SetUp() => setup = ScriptableObject.CreateInstance<GameSetup>();

    [TearDown]
    public void TearDown() => Object.DestroyImmediate(setup);

    [Test]
    public void UnlockEverything_FreesAllHeroesAndItems_AndGivesFiftyUnspentUpgrades()
    {
        setup.UnlockEverything();

        Assert.That(GameSetup.StartingHeroes.Concat(GameSetup.HostageHeroes).All(setup.IsHeroUnlocked), Is.True);
        Assert.That(Loadout.StartingItems.Concat(Loadout.UnlockableItems).All(setup.IsItemUnlocked), Is.True);
        Assert.That(setup.upgrades, Is.EqualTo(50));
        Assert.That(setup.SavedLevels(), Is.Empty);
    }

    [Test]
    public void LockEverything_RevertsToAFreshStart_ButKeepsThePlayer()
    {
        setup.playerId = "same-player";
        setup.UnlockEverything();
        setup.RecordBossKill("Druid", .1f);
        setup.TryLevelUp(HeroLevels.Kind, "Developer");

        setup.LockEverything();

        Assert.That(setup.UnlockedHeroes, Is.EquivalentTo(GameSetup.StartingHeroes));
        Assert.That(setup.UnlockedItems, Is.EquivalentTo(Loadout.StartingItems));
        Assert.That(setup.HasKilledBoss("Druid"), Is.False);
        Assert.That(setup.upgrades, Is.Zero);
        Assert.That(setup.SavedLevels(), Is.Empty);
        Assert.That(setup.playerId, Is.EqualTo("same-player"));
    }
}
