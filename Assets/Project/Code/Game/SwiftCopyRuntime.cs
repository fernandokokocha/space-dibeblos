using System.Linq;
using UnityEngine;

public class SwiftCopyRuntime : MonoBehaviour
{
    private Stats stats;
    private Health health;

    public Transform ActiveCopy { get; private set; }
    public float ExpiresAt { get; private set; }

    public void Initialize(Stats ownerStats)
    {
        stats = ownerStats;
        Health nextHealth = GetComponentInChildren<Health>();
        if (health == nextHealth) return;
        if (health) health.OnDamageDodged -= OnDamageDodged;
        health = nextHealth;
        if (health) health.OnDamageDodged += OnDamageDodged;
    }

    private void OnDestroy()
    {
        if (health) health.OnDamageDodged -= OnDamageDodged;
    }

    private void Update()
    {
        if (ActiveCopy && Time.time >= ExpiresAt)
            RemoveCopy();
    }

    private void OnDamageDodged(Health attacker)
    {
        if (!stats || stats.swiftCopyDuration <= 0f) return;
        MakeCopy(Time.time);
    }

    public void MakeCopy(float now)
    {
        RemoveCopy();
        GameObject copy = new GameObject("Swift dodge copy");
        copy.transform.position = transform.position;
        CopyAppearance(copy);
        ActiveCopy = copy.transform;
        ExpiresAt = now + stats.swiftCopyDuration;
        RunTelemetryRecorder.Active?.RecordCopy();
    }

    public Transform TargetForMob(Vector2 mobPosition, float now)
    {
        if (!ActiveCopy || now >= ExpiresAt) return transform;
        float radius = Calibration.Current.perks.swiftCopyAttractionRadius;
        return Vector2.Distance(mobPosition, ActiveCopy.position) <= radius
            ? ActiveCopy
            : transform;
    }

    public static Transform TargetFor(Transform player, Vector2 mobPosition, float now)
    {
        if (!player) return null;
        SwiftCopyRuntime runtime = player.GetComponent<SwiftCopyRuntime>();
        return runtime ? runtime.TargetForMob(mobPosition, now) : player;
    }

    private void CopyAppearance(GameObject copy)
    {
        SpriteRenderer[] renderers = GetComponentsInChildren<SpriteRenderer>();
        SpriteRenderer source = renderers.FirstOrDefault(renderer => renderer.CompareTag("Player"))
            ?? renderers.FirstOrDefault();
        if (!source) return;

        SpriteRenderer ghost = copy.AddComponent<SpriteRenderer>();
        ghost.sprite = source.sprite;
        ghost.flipX = source.flipX;
        ghost.flipY = source.flipY;
        ghost.drawMode = source.drawMode;
        ghost.size = source.size;
        ghost.sortingLayerID = source.sortingLayerID;
        ghost.sortingOrder = source.sortingOrder;
        Color color = source.color;
        color.a = Calibration.Current.perks.swiftCopyOpacity;
        ghost.color = color;
    }

    private void RemoveCopy()
    {
        if (!ActiveCopy) return;
        GameObject copy = ActiveCopy.gameObject;
        ActiveCopy = null;
        if (Application.isPlaying) Destroy(copy);
        else DestroyImmediate(copy);
    }
}
