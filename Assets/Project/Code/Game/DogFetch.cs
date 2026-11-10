using UnityEngine;

public static class DogFetch
{
    public static float FetchRadius => Calibration.Current.Weapon(Loadout.DogLauncher).fetchRadius;

    public static float FetchRadiusForArea(float area) =>
        FetchRadius * ControlEffects.AreaMultiplier(AreaEffect.DogLauncherFetch, area);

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
}
