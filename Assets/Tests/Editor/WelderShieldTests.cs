using NUnit.Framework;
using UnityEngine;

public class WelderShieldTests
{
    private GameObject player;
    private Health health;
    private PlayerShield shield;

    [SetUp]
    public void SetUp()
    {
        player = new GameObject("Welder");
        Stats stats = player.AddComponent<Stats>();
        GameObject healthObject = new GameObject("Health");
        healthObject.transform.SetParent(player.transform, false);
        health = healthObject.AddComponent<Health>();
        health.stats = stats;
        health.playerInvulnerabilityDuration = 0f;
        health.SetMaxHP(3f);
        shield = healthObject.AddComponent<PlayerShield>();
        shield.Initialize(health, 8f, false);
    }

    [TearDown]
    public void TearDown()
    {
        RunTelemetryRecorder.Active?.Finish();
        Object.DestroyImmediate(player);
    }

    [Test]
    public void FirstHit_IsCompletelyBlockedAndStartsHitInvulnerability()
    {
        health.playerInvulnerabilityDuration = 1f;
        int blockedEffects = 0;
        health.OnDamageBlocked += () => blockedEffects++;
        var recorder = RunTelemetryRecorder.Begin(() => 0f, null);

        Assert.That(health.DealDamage(-1f), Is.False);
        Assert.That(health.currentHP, Is.EqualTo(3f));
        Assert.That(shield.IsCharged, Is.False);
        Assert.That(blockedEffects, Is.EqualTo(1));

        Assert.That(health.DealDamage(-1f), Is.False,
            "overlapping damage should be rejected by the shield break's invulnerability");
        Assert.That(health.currentHP, Is.EqualTo(3f));
        Assert.That(recorder.Finish().shieldHitsBlocked, Is.EqualTo(1));
    }

    [Test]
    public void RechargeProgress_FillsFromEmptyToReady()
    {
        health.DealDamage(-1f);

        Assert.That(shield.RechargeProgress, Is.Zero);
        shield.Advance(2f);
        Assert.That(shield.RechargeProgress, Is.EqualTo(.25f).Within(.001f));
        shield.Advance(6f);
        Assert.That(shield.RechargeProgress, Is.EqualTo(1f));
    }

    [Test]
    public void Shield_ReturnsAfterConfiguredTimeWithoutAHit()
    {
        health.DealDamage(-1f);

        shield.Advance(7.99f);
        Assert.That(shield.IsCharged, Is.False);
        shield.Advance(.01f);
        Assert.That(shield.IsCharged, Is.True);
    }

    [Test]
    public void DamageDuringWait_RestartsRechargeFromZero()
    {
        health.DealDamage(-1f);
        shield.Advance(5f);

        health.DealDamage(-1f);
        shield.Advance(7.99f);
        Assert.That(shield.IsCharged, Is.False);
        shield.Advance(.01f);
        Assert.That(shield.IsCharged, Is.True);
    }

    [Test]
    public void WelderCalibration_ContainsRechargeAndPickerText()
    {
        HeroCalibration welder = Calibration.Current.Hero("Welder");

        Assert.That(welder.shieldRechargeSeconds, Is.EqualTo(8f));
        Assert.That(welder.shieldVisualRadius, Is.GreaterThan(0f));
        Assert.That(welder.shieldVisualWidth, Is.GreaterThan(0f));
        Assert.That(PickHero.HeroKitText(welder), Does.Contain(
            "A shield blocks one hit and pops, pushing and hurting the mobs around you. " +
            "Comes back after 8 s without being hit"));
    }
}
