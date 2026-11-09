using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class PrecisionEffects
{
    public const string PopDamageSource = "Crit-kill Pop";
    public const string CritHealingSource = "Crit healing";

    public static void AfterHit(Stats stats, Transform mob, bool isCritical, bool killed,
        float hitDamage)
    {
        if (!stats || !mob || !isCritical) return;

        TryHealFromCrit(stats);

        Vector2 hitPosition = mob.position;

        if (!killed || stats.critKillPopDamageShare <= 0f) return;
        Pop(hitPosition, mob, Mathf.Max(0f, hitDamage) *
            stats.critKillPopDamageShare,
            Calibration.Current.perks.critPopRadius *
            ControlEffects.AreaMultiplier(AreaEffect.CritKillPop, stats.area));
    }

    public static bool TryHealFromCrit(Stats stats)
    {
        if (!stats || stats.critHealingRanks <= 0)
            return false;

        Health health = stats.GetComponentInChildren<Health>();
        if (!health || health.currentHP >= health.maxHP)
            return false;

        float before = health.currentHP;
        float amount = health.maxHP * Calibration.Current.perks.critHealMaxHpSharePerLevel *
            stats.critHealingRanks;
        health.Heal(amount, CritHealingSource);
        float healed = health.currentHP - before;
        if (healed <= 0f)
            return false;

        if (health.messageManager)
            health.messageManager.AccumulateCritHealing(healed);
        return true;
    }

    public static int Pop(Vector2 center, Transform killedMob, float damage, float radius)
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(center, radius);
        var hitMobs = new HashSet<Transform>();
        int hitCount = 0;

        foreach (Collider2D collider in colliders)
        {
            if (!collider.CompareTag("MobsToPlayer")) continue;
            Transform mob = collider.transform.parent ? collider.transform.parent : collider.transform;
            if (mob == killedMob || !hitMobs.Add(mob)) continue;
            if (PoliticianSwitchRuntime.Protects(mob.GetComponent<Mob>())) continue;

            Health health = mob.GetComponentInChildren<Health>();
            if (!health || health.currentHP <= 0f) continue;
            health.DealDamage(-Mathf.Min(damage, health.currentHP), null, PopDamageSource);
            hitCount++;
        }

        if (Application.isPlaying)
            CreateVisual(center, radius);
        return hitCount;
    }

    private static void CreateVisual(Vector2 center, float radius)
    {
        GameObject visual = new GameObject("Crit-kill Pop");
        visual.transform.position = center;
        visual.transform.localScale = Vector3.one * radius * 2f;
        SpriteRenderer renderer = visual.AddComponent<SpriteRenderer>();
        renderer.sprite = ShrineArt.CircleSprite;
        renderer.color = new Color(1f, .28f, .72f, .8f);
        DrawOrder.Put(renderer, DrawOrder.Effects);
        visual.AddComponent<CritPopVisual>().Setup(renderer);
    }
}

public sealed class CritPopVisual : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;

    public void Setup(SpriteRenderer target)
    {
        spriteRenderer = target;
        StartCoroutine(Fade());
    }

    private IEnumerator Fade()
    {
        float duration = Mathf.Max(.01f, Calibration.Current.perks.critPopVisualDuration);
        Vector3 fullScale = transform.localScale;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsed / duration);
            transform.localScale = fullScale * Mathf.Lerp(.35f, 1f, progress);
            Color color = spriteRenderer.color;
            color.a = .8f * (1f - progress);
            spriteRenderer.color = color;
            yield return null;
        }
        Destroy(gameObject);
    }
}
