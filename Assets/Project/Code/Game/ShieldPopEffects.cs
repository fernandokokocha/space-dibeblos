using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class ShieldPopEffects
{
    public const string DamageSource = "Shield pop";

    public static float Radius(float area) =>
        Calibration.Current.perks.shieldPopRadius * ControlEffects.AreaMultiplier(area);

    public static float Damage(float maxHp) =>
        Mathf.Max(0f, maxHp) * Calibration.Current.perks.shieldPopMaxHpMultiplier;

    public static bool ShouldPush(Mob mob) => mob && !mob.isBoss && !mob.isShrineGuard;

    public static void ApplyHit(Stats stats, Mob mob, float damage)
    {
        if (!mob || damage <= 0f) return;
        Health target = mob.myHealth ? mob.myHealth : mob.GetComponentInChildren<Health>();
        if (!target || target.currentHP <= 0f) return;

        target.DealDamage(-damage, null, DamageSource);
        if (target.currentHP > 0f)
            ControlEffects.TryFreeze(stats, mob);
    }

    public static void Trigger(MonoBehaviour host, Health playerHealth)
    {
        if (!host || !playerHealth) return;

        Stats stats = playerHealth.stats;
        Vector2 origin = playerHealth.transform.position;
        float radius = Radius(stats ? stats.area : 0f);
        float damage = Damage(playerHealth.maxHP);
        var targets = new List<Mob>();
        foreach (Mob mob in Object.FindObjectsOfType<Mob>())
        {
            if (!mob || !mob.enabled) continue;
            Health target = mob.myHealth ? mob.myHealth : mob.GetComponentInChildren<Health>();
            if (!target || target.currentHP <= 0f ||
                Vector2.Distance(origin, mob.transform.position) > radius)
                continue;
            targets.Add(mob);
        }

        if (Application.isPlaying)
            host.StartCoroutine(Animate(origin, stats, targets, radius, damage));
        else
            foreach (Mob mob in targets)
                ApplyHit(stats, mob, damage);
    }

    private sealed class Target
    {
        public Mob mob;
        public Health health;
        public Vector2 start;
        public float hitAt;
        public bool hit;
    }

    private static IEnumerator Animate(Vector2 origin, Stats stats, List<Mob> mobs,
        float radius, float damage)
    {
        float duration = Calibration.Current.perks.shockwaveVisualDuration;
        float pushDuration = Calibration.Current.perks.shockwavePushDuration;
        float bubbleRadius = Calibration.Current.Hero("Welder").shieldVisualRadius;
        var targets = new List<Target>();
        foreach (Mob mob in mobs)
        {
            if (!mob) continue;
            targets.Add(new Target
            {
                mob = mob,
                health = mob.myHealth ? mob.myHealth : mob.GetComponentInChildren<Health>(),
                start = mob.transform.position,
                hitAt = duration * Mathf.Clamp01((Vector2.Distance(origin, mob.transform.position) -
                    bubbleRadius) / Mathf.Max(.01f, radius - bubbleRadius))
            });
        }

        GameObject ringObject = new GameObject("Shield Pop");
        ringObject.transform.position = origin;
        LineRenderer ring = ringObject.AddComponent<LineRenderer>();
        const int segments = 48;
        ring.positionCount = segments + 1;
        ring.loop = true;
        ring.useWorldSpace = false;
        ring.startWidth = ring.endWidth = 0.14f;
        ring.sharedMaterial = new Material(Shader.Find("Sprites/Default"));
        ring.sortingLayerName = "Bullet";
        ring.sortingOrder = 20;

        float elapsed = 0f;
        while (elapsed < duration + pushDuration)
        {
            elapsed += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsed / Mathf.Max(.01f, duration));
            float ringRadius = Mathf.Lerp(bubbleRadius, radius,
                Mathf.SmoothStep(0f, 1f, progress));
            for (int i = 0; i <= segments; i++)
            {
                float angle = i * Mathf.PI * 2f / segments;
                ring.SetPosition(i, new Vector3(Mathf.Cos(angle), Mathf.Sin(angle)) * ringRadius);
            }
            Color cyan = new Color32(90, 225, 255, 230);
            Color violet = new Color32(130, 115, 255, 230);
            Color color = Color.Lerp(cyan, violet, progress);
            color.a *= 1f - progress * .7f;
            ring.startColor = ring.endColor = color;
            if (elapsed >= duration) ring.enabled = false;

            foreach (Target target in targets)
            {
                if (!target.mob) continue;
                if (!target.hit && elapsed >= target.hitAt)
                {
                    target.hit = true;
                    ApplyHit(stats, target.mob, damage);
                }
                if (target.hit && target.health && target.health.currentHP > 0f &&
                    ShouldPush(target.mob))
                {
                    float pushedFor = (elapsed - target.hitAt) / Mathf.Max(.01f, pushDuration);
                    target.mob.SetWorldPosition(ControlEffects.AnimatedPushPosition(target.start,
                        origin, Calibration.Current.perks.shieldPopPush, pushedFor));
                }
            }
            yield return null;
        }

        Material material = ring.sharedMaterial;
        Object.Destroy(ringObject);
        Object.Destroy(material);
    }
}
