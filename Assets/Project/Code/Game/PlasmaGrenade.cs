using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlasmaGrenade : MonoBehaviour
{
    public static float BlastRadius => Calibration.Current.Weapon(Loadout.PlasmaGrenade).blastRadius;
    public static float BlastDuration => Calibration.Current.Weapon(Loadout.PlasmaGrenade).blastDuration;

    public Sprite blastSprite;

    private Vector2 start;
    private Vector2 landingPoint;
    private float flightDuration;
    private float elapsed;
    private Vector3 baseScale;
    private Stats stats;
    private Transform player;
    private MessageManager messageManager;
    private float damageMultiplier = 1f;
    private float blastRadius;
    private bool isBigShot;

    public static float BlastRadiusForLevel(int weaponLevel, float area = 0f) =>
        BlastRadius * ControlEffects.AreaMultiplier(AreaEffect.PlasmaGrenadeBlast, area);

    public static Vector2 LandingPoint(Vector2 origin, Vector2 requestedPoint, float range)
    {
        Vector2 offset = requestedPoint - origin;
        return origin + Vector2.ClampMagnitude(offset, Mathf.Max(0f, range));
    }

    public void Setup(Vector2 target, Stats stats, float speed, Transform player,
        MessageManager messageManager, float damageMultiplier = 1f, int weaponLevel = 1)
    {
        Setup(target, stats, speed, player, messageManager, damageMultiplier, weaponLevel, false);
    }

    public void Setup(Vector2 target, Stats stats, float speed, Transform player,
        MessageManager messageManager, float damageMultiplier, int weaponLevel, bool isBigShot)
    {
        start = transform.position;
        landingPoint = target;
        flightDuration = Vector2.Distance(start, landingPoint) / Mathf.Max(0.01f, speed);
        baseScale = transform.localScale;
        this.stats = stats;
        this.player = player;
        this.messageManager = messageManager;
        this.damageMultiplier = damageMultiplier;
        this.isBigShot = isBigShot;
        blastRadius = BlastRadiusForLevel(weaponLevel, stats ? stats.area : 0f);
        ProjectileVisuals.Apply(gameObject, Loadout.PlasmaGrenade, true, isBigShot);

        if (flightDuration <= 0f)
            Land();
    }

    private void Update()
    {
        elapsed += Time.deltaTime;
        float progress = Mathf.Clamp01(elapsed / flightDuration);
        transform.position = Vector2.Lerp(start, landingPoint, progress);
        float lobScale = 1f + Mathf.Sin(progress * Mathf.PI) * 0.75f;
        transform.localScale = baseScale * lobScale;

        if (progress >= 1f)
            Land();
    }

    public static int Blast(Vector2 center, float radius, Stats stats, Transform player,
        MessageManager messageManager, float damageMultiplier = 1f, bool isBigShot = false)
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(center, radius);
        var hitMobs = new HashSet<Transform>();
        Health playerHealth = player && player.childCount > 0 ? player.GetChild(0).GetComponent<Health>() : null;
        int hitCount = 0;

        foreach (Collider2D collider in colliders)
        {
            if (!collider.CompareTag("MobsToPlayer")) continue;
            Transform mob = collider.transform.parent ? collider.transform.parent : collider.transform;
            if (!hitMobs.Add(mob)) continue;
            if (PoliticianSwitchRuntime.Protects(mob.GetComponent<Mob>())) continue;

            Health mobHealth = mob.GetComponentInChildren<Health>();
            if (!mobHealth) continue;

            bool naturalCrit = Random.Range(0f, 1f) < stats.critChance;
            CritResult crit = CritResolver.Resolve(mob, naturalCrit,
                stats.damage * damageMultiplier * BigShot.DamageMultiplier(stats, isBigShot),
                stats.critMultiplier);
            float hitDamage = crit.damage;
            float hpBeforeHit = mobHealth.currentHP;
            if (hpBeforeHit <= 0f) continue;
            float damageDealt = Mathf.Min(hitDamage, hpBeforeHit);
            mobHealth.DealDamage(-damageDealt, null, Loadout.PlasmaGrenade);
            CritResolver.RecordForcedCritBonus(crit, hpBeforeHit, mob.GetComponent<Mob>());
            PrecisionEffects.AfterHit(stats, mob, crit.isCrit, mobHealth.currentHP <= 0f, hitDamage);
            if (mobHealth.currentHP > 0f)
                ControlEffects.TryFreeze(stats, mob.GetComponent<Mob>());
            BigShot.ApplyKnockback(stats, mob, player ? player.position : center, isBigShot);
            if (playerHealth)
                playerHealth.Heal(damageDealt * stats.lifesteal, Loadout.VampireFangs);
            if (crit.isCrit && messageManager) messageManager.SpawnCritMessage(collider.transform.position);
            hitCount++;
        }

        return hitCount;
    }

    private void Land()
    {
        Blast(landingPoint, blastRadius, stats, player, messageManager, damageMultiplier, isBigShot);
        PlayBlastSound(landingPoint);
        CreateBlastVisual();
        Destroy(gameObject);
    }

    private static void PlayBlastSound(Vector2 position)
    {
        GameObject soundObject = new GameObject("Plasma Blast Sound");
        soundObject.transform.position = position;
        AudioSource source = soundObject.AddComponent<AudioSource>();
        source.spatialBlend = 0f;
        float duration = SoundEffectPlayer.PlayOneShot(source, SoundEffect.PlasmaGrenadeBlast);
        Destroy(soundObject, Mathf.Max(0.1f, duration + 0.05f));
    }

    private void CreateBlastVisual()
    {
        if (!blastSprite) return;
        GameObject visual = new GameObject("Plasma Blast");
        visual.transform.position = landingPoint;
        visual.transform.localScale = Vector3.one * (blastRadius * 2f * BigShot.VisualScale(isBigShot));
        SpriteRenderer renderer = visual.AddComponent<SpriteRenderer>();
        renderer.sprite = blastSprite;
        DrawOrder.Put(renderer, DrawOrder.Effects);
        renderer.color = BigShot.Brighter(Color.white, isBigShot);
        visual.AddComponent<PlasmaBlastFade>().Setup(renderer, blastRadius, isBigShot);
    }
}

public class PlasmaBlastFade : MonoBehaviour
{
    private SpriteRenderer renderer;
    private float blastRadius;
    private bool isBigShot;

    public void Setup(SpriteRenderer spriteRenderer, float radius, bool isBigShot)
    {
        renderer = spriteRenderer;
        blastRadius = radius;
        this.isBigShot = isBigShot;
        StartCoroutine(Fade());
    }

    private IEnumerator Fade()
    {
        float elapsed = 0f;
        while (elapsed < PlasmaGrenade.BlastDuration)
        {
            elapsed += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsed / PlasmaGrenade.BlastDuration);
            Color color = BigShot.Brighter(Color.white, isBigShot);
            color.a = 1f - progress;
            renderer.color = color;
            transform.localScale = Vector3.one * (blastRadius * 2f *
                BigShot.VisualScale(isBigShot) * (0.72f + progress * 0.28f));
            yield return null;
        }
        Destroy(gameObject);
    }
}
