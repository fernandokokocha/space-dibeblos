using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class GreedEffects
{
    public const string GemHealingSource = "Gem healing";
    public const string GemPopDamageSource = "Gem pops";

    public static bool IsDoubleGem(float chance, float roll) =>
        roll < Mathf.Clamp01(chance);

    public static int HealingThreshold(int rank)
    {
        PerkCalibration perks = Calibration.Current.perks;
        int reductions = Mathf.Max(0, rank - 1);
        return Mathf.Max(perks.gemHealingMinimumThreshold,
            perks.gemHealingBaseThreshold - reductions * perks.gemHealingThresholdReduction);
    }

    public static bool OnGemPickedUp(Stats stats)
    {
        if (!stats || stats.gemHealingRanks <= 0)
            return false;

        stats.gemsTowardsHealing++;
        int threshold = HealingThreshold(stats.gemHealingRanks);
        if (stats.gemsTowardsHealing < threshold)
            return false;

        stats.gemsTowardsHealing -= threshold;
        Health health = stats.GetComponentInChildren<Health>();
        if (!health || health.currentHP >= health.maxHP)
            return false;

        float amount = health.maxHP * Calibration.Current.perks.gemHealingMaxHpShare;
        float before = health.currentHP;
        health.Heal(amount, GemHealingSource);
        if (health.currentHP <= before)
            return false;

        if (health.messageManager)
            health.messageManager.SpawnHealingMessage(health.currentHP - before);
        return true;
    }

    public static int PopGem(Stats stats, bool isDouble)
    {
        if (!stats || stats.gemPopDamage <= 0f) return 0;

        float damage = stats.gemPopDamage * (isDouble
            ? Calibration.Current.perks.doubleGemPopMultiplier
            : 1f);
        float radius = Calibration.Current.perks.gemPopRadius *
            ControlEffects.AreaMultiplier(AreaEffect.GemPop, stats.area);
        Collider2D[] colliders = Physics2D.OverlapCircleAll(stats.transform.position, radius);
        var hitMobs = new HashSet<Transform>();
        int hitCount = 0;
        foreach (Collider2D collider in colliders)
        {
            if (!collider.CompareTag("MobsToPlayer")) continue;
            Transform mob = collider.transform.parent ? collider.transform.parent : collider.transform;
            if (!hitMobs.Add(mob)) continue;
            if (PoliticianSwitchRuntime.Protects(mob.GetComponent<Mob>())) continue;
            Health health = mob.GetComponentInChildren<Health>();
            if (!health || health.currentHP <= 0f) continue;
            health.DealDamage(-Mathf.Min(damage, health.currentHP), null, GemPopDamageSource);
            hitCount++;
        }

        if (Application.isPlaying)
            CreatePopVisual(stats.transform.position, radius);
        return hitCount;
    }

    private static void CreatePopVisual(Vector2 center, float radius)
    {
        GameObject visual = new GameObject("Gem Pop");
        visual.transform.position = center;
        visual.transform.localScale = Vector3.one * radius * 2f;
        SpriteRenderer renderer = visual.AddComponent<SpriteRenderer>();
        renderer.sprite = ShrineArt.CircleSprite;
        Color color = PerkSchoolVisuals.SchoolColor(PerkSchool.Greed);
        color.a = .8f;
        renderer.color = color;
        DrawOrder.Put(renderer, DrawOrder.Effects);
        visual.AddComponent<GemPopVisual>().Setup(renderer);
    }
}

public sealed class GemPopVisual : MonoBehaviour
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
