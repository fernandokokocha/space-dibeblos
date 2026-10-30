using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class ControlEffects
{
    public const string ShockwaveDamageSource = "Shockwave";

    public static float AreaMultiplier(float area) => 1f + Mathf.Max(0f, area);

    public static float AuraRadius(float area) =>
        Calibration.Current.perks.slowAuraRadius * AreaMultiplier(area);

    public static float ShockwaveRadius(float area) =>
        Calibration.Current.perks.shockwaveRadius * AreaMultiplier(area);

    public static float ShockwaveDamagePerMob(int caughtMobCount, float strengthMultiplier)
    {
        int crowd = Mathf.Clamp(caughtMobCount, 0,
            Calibration.Current.perks.shockwaveDamageMobCap);
        return Calibration.Current.perks.shockwaveDamagePerMob * crowd *
            Mathf.Max(1f, strengthMultiplier);
    }

    public static void ApplyShockwaveHit(Stats stats, Mob mob, float damage)
    {
        if (!mob || damage <= 0f) return;
        Health health = mob.myHealth ? mob.myHealth : mob.GetComponentInChildren<Health>();
        if (!health) return;

        health.DealDamage(-damage, null, ShockwaveDamageSource);
        if (health.currentHP > 0f)
            TryFreeze(stats, mob);
    }

    public static bool ShouldFreeze(float roll, float chance) =>
        Mathf.Clamp01(roll) < Mathf.Clamp01(chance);

    public static bool TryFreeze(Stats stats, Mob mob)
    {
        if (!stats || !mob || stats.freezeChance <= 0f ||
            !ShouldFreeze(Random.value, stats.freezeChance))
            return false;

        mob.FreezeFor(Calibration.Current.perks.freezeDuration);
        RunTelemetryRecorder.Active?.RecordPerkFreeze();
        return true;
    }

    public static float MovementMultiplier(float distance, float radius, float slowFraction)
    {
        if (distance > Mathf.Max(0f, radius)) return 1f;
        return Mathf.Clamp01(1f - Mathf.Max(0f, slowFraction));
    }

    public static Vector2 PushDestination(Vector2 mobPosition, Vector2 origin, float distance)
    {
        Vector2 direction = mobPosition - origin;
        if (direction.sqrMagnitude < 0.0001f) direction = Vector2.right;
        return mobPosition + direction.normalized * Mathf.Max(0f, distance);
    }

    public static Vector2 AnimatedPushPosition(Vector2 start, Vector2 origin, float distance,
        float progress)
    {
        return Vector2.Lerp(start, PushDestination(start, origin, distance),
            Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(progress)));
    }

    public static bool RingHasReached(float mobDistance, float ringRadius) =>
        Mathf.Max(0f, mobDistance) <= Mathf.Max(0f, ringRadius);
}

public sealed class ShockwaveClock
{
    private readonly float interval;
    private float nextFire;

    public ShockwaveClock(float startedAt, float interval)
    {
        this.interval = Mathf.Max(0.01f, interval);
        nextFire = startedAt + this.interval;
    }

    public bool Tick(float now)
    {
        if (now < nextFire) return false;
        nextFire = now + interval;
        return true;
    }
}

[DisallowMultipleComponent]
public sealed class SlowAuraRuntime : MonoBehaviour
{
    private GameObject visual;
    private Texture2D texture;
    private Sprite sprite;

    private Stats stats;

    public float WorldRadius => ControlEffects.AuraRadius(stats ? stats.area : 0f);

    private void Awake()
    {
        stats = GetComponent<Stats>();
        CreateVisual();
    }

    private void LateUpdate()
    {
        if (visual)
        {
            visual.transform.position = transform.position;
            visual.transform.localScale = Vector3.one * WorldRadius * 2f;
        }
    }

    private void CreateVisual()
    {
        const int size = 64;
        texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        texture.name = "Control Slow Aura";
        texture.filterMode = FilterMode.Bilinear;
        texture.wrapMode = TextureWrapMode.Clamp;
        Color school = PerkSchoolVisuals.SchoolColor(PerkSchool.Bulk);
        Color fill = new Color(school.r, school.g, school.b,
            Calibration.Current.perks.slowAuraVisualAlpha);
        Color edge = new Color(school.r, school.g, school.b, Mathf.Min(1f, fill.a * 3f));
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float distance = Vector2.Distance(new Vector2(x, y), Vector2.one * (size - 1) * .5f) /
                    (size * .5f);
                Color color = distance <= .91f ? fill :
                    distance <= 1f ? Color.Lerp(edge, Color.clear, (distance - .91f) / .09f) : Color.clear;
                texture.SetPixel(x, y, color);
            }
        }
        texture.Apply();

        sprite = Sprite.Create(texture, new Rect(0f, 0f, size, size), Vector2.one * .5f, size);
        sprite.name = "Control Slow Aura";
        visual = new GameObject("Control Slow Aura Radius");
        visual.transform.position = transform.position;
        visual.transform.localScale = Vector3.one * WorldRadius * 2f;
        SpriteRenderer renderer = visual.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.sortingLayerName = "Bullet";
        renderer.sortingOrder = -20;
    }

    private void OnDestroy()
    {
        DestroyOwned(visual);
        DestroyOwned(sprite);
        DestroyOwned(texture);
    }

    private static void DestroyOwned(Object owned)
    {
        if (!owned) return;
        if (Application.isPlaying) Destroy(owned);
        else DestroyImmediate(owned);
    }
}

[DisallowMultipleComponent]
public sealed class ShockwaveRuntime : MonoBehaviour
{
    private sealed class PushedMob
    {
        public Mob mob;
        public Vector2 start;
        public Vector2 origin;
        public float startedAt;
        public bool struck;
    }

    private ShockwaveClock clock;
    private float strengthMultiplier = 1f;

    public void Initialize(float multiplier = 1f)
    {
        strengthMultiplier = Mathf.Max(1f, multiplier);
        clock = new ShockwaveClock(Time.time, Calibration.Current.perks.shockwaveInterval);
    }

    private void Update()
    {
        if (clock == null) Initialize();
        if (!clock.Tick(Time.time)) return;

        StartCoroutine(AnimateShockwave());
    }

    private IEnumerator AnimateShockwave()
    {
        Vector2 origin = transform.position;
        Stats stats = GetComponent<Stats>();
        float radius = ControlEffects.ShockwaveRadius(stats ? stats.area : 0f);
        var pushed = new List<PushedMob>();
        foreach (Mob mob in FindObjectsOfType<Mob>())
        {
            if (!mob || !mob.enabled) continue;
            Health health = mob.myHealth ? mob.myHealth : mob.GetComponentInChildren<Health>();
            if (!health || health.currentHP <= 0f) continue;
            float distance = Vector2.Distance(origin, mob.transform.position);
            if (!ControlEffects.RingHasReached(distance, radius)) continue;
            pushed.Add(new PushedMob
            {
                mob = mob,
                start = mob.transform.position,
                origin = origin,
                startedAt = Calibration.Current.perks.shockwaveVisualDuration *
                    distance / Mathf.Max(.01f, radius)
            });
        }
        float damagePerMob = ControlEffects.ShockwaveDamagePerMob(pushed.Count,
            strengthMultiplier);

        RunTelemetryRecorder.Active?.RecordShockwave();
        PlaySound(origin);
        GameObject ringObject = new GameObject("Control Shockwave");
        ringObject.transform.position = origin;
        LineRenderer ring = ringObject.AddComponent<LineRenderer>();
        const int segments = 48;
        ring.positionCount = segments + 1;
        ring.loop = true;
        ring.useWorldSpace = false;
        ring.startWidth = ring.endWidth = 0.14f;
        ring.sharedMaterial = new Material(Shader.Find("Sprites/Default"));
        ring.startColor = ring.endColor = new Color(0.2f, 0.86f, 1f, 0.9f);
        ring.sortingLayerName = "Bullet";
        ring.sortingOrder = 20;

        float duration = Calibration.Current.perks.shockwaveVisualDuration;
        float pushDuration = Calibration.Current.perks.shockwavePushDuration;
        float elapsed = 0f;
        while (elapsed < duration + pushDuration)
        {
            float previousElapsed = elapsed;
            elapsed += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsed / Mathf.Max(.01f, duration));
            float eased = Mathf.SmoothStep(0f, 1f, progress);
            float ringRadius = radius * eased;
            origin = transform.position;
            ringObject.transform.position = origin;

            if (previousElapsed < duration)
            {
                for (int i = 0; i <= segments; i++)
                {
                    float angle = i * Mathf.PI * 2f / segments;
                    ring.SetPosition(i, new Vector3(Mathf.Cos(angle), Mathf.Sin(angle)) * ringRadius);
                }

                Color ringColor = new Color(0.2f, 0.86f, 1f, 0.9f * (1f - progress * .7f));
                ring.startColor = ring.endColor = ringColor;
            }
            else
                ring.enabled = false;

            foreach (PushedMob target in pushed)
            {
                if (target.mob && !target.struck && elapsed >= target.startedAt)
                {
                    target.struck = true;
                    ControlEffects.ApplyShockwaveHit(stats, target.mob, damagePerMob);
                }
                if (target.mob && target.struck)
                    target.mob.SetWorldPosition(ControlEffects.AnimatedPushPosition(target.start,
                        target.origin, Calibration.Current.perks.shockwavePush * strengthMultiplier,
                        (elapsed - target.startedAt) / Mathf.Max(.01f, pushDuration)));
            }
            yield return null;
        }

        foreach (PushedMob target in pushed)
        {
            if (target.mob)
                target.mob.SetWorldPosition(ControlEffects.AnimatedPushPosition(target.start,
                    target.origin, Calibration.Current.perks.shockwavePush * strengthMultiplier, 1f));
        }

        Material material = ring.sharedMaterial;
        Destroy(ringObject);
        Destroy(material);
    }

    private static void PlaySound(Vector2 position)
    {
        GameObject soundObject = new GameObject("Shockwave Sound");
        soundObject.transform.position = position;
        AudioSource source = soundObject.AddComponent<AudioSource>();
        source.spatialBlend = 0f;
        float duration = SoundEffectPlayer.PlayOneShot(source, SoundEffect.Shockwave);
        Destroy(soundObject, Mathf.Max(0.1f, duration + 0.05f));
    }
}
