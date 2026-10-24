using UnityEngine;

public static class DogFetch
{
    public const float FetchRadius = 4f;
    public const float KnockbackDistance = 2f;

    public static Transform FindNextMob(Vector2 origin, Transform bittenMob, float maxDistance = FetchRadius)
    {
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

    public static float DamageForBite(float baseDamage, int biteIndex)
    {
        return baseDamage * (biteIndex == 0 ? 1f : 0.5f);
    }

    public static Vector2 KnockbackTarget(Vector2 mobPosition, Vector2 playerPosition,
        float distance = KnockbackDistance)
    {
        Vector2 awayFromPlayer = mobPosition - playerPosition;
        if (awayFromPlayer.sqrMagnitude <= Mathf.Epsilon)
            return mobPosition;

        return mobPosition + awayFromPlayer.normalized * distance;
    }

    public static bool ApplyKnockback(Transform mob, Vector2 playerPosition,
        float distance = KnockbackDistance)
    {
        Mob mobComponent = mob.GetComponent<Mob>();
        if (mobComponent && mobComponent.isBoss)
            return false;

        mob.position = KnockbackTarget(mob.position, playerPosition, distance);
        return true;
    }
}
