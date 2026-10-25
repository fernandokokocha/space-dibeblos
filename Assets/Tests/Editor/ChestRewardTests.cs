using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class ChestRewardTests
{
    [Test]
    public void ChestTexture_IsAvailableAtRuntime()
    {
        Assert.That(Resources.Load<Texture2D>("Chest/chest"), Is.Not.Null);
    }

    [Test]
    public void LockedPool_ContainsPlasmaAndSixPassivesButNeverStartingItems()
    {
        GameSetup setup = ScriptableObject.CreateInstance<GameSetup>();
        try
        {
            setup.LockAllItems();
            string[] locked = ChestRewards.LockedItems(setup).ToArray();

            Assert.That(locked, Has.Length.EqualTo(7));
            Assert.That(locked, Does.Contain(Loadout.PlasmaGrenade));
            CollectionAssert.IsSubsetOf(Loadout.PassiveItems, locked);
            Assert.That(locked, Does.Not.Contain(Loadout.Beam));
            Assert.That(locked, Does.Not.Contain(Loadout.DogLauncher));
            Assert.That(locked, Does.Not.Contain(Loadout.Laser));
        }
        finally
        {
            Object.DestroyImmediate(setup);
        }
    }

    [Test]
    public void BossChoices_AreDistinctLockedItemsAndCapAtThree()
    {
        GameSetup setup = ScriptableObject.CreateInstance<GameSetup>();
        try
        {
            setup.LockAllItems();
            setup.UnlockItem(Loadout.ArmorPlate);

            string[] choices = ChestRewards.BossChoices(setup, new System.Random(17)).ToArray();

            Assert.That(choices, Has.Length.EqualTo(3));
            Assert.That(choices.Distinct().Count(), Is.EqualTo(3));
            Assert.That(choices.All(item => !setup.IsItemUnlocked(item)), Is.True);
            Assert.That(choices, Does.Not.Contain(Loadout.Laser));
        }
        finally
        {
            Object.DestroyImmediate(setup);
        }
    }

    [TestCase(0f, true)]
    [TestCase(.049999f, true)]
    [TestCase(.05f, false)]
    [TestCase(.9f, false)]
    public void BlobChestDrop_UsesNamedFivePercentSetting(float roll, bool expected)
    {
        Assert.That(ChestRewards.ShouldDropMobChest(roll), Is.EqualTo(expected));
        Assert.That(ChestRewards.BlobChestDropChance, Is.EqualTo(.05f));
    }
}
