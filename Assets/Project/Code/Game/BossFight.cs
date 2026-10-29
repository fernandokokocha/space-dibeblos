using System;
using System.Collections.Generic;
using UnityEngine;

public enum BossEventType
{
    BigOne,
    Tantrum,
    Rush
}

public sealed class BossEventSchedule
{
    private readonly float[] thresholds;
    private readonly BossEventType[] events;
    private readonly Queue<BossEventType> pending = new Queue<BossEventType>();
    private int nextThreshold;

    public bool EventRunning { get; private set; }
    public bool LastGasp { get; private set; }
    public int PendingCount => pending.Count;

    public BossEventSchedule(float[] thresholds, BossEventType[] events)
    {
        this.thresholds = thresholds ?? Array.Empty<float>();
        this.events = events ?? Array.Empty<BossEventType>();
    }

    public void ObserveHp(float hpFraction, float lastGaspThreshold)
    {
        while (nextThreshold < thresholds.Length && hpFraction <= thresholds[nextThreshold])
        {
            if (nextThreshold < events.Length)
                pending.Enqueue(events[nextThreshold]);
            nextThreshold++;
        }
        if (hpFraction <= lastGaspThreshold)
            LastGasp = true;
    }

    public bool TryStartNext(out BossEventType type)
    {
        if (EventRunning || pending.Count == 0)
        {
            type = default;
            return false;
        }
        type = pending.Dequeue();
        EventRunning = true;
        return true;
    }

    public void CompleteCurrent() => EventRunning = false;
}

public sealed class BossFightController : MonoBehaviour
{
    private const int RingSegments = 64;
    private Mob boss;
    private Health bossHealth;
    private Transform player;
    private Health playerHealth;
    private WeaponBoss weapon;
    private BossCalibration values;
    private BossEventSchedule schedule;
    private BossEventType current;
    private float eventEndsAt;
    private LineRenderer warning;
    private SpriteRenderer sprite;
    private Color normalColor;

    public void Initialize(Mob mob, Transform playerTransform)
    {
        boss = mob;
        bossHealth = mob.myHealth;
        player = playerTransform;
        playerHealth = player ? player.GetComponentInChildren<Health>() : null;
        weapon = mob.GetComponentInChildren<WeaponBoss>();
        values = Calibration.Current.boss;
        schedule = new BossEventSchedule(values.eventHpThresholds, ShuffledEvents());
        sprite = mob.GetComponent<SpriteRenderer>();
        if (sprite) normalColor = sprite.color;
        bossHealth.OnHPChanged += ObserveHp;
        RunTelemetryRecorder.Active?.RecordBossSpawn();
        ObserveHp(bossHealth.currentHP);
    }

    private void Update()
    {
        if (schedule == null) return;

        if (schedule.LastGasp)
            boss.bossLastGasp = true;

        if (schedule.EventRunning && Time.time >= eventEndsAt)
            FinishEvent();

        if (!schedule.EventRunning && schedule.TryStartNext(out BossEventType next))
            StartEvent(next);
    }

    private void ObserveHp(float hp)
    {
        float fraction = bossHealth.maxHP <= 0f ? 0f : hp / bossHealth.maxHP;
        schedule.ObserveHp(fraction, values.lastGaspHpThreshold);
    }

    private void StartEvent(BossEventType type)
    {
        current = type;
        RunTelemetryRecorder.Active?.RecordBossEvent(EventName(type), bossHealth.currentHP);
        switch (type)
        {
            case BossEventType.BigOne:
                boss.bossMovementPaused = true;
                warning = CreateCircle(values.slamRadius, new Color(1f, .12f, .05f, .9f));
                eventEndsAt = Time.time + values.slamWarningDuration;
                break;
            case BossEventType.Tantrum:
                weapon?.SetEventCooldown(values.tantrumCooldown);
                eventEndsAt = Time.time + values.tantrumDuration;
                break;
            case BossEventType.Rush:
                boss.bossMovementPaused = true;
                warning = CreateRushLine();
                if (sprite) sprite.color = new Color(1f, .35f, .1f, 1f);
                eventEndsAt = Time.time + values.rushWindup;
                break;
        }
    }

    private void FinishEvent()
    {
        switch (current)
        {
            case BossEventType.BigOne:
                if (playerHealth && Vector2.Distance(transform.position, player.position) <= values.slamRadius)
                    playerHealth.DealDamage(-values.slamDamage, bossHealth, "Solbebid's big one");
                boss.bossMovementPaused = false;
                break;
            case BossEventType.Tantrum:
                weapon?.SetEventCooldown(-1f);
                break;
            case BossEventType.Rush:
                if (player)
                    transform.position = Vector3.Lerp(transform.position, player.position,
                        values.rushDistanceFraction);
                boss.bossMovementPaused = false;
                if (sprite) sprite.color = normalColor;
                break;
        }
        if (warning) Destroy(warning.gameObject);
        warning = null;
        schedule.CompleteCurrent();
    }

    private LineRenderer CreateCircle(float radius, Color color)
    {
        GameObject visual = new GameObject("Solbebid warning circle", typeof(LineRenderer));
        visual.transform.SetParent(transform, false);
        LineRenderer line = visual.GetComponent<LineRenderer>();
        line.useWorldSpace = false;
        line.loop = true;
        line.positionCount = RingSegments;
        line.startWidth = line.endWidth = .12f;
        line.material = new Material(Shader.Find("Sprites/Default"));
        line.startColor = line.endColor = color;
        line.sortingOrder = 20;
        for (int i = 0; i < RingSegments; i++)
        {
            float angle = Mathf.PI * 2f * i / RingSegments;
            line.SetPosition(i, new Vector3(Mathf.Cos(angle), Mathf.Sin(angle)) * radius);
        }
        return line;
    }

    private LineRenderer CreateRushLine()
    {
        GameObject visual = new GameObject("Solbebid rush warning", typeof(LineRenderer));
        LineRenderer line = visual.GetComponent<LineRenderer>();
        line.positionCount = 2;
        line.startWidth = .2f;
        line.endWidth = .05f;
        line.material = new Material(Shader.Find("Sprites/Default"));
        line.startColor = line.endColor = new Color(1f, .4f, .05f, .9f);
        line.sortingOrder = 20;
        line.SetPosition(0, transform.position);
        line.SetPosition(1, player ? player.position : transform.position);
        return line;
    }

    public void RecordPlayerDeath()
    {
        RunTelemetryRecorder.Active?.RecordBossPlayerDeath(bossHealth ? bossHealth.currentHP : 0f);
    }

    private void OnDestroy()
    {
        if (bossHealth) bossHealth.OnHPChanged -= ObserveHp;
    }

    private static string EventName(BossEventType type) => type switch
    {
        BossEventType.BigOne => "The big one",
        BossEventType.Tantrum => "Tantrum",
        BossEventType.Rush => "Rush",
        _ => type.ToString()
    };

    private static BossEventType[] ShuffledEvents()
    {
        BossEventType[] result =
        {
            BossEventType.BigOne,
            BossEventType.Tantrum,
            BossEventType.Rush
        };
        for (int i = result.Length - 1; i > 0; i--)
        {
            int pick = UnityEngine.Random.Range(0, i + 1);
            (result[i], result[pick]) = (result[pick], result[i]);
        }
        return result;
    }
}
