using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class SwiftCopyTests
{
    [Test]
    public void Dodge_CreatesCopyForConfiguredTimeAndNearbyMobsChaseIt()
    {
        GameObject player = new GameObject("Player");
        GameObject healthObject = new GameObject("Health");
        GameObject appearance = new GameObject("Appearance");
        healthObject.transform.SetParent(player.transform);
        appearance.transform.SetParent(player.transform);
        appearance.AddComponent<SpriteRenderer>();
        try
        {
            Stats stats = player.AddComponent<Stats>();
            stats.dodge = 1f;
            Health health = healthObject.AddComponent<Health>();
            health.stats = stats;
            health.SetMaxHP(3f);
            var perk = new SwiftCopyPerk(1f, stats);
            perk.ApplyRarity(Rarity.Common);
            SwiftCopyPerk.Apply(stats, perk);
            var recorder = RunTelemetryRecorder.Begin(() => 0f, null);

            health.DealDamage(-1f);

            SwiftCopyRuntime runtime = player.GetComponent<SwiftCopyRuntime>();
            float madeAt = Time.time;
            Assert.That(runtime.ActiveCopy, Is.Not.Null);
            Assert.That(runtime.ExpiresAt - madeAt,
                Is.EqualTo(Calibration.Current.perks.swiftCopyBaseDuration).Within(.01f));
            Assert.That(runtime.TargetForMob(player.transform.position + Vector3.right, madeAt),
                Is.SameAs(runtime.ActiveCopy));
            Assert.That(runtime.TargetForMob(player.transform.position + Vector3.right * 6f, madeAt),
                Is.SameAs(player.transform));
            Assert.That(runtime.TargetForMob(player.transform.position, runtime.ExpiresAt + .01f),
                Is.SameAs(player.transform));
            Assert.That(recorder.Finish().copiesMade, Is.EqualTo(1));
        }
        finally
        {
            Object.DestroyImmediate(player);
        }
    }

    [Test]
    public void FurtherPick_AddsConfiguredSecondAndDodgeMovesTheOnlyCopy()
    {
        GameObject player = new GameObject("Player");
        GameObject healthObject = new GameObject("Health");
        healthObject.transform.SetParent(player.transform);
        try
        {
            Stats stats = player.AddComponent<Stats>();
            stats.dodge = 1f;
            Health health = healthObject.AddComponent<Health>();
            health.stats = stats;
            health.SetMaxHP(3f);
            var perk = new SwiftCopyPerk(1f, stats);
            perk.ApplyRarity(Rarity.Common);
            SwiftCopyPerk.Apply(stats, perk);
            Assert.That(perk.GetNameWithRarity(), Does.Contain("2.5 s"));
            SwiftCopyPerk.Apply(stats, perk);

            Assert.That(stats.swiftCopyDuration,
                Is.EqualTo(Calibration.Current.perks.swiftCopyBaseDuration +
                    Calibration.Current.perks.swiftCopyDurationPerPick));
            Assert.That(perk.GetNameWithRarity(), Does.Contain("3.5 s"));

            health.DealDamage(-1f);
            SwiftCopyRuntime runtime = player.GetComponent<SwiftCopyRuntime>();
            Transform first = runtime.ActiveCopy;
            player.transform.position = Vector3.right * 3f;
            health.DealDamage(-1f);

            Assert.That(runtime.ActiveCopy, Is.Not.SameAs(first));
            Assert.That(runtime.ActiveCopy.position.x, Is.EqualTo(3f));
        }
        finally
        {
            Object.DestroyImmediate(player);
        }
    }

    [Test]
    public void SwiftSchool_ContainsCopyAsThirdNormalPerk()
    {
        GameObject player = new GameObject("Player");
        try
        {
            Stats stats = player.AddComponent<Stats>();
            var list = new PerkList(stats);
            var types = Enumerable.Range(0, 100)
                .SelectMany(seed => list.RollPerks(3, 0, 7,
                    new[] { PerkSchool.Swift, PerkSchool.Firepower, PerkSchool.Control },
                    new System.Random(seed)))
                .Where(perk => perk.school == PerkSchool.Swift)
                .Select(perk => perk.GetType())
                .Distinct()
                .ToList();

            CollectionAssert.AreEquivalent(new[] {
                typeof(DodgePerk), typeof(MovementSpeedPerk), typeof(SwiftCopyPerk)
            }, types);
        }
        finally
        {
            Object.DestroyImmediate(player);
        }
    }
}
