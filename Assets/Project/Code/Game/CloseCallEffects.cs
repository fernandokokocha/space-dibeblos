using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class CloseCallEffects
{
    public const string DamageSource = "Close Call";

    public static float DamageMultiplier(int ranks)
    {
        if (ranks <= 0) return 0f;
        return Calibration.Current.perks.closeCallMovementSpeedBaseMultiplier +
            (ranks - 1) * Calibration.Current.perks.closeCallMovementSpeedMultiplierPerPick;
    }

    public static void Trigger(Stats stats, Vector2 playerPosition, Health attacker)
    {
        if (!stats || stats.closeCallRanks <= 0)
            return;

        Health target = ResolveTarget(playerPosition, attacker,
            Object.FindObjectsOfType<Health>());
        if (!target)
            return;

        float damage = stats.movementSpeed * DamageMultiplier(stats.closeCallRanks) *
            stats.closeCallStrengthMultiplier;
        target.DealDamage(-Mathf.Min(damage, target.currentHP), null, DamageSource);
        CreateZap(playerPosition, target.transform.position);
    }

    public static Health ResolveTarget(Vector2 playerPosition, Health attacker,
        IEnumerable<Health> candidates)
    {
        if (AvailableMob(attacker))
            return attacker;

        return (candidates ?? Enumerable.Empty<Health>())
            .Where(AvailableMob)
            .OrderBy(candidate => Vector2.SqrMagnitude((Vector2)candidate.transform.position - playerPosition))
            .FirstOrDefault();
    }

    private static bool AvailableMob(Health health) =>
        health && health.currentHP > 0f && health.gameObject.activeInHierarchy &&
        health.GetComponentInParent<Mob>() &&
        !PoliticianSwitchRuntime.Protects(health.GetComponentInParent<Mob>());

    private static void CreateZap(Vector2 start, Vector2 end)
    {
        if (!Application.isPlaying)
            return;

        GameObject zap = new GameObject("Close Call Zap");
        LineRenderer line = zap.AddComponent<LineRenderer>();
        line.positionCount = 2;
        line.SetPosition(0, start);
        line.SetPosition(1, end);
        line.useWorldSpace = true;
        line.startWidth = Calibration.Current.perks.closeCallZapStartWidth;
        line.endWidth = Calibration.Current.perks.closeCallZapEndWidth;
        line.numCapVertices = 2;
        DrawOrder.Put(line, DrawOrder.Effects);
        line.sharedMaterial = new Material(Shader.Find("Sprites/Default"));
        line.startColor = Color.cyan;
        line.endColor = Color.magenta;
        zap.AddComponent<CloseCallZapFade>().Setup(line.sharedMaterial);
    }
}

public sealed class CloseCallZapFade : MonoBehaviour
{
    private Material material;

    public void Setup(Material lineMaterial)
    {
        material = lineMaterial;
        StartCoroutine(Fade());
    }

    private IEnumerator Fade()
    {
        LineRenderer line = GetComponent<LineRenderer>();
        Color start = line.startColor;
        Color end = line.endColor;
        float duration = Mathf.Max(0.01f, Calibration.Current.perks.closeCallVisualDuration);
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float alpha = 1f - Mathf.Clamp01(elapsed / duration);
            line.startColor = new Color(start.r, start.g, start.b, alpha);
            line.endColor = new Color(end.r, end.g, end.b, alpha);
            yield return null;
        }
        Destroy(material);
        Destroy(gameObject);
    }
}
