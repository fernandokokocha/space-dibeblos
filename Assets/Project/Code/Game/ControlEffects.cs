using UnityEngine;

public static class ControlEffects
{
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
public sealed class ShockwaveRuntime : MonoBehaviour
{
    private ShockwaveClock clock;

    public void Initialize()
    {
        clock = new ShockwaveClock(Time.time, Calibration.Current.perks.shockwaveInterval);
    }

    private void Update()
    {
        if (clock == null) Initialize();
        if (!clock.Tick(Time.time)) return;

        float radius = Calibration.Current.perks.shockwaveRadius;
        foreach (Mob mob in FindObjectsOfType<Mob>())
        {
            if (!mob || !mob.enabled || Vector2.Distance(transform.position, mob.transform.position) > radius)
                continue;
            mob.PushAway(transform.position, Calibration.Current.perks.shockwavePush);
        }

        CreateRing();
        RunTelemetryRecorder.Active?.RecordShockwave();
    }

    private void CreateRing()
    {
        GameObject ringObject = new GameObject("Control Shockwave");
        ringObject.transform.position = transform.position;
        LineRenderer ring = ringObject.AddComponent<LineRenderer>();
        const int segments = 48;
        ring.positionCount = segments + 1;
        ring.loop = true;
        ring.useWorldSpace = false;
        ring.startWidth = ring.endWidth = 0.14f;
        ring.sharedMaterial = new Material(Shader.Find("Sprites/Default"));
        ring.startColor = ring.endColor = new Color(0.2f, 0.86f, 1f, 0.9f);
        float radius = Calibration.Current.perks.shockwaveRadius;
        for (int i = 0; i <= segments; i++)
        {
            float angle = i * Mathf.PI * 2f / segments;
            ring.SetPosition(i, new Vector3(Mathf.Cos(angle), Mathf.Sin(angle)) * radius);
        }
        Object.Destroy(ring.sharedMaterial, Calibration.Current.perks.shockwaveVisualDuration);
        Object.Destroy(ringObject, Calibration.Current.perks.shockwaveVisualDuration);
    }
}
