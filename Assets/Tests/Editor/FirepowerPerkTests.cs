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

            CollectionAssert.AreEquivalent(new[] { typeof(DamagePerk), typeof(AttackRangePerk),
                    typeof(BigShotPerk) },
                offer.Select(perk => perk.GetType()));
        }
        finally
        {
            Object.DestroyImmediate(player);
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
    public void BigShotKnocksMobBackByConfiguredDistance()
    {
        var mobObject = new GameObject("Blob");
        try
        {
            mobObject.transform.position = new Vector2(2f, 0f);
            mobObject.AddComponent<Mob>();

            Assert.That(BigShot.ApplyKnockback(mobObject.transform, Vector2.zero, true), Is.True);
            Assert.That(mobObject.transform.position.x,
                Is.EqualTo(2f + Calibration.Current.perks.bigShotKnockback).Within(.001f));
        }
        finally
        {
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
