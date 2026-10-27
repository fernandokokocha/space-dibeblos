using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class FirepowerEffects
{
    public const string DamageSource = "Leftover Zap";

    public static int AfterKill(Stats stats, Transform killedMob, float hitDamage, float hpBeforeHit)
    {
        if (!stats || !killedMob || stats.leftoverDamageShare <= 0f)
            return 0;

        float leftover = Mathf.Max(0f, hitDamage - hpBeforeHit);
        float jumpDamage = leftover * stats.leftoverDamageShare;
        Vector2 origin = killedMob.position;
        Transform excluded = killedMob;
        int jumpCount = 0;

        while (jumpDamage > 0f)
        {
            Health target = FindNearest(origin, excluded);
            if (!target)
                break;

            float hp = target.currentHP;
            Vector2 targetPosition = target.transform.position;
            target.DealDamage(-Mathf.Min(jumpDamage, hp), null, DamageSource);
            CreateZap(origin, targetPosition);
            jumpCount++;

            if (target.currentHP > 0f)
                break;

            origin = targetPosition;
            excluded = target.transform;
            jumpDamage = Mathf.Max(0f, jumpDamage - hp) * stats.leftoverDamageShare;
        }

        return jumpCount;
    }

    private static Health FindNearest(Vector2 origin, Transform excluded)
    {
        float range = Calibration.Current.perks.leftoverDamageRange;
        Collider2D[] colliders = Physics2D.OverlapCircleAll(origin, range);
        var seen = new HashSet<Health>();
        return colliders
            .Where(collider => collider.CompareTag("MobsToPlayer"))
            .Select(collider => collider.GetComponentInParent<Health>() ??
                (collider.transform.parent
                    ? collider.transform.parent.GetComponentInChildren<Health>()
                    : null))
            .Where(health => health && health.currentHP > 0f &&
                health.transform != excluded && seen.Add(health) &&
                Vector2.SqrMagnitude((Vector2)health.transform.position - origin) <= range * range)
            .OrderBy(health => Vector2.SqrMagnitude((Vector2)health.transform.position - origin))
            .FirstOrDefault();
    }

    private static void CreateZap(Vector2 start, Vector2 end)
    {
        if (!Application.isPlaying)
            return;

        GameObject zap = new GameObject("Leftover Damage Zap");
        LineRenderer line = zap.AddComponent<LineRenderer>();
        line.positionCount = 2;
        line.SetPosition(0, start);
        line.SetPosition(1, end);
        line.useWorldSpace = true;
        line.startWidth = Calibration.Current.perks.leftoverDamageZapStartWidth;
        line.endWidth = Calibration.Current.perks.leftoverDamageZapEndWidth;
        line.numCapVertices = 2;
        line.sortingLayerName = "Bullet";
        line.sharedMaterial = new Material(Shader.Find("Sprites/Default"));
        line.startColor = new Color(1f, .78f, .1f);
        line.endColor = new Color(1f, .22f, .05f);
        zap.AddComponent<FirepowerZapFade>().Setup(line.sharedMaterial);
    }
}

public sealed class FirepowerZapFade : MonoBehaviour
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
        float duration = Mathf.Max(.01f, Calibration.Current.perks.leftoverDamageVisualDuration);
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
