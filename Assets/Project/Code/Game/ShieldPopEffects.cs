using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class ShieldPopEffects
{
    public const string DamageSource = "Shield pop";

    public static float Radius(float area) =>
        Calibration.Current.perks.shieldPopRadius *
        ControlEffects.AreaMultiplier(AreaEffect.WelderShieldPop, area);

    public static float Damage(float maxHp) =>
        Mathf.Max(0f, maxHp) * Calibration.Current.perks.shieldPopMaxHpMultiplier;

    public static bool ShouldPush(Mob mob) => mob && !mob.isBoss && !mob.isShrineGuard;

    public static void ApplyHit(Stats stats, Mob mob, float damage)
    {
        if (!mob || damage <= 0f || PoliticianSwitchRuntime.Protects(mob)) return;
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
        Vector2 origin = stats ? stats.transform.position : host.transform.position;
        float radius = Radius(stats ? stats.area : 0f);
        float damage = Damage(playerHealth.maxHP);
        ApplyBurst(stats, origin, radius, damage, Object.FindObjectsOfType<Mob>());

        if (Application.isPlaying)
            host.StartCoroutine(FadeFlash(origin, radius));
    }

    public static int ApplyBurst(Stats stats, Vector2 origin, float radius, float damage,
        IEnumerable<Mob> mobs)
    {
        int hitCount = 0;
        foreach (Mob mob in mobs)
        {
            if (!mob || !mob.enabled || PoliticianSwitchRuntime.Protects(mob) ||
                !ControlEffects.BurstContains(origin, mob.transform.position, radius))
                continue;
            Health health = mob.myHealth ? mob.myHealth : mob.GetComponentInChildren<Health>();
            if (!health || health.currentHP <= 0f) continue;

            hitCount++;
            ApplyHit(stats, mob, damage);
            if (health.currentHP > 0f && ShouldPush(mob))
                ControlEffects.BeginPushSlide(mob, origin,
                    Calibration.Current.perks.shieldPopPush);
        }
        return hitCount;
    }

    private static IEnumerator FadeFlash(Vector2 origin, float radius)
    {
        float duration = Calibration.Current.perks.shockwaveVisualDuration;
        GameObject ringObject = new GameObject("Shield Pop");
        ringObject.transform.position = origin;
        LineRenderer ring = ringObject.AddComponent<LineRenderer>();
        const int segments = 48;
        ring.positionCount = segments + 1;
        ring.loop = true;
        ring.useWorldSpace = false;
        ring.startWidth = ring.endWidth = 0.14f;
        ring.sharedMaterial = new Material(Shader.Find("Sprites/Default"));
        DrawOrder.Put(ring, DrawOrder.Effects);
        for (int i = 0; i <= segments; i++)
        {
            float angle = i * Mathf.PI * 2f / segments;
            ring.SetPosition(i, new Vector3(Mathf.Cos(angle), Mathf.Sin(angle)) * radius);
        }

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsed / Mathf.Max(.01f, duration));
            Color cyan = new Color32(90, 225, 255, 230);
            Color violet = new Color32(130, 115, 255, 230);
            Color color = Color.Lerp(cyan, violet, progress);
            color.a *= 1f - progress;
            ring.startColor = ring.endColor = color;
            yield return null;
        }

        Material material = ring.sharedMaterial;
        Object.Destroy(ringObject);
        Object.Destroy(material);
    }
}
