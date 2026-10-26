using NUnit.Framework;
using UnityEngine;

public class MaxHpPerkTests
{
    [Test]
    public void MaxHpPerk_IncreasesMaximumAndHealsByTheSameAmount()
    {
        GameObject player = new GameObject("Player");
        GameObject body = new GameObject("Body");
        body.transform.SetParent(player.transform);
        try
        {
            Stats stats = player.AddComponent<Stats>();
            Health health = body.AddComponent<Health>();
            health.stats = stats;
            health.SetMaxHP(3f);
            health.currentHP = 2f;
            var perk = new MaxHpPerk(1f);
            perk.ApplyRarity(Rarity.Common);

            perk.callback(stats, perk);

            Assert.That(health.maxHP, Is.EqualTo(4f));
            Assert.That(health.currentHP, Is.EqualTo(3f));
            Assert.That(stats.baseHP, Is.EqualTo(4));
        }
        finally
        {
            Object.DestroyImmediate(player);
        }
    }
}
