using NUnit.Framework;
using UnityEngine;

public class DruidPolymorphTests
{
    [TestCase(0, 3f)]
    [TestCase(1, 4f)]
    [TestCase(6, 9f)]
    [TestCase(20, 12f)]
    public void SheepDuration_GrowsPerControlPerkAndStopsAtTwelveSeconds(
        int controlPerks, float expected)
    {
        HeroCalibration druid = Calibration.Current.Hero("Druid");

        Assert.That(DruidPolymorphRuntime.SheepDuration(druid, controlPerks),
            Is.EqualTo(expected));
    }

    [Test]
    public void PolymorphEligibility_RejectsBossesAndExistingSheep()
    {
        GameObject mobObject = new GameObject("Mob");
        new GameObject("Health").transform.SetParent(mobObject.transform);
        mobObject.transform.GetChild(0).gameObject.AddComponent<Health>();
        mobObject.AddComponent<Rigidbody2D>();
        try
        {
            Mob mob = mobObject.AddComponent<Mob>();
            Assert.That(DruidPolymorphRuntime.CanPolymorph(mob), Is.True);

            mob.isBoss = true;
            Assert.That(DruidPolymorphRuntime.CanPolymorph(mob), Is.False);

            mob.isBoss = false;
            mob.SetSheepStateForTests(true);
            Assert.That(DruidPolymorphRuntime.CanPolymorph(mob), Is.False);
        }
        finally
        {
            Object.DestroyImmediate(mobObject);
        }
    }

    [Test]
    public void Sheep_TakeDoubleDamageAndCannotDealContactDamage()
    {
        GameObject mobObject = new GameObject("Mob");
        GameObject healthObject = new GameObject("Health");
        healthObject.transform.SetParent(mobObject.transform);
        healthObject.AddComponent<Health>();
        mobObject.AddComponent<Rigidbody2D>();
        try
        {
            Mob mob = mobObject.AddComponent<Mob>();
            Health health = healthObject.GetComponent<Health>();
            health.SetMaxHP(10f);
            mob.SetSheepStateForTests(true);

            health.DealDamage(-2f, null, "test");

            Assert.That(health.currentHP, Is.EqualTo(6f));
            Assert.That(mob.CanAttack, Is.False);
        }
        finally
        {
            Object.DestroyImmediate(mobObject);
        }
    }

    [Test]
    public void DruidPicker_ExplainsTheCompletePolymorphPerk()
    {
        string text = PickHero.HeroKitText(Calibration.Current.Hero("Druid"));

        Assert.That(text, Does.Contain(
            "Every 6 s, a random mob becomes a sheep for 3 s (+1 s per Control perk). Sheep take double damage."));
    }
}
