using UnityEngine;

public static class BinzookaShot
{
    public static float Knockback(int weaponLevel, float perkKnockback = 0f) =>
        WeaponLevels.TraitValue(Loadout.Binzooka, weaponLevel) + Mathf.Max(0f, perkKnockback);

    public static bool ApplyKnockback(Stats stats, Transform mob, Vector2 playerPosition,
        int weaponLevel)
    {
        if (!mob) return false;
        float perkKnockback = stats ? stats.knockback : 0f;
        return ControlEffects.BeginPushSlide(mob.GetComponent<Mob>(), playerPosition,
            Knockback(weaponLevel, perkKnockback));
    }

    public static float ApplyImpact(Stats stats, Mob mob, Health health, float damage,
        Vector2 playerPosition, int weaponLevel)
    {
        if (!mob || !health || health.currentHP <= 0f) return 0f;
        float dealt = Mathf.Min(Mathf.Max(0f, damage), health.currentHP);
        health.DealDamage(-dealt, null, Loadout.Binzooka);
        ApplyKnockback(stats, mob.transform, playerPosition, weaponLevel);
        return dealt;
    }
}
