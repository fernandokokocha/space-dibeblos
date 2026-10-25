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
    [Min(1)] public int xpGemCount = 1;
    [Range(0f, 1f)] public float upgradeDropChance;
    public bool upgradeReplacesXp = true;

    [Header("Sound")]
    public SoundEffect deathSound;

    public void ApplyTo(Mob mob, Health health, DealDamage contactDamageDealer)
    {
        MobCalibration values = Calibration.Current.Mob(displayName);
        mob.speed = values.speed;
        mob.pGemXP = values.gemChance;
        mob.xpGemsPerDrop = Mathf.Max(1, values.gemsPerDrop);
        mob.pGemUpgrade = values.upgradeGemChance;
        mob.upgradeReplacesXp = values.upgradeReplacesGems;

        health.SetMaxHP(values.hp);

        if (contactDamageDealer)
        {
            contactDamageDealer.damage = values.damage;
            contactDamageDealer.damageCooldown = values.contactCooldown;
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
