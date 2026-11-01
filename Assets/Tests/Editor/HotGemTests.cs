using NUnit.Framework;
using UnityEngine;

public class HotGemTests
{
    [Test]
    public void GreedyWigGem_IsWorthOneAndAHalfXp()
    {
        Assert.That(GemXP.ExperienceValue(true), Is.EqualTo(1.5f));
        Assert.That(GemXP.ExperienceValue(false), Is.EqualTo(1f));
    }

    [Test]
    public void DoubleGem_LooksBigger()
    {
        GameObject gemObject = new GameObject("Double gem");
        try
        {
            GemXP gem = gemObject.AddComponent<GemXP>();
            gem.ConfigureDouble(true);

            Assert.That(gem.IsDouble, Is.True);
            Assert.That(gemObject.transform.localScale.x,
                Is.EqualTo(Calibration.Current.perks.doubleGemVisualScale));
        }
        finally { Object.DestroyImmediate(gemObject); }
    }

    [Test]
    public void UncollectedHotGem_ExpiresAfterFourSeconds()
    {
        GameObject gemObject = new GameObject("Hot gem");
        try
        {
            GemXP gem = gemObject.AddComponent<GemXP>();
            gem.ConfigureHot(true);

            Assert.That(gem.TickHotLifetime(3.99f), Is.False);
            Assert.That(gem.TickHotLifetime(.01f), Is.True);
        }
        finally { Object.DestroyImmediate(gemObject); }
    }

    [Test]
    public void HotGemInFlight_DoesNotExpire()
    {
        GameObject gemObject = new GameObject("Hot gem");
        GameObject player = new GameObject("Player");
        try
        {
            GemXP gem = gemObject.AddComponent<GemXP>();
            gem.ConfigureHot(true);
            gem.Magnetize(player.transform);

            Assert.That(gem.TickHotLifetime(99f), Is.False);
            Assert.That(gem.RemainingHotSeconds,
                Is.EqualTo(Calibration.Current.passives.hotGemLifetimeAtLevel1));
        }
        finally
        {
            Object.DestroyImmediate(gemObject);
            Object.DestroyImmediate(player);
        }
    }

    [Test]
    public void UpgradeGem_HasNoHotGemExpiry()
    {
        GameObject upgradeObject = new GameObject("Upgrade gem");
        try
        {
            upgradeObject.AddComponent<GemUpgrade>();
            Assert.That(upgradeObject.GetComponent<GemXP>(), Is.Null);
        }
        finally { Object.DestroyImmediate(upgradeObject); }
    }
}
