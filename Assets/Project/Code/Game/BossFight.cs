using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public enum BossEventType { BigOne, Tantrum, Rush, Hiccups }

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
            if (nextThreshold < events.Length) pending.Enqueue(events[nextThreshold]);
            nextThreshold++;
        }
        if (hpFraction <= lastGaspThreshold) LastGasp = true;
    }

    public bool TryStartNext(out BossEventType type)
    {
        if (EventRunning || pending.Count == 0) { type = default; return false; }
        type = pending.Dequeue();
        EventRunning = true;
        return true;
    }

    public void CompleteCurrent() => EventRunning = false;
}

public sealed class BossFightController : MonoBehaviour
{
    private enum Beat { None, Warning, Action, Result, LastGaspWarning }
    private const int RingSegments = 64;
    private static readonly Color BigOneColor = new Color(1f, .1f, .65f, 1f);
    private static readonly Color TantrumColor = new Color(1f, .02f, .15f, 1f);
    private static readonly Color RushColor = new Color(.05f, .9f, 1f, 1f);
    private static readonly Color LastGaspColor = new Color(1f, .03f, .03f, 1f);

    private Mob boss;
    private Health bossHealth;
    private Transform player;
    private PlayerMovement playerMovement;
    private Health playerHealth;
    private WeaponBoss weapon;
    private BossVisualAnimator visualAnimator;
    private MobVisualFeedback visualFeedback;
    private BossCalibration values;
    private BossEventSchedule schedule;
    private BossEventType current;
    private Beat beat;
    private float beatStartedAt, beatEndsAt;
    private LineRenderer warning;
    private TextMeshPro announcement;
    private SpriteRenderer sprite;
    private Color normalColor;
    private Vector3 normalScale;
    private Vector3 rushTarget;
    private bool rushHit, lastGaspAnnounced;
    private AudioSource eventAudio;
    private DibeblosCamera gameCamera;

    public void Initialize(Mob mob, Transform playerTransform)
    {
        boss = mob;
        bossHealth = mob.myHealth;
        player = playerTransform;
        playerMovement = player ? player.GetComponent<PlayerMovement>() : null;
        playerHealth = player ? player.GetComponentInChildren<Health>() : null;
        weapon = mob.GetComponentInChildren<WeaponBoss>();
        visualAnimator = mob.GetComponent<BossVisualAnimator>();
        visualFeedback = mob.GetComponent<MobVisualFeedback>();
        values = Calibration.Current.boss;
        schedule = new BossEventSchedule(values.eventHpThresholds, ShuffledEvents());
        sprite = mob.GetComponent<SpriteRenderer>();
        if (sprite) normalColor = sprite.color;
        normalScale = transform.localScale;
        eventAudio = gameObject.AddComponent<AudioSource>();
        eventAudio.spatialBlend = 0f;
        gameCamera = Camera.main ? Camera.main.GetComponent<DibeblosCamera>() : null;
        bossHealth.OnHPChanged += ObserveHp;
        RunTelemetryRecorder.Active?.RecordBossSpawn();
        ObserveHp(bossHealth.currentHP);
    }

    private void Update()
    {
        if (schedule == null) return;
        if (boss && boss.bossLastGasp && beat == Beat.None)
            Tint(Color.Lerp(LastGaspColor, Color.white, Mathf.PingPong(Time.time * 7f, 1f)));
        AnimateBeat();
        if (beat != Beat.None && Time.time >= beatEndsAt) AdvanceBeat();
        if (beat != Beat.None) return;
        if (schedule.LastGasp && !lastGaspAnnounced) { StartLastGasp(); return; }
        if (schedule.TryStartNext(out BossEventType next)) StartEvent(next);
    }

    private void ObserveHp(float hp)
    {
        float fraction = bossHealth.maxHP <= 0f ? 0f : hp / bossHealth.maxHP;
        schedule.ObserveHp(fraction, values.lastGaspHpThreshold);
    }

    private void StartEvent(BossEventType type)
    {
        current = type;
        beat = Beat.Warning;
        beatStartedAt = Time.time;
        RunTelemetryRecorder.Active?.RecordBossEvent(EventName(type), bossHealth.currentHP);
        ShowAnnouncement(EventShout(type), EventColor(type));
        if (type != BossEventType.Hiccups)
            PlayEventSound(EventSound(type));
        Tint(EventColor(type));
        visualAnimator?.StartEvent(type);
        switch (type)
        {
            case BossEventType.BigOne:
                boss.bossMovementPaused = true;
                warning = CreateCircle(values.slamRadius, BigOneColor);
                beatEndsAt = Time.time + values.slamWarningDuration;
                break;
            case BossEventType.Tantrum:
                boss.bossMovementPaused = true;
                warning = CreateCircle(values.tantrumAuraRadius, TantrumColor);
                beatEndsAt = Time.time + values.eventAnnouncementDuration;
                break;
            case BossEventType.Rush:
                boss.bossMovementPaused = true;
                rushTarget = player ? player.position : transform.position;
                rushHit = false;
                warning = CreateRushLine(rushTarget);
                beatEndsAt = Time.time + values.rushWindup;
                break;
            case BossEventType.Hiccups:
                boss.bossMovementPaused = true;
                beatEndsAt = Time.time + values.hiccupWarningDuration;
                break;
        }
    }

    private void AdvanceBeat()
    {
        switch (beat)
        {
            case Beat.Warning: BeginAction(); break;
            case Beat.Action: BeginResult(); break;
            case Beat.Result: FinishEvent(); break;
            case Beat.LastGaspWarning: BeginLastGaspChase(); break;
        }
    }

    private void BeginAction()
    {
        beat = Beat.Action;
        beatStartedAt = Time.time;
        visualAnimator?.BeginEvent(current);
        if (announcement) announcement.text = ResultShout(current);
        switch (current)
        {
            case BossEventType.BigOne:
                SlamImpact();
                beatEndsAt = Time.time;
                break;
            case BossEventType.Tantrum:
                boss.bossMovementPaused = false;
                weapon?.SetEventCooldown(values.tantrumCooldown);
                weapon?.SetEventProjectileVisual(values.tantrumBulletScale, TantrumColor);
                StartTantrumLoop();
                beatEndsAt = Time.time + values.tantrumDuration;
                break;
            case BossEventType.Rush:
                if (warning) Destroy(warning.gameObject);
                warning = null;
                beatEndsAt = Time.time + Vector2.Distance(transform.position, rushTarget) /
                    Mathf.Max(.01f, values.rushSpeed);
                break;
            case BossEventType.Hiccups:
                boss.bossMovementPaused = false;
                transform.localScale = normalScale;
                playerMovement?.BeginHiccups(values);
                beatEndsAt = Time.time + values.hiccupDuration;
                break;
        }
    }

    private void BeginResult()
    {
        beat = Beat.Result;
        beatStartedAt = Time.time;
        beatEndsAt = Time.time + values.eventResultDuration;
        if (current != BossEventType.BigOne)
            visualAnimator?.BeginRecovery();
        if (announcement) announcement.text = RecoveryShout(current);
        if (current == BossEventType.Tantrum)
        {
            weapon?.SetEventCooldown(-1f);
            weapon?.SetEventProjectileVisual(1f, Color.white);
            StopTantrumLoop();
        }
        if (current == BossEventType.Rush)
        {
            boss.bossMovementPaused = true;
            warning = CreateShockwave(RushColor);
            ShakeCamera(.5f);
        }
        if (current == BossEventType.Hiccups)
            playerMovement?.EndHiccups();
    }

    private void FinishEvent()
    {
        boss.bossMovementPaused = false;
        transform.rotation = Quaternion.identity;
        transform.localScale = normalScale;
        if (warning) Destroy(warning.gameObject);
        if (announcement) Destroy(announcement.gameObject);
        warning = null;
        announcement = null;
        Tint(normalColor);
        if (boss.bossLastGasp) visualAnimator?.BeginLastGasp();
        else visualAnimator?.FinishEvent();
        schedule.CompleteCurrent();
        beat = Beat.None;
    }

    private void StartLastGasp()
    {
        lastGaspAnnounced = true;
        beat = Beat.LastGaspWarning;
        beatStartedAt = Time.time;
        beatEndsAt = Time.time + values.lastGaspWarningDuration;
        boss.bossMovementPaused = true;
        ShowAnnouncement("LAST GASP!", LastGaspColor);
        PlayEventSound(SoundEffect.BossLastGasp);
        Tint(LastGaspColor);
        visualAnimator?.StartLastGaspWarning();
    }

    private void BeginLastGaspChase()
    {
        boss.bossMovementPaused = false;
        boss.bossLastGasp = true;
        visualAnimator?.BeginLastGasp();
        if (announcement) announcement.text = "oh no.";
        beat = Beat.Result;
        beatStartedAt = Time.time;
        beatEndsAt = Time.time + values.eventResultDuration;
    }

    private void AnimateBeat()
    {
        if (beat == Beat.None) return;
        float duration = Mathf.Max(.01f, beatEndsAt - beatStartedAt);
        float progress = Mathf.Clamp01((Time.time - beatStartedAt) / duration);
        if (announcement)
        {
            float pop = Mathf.Sin(Mathf.Clamp01(progress * 2f) * Mathf.PI * .5f);
            announcement.transform.localScale = Vector3.one * Mathf.Lerp(.4f, 1f, pop);
        }
        if (beat == Beat.Warning && current == BossEventType.BigOne && warning)
        {
            float pulse = 1f + .12f * Mathf.Sin(Time.time * 18f);
            warning.transform.localScale = Vector3.one * Mathf.Lerp(.12f, 1f, progress) * pulse;
            warning.startWidth = warning.endWidth = Mathf.Lerp(.08f, .3f, progress);
        }
        if (beat == Beat.Warning && current == BossEventType.Hiccups)
        {
            float hicFace = Mathf.Sin(progress * Mathf.PI * 5f);
            transform.localScale = new Vector3(normalScale.x * (1f + .18f * hicFace),
                normalScale.y * (1f - .22f * hicFace), normalScale.z);
            transform.rotation = Quaternion.Euler(0f, 0f, hicFace * 7f);
        }
        if (beat == Beat.Action && current == BossEventType.Tantrum)
        {
            Tint(Color.Lerp(TantrumColor, Color.yellow, Mathf.PingPong(Time.time * 5f, 1f)));
            transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Sin(Time.time * 45f) * 3f);
        }
        else if (beat == Beat.Action && current == BossEventType.Rush)
        {
            transform.position = RushPosition(transform.position, rushTarget, values.rushSpeed, Time.deltaTime);
            TryRushHit();
        }
        else if (beat == Beat.LastGaspWarning || boss.bossLastGasp)
            Tint(Color.Lerp(LastGaspColor, Color.white, Mathf.PingPong(Time.time * 7f, 1f)));
    }

    private void SlamImpact()
    {
        if (playerHealth && Vector2.Distance(transform.position, player.position) <= values.slamRadius)
            playerHealth.DealDamage(-values.slamDamage, bossHealth, "Solbebid's big one");
        if (warning) Destroy(warning.gameObject);
        warning = CreateShockwave(BigOneColor);
        PlayEventSound(SoundEffect.BossSlamImpact);
        ShakeCamera(1f);
        Tint(Color.white);
    }

    private void TryRushHit()
    {
        if (rushHit || !playerHealth || Vector2.Distance(transform.position, player.position) > values.rushHitRadius) return;
        rushHit = true;
        playerHealth.DealDamage(-values.rushDamage, bossHealth, "Solbebid's rush");
        ShakeCamera(.65f);
    }

    private void ShowAnnouncement(string message, Color color)
    {
        GameObject textObject = new GameObject("Solbebid dramatic shout", typeof(TextMeshPro));
        textObject.transform.SetParent(transform, false);
        textObject.transform.localPosition = new Vector3(0f, 2.2f, -.2f);
        announcement = textObject.GetComponent<TextMeshPro>();
        announcement.text = message;
        announcement.alignment = TextAlignmentOptions.Center;
        announcement.fontSize = 5f;
        announcement.fontStyle = FontStyles.Bold;
        announcement.color = color;
        announcement.outlineWidth = .25f;
        announcement.outlineColor = Color.black;
        DrawOrder.Put(announcement.GetComponent<Renderer>(), DrawOrder.WorldBars);
    }

    private void PlayEventSound(SoundEffect effect) => SoundEffectPlayer.PlayOneShot(eventAudio, effect);

    private void StartTantrumLoop()
    {
        AudioClip clip = Resources.Load<AudioClip>("Sounds/Approved/BossTantrumLoop/tantrum_loop");
        if (!clip) return;
        eventAudio.clip = clip;
        eventAudio.loop = true;
        eventAudio.volume = .35f;
        eventAudio.Play();
    }

    private void StopTantrumLoop()
    {
        eventAudio.loop = false;
        eventAudio.Stop();
        eventAudio.clip = null;
    }

    private void Tint(Color color)
    {
        if (visualFeedback) visualFeedback.SetTint(color);
        else if (sprite) sprite.color = color;
    }
    private void ShakeCamera(float strength) => gameCamera?.Shake(values.cameraShakeDuration, values.cameraShakeMagnitude * strength);

    private LineRenderer CreateCircle(float radius, Color color)
    {
        GameObject visual = new GameObject("Solbebid warning circle", typeof(LineRenderer));
        visual.transform.SetParent(transform, false);
        LineRenderer line = ConfigureLine(visual, color, .16f);
        line.useWorldSpace = false;
        line.loop = true;
        line.positionCount = RingSegments;
        for (int i = 0; i < RingSegments; i++)
        {
            float angle = Mathf.PI * 2f * i / RingSegments;
            line.SetPosition(i, new Vector3(Mathf.Cos(angle), Mathf.Sin(angle)) * radius);
        }
        return line;
    }

    private LineRenderer CreateRushLine(Vector3 target)
    {
        GameObject visual = new GameObject("Solbebid rush warning", typeof(LineRenderer));
        LineRenderer line = ConfigureLine(visual, RushColor, .28f);
        line.positionCount = 2;
        line.startWidth = .32f;
        line.endWidth = .08f;
        line.SetPosition(0, transform.position);
        line.SetPosition(1, target);
        return line;
    }

    private LineRenderer CreateShockwave(Color color)
    {
        LineRenderer line = CreateCircle(.4f, color);
        line.transform.localScale = Vector3.one * 4f;
        line.startWidth = line.endWidth = .35f;
        return line;
    }

    private static LineRenderer ConfigureLine(GameObject visual, Color color, float width)
    {
        LineRenderer line = visual.GetComponent<LineRenderer>();
        line.startWidth = line.endWidth = width;
        line.material = new Material(Shader.Find("Sprites/Default"));
        line.startColor = line.endColor = color;
        DrawOrder.Put(line, DrawOrder.Effects);
        return line;
    }

    public void RecordPlayerDeath() => RunTelemetryRecorder.Active?.RecordBossPlayerDeath(bossHealth ? bossHealth.currentHP : 0f);
    private void OnDestroy()
    {
        if (bossHealth) bossHealth.OnHPChanged -= ObserveHp;
        playerMovement?.EndHiccups();
    }

    public static Vector3 RushPosition(Vector3 current, Vector3 capturedTarget, float speed, float deltaTime) =>
        Vector3.MoveTowards(current, capturedTarget, Mathf.Max(0f, speed) * Mathf.Max(0f, deltaTime));

    public static string EventShout(BossEventType type) => type switch
    {
        BossEventType.BigOne => "THE BIG ONE!", BossEventType.Tantrum => "TANTRUM!",
        BossEventType.Rush => "RUSH!", BossEventType.Hiccups => "hic...?",
        _ => type.ToString().ToUpperInvariant() + "!"
    };
    private static string ResultShout(BossEventType type) => type switch
    {
        BossEventType.BigOne => "KABONK!", BossEventType.Tantrum => "AAAAAA!",
        BossEventType.Rush => "NYOOOM!", BossEventType.Hiccups => "YOU GOT 'EM!", _ => "!"
    };
    private static string RecoveryShout(BossEventType type) => type switch
    {
        BossEventType.BigOne => "ta-da.", BossEventType.Tantrum => "huff... huff...",
        BossEventType.Rush => "SKRRRT!", BossEventType.Hiccups => "burp.", _ => string.Empty
    };
    private static string EventName(BossEventType type) => type switch
    {
        BossEventType.BigOne => "The big one", BossEventType.Tantrum => "Tantrum",
        BossEventType.Rush => "Rush", BossEventType.Hiccups => "Hiccups", _ => type.ToString()
    };
    private static Color EventColor(BossEventType type) => type switch
    {
        BossEventType.BigOne => BigOneColor, BossEventType.Tantrum => TantrumColor,
        BossEventType.Rush => RushColor, BossEventType.Hiccups => new Color(1f, .85f, .15f, 1f),
        _ => Color.white
    };
    private static SoundEffect EventSound(BossEventType type) => type switch
    {
        BossEventType.BigOne => SoundEffect.BossBigOne, BossEventType.Tantrum => SoundEffect.BossTantrum,
        BossEventType.Rush => SoundEffect.BossRush, _ => SoundEffect.BossAttack
    };

    private static BossEventType[] ShuffledEvents()
    {
        BossEventType[] result =
            { BossEventType.BigOne, BossEventType.Tantrum, BossEventType.Rush, BossEventType.Hiccups };
        for (int i = result.Length - 1; i > 0; i--)
        {
            int pick = UnityEngine.Random.Range(0, i + 1);
            (result[i], result[pick]) = (result[pick], result[i]);
        }
        return result;
    }
}
