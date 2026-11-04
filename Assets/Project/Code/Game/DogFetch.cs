using System.Collections.Generic;
using UnityEngine;

public static class DogFetch
{
    private static readonly HashSet<GameObject> fetchedProjectiles = new HashSet<GameObject>();

    public static float FetchRadius => Calibration.Current.Weapon(Loadout.DogLauncher).fetchRadius;
    public static float KnockbackDistance => Calibration.Current.Weapon(Loadout.DogLauncher).knockback;

    public static float FetchRadiusForArea(float area) =>
        FetchRadius * ControlEffects.AreaMultiplier(area);

    public static void BeginFetch(GameObject projectile)
    {
        if (projectile) fetchedProjectiles.Add(projectile);
    }

    public static void CancelFetch(GameObject projectile)
    {
        if (projectile) fetchedProjectiles.Remove(projectile);
    }

    public static void FinishFetch()
    {
        var projectiles = new GameObject[fetchedProjectiles.Count];
        fetchedProjectiles.CopyTo(projectiles);
        fetchedProjectiles.Clear();
        foreach (GameObject projectile in projectiles)
        {
            if (!projectile) continue;
            projectile.SetActive(false);
            if (Application.isPlaying)
                Object.Destroy(projectile);
            else
                Object.DestroyImmediate(projectile);
        }
    }

    public static Transform FindNextMob(Vector2 origin, Transform bittenMob, float maxDistance = -1f)
    {
        if (maxDistance < 0f) maxDistance = FetchRadius;
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Mob");
        Transform nearest = null;
        float nearestDistance = maxDistance;

        foreach (GameObject enemy in enemies)
        {
            Transform candidate = enemy.transform;
            if (candidate == bittenMob)
                continue;

            float distance = Vector2.Distance(origin, candidate.position);
            if (distance <= nearestDistance && (!nearest || distance < nearestDistance))
            {
                nearest = candidate;
                nearestDistance = distance;
            }
        }

        return nearest;
    }

    public static float DamageForBite(float baseDamage, int biteIndex, int weaponLevel = 1)
    {
        return baseDamage * (biteIndex == 0 ? 1f :
            WeaponLevels.TraitValue(Loadout.DogLauncher, weaponLevel));
    }

    public static Vector2 KnockbackTarget(Vector2 mobPosition, Vector2 playerPosition,
        float distance = -1f)
    {
        if (distance < 0f) distance = KnockbackDistance;
        Vector2 awayFromPlayer = mobPosition - playerPosition;
        if (awayFromPlayer.sqrMagnitude <= Mathf.Epsilon)
            return mobPosition;

        return mobPosition + awayFromPlayer.normalized * distance;
    }

    public static bool ApplyKnockback(Transform mob, Vector2 playerPosition,
        float distance = -1f)
    {
        if (distance < 0f) distance = KnockbackDistance;
        Mob mobComponent = mob.GetComponent<Mob>();
        if (mobComponent && mobComponent.isBoss)
            return false;

        mob.position = KnockbackTarget(mob.position, playerPosition, distance);
        return true;
    }
}
