using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed class BulkEffects : MonoBehaviour
{
    public const string DamageSource = "Bulk Sparks";

    private Stats stats;
    private Health playerHealth;

    public void Initialize(Stats playerStats)
    {
        Unsubscribe();
        stats = playerStats;
        playerHealth = stats ? stats.GetComponentInChildren<Health>() : null;
        if (!playerHealth) return;
        playerHealth.OnDamageTaken += Trigger;
        playerHealth.OnDamageBlocked += Trigger;
    }

    public void Trigger()
    {
        if (!stats || !stats.bulkBurnUnlocked) return;
        BurnMobs(transform.position, playerHealth.maxHP, stats.bulkBurnStrengthMultiplier);
    }

    public static int BurnMobs(Vector2 center, float maxHp, float strengthMultiplier = 1f)
    {
        float radius = Calibration.Current.perks.bulkBurnRadius;
        var seen = new HashSet<Health>();
        List<Health> targets = Physics2D.OverlapCircleAll(center, radius)
            .Where(collider => collider.CompareTag("MobsToPlayer"))
            .Select(collider => collider.GetComponentInParent<Health>() ??
                (collider.transform.parent
                    ? collider.transform.parent.GetComponentInChildren<Health>()
                    : null))
            .Where(health => health && health.currentHP > 0f && seen.Add(health) &&
                !PoliticianSwitchRuntime.Protects(health.GetComponentInParent<Mob>()) &&
                Vector2.SqrMagnitude((Vector2)health.transform.position - center) <= radius * radius)
            .ToList();

        foreach (Health target in targets)
        {
            BulkBurnStatus burn = target.GetComponent<BulkBurnStatus>();
            if (!burn) burn = target.gameObject.AddComponent<BulkBurnStatus>();
            burn.AddBurn(maxHp * Calibration.Current.perks.bulkBurnMaxHpMultiplier *
                    strengthMultiplier,
                Calibration.Current.perks.bulkBurnDuration);
        }

        CreateSparks(center);
        return targets.Count;
    }

    private static void CreateSparks(Vector2 center)
    {
        if (!Application.isPlaying) return;

        PerkCalibration calibration = Calibration.Current.perks;
        GameObject sparks = new GameObject("Bulk Sparks");
        sparks.transform.position = center;
        ParticleSystem particles = sparks.AddComponent<ParticleSystem>();
        ParticleSystem.MainModule main = particles.main;
        main.duration = .01f;
        main.loop = false;
        main.startLifetime = calibration.bulkSparkLifetime;
        main.startSpeed = calibration.bulkSparkSpeed;
        main.startSize = calibration.bulkSparkSize;
        main.startColor = new ParticleSystem.MinMaxGradient(
            new Color32(255, 230, 85, 255), new Color32(255, 75, 15, 255));
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.stopAction = ParticleSystemStopAction.Destroy;

        ParticleSystem.EmissionModule emission = particles.emission;
        emission.rateOverTime = 0f;
        emission.SetBursts(new[]
        {
            new ParticleSystem.Burst(0f, (short)calibration.bulkSparkCount)
        });
        ParticleSystem.ShapeModule shape = particles.shape;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = 0f;
        DrawOrder.Put(particles.GetComponent<ParticleSystemRenderer>(), DrawOrder.Effects);
        particles.Play();
    }

    private void OnDestroy()
    {
        Unsubscribe();
    }

    private void Unsubscribe()
    {
        if (!playerHealth) return;
        playerHealth.OnDamageTaken -= Trigger;
        playerHealth.OnDamageBlocked -= Trigger;
        playerHealth = null;
    }
}

public sealed class BulkBurnStatus : MonoBehaviour
{
    private struct Burn
    {
        public float remainingDamage;
        public float remainingDuration;
    }

    private readonly List<Burn> burns = new List<Burn>();
    private Health health;

    public float RemainingDamage => burns.Sum(burn => burn.remainingDamage);

    public void AddBurn(float damage, float duration)
    {
        if (damage <= 0f || duration <= 0f) return;
        if (!health) health = GetComponent<Health>();
        burns.Add(new Burn { remainingDamage = damage, remainingDuration = duration });
    }

    private void Update()
    {
        Advance(Time.deltaTime);
    }

    public void Advance(float elapsedSeconds)
    {
        if (elapsedSeconds <= 0f || burns.Count == 0) return;
        if (!health) health = GetComponent<Health>();
        if (!health || health.currentHP <= 0f)
        {
            burns.Clear();
            return;
        }

        float damage = 0f;
        for (int i = burns.Count - 1; i >= 0; i--)
        {
            Burn burn = burns[i];
            float fraction = Mathf.Clamp01(elapsedSeconds / burn.remainingDuration);
            float tickDamage = burn.remainingDamage * fraction;
            damage += tickDamage;
            burn.remainingDamage -= tickDamage;
            burn.remainingDuration -= Mathf.Min(elapsedSeconds, burn.remainingDuration);
            if (burn.remainingDuration <= 0f || burn.remainingDamage <= 0.0001f)
                burns.RemoveAt(i);
            else
                burns[i] = burn;
        }

        if (damage > 0f)
            health.DealDamage(-Mathf.Min(damage, health.currentHP), null, BulkEffects.DamageSource);
    }
}
