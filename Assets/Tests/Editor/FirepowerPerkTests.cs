using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class FirepowerPerkTests
{
    [Test]
    public void FirepowerSchool_ContainsThreeNormalPerks()
    {
        var player = new GameObject("Stats");
        try
        {
            var list = new PerkList(player.AddComponent<Stats>());
            var offer = list.RollShrinePerks(PerkSchool.Firepower, new System.Random(1));

            CollectionAssert.AreEquivalent(new[] { typeof(DamagePerk), typeof(KnockbackPerk),
                    typeof(BigShotPerk) },
                offer.Select(perk => perk.GetType()));
        }
        finally
        {
            Object.DestroyImmediate(player);
        }
    }

    [Test]
    public void AimWander_LeansTowardTheTargetWithoutExceedingTheRange()
    {
        Assert.That(Weapon.AimWanderAngle(0f, 0f), Is.EqualTo(0f));
        Assert.That(Weapon.AimWanderAngle(0f, 1f), Is.EqualTo(0f));

        float[] rolls = Enumerable.Range(0, 10000)
            .Select(index => Weapon.AimWanderAngle(7f, (index + .5f) / 10000f)).ToArray();

        Assert.That(rolls.All(angle => angle >= -7f && angle <= 7f), Is.True);
        float centeredShare = rolls.Count(angle => Mathf.Abs(angle) <= 7f / 4f) /
            (float)rolls.Length;
        Assert.That(centeredShare, Is.EqualTo(.5f).Within(.01f));
    }

    [TestCase(Rarity.Common, 1f)]
    [TestCase(Rarity.Rare, 3f)]
    [TestCase(Rarity.Epic, 6f)]
    public void SloppySpecial_ScalesDamageRangeAndWander(Rarity rarity, float rarityMultiplier)
    {
        var stats = new GameObject("Stats").AddComponent<Stats>();
        try
        {
            var perk = new FirepowerRangePerk(1f, stats);
            perk.ApplyRarity(rarity);
            perk.callback(stats, perk);

            Assert.That(stats.damage - stats.baseDamage,
                Is.EqualTo(stats.baseDamage * Calibration.Current.perks.firepowerRangeDamage * rarityMultiplier)
                    .Within(.001f));
            Assert.That(stats.range - stats.baseRange,
                Is.EqualTo(stats.baseRange * Calibration.Current.perks.range * rarityMultiplier)
                    .Within(.001f));
            Assert.That(stats.aimWander,
                Is.EqualTo(Calibration.Current.perks.firepowerRangeAimWander * rarityMultiplier)
                    .Within(.001f));
            Assert.That(Calibration.Current.perks.firepowerRangeDamage, Is.EqualTo(.05f));
            Assert.That(Calibration.Current.perks.firepowerRangeAimWander, Is.EqualTo(1f));
        }
        finally
        {
            Object.DestroyImmediate(stats.gameObject);
        }
    }

    [Test]
    public void SloppySpecial_IsOfferedAgainAtLaterSpecialLevels()
    {
        var stats = new GameObject("Stats").AddComponent<Stats>();
        try
        {
            var list = new PerkList(stats, Calibration.Current.Hero("Dibeblos"));
            Assert.That(list.RollPerks(3, 5, new[] { PerkSchool.Firepower }, new System.Random(1))
                .Single(), Is.TypeOf<FirepowerRangePerk>());
            Assert.That(list.RollPerks(3, 10, new[] { PerkSchool.Firepower }, new System.Random(2))
                .Single(), Is.TypeOf<FirepowerRangePerk>());
        }
        finally
        {
            Object.DestroyImmediate(stats.gameObject);
        }
    }

    [Test]
    public void EveryFifthVolley_IsBig()
    {
        var stats = new GameObject("Stats").AddComponent<Stats>();
        try
        {
            stats.bigShotBonus = .5f;

            CollectionAssert.AreEqual(new[] { false, false, false, false, true,
                    false, false, false, false, true },
                Enumerable.Range(0, 10).Select(_ => BigShot.BeginVolley(stats)).ToArray());
        }
        finally
        {
            Object.DestroyImmediate(stats.gameObject);
        }
    }

    [Test]
    public void WholeVolleySharesOneBigShotAndItsStackedDamage()
    {
        var stats = new GameObject("Stats").AddComponent<Stats>();
        try
        {
            stats.bigShotBonus = 1f;
            stats.shotsFired = Calibration.Current.perks.bigShotInterval - 1;

            bool big = BigShot.BeginVolley(stats);

            Assert.That(big, Is.True);
            Assert.That(Weapon.ProjectileCount(3, false), Is.EqualTo(3));
            Assert.That(BigShot.DamageMultiplier(stats, big), Is.EqualTo(2f));
            Assert.That(stats.shotsFired, Is.EqualTo(Calibration.Current.perks.bigShotInterval));
        }
        finally
        {
            Object.DestroyImmediate(stats.gameObject);
        }
    }

    [Test]
    public void NormalAndBigShotsUseTheSamePerkKnockback()
    {
        var mobObject = new GameObject("Blob");
        try
        {
            mobObject.transform.position = new Vector2(2f, 0f);
            Mob mob = mobObject.AddComponent<Mob>();

            Stats stats = new GameObject("Stats").AddComponent<Stats>();
            stats.knockback = .75f;
            Assert.That(BigShot.ApplyKnockback(stats, mobObject.transform, Vector2.zero, false), Is.True);
            Vector2 normalTarget = mob.PushSlideTarget;
            mobObject.transform.position = new Vector2(2f, 0f);
            Assert.That(BigShot.ApplyKnockback(stats, mobObject.transform, Vector2.zero, true), Is.True);
            Assert.That(mobObject.transform.position.x, Is.EqualTo(2f).Within(.001f));
            Assert.That(mob.PushSlideTarget, Is.EqualTo(normalTarget));
            Object.DestroyImmediate(stats.gameObject);
        }
        finally
        {
            Object.DestroyImmediate(mobObject);
        }
    }

    [Test]
    public void FirepowerNormalsAreDamageKnockbackAndBigShotAndSloppyIsRepeatableSpecial()
    {
        var stats = new GameObject("Stats").AddComponent<Stats>();
        try
        {
            var list = new PerkList(stats);
            CollectionAssert.AreEquivalent(
                new[] { typeof(DamagePerk), typeof(KnockbackPerk), typeof(BigShotPerk) },
                list.RollShrinePerks(PerkSchool.Firepower).Select(perk => perk.GetType()));
            Assert.That(list.RollPerks(3, 5, new[] { PerkSchool.Firepower },
                new System.Random(1)).Single(), Is.TypeOf<FirepowerRangePerk>());
            Assert.That(list.RollPerks(3, 10, new[] { PerkSchool.Firepower },
                new System.Random(1)).Single(), Is.TypeOf<FirepowerRangePerk>());
        }
        finally
        {
            Object.DestroyImmediate(stats.gameObject);
        }
    }

    [Test]
    public void KnockbackRarityGrowsAndCapDisablesCard()
    {
        var stats = new GameObject("Stats").AddComponent<Stats>();
        try
        {
            var perk = new KnockbackPerk(1f, stats);
            perk.ApplyRarity(Rarity.Rare);
            perk.callback(stats, perk);
            Assert.That(stats.knockback, Is.EqualTo(Calibration.Current.perks.knockback * 3f));
            stats.knockback = Calibration.Current.perks.maxKnockback;
            Assert.That(new PerkList(stats).AllPerks.OfType<KnockbackPerk>().Single().disabled,
                Is.True);
        }
        finally
        {
            Object.DestroyImmediate(stats.gameObject);
        }
    }

    [TestCase(false, false, true)]
    [TestCase(true, false, false)]
    [TestCase(false, true, false)]
    public void PerkKnockbackSkipsBossAndShrineGuard(bool boss, bool guard, bool expected)
    {
        var stats = new GameObject("Stats").AddComponent<Stats>();
        var mobObject = new GameObject("Mob");
        try
        {
            stats.knockback = 1f;
            mobObject.transform.position = Vector2.right;
            Mob mob = mobObject.AddComponent<Mob>();
            mob.isBoss = boss;
            mob.isShrineGuard = guard;
            Assert.That(BigShot.ApplyKnockback(stats, mobObject.transform, Vector2.zero, false),
                Is.EqualTo(expected));
        }
        finally
        {
            Object.DestroyImmediate(stats.gameObject);
            Object.DestroyImmediate(mobObject);
        }
    }

    [Test]
    public void PerkPicksStackRarityAndHomeBonus()
    {
        var stats = new GameObject("Stats").AddComponent<Stats>();
        try
        {
            var perk = new BigShotPerk(1f, stats) { strengthMultiplier = 1.5f };
            perk.ApplyRarity(Rarity.Rare);
            perk.callback(stats, perk);
            perk.ApplyRarity(Rarity.Common);
            perk.callback(stats, perk);

            float expected = Calibration.Current.perks.bigShotDamageBonus * (4.5f + 1.5f);
            Assert.That(stats.bigShotBonus, Is.EqualTo(expected).Within(.001f));
            float nextPick = expected + Calibration.Current.perks.bigShotDamageBonus * 1.5f;
            Assert.That(perk.GetNameWithRarity(),
                Does.Contain($"+{nextPick * 100f:0.##}% damage"));
        }
        finally
        {
            Object.DestroyImmediate(stats.gameObject);
        }
    }
}
