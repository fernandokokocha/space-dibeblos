using UnityEngine;

[CreateAssetMenu(menuName = "Dibeblos/Enemy Definition")]
public class EnemyDefinition : ScriptableObject
{
    public string displayName = "Enemy";

    [Header("Combat")]
    [Min(0.1f)] public float maxHealth = 1f;
    [Min(0f)] public float movementSpeed = 2f;
    [Min(0f)] public float contactDamage = 1f;
    [Min(0.05f)] public float contactCooldown = 0.3f;

    [Header("Rewards")]
    [Range(0f, 1f)] public float xpDropChance = 0.6f;
    [Range(0f, 1f)] public float upgradeDropChance;

    public void ApplyTo(Mob mob, Health health, DealDamage contactDamageDealer)
    {
        mob.speed = movementSpeed;
        mob.pGemXP = xpDropChance;
        mob.pGemUpgrade = upgradeDropChance;

        health.SetMaxHP(maxHealth);

        if (contactDamageDealer)
        {
            contactDamageDealer.damage = contactDamage;
            contactDamageDealer.damageCooldown = contactCooldown;
        }
    }

    public static int HitsToKill(float health, float damagePerHit)
    {
        if (health <= 0f)
            return 0;
        if (damagePerHit <= 0f)
            return int.MaxValue;

        return Mathf.CeilToInt(health / damagePerHit);
    }
}
