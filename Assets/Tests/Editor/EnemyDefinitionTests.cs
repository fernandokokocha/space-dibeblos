using NUnit.Framework;
using UnityEditor;
using UnityEngine;

public class EnemyDefinitionTests
{
    [Test]
    public void ApplyTo_ConfiguresCombatMovementAndRewardsTogether()
    {
        EnemyDefinition definition = ScriptableObject.CreateInstance<EnemyDefinition>();
        definition.displayName = "Gravity Goon";
        definition.movementSpeed = 1.2f;
        definition.maxHealth = 20f;
        definition.contactDamage = 2f;
        definition.contactCooldown = 0.75f;
        definition.xpDropChance = 1f;
        definition.xpGemCount = 3;
        definition.upgradeDropChance = 0.02f;
        definition.upgradeReplacesXp = false;

        GameObject enemyObject = new GameObject("Enemy");
        enemyObject.AddComponent<SpriteRenderer>();
        enemyObject.AddComponent<Rigidbody2D>();
        GameObject healthObject = new GameObject("Health");
        healthObject.transform.SetParent(enemyObject.transform);
        Health health = healthObject.AddComponent<Health>();
        GameObject contactObject = new GameObject("Contact");
        contactObject.transform.SetParent(enemyObject.transform);
        DealDamage contact = contactObject.AddComponent<DealDamage>();
        Mob mob = enemyObject.AddComponent<Mob>();

        definition.ApplyTo(mob, health, contact);

        Assert.That(mob.speed, Is.EqualTo(1.2f));
        Assert.That(mob.pGemXP, Is.EqualTo(1f));
        Assert.That(mob.xpGemsPerDrop, Is.EqualTo(3));
        Assert.That(mob.pGemUpgrade, Is.EqualTo(0.02f));
        Assert.That(mob.upgradeReplacesXp, Is.False);
        Assert.That(health.maxHP, Is.EqualTo(20f));
        Assert.That(health.currentHP, Is.EqualTo(20f));
        Assert.That(contact.damage, Is.EqualTo(2f));
        Assert.That(contact.damageCooldown, Is.EqualTo(0.75f));

        Object.DestroyImmediate(enemyObject);
        Object.DestroyImmediate(definition);
    }

    [Test]
    public void MultipleXpGems_SpreadAroundTheDefeatedMob()
    {
        Vector2 first = Mob.CalculateGemOffset(0, 3, 0.35f);
        Vector2 second = Mob.CalculateGemOffset(1, 3, 0.35f);
        Vector2 third = Mob.CalculateGemOffset(2, 3, 0.35f);

        Assert.That(first.magnitude, Is.EqualTo(0.35f).Within(0.001f));
        Assert.That(second.magnitude, Is.EqualTo(0.35f).Within(0.001f));
        Assert.That(third.magnitude, Is.EqualTo(0.35f).Within(0.001f));
        Assert.That(Vector2.Distance(first, second), Is.GreaterThan(0.5f));
        Assert.That(Vector2.Distance(second, third), Is.GreaterThan(0.5f));
    }

    [Test]
    public void GravityGoon_UsesBruteSizedRewards()
    {
        EnemyDefinition brute = AssetDatabase.LoadAssetAtPath<EnemyDefinition>(
            "Assets/Project/ScriptableObjects/Enemies/Gravity Goon.asset");

        Assert.That(brute.xpDropChance, Is.EqualTo(1f));
        Assert.That(brute.xpGemCount, Is.EqualTo(3));
        Assert.That(brute.upgradeDropChance, Is.EqualTo(0.15f));
        Assert.That(brute.upgradeReplacesXp, Is.False);
    }

    [Test]
    public void HitsToKill_RoundsUpForHeroMatchupChecks()
    {
        Assert.That(EnemyDefinition.HitsToKill(20f, 1f), Is.EqualTo(20));
        Assert.That(EnemyDefinition.HitsToKill(20f, 3f), Is.EqualTo(7));
    }

    [Test]
    public void WalkFrameIndex_LoopsAtRequestedRate()
    {
        Assert.That(MobVisualFeedback.CalculateWalkFrameIndex(0f, 6, 6f), Is.EqualTo(0));
        Assert.That(MobVisualFeedback.CalculateWalkFrameIndex(0.5f, 6, 6f), Is.EqualTo(3));
        Assert.That(MobVisualFeedback.CalculateWalkFrameIndex(1f, 6, 6f), Is.EqualTo(0));
    }
}
