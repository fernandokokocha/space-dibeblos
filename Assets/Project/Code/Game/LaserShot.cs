using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public struct LaserHit
{
    public Collider2D collider;
    public float distance;
    public float damageMultiplier;

    public LaserHit(Collider2D collider, float distance, float damageMultiplier)
    {
        this.collider = collider;
        this.distance = distance;
        this.damageMultiplier = damageMultiplier;
    }
}

public static class LaserShot
{
    public static readonly Color Color = new Color32(60, 232, 255, 255);
    public const float MainWidth = 0.2f;
    public const float SideWidth = 0.13f;
    public const float FadeDuration = 0.1f;

    private static int MaxHits => Calibration.Current.Weapon(Loadout.Laser).pierce + 1;
    private static float PiercingFactor(int weaponLevel) =>
        WeaponLevels.TraitValue(Loadout.Laser, weaponLevel);

    public static LaserHit[] FindHits(Vector2 origin, Vector2 direction, float range, float width,
        int weaponLevel = 1)
    {
        RaycastHit2D[] castHits = Physics2D.CircleCastAll(origin, width * 0.5f, direction.normalized, range);
        Array.Sort(castHits, (left, right) => left.distance.CompareTo(right.distance));

        var hits = new List<LaserHit>(MaxHits);
        var seenMobs = new HashSet<Transform>();
        foreach (RaycastHit2D castHit in castHits)
        {
            Collider2D collider = castHit.collider;
            if (!collider || !collider.CompareTag("MobsToPlayer")) continue;

            Transform mob = collider.transform.parent ? collider.transform.parent : collider.transform;
            if (!seenMobs.Add(mob)) continue;
            if (PoliticianSwitchRuntime.Protects(mob.GetComponent<Mob>())) continue;

            hits.Add(new LaserHit(collider, castHit.distance,
                Mathf.Pow(PiercingFactor(weaponLevel), hits.Count)));
            if (hits.Count == MaxHits) break;
        }

        return hits.ToArray();
    }

    public static float DamageForHit(float baseDamage, int hitIndex, float damageMultiplier = 1f,
        int weaponLevel = 1)
    {
        return baseDamage * Mathf.Pow(PiercingFactor(weaponLevel), hitIndex) * damageMultiplier;
    }

    public static void Fire(
        Vector2 origin,
        Vector2 direction,
        Stats stats,
        bool isMainProjectile,
        Transform player,
        MessageManager messageManager,
        float damageMultiplier = 1f,
        int weaponLevel = 1,
        bool isBigShot = false)
    {
        float width = isMainProjectile ? MainWidth : SideWidth;
        LaserHit[] hits = FindHits(origin, direction, stats.range, width, weaponLevel);
        Health playerHealth = player.GetChild(0).GetComponent<Health>();

        for (int i = 0; i < hits.Length; i++)
        {
            Health mobHealth = hits[i].collider.GetComponentInParent<Health>();
            if (!mobHealth && hits[i].collider.transform.parent)
                mobHealth = hits[i].collider.transform.parent.GetComponentInChildren<Health>();
            if (!mobHealth) continue;

            bool naturalCrit = UnityEngine.Random.Range(0f, 1f) < stats.critChance;
            Transform mobTransform = mobHealth.transform.parent ?
                mobHealth.transform.parent : mobHealth.transform;
            CritResult crit = CritResolver.Resolve(mobTransform, naturalCrit,
                DamageForHit(stats.damage, i, damageMultiplier, weaponLevel) *
                    BigShot.DamageMultiplier(stats, isBigShot), stats.critMultiplier);
            float damage = crit.damage;

            Mob mob = mobHealth.GetComponentInParent<Mob>();
            float hitDamage = damage;
            float hpBeforeHit = mobHealth.currentHP;
            if (hpBeforeHit <= 0f) continue;
            float damageDealt = Mathf.Min(hitDamage, hpBeforeHit);
            mobHealth.DealDamage(-damageDealt, null, Loadout.Laser);
            CritResolver.RecordForcedCritBonus(crit, hpBeforeHit, mob);
            PrecisionEffects.AfterHit(stats, mobTransform,
                crit.isCrit, mobHealth.currentHP <= 0f, hitDamage);
            if (mobHealth.currentHP > 0f)
                ControlEffects.TryFreeze(stats, mob);
            BigShot.ApplyKnockback(stats, mobTransform, player.position, isBigShot);
            playerHealth.Heal(damageDealt * stats.lifesteal, Loadout.VampireFangs);
            if (crit.isCrit) messageManager.SpawnCritMessage(hits[i].collider.transform.position);
        }

        CreateVisual(origin, origin + direction.normalized * stats.range, width, isBigShot);
    }

    private static void CreateVisual(Vector2 start, Vector2 end, float width, bool isBigShot)
    {
        GameObject lineObject = new GameObject("Laser Line");
        LineRenderer line = lineObject.AddComponent<LineRenderer>();
        line.positionCount = 2;
        line.SetPosition(0, start);
        line.SetPosition(1, end);
        line.useWorldSpace = true;
        line.startWidth = width * BigShot.VisualScale(isBigShot);
        line.endWidth = width * 0.72f * BigShot.VisualScale(isBigShot);
        line.numCapVertices = 2;
        ConfigureVisualSorting(line);
        line.sharedMaterial = new Material(Shader.Find("Sprites/Default"));
        line.startColor = BigShot.Brighter(Color, isBigShot);
        line.endColor = BigShot.Brighter(Color, isBigShot);
        lineObject.AddComponent<LaserLineFade>().Setup(line.sharedMaterial,
            BigShot.Brighter(Color, isBigShot));
    }

    public static void ConfigureVisualSorting(LineRenderer line)
    {
        DrawOrder.Put(line, DrawOrder.Projectiles);
    }
}

public class LaserLineFade : MonoBehaviour
{
    private Material material;
    private Color color;

    public void Setup(Material material, Color color)
    {
        this.material = material;
        this.color = color;
        StartCoroutine(Fade());
    }

    private IEnumerator Fade()
    {
        LineRenderer line = GetComponent<LineRenderer>();
        float elapsed = 0f;
        while (elapsed < LaserShot.FadeDuration)
        {
            elapsed += Time.deltaTime;
            Color faded = color;
            faded.a = 1f - Mathf.Clamp01(elapsed / LaserShot.FadeDuration);
            line.startColor = faded;
            line.endColor = faded;
            yield return null;
        }

        Destroy(material);
        Destroy(gameObject);
    }
}
