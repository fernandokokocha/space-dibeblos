using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed class DeveloperDuckMark : MonoBehaviour
{
    [NonSerialized] public bool active;
    [NonSerialized] public float damageMultiplier = 1f;
}

public sealed class PrecisionHitCounter : MonoBehaviour
{
    [NonSerialized] public int hits;
}

public struct CritResult
{
    public bool isCrit;
    public bool forcedByDuck;
    public bool forcedByFirstHits;
    public float baseDamage;
    public float damage;
}

public static class CritResolver
{
    public const string DuckSource = "Rubber duck";
    public const string FirstHitsSource = "First hits";

    public static CritResult Resolve(Transform mob, bool naturalCrit, float baseDamage,
        float critMultiplier, int guaranteedFirstCritHits = 0)
    {
        bool firstHit = IsGuaranteedFirstHit(mob, guaranteedFirstCritHits);
        DeveloperDuckMark duck = mob
            ? mob.GetComponents<DeveloperDuckMark>().FirstOrDefault(value => value.active)
            : null;
        bool marked = duck;
        bool forcedByFirstHits = firstHit && !naturalCrit;
        bool forcedByDuck = marked && !naturalCrit && !forcedByFirstHits;
        bool isCrit = naturalCrit || forcedByFirstHits || forcedByDuck;
        return new CritResult
        {
            isCrit = isCrit,
            forcedByDuck = forcedByDuck,
            forcedByFirstHits = forcedByFirstHits,
            baseDamage = Mathf.Max(0f, baseDamage),
            damage = Mathf.Max(0f, baseDamage) * (isCrit ? Mathf.Max(1f, critMultiplier) : 1f) *
                (marked ? Mathf.Max(1f, duck.damageMultiplier) : 1f)
        };
    }

    private static bool IsGuaranteedFirstHit(Transform mob, int guaranteedHits)
    {
        if (!mob || guaranteedHits <= 0)
            return false;
        PrecisionHitCounter counter = mob.GetComponent<PrecisionHitCounter>();
        if (!counter) counter = mob.gameObject.AddComponent<PrecisionHitCounter>();
        bool guaranteed = counter.hits < guaranteedHits;
        counter.hits++;
        return guaranteed;
    }

    public static void RecordForcedCritBonus(CritResult result, float hpBeforeHit, Mob mob)
    {
        string source = result.forcedByFirstHits ? FirstHitsSource :
            result.forcedByDuck ? DuckSource : null;
        if (source == null)
            return;
        float targetMultiplier = mob ? mob.DamageTakenMultiplier : 1f;
        float normalDamageDealt = Mathf.Min(result.baseDamage * targetMultiplier,
            Mathf.Max(0f, hpBeforeHit));
        float critDamageDealt = Mathf.Min(result.damage * targetMultiplier,
            Mathf.Max(0f, hpBeforeHit));
        RunTelemetryRecorder.Active?.RecordForcedCrit(source,
            critDamageDealt - normalDamageDealt);
    }
}

[DisallowMultipleComponent]
public sealed class DeveloperDuckRuntime : MonoBehaviour
{
    private const string SpriteResource = "HeroPerks/DeveloperDuck";

    private Stats stats;
    private HeroCalibration values;
    private Mob target;
    private DeveloperDuckMark mark;
    private Transform visual;
    private Coroutine hop;
    private bool hasAssignment;
    private float damageMultiplier = 1f;

    public static DeveloperDuckRuntime AddForHero(GameObject player, Stats playerStats, string hero,
        int level = 1)
    {
        if (!player || hero != "Developer")
            return null;
        DeveloperDuckRuntime runtime = player.AddComponent<DeveloperDuckRuntime>();
        runtime.Initialize(playerStats, level);
        return runtime;
    }

    public void Initialize(Stats playerStats, int level = 1)
    {
        stats = playerStats;
        values = Calibration.Current.Hero("Developer");
        damageMultiplier = 1f + HeroLevels.PerkValue("Developer", level);
        CreateVisual();
    }

    public static Sprite LoadDuckSprite() => Resources.Load<Sprite>(SpriteResource);

    private void Update()
    {
        if (!stats || values == null)
            return;
        Camera camera = Camera.main;
        if (target && ShouldKeepTarget(target, IsOnScreen(target.transform.position, camera)))
        {
            if (hop == null) visual.position = DuckPosition(target.transform);
            return;
        }

        bool needsHopHome = hasAssignment;
        ClearMark();
        Mob[] candidates = EligibleCandidates(transform.position, stats.range,
            FindObjectsOfType<Mob>()).Where(mob => IsOnScreen(mob.transform.position, camera)).ToArray();
        if (candidates.Length > 0)
            MoveTo(candidates[UnityEngine.Random.Range(0, candidates.Length)]);
        else if (needsHopHome)
            MoveTo(null);
        else if (hop == null)
            visual.position = DuckPosition(transform);
    }

    private void OnDestroy()
    {
        ClearMark();
        if (visual) Destroy(visual.gameObject);
    }

    public static bool ShouldKeepTarget(Mob mob, bool isOnScreen)
    {
        if (!mob || !mob.enabled || mob.isBoss || !isOnScreen)
            return false;
        Health health = mob.GetComponentInChildren<Health>();
        return health && health.currentHP > 0f;
    }

    public static Mob[] EligibleCandidates(Vector2 heroPosition, float attackRange,
        IEnumerable<Mob> mobs)
    {
        if (mobs == null)
            return new Mob[0];
        float rangeSquared = Mathf.Max(0f, attackRange) * Mathf.Max(0f, attackRange);
        return mobs.Where(mob => mob && mob.enabled && !mob.isBoss &&
            IsAlive(mob) && ((Vector2)mob.transform.position - heroPosition).sqrMagnitude <= rangeSquared)
            .ToArray();
    }

    private static bool IsAlive(Mob mob)
    {
        Health health = mob.GetComponentInChildren<Health>();
        return health && health.currentHP > 0f;
    }

    private void MoveTo(Mob next)
    {
        target = next;
        hasAssignment = target;
        if (target)
        {
            mark = target.gameObject.AddComponent<DeveloperDuckMark>();
            mark.active = true;
            mark.damageMultiplier = damageMultiplier;
        }
        Transform destination = target ? target.transform : transform;
        if (hop != null) StopCoroutine(hop);
        hop = StartCoroutine(HopTo(destination));
    }

    private void ClearMark()
    {
        target = null;
        if (!mark) return;
        mark.active = false;
        Destroy(mark);
        mark = null;
    }

    private void CreateVisual()
    {
        GameObject duck = new GameObject("Developer's Rubber Duck");
        visual = duck.transform;
        visual.position = DuckPosition(transform);
        visual.localScale = Vector3.one * values.duckSpriteScale;
        SpriteRenderer renderer = duck.AddComponent<SpriteRenderer>();
        renderer.sprite = LoadDuckSprite();
        renderer.sortingLayerName = "Bullet";
        renderer.sortingOrder = 5;
    }

    private IEnumerator HopTo(Transform destination)
    {
        Vector3 start = visual.position;
        float elapsed = 0f;
        float duration = Mathf.Max(0f, values.duckHopDuration);
        if (duration == 0f)
        {
            visual.position = DuckPosition(destination ? destination : transform);
            hop = null;
            yield break;
        }
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsed / duration);
            Vector3 end = DuckPosition(destination ? destination : transform);
            visual.position = Vector3.Lerp(start, end, progress) +
                Vector3.up * (Mathf.Sin(progress * Mathf.PI) * values.duckHopHeight);
            yield return null;
        }
        visual.position = DuckPosition(destination ? destination : transform);
        hop = null;
    }

    private Vector3 DuckPosition(Transform owner) =>
        owner.position + Vector3.up * values.duckOffsetY;

    private static bool IsOnScreen(Vector3 worldPosition, Camera camera)
    {
        if (!camera) return false;
        Vector3 viewport = camera.WorldToViewportPoint(worldPosition);
        return viewport.z > 0f && viewport.x >= 0f && viewport.x <= 1f &&
            viewport.y >= 0f && viewport.y <= 1f;
    }
}
