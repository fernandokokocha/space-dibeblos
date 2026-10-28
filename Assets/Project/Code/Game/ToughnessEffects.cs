using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed class ToughnessEffects : MonoBehaviour
{
    public const string DamageSource = "Toughness Sparks";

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
        if (!stats || !stats.toughnessBurnUnlocked) return;
        BurnMobs(transform.position, stats.toughnessBurnStrengthMultiplier);
    }

    public static int BurnMobs(Vector2 center, float strengthMultiplier = 1f)
    {
        float radius = Calibration.Current.perks.toughnessBurnRadius;
        var seen = new HashSet<Health>();
        List<Health> targets = Physics2D.OverlapCircleAll(center, radius)
            .Where(collider => collider.CompareTag("MobsToPlayer"))
            .Select(collider => collider.GetComponentInParent<Health>() ??
                (collider.transform.parent
                    ? collider.transform.parent.GetComponentInChildren<Health>()
                    : null))
            .Where(health => health && health.currentHP > 0f && seen.Add(health) &&
                Vector2.SqrMagnitude((Vector2)health.transform.position - center) <= radius * radius)
            .ToList();

        foreach (Health target in targets)
        {
            ToughnessBurnStatus burn = target.GetComponent<ToughnessBurnStatus>();
            if (!burn) burn = target.gameObject.AddComponent<ToughnessBurnStatus>();
            burn.AddBurn(Calibration.Current.perks.toughnessBurnDamage * strengthMultiplier,
                Calibration.Current.perks.toughnessBurnDuration);
        }

        CreateSparks(center);
        return targets.Count;
    }

    private static void CreateSparks(Vector2 center)
    {
        if (!Application.isPlaying) return;

        PerkCalibration calibration = Calibration.Current.perks;
        GameObject sparks = new GameObject("Toughness Sparks");
        sparks.transform.position = center;
        ParticleSystem particles = sparks.AddComponent<ParticleSystem>();
        ParticleSystem.MainModule main = particles.main;
        main.duration = .01f;
        main.loop = false;
        main.startLifetime = calibration.toughnessSparkLifetime;
        main.startSpeed = calibration.toughnessSparkSpeed;
        main.startSize = calibration.toughnessSparkSize;
        main.startColor = new ParticleSystem.MinMaxGradient(
            new Color32(255, 230, 85, 255), new Color32(255, 75, 15, 255));
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.stopAction = ParticleSystemStopAction.Destroy;

        ParticleSystem.EmissionModule emission = particles.emission;
        emission.rateOverTime = 0f;
        emission.SetBursts(new[]
        {
            new ParticleSystem.Burst(0f, (short)calibration.toughnessSparkCount)
        });
        ParticleSystem.ShapeModule shape = particles.shape;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = 0f;
        particles.GetComponent<ParticleSystemRenderer>().sortingLayerName = "Bullet";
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

public sealed class ToughnessBurnStatus : MonoBehaviour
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
            health.DealDamage(-Mathf.Min(damage, health.currentHP), null, ToughnessEffects.DamageSource);
    }
}
