using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class BlastEffects
{
    public static float Radius(float area, AreaEffect areaEffect)
        => Calibration.Current.perks.shockwaveRadius *
            ControlEffects.AreaMultiplier(areaEffect, area);

    public static bool Contains(Vector2 origin, Vector2 position, float radius) =>
        Vector2.Distance(origin, position) <= Mathf.Max(0f, radius);

    public static bool ShouldPush(Mob mob) => mob && !mob.isBoss && !mob.isShrineGuard;

    public static bool ApplyHit(Stats stats, Mob mob, float damage, string damageSource)
    {
        if (!mob || damage <= 0f || PoliticianSwitchRuntime.Protects(mob)) return false;
        Health health = HealthOf(mob);
        if (!health || health.currentHP <= 0f) return false;

        health.DealDamage(-damage, null, damageSource);
        if (health.currentHP <= 0f) return false;
        ControlEffects.TryFreeze(stats, mob);
        return true;
    }

    public static int ApplyBurst(Stats stats, Vector2 origin, float radius,
        System.Func<int, float> damageForMobCount, string damageSource, IEnumerable<Mob> mobs)
    {
        var targets = new List<Mob>();
        foreach (Mob mob in mobs)
        {
            if (!mob || !mob.enabled || PoliticianSwitchRuntime.Protects(mob) ||
                !Contains(origin, mob.transform.position, radius))
                continue;
            Health health = HealthOf(mob);
            if (health && health.currentHP > 0f) targets.Add(mob);
        }

        float damage = Mathf.Max(0f, damageForMobCount(targets.Count));
        foreach (Mob mob in targets)
        {
            if (ApplyHit(stats, mob, damage, damageSource) && ShouldPush(mob))
                ControlEffects.BeginPushSlide(mob, origin,
                    Calibration.Current.perks.shockwavePush);
        }
        return targets.Count;
    }

    public static void Play(MonoBehaviour host, Vector2 origin, float radius)
    {
        RunTelemetryRecorder.Active?.RecordBlast();
        if (!host || !Application.isPlaying) return;
        host.StartCoroutine(FadeRing(origin, radius));
        PlaySound(origin);
    }

    private static Health HealthOf(Mob mob) =>
        mob.myHealth ? mob.myHealth : mob.GetComponentInChildren<Health>();

    private static IEnumerator FadeRing(Vector2 origin, float radius)
    {
        GameObject ringObject = new GameObject("Blast");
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

        float duration = Calibration.Current.perks.shockwaveVisualDuration;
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

    private static void PlaySound(Vector2 position)
    {
        GameObject soundObject = new GameObject("Blast Sound");
        soundObject.transform.position = position;
        AudioSource source = soundObject.AddComponent<AudioSource>();
        source.spatialBlend = 0f;
        float duration = SoundEffectPlayer.PlayOneShot(source, SoundEffect.Shockwave);
        Object.Destroy(soundObject, Mathf.Max(0.1f, duration + 0.05f));
    }
}

public static class ShieldPopEffects
{
    public const string DamageSource = "Shield pop";

    public static float Radius(float area) =>
        BlastEffects.Radius(area, AreaEffect.WelderShieldPop);

    public static float Damage(float maxHp) =>
        Mathf.Max(0f, maxHp) * Calibration.Current.perks.shieldPopMaxHpMultiplier;

    public static bool ShouldPush(Mob mob) => BlastEffects.ShouldPush(mob);

    public static void ApplyHit(Stats stats, Mob mob, float damage)
        => BlastEffects.ApplyHit(stats, mob, damage, DamageSource);

    public static void Trigger(MonoBehaviour host, Health playerHealth)
    {
        if (!host || !playerHealth) return;

        Stats stats = playerHealth.stats;
        Vector2 origin = stats ? stats.transform.position : host.transform.position;
        float radius = Radius(stats ? stats.area : 0f);
        ApplyBurst(stats, origin, radius, Damage(playerHealth.maxHP),
            Object.FindObjectsOfType<Mob>());
        BlastEffects.Play(host, origin, radius);
    }

    public static int ApplyBurst(Stats stats, Vector2 origin, float radius, float damage,
        IEnumerable<Mob> mobs) =>
        BlastEffects.ApplyBurst(stats, origin, radius, ignored => damage, DamageSource, mobs);
}
