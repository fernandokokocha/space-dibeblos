using NUnit.Framework;
using UnityEditor;
using UnityEngine;

public class EnemyDefinitionTests
{
    [Test]
    public void ApplyTo_ConfiguresCombatMovementAndRewardsTogether()
    {
        EnemyDefinition definition = ScriptableObject.CreateInstance<EnemyDefinition>();
        definition.displayName = "Brute";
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
        Assert.That(brute.maxHealth, Is.EqualTo(20f));
        Assert.That(brute.upgradeDropChance, Is.EqualTo(0.10f));
        Assert.That(brute.upgradeReplacesXp, Is.False);
    }

    [Test]
    public void Charger_UsesRetunedUpgradeDropChanceWithoutChangingHealth()
    {
        EnemyDefinition charger = AssetDatabase.LoadAssetAtPath<EnemyDefinition>(
            "Assets/Project/ScriptableObjects/Enemies/Elite.asset");

        Assert.That(charger.maxHealth, Is.EqualTo(14f));
        Assert.That(charger.upgradeDropChance, Is.EqualTo(0.5f));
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

    [Test]
    public void SpawnBatch_RespectsGroupSizeAndRemainingLiveCap()
    {
        Assert.That(MobController.CalculateSpawnBatch(0, 5, 5), Is.EqualTo(5));
        Assert.That(MobController.CalculateSpawnBatch(3, 5, 5), Is.EqualTo(2));
        Assert.That(MobController.CalculateSpawnBatch(5, 5, 5), Is.Zero);
        Assert.That(MobController.CalculateSpawnBatch(0, 20, 1), Is.EqualTo(1));
    }

    [Test]
    public void GroupOffsets_SpreadAMobCohortWithoutMovingItsCenter()
    {
        Vector2 total = Vector2.zero;
        for (int i = 0; i < 5; i++)
        {
            Vector2 offset = MobController.CalculateGroupOffset(i, 5, 1.25f);
            Assert.That(offset.magnitude, Is.EqualTo(1.25f).Within(0.001f));
            total += offset;
        }

        Assert.That(total.magnitude, Is.LessThan(0.001f));
    }

    [Test]
    public void MoonMite_IsFragileFastAndLowReward()
    {
        EnemyDefinition mite = AssetDatabase.LoadAssetAtPath<EnemyDefinition>(
            "Assets/Project/ScriptableObjects/Enemies/Moon Mite.asset");

        Assert.That(mite, Is.Not.Null);
        Assert.That(mite.maxHealth, Is.LessThanOrEqualTo(1f));
        Assert.That(mite.movementSpeed, Is.GreaterThan(4f));
        Assert.That(mite.contactDamage, Is.LessThan(1f));
        Assert.That(mite.xpDropChance, Is.LessThanOrEqualTo(0.3f));
    }

    [Test]
    public void MoonMitePrefab_UsesItsDefinitionAndSixFrameWalk()
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(
            "Assets/Project/Prefabs/MobSwarmer.prefab");

        Assert.That(prefab, Is.Not.Null);
        Assert.That(prefab.GetComponent<Mob>().definition.displayName, Is.EqualTo("Swarmer"));

        MobVisualFeedback visuals = prefab.GetComponent<MobVisualFeedback>();
        Assert.That(visuals.walkFrames, Has.Length.EqualTo(6));
        Assert.That(visuals.walkFrames, Has.None.Null);
        Assert.That(visuals.walkFramesPerSecond, Is.GreaterThanOrEqualTo(9f));
    }

    [TestCase("Drifter", SoundEffect.BlobDeath)]
    [TestCase("Mob2", SoundEffect.RogueDeath)]
    [TestCase("Moon Mite", SoundEffect.SwarmerDeath)]
    [TestCase("Leakwalker", SoundEffect.LeakwalkerDeath)]
    [TestCase("Gravity Goon", SoundEffect.BruteDeath)]
    [TestCase("Elite", SoundEffect.ChargerDeath)]
    [TestCase("Boss", SoundEffect.BruteDeath)]
    public void EachMobDiesWithItsOwnSound(string asset, SoundEffect expected)
    {
        EnemyDefinition definition = AssetDatabase.LoadAssetAtPath<EnemyDefinition>(
            $"Assets/Project/ScriptableObjects/Enemies/{asset}.asset");

        Assert.AreEqual(expected, definition.deathSound);
    }
}
