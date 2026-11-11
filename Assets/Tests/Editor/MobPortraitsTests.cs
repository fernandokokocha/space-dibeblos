using System.Linq;
using NUnit.Framework;

public class MobPortraitsTests
{
    [Test]
    public void EveryMobHasAPortrait()
    {
        MobPortraits portraits = MobPortraits.Load();
        foreach (MobCalibration mob in Calibration.Current.mobs)
            Assert.That(portraits.For(mob.name)?.sprite, Is.Not.Null, mob.name);
    }

    [Test]
    public void PortraitsMatchTheMobPrefabs()
    {
        var expected = MobPortraits.FromPrefabs()
            .Select(value => (value.mob, value.sprite, value.tint));
        var actual = MobPortraits.Load().portraits
            .Select(value => (value.mob, value.sprite, value.tint));

        CollectionAssert.AreEqual(expected, actual,
            "Run Space Dibeblos → Rebuild mob portraits after changing a mob's look.");
    }
}
