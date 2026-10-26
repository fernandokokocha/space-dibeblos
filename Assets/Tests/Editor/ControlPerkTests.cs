using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class ControlPerkTests
{
    [Test]
    public void FreezeRoll_UsesConfiguredChanceAndDuration()
    {
        Assert.That(ControlEffects.ShouldFreeze(.049f, .05f), Is.True);
        Assert.That(ControlEffects.ShouldFreeze(.05f, .05f), Is.False);
        Assert.That(Calibration.Current.perks.freezeChance, Is.EqualTo(.05f));
        Assert.That(Calibration.Current.perks.freezeDuration, Is.EqualTo(1.5f));
    }

    [Test]
    public void NearbyAura_SlowsOnlyMobsInsideConfiguredRadius()
    {
        Assert.That(ControlEffects.MovementMultiplier(2.99f, 3f, .1f), Is.EqualTo(.9f));
        Assert.That(ControlEffects.MovementMultiplier(3f, 3f, .1f), Is.EqualTo(.9f));
        Assert.That(ControlEffects.MovementMultiplier(3.01f, 3f, .1f), Is.EqualTo(1f));
        Assert.That(ControlEffects.MovementMultiplier(1f, 3f, .6f), Is.EqualTo(.4f).Within(.0001f));
        Assert.That(Calibration.Current.perks.slowAuraRadius, Is.EqualTo(3f));
    }

    [Test]
    public void NearbyAura_PickCreatesVisibleRadiusOnPlayer()
    {
        var player = new GameObject("Player");
        try
        {
            Stats stats = player.AddComponent<Stats>();
            var perk = new SlowAuraPerk(1f);
            perk.ApplyRarity(Rarity.Common);

            SlowAuraPerk.Apply(stats, perk);

            Assert.That(stats.nearbyMobSlow, Is.EqualTo(.1f).Within(.0001f));
            Assert.That(player.GetComponent<SlowAuraRuntime>(), Is.Not.Null);
            Assert.That(player.GetComponent<SlowAuraRuntime>().WorldRadius, Is.EqualTo(3f));
        }
        finally
        {
            Object.DestroyImmediate(player);
        }
    }

    [Test]
    public void Shockwave_FiresOnIntervalAndPushesDirectlyAway()
    {
        var clock = new ShockwaveClock(10f, 6f);

        Assert.That(clock.Tick(15.99f), Is.False);
        Assert.That(clock.Tick(16f), Is.True);
        Assert.That(clock.Tick(21.99f), Is.False);
        Assert.That(clock.Tick(22f), Is.True);
        Assert.That(ControlEffects.PushDestination(Vector2.right * 2f, Vector2.zero, 3f),
            Is.EqualTo(Vector2.right * 5f));
        Assert.That(ControlEffects.RingHasReached(2.01f, 2f), Is.False);
        Assert.That(ControlEffects.RingHasReached(2f, 2f), Is.True);
        Vector2 halfway = ControlEffects.AnimatedPushPosition(Vector2.right * 2f,
            Vector2.zero, 3f, .5f);
        Assert.That(halfway.x, Is.EqualTo(3.5f).Within(.001f));
        Assert.That(Calibration.Current.perks.shockwaveRadius, Is.EqualTo(4f));
        Assert.That(Calibration.Current.perks.shockwavePush, Is.EqualTo(3f));
        Assert.That(Calibration.Current.perks.shockwaveVisualDuration,
            Is.InRange(.5f, 1f));
        Assert.That(Calibration.Current.perks.shockwavePushDuration,
            Is.GreaterThan(0f).And.LessThan(Calibration.Current.perks.shockwaveVisualDuration));
    }

    [Test]
    public void ControlSchool_ContainsFreezeAuraAndShockwaveSpecial()
    {
        var gameObject = new GameObject("Stats");
        try
        {
            var list = new PerkList(gameObject.AddComponent<Stats>());
            var normals = list.RollPerks(3, 0, 7,
                new[] { PerkSchool.Control, PerkSchool.Firepower, PerkSchool.Toughness },
                new System.Random(1));
            var special = list.RollPerks(3, 0, 5,
                new[] { PerkSchool.Control }, new System.Random(1));

            Assert.That(normals.Single(perk => perk.school == PerkSchool.Control).GetType(),
                Is.EqualTo(typeof(AttackRangePerk)).Or.EqualTo(typeof(FreezeChancePerk))
                    .Or.EqualTo(typeof(SlowAuraPerk)));
            Assert.That(special, Has.Count.EqualTo(1));
            Assert.That(special[0], Is.TypeOf<ShockwavePerk>());
        }
        finally
        {
            Object.DestroyImmediate(gameObject);
        }
    }
}
