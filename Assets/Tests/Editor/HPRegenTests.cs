using NUnit.Framework;
using UnityEngine;

public class HPRegenTests
{
    [TestCase(Rarity.Common, 1f)]
    [TestCase(Rarity.Rare, 2f)]
    [TestCase(Rarity.Epic, 3f)]
    public void HPRegenPerk_AddsRarityScaledRegen(Rarity rarity, float expectedRegen)
    {
        GameObject player = new GameObject("Player");

        try
        {
            Stats stats = player.AddComponent<Stats>();
            HPRegenPerk perk = new HPRegenPerk(1f);
            perk.ApplyRarity(rarity);

            perk.callback(stats, perk);

            Assert.That(stats.hpRegenPerMinute, Is.EqualTo(expectedRegen));
        }
        finally
        {
            Object.DestroyImmediate(player);
        }
    }

    [Test]
    public void Regeneration_HealsContinuouslyAndClampsAtMaxHP()
    {
        GameObject player = new GameObject("Player");
        GameObject healthObject = new GameObject("Health");
        healthObject.transform.SetParent(player.transform);

        try
        {
            Stats stats = player.AddComponent<Stats>();
            stats.hpRegenPerMinute = 3f;
            Health health = healthObject.AddComponent<Health>();
            health.stats = stats;
            health.SetMaxHP(10f);
            health.currentHP = 1f;

            health.ApplyRegeneration(0f);
            Assert.That(health.currentHP, Is.EqualTo(1f));

            health.ApplyRegeneration(60f);
            Assert.That(health.currentHP, Is.EqualTo(4f));

            health.ApplyRegeneration(600f);
            Assert.That(health.currentHP, Is.EqualTo(10f));
        }
        finally
        {
            Object.DestroyImmediate(player);
        }
    }

    [TestCase("Dibeblos")]
    [TestCase("Druid")]
    [TestCase("Welder")]
    [TestCase("Virus")]
    public void EveryHero_StartsWithZeroHPRegen(string heroClass)
    {
        GameSetup gameSetup = ScriptableObject.CreateInstance<GameSetup>();
        GameObject player = new GameObject("Player");

        try
        {
            gameSetup.klass = heroClass;
            gameSetup.Setup();
            Stats stats = player.AddComponent<Stats>();
            stats.Setup(gameSetup);

            Assert.That(stats.baseHpRegenPerMinute, Is.Zero);
            Assert.That(stats.hpRegenPerMinute, Is.Zero);
        }
        finally
        {
            Object.DestroyImmediate(player);
            Object.DestroyImmediate(gameSetup);
        }
    }
}
