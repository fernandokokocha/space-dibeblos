using NUnit.Framework;
using UnityEngine;

public class DruidPolymorphTests
{
    [Test]
    public void SheepDuration_IsFlatDuringTheRun()
    {
        HeroCalibration druid = Calibration.Current.Hero("Druid");

        Assert.That(DruidPolymorphRuntime.SheepDuration(druid), Is.EqualTo(4f));
    }

    [Test]
    public void Burst_CatchesNearbyMobsButNeverTheBoss()
    {
        Mob center = CreateBareMob("Center", Vector2.zero);
        Mob nearby = CreateBareMob("Nearby", new Vector2(2.49f, 0f));
        Mob far = CreateBareMob("Far", new Vector2(2.51f, 0f));
        Mob boss = CreateBareMob("Boss", new Vector2(.5f, 0f));
        boss.isBoss = true;
        try
        {
            Mob[] caught = DruidPolymorphRuntime.MobsInBurst(Vector2.zero, 2.5f,
                new[] { center, nearby, far, boss });

            CollectionAssert.AreEquivalent(new[] { center, nearby }, caught);
        }
        finally
        {
            Object.DestroyImmediate(center.gameObject);
            Object.DestroyImmediate(nearby.gameObject);
            Object.DestroyImmediate(far.gameObject);
            Object.DestroyImmediate(boss.gameObject);
        }
    }

    [Test]
    public void PolymorphEligibility_RejectsBossesAndExistingSheep()
    {
        GameObject mobObject = new GameObject("Mob");
        new GameObject("Health").transform.SetParent(mobObject.transform);
        mobObject.transform.GetChild(0).gameObject.AddComponent<Health>().SetMaxHP(1f);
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

            mob.SetSheepStateForTests(false);
            mob.enabled = false;
            Assert.That(DruidPolymorphRuntime.CanPolymorph(mob), Is.False);
        }
        finally
        {
            Object.DestroyImmediate(mobObject);
        }
    }

    [TestCase(.542857f)]
    [TestCase(1.5f)]
    [TestCase(2.142857f)]
    public void SheepPicture_AlwaysUsesBlobWorldScale(float mobScale)
    {
        Assert.That(mobScale * Mob.SheepVisualScale(mobScale),
            Is.EqualTo(1.5f).Within(.001f));
    }

    [Test]
    public void SheepHitboxes_MatchBlobWorldSizeThenRestore()
    {
        Mob mob = CreateBareMob("Brute-sized", Vector2.zero, 2.142857f);
        BoxCollider2D body = mob.gameObject.AddComponent<BoxCollider2D>();
        body.size = new Vector2(1.45f, 1.65f);
        body.offset = new Vector2(0f, -.08f);
        CapsuleCollider2D contact = mob.transform.GetChild(0).gameObject
            .AddComponent<CapsuleCollider2D>();
        contact.size = new Vector2(1.45f, 1.65f);
        contact.offset = new Vector2(0f, -.08f);
        Vector2 originalBodySize = body.size;
        Vector2 originalContactSize = contact.size;
        try
        {
            mob.Polymorph(4f, null);

            Assert.That(body.size.x * mob.transform.localScale.x,
                Is.EqualTo(.55f * 1.5f).Within(.001f));
            Assert.That(contact.size.y * mob.transform.localScale.y,
                Is.EqualTo(.64f * 1.5f).Within(.001f));

            mob.RestoreFromSheep();

            Assert.That(body.size, Is.EqualTo(originalBodySize));
            Assert.That(contact.size, Is.EqualTo(originalContactSize));
            Assert.That(mob.transform.localScale.x, Is.EqualTo(2.142857f));
        }
        finally
        {
            Object.DestroyImmediate(mob.gameObject);
        }
    }

    [Test]
    public void Sheep_TakeDoubleDamageAndCannotDealContactDamage()
    {
        GameObject mobObject = new GameObject("Mob");
        GameObject healthObject = new GameObject("Health");
        healthObject.transform.SetParent(mobObject.transform, false);
        healthObject.AddComponent<Health>().SetMaxHP(1f);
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
            "Every 6 s, a random mob and mobs within 2.5 units become sheep for 4 s. Sheep take double damage."));
    }

    [TestCase(1, 1)]
    [TestCase(5, 5)]
    [TestCase(12, 8)]
    public void BaaVoices_GrowWithHerdAndCapAtEight(int sheep, int expected)
    {
        Assert.That(SheepBurstAudio.VoiceCount(sheep), Is.EqualTo(expected));
    }

    [TestCase(1)]
    [TestCase(5)]
    [TestCase(8)]
    public void BaaChorus_KeepsTheSameSummedPeakVolume(int voices)
    {
        Assert.That(SheepBurstAudio.VoiceVolume(voices) * voices,
            Is.EqualTo(SheepBurstAudio.PeakVolume).Within(.0001f));
    }

    [Test]
    public void BaaVoices_UseRequestedPitchAndStaggerRanges()
    {
        Assert.That(SheepBurstAudio.PitchForRoll(0f), Is.EqualTo(.88f));
        Assert.That(SheepBurstAudio.PitchForRoll(1f), Is.EqualTo(1.18f));
        Assert.That(SheepBurstAudio.DelayForVoice(7), Is.EqualTo(.56f).Within(.0001f));
    }

    [Test]
    public void RoboticEcho_HasFourRepeatsAtOneHundredThirtyMilliseconds()
    {
        float[] dry = { 1f };
        float[] echo = SheepBurstAudio.BuildRoboticEcho(dry, 1000);

        Assert.That(echo, Has.Length.EqualTo(521));
        Assert.That(echo[0], Is.EqualTo(1f));
        Assert.That(echo[130], Is.Not.Zero);
        Assert.That(echo[260], Is.Not.Zero);
        Assert.That(echo[390], Is.Not.Zero);
        Assert.That(echo[520], Is.Not.Zero);
    }

    private static Mob CreateBareMob(string name, Vector2 position, float scale = 1f)
    {
        GameObject mobObject = new GameObject(name);
        mobObject.transform.position = position;
        mobObject.transform.localScale = new Vector3(scale, scale, 1f);
        GameObject healthObject = new GameObject("Health");
        healthObject.transform.SetParent(mobObject.transform, false);
        healthObject.AddComponent<Health>().SetMaxHP(1f);
        mobObject.AddComponent<Rigidbody2D>();
        return mobObject.AddComponent<Mob>();
    }
}
