using NUnit.Framework;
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
        definition.upgradeDropChance = 0.02f;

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
        Assert.That(mob.pGemUpgrade, Is.EqualTo(0.02f));
        Assert.That(health.maxHP, Is.EqualTo(20f));
        Assert.That(health.currentHP, Is.EqualTo(20f));
        Assert.That(contact.damage, Is.EqualTo(2f));
        Assert.That(contact.damageCooldown, Is.EqualTo(0.75f));

        Object.DestroyImmediate(enemyObject);
        Object.DestroyImmediate(definition);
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
