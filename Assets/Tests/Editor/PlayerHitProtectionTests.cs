using NUnit.Framework;
using UnityEngine;

public class PlayerHitProtectionTests
{
    [TestCase("Dibeblos", 3)]
    [TestCase("Druid", 3)]
    [TestCase("Virus", 3)]
    [TestCase("Welder", 6)]
    public void Hero_MaxHPIsHalfOfPreviousTotal(string heroClass, int expectedHP)
    {
        GameSetup gameSetup = ScriptableObject.CreateInstance<GameSetup>();
        gameSetup.klass = heroClass;
        gameSetup.Setup();
        GameObject player = new GameObject("Player");
        Stats stats = player.AddComponent<Stats>();

        stats.Setup(gameSetup);

        Assert.That(stats.baseHP, Is.EqualTo(expectedHP));

        Object.DestroyImmediate(player);
        Object.DestroyImmediate(gameSetup);
    }

    [Test]
    public void Player_IgnoresAdditionalDamageDuringInvulnerabilityWindow()
    {
        GameObject player = new GameObject("Player");
        GameObject healthObject = new GameObject("Health");
        healthObject.transform.SetParent(player.transform);
        Stats stats = player.AddComponent<Stats>();
        Health health = healthObject.AddComponent<Health>();
        health.stats = stats;
        health.SetMaxHP(6f);

        bool firstHit = health.DealDamage(-1f);
        bool overlappingHit = health.DealDamage(-1f);

        Assert.That(firstHit, Is.True);
        Assert.That(overlappingHit, Is.False);
        Assert.That(health.currentHP, Is.EqualTo(5f));

        Object.DestroyImmediate(player);
    }

    [Test]
    public void Player_ArmorStillReducesAcceptedHit()
    {
        GameObject player = new GameObject("Player");
        GameObject healthObject = new GameObject("Health");
        healthObject.transform.SetParent(player.transform);
        Stats stats = player.AddComponent<Stats>();
        stats.damageReduction = 0.5f;
        Health health = healthObject.AddComponent<Health>();
        health.stats = stats;
        health.SetMaxHP(6f);

        Assert.That(health.DealDamage(-2f), Is.True);
        Assert.That(health.currentHP, Is.EqualTo(5f));

        Object.DestroyImmediate(player);
    }

    [Test]
    public void Player_DodgeStillRejectsHitAndRaisesFeedbackEvent()
    {
        GameObject player = new GameObject("Player");
        GameObject healthObject = new GameObject("Health");
        healthObject.transform.SetParent(player.transform);
        Stats stats = player.AddComponent<Stats>();
        stats.dodge = 1f;
        Health health = healthObject.AddComponent<Health>();
        health.stats = stats;
        health.SetMaxHP(6f);
        bool dodgeFeedbackRaised = false;
        health.OnDamageDodged += source => dodgeFeedbackRaised = true;

        Assert.That(health.DealDamage(-1f), Is.False);
        Assert.That(health.currentHP, Is.EqualTo(6f));
        Assert.That(dodgeFeedbackRaised, Is.True);

        Object.DestroyImmediate(player);
    }

    [Test]
    public void Mob_DoesNotReceivePlayerInvulnerability()
    {
        GameObject mob = new GameObject("Mob");
        Health health = mob.AddComponent<Health>();
        health.SetMaxHP(3f);

        Assert.That(health.DealDamage(-1f), Is.True);
        Assert.That(health.DealDamage(-1f), Is.True);
        Assert.That(health.currentHP, Is.EqualTo(1f));

        Object.DestroyImmediate(mob);
    }
}
