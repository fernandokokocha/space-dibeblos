using TMPro;
using UnityEngine;

public static class HiccupRestrictions
{
    public static bool AllowsMovement(bool stuck) => !stuck;
    public static bool AllowsShooting(bool stuck) => true;
    public static bool AllowsDash(bool stuck) => true;
}

public sealed class HiccupRhythm
{
    private readonly float duration;
    private readonly float movingDuration;
    private readonly float cycleDuration;

    public HiccupRhythm(float duration, float movingDuration, float stuckDuration)
    {
        this.duration = Mathf.Max(0f, duration);
        this.movingDuration = Mathf.Max(0f, movingDuration);
        cycleDuration = Mathf.Max(.0001f, this.movingDuration + Mathf.Max(0f, stuckDuration));
    }

    public bool IsFinished(float elapsed) => elapsed >= duration;

    public bool IsStuck(float elapsed)
    {
        if (elapsed < 0f || IsFinished(elapsed)) return false;
        return elapsed % cycleDuration >= movingDuration;
    }
}

public sealed class HiccupEffect : MonoBehaviour
{
    private Health health;
    private SpriteRenderer hero;
    private PlayerHitFeedback hitFeedback;
    private BossCalibration values;
    private HiccupRhythm rhythm;
    private AudioSource audioSource;
    private TextMeshPro bubble;
    private Transform barFill;
    private GameObject visualRoot;
    private Color normalColor;
    private float startedAt;
    private bool active;

    public bool IsStuck { get; private set; }

    public void Begin(PlayerMovement playerMovement, Health playerHealth,
        SpriteRenderer heroRenderer, BossCalibration calibration)
    {
        End();
        health = playerHealth;
        hero = heroRenderer;
        hitFeedback = playerMovement ? playerMovement.GetComponent<PlayerHitFeedback>() : null;
        values = calibration;
        rhythm = new HiccupRhythm(values.hiccupDuration, values.hiccupMovingDuration,
            values.hiccupStuckDuration);
        startedAt = Time.time;
        active = true;
        if (hero) normalColor = hitFeedback ? hitFeedback.BaseColor : hero.color;
        if (health) health.OnDamageTaken += RecordHitWhileStuck;
        EnsureAudio();
        CreateVisuals();
        ApplyState(false, true);
    }

    private void Update()
    {
        if (!active) return;
        float elapsed = Time.time - startedAt;
        if (rhythm.IsFinished(elapsed))
        {
            End();
            return;
        }

        bool stuck = rhythm.IsStuck(elapsed);
        ApplyState(stuck, false);
        UpdateBar(elapsed);
    }

    private void ApplyState(bool stuck, bool force)
    {
        if (!force && stuck == IsStuck) return;
        IsStuck = stuck;
        Color color = stuck
            ? new Color32((byte)values.hiccupTintRed, (byte)values.hiccupTintGreen,
                (byte)values.hiccupTintBlue, 255)
            : normalColor;
        if (hitFeedback) hitFeedback.SetBaseColor(color);
        else if (hero) hero.color = color;
        if (bubble) bubble.gameObject.SetActive(stuck);
        if (stuck)
            SoundEffectPlayer.PlayOneShot(audioSource, SoundEffect.Hiccup);
    }

    private void CreateVisuals()
    {
        visualRoot = new GameObject("Hiccups remaining");
        visualRoot.transform.SetParent(transform, false);

        GameObject bubbleObject = new GameObject("HIC bubble", typeof(TextMeshPro));
        bubbleObject.transform.SetParent(visualRoot.transform, false);
        bubbleObject.transform.localPosition = new Vector3(0f, values.hiccupBubbleOffsetY, -.2f);
        bubble = bubbleObject.GetComponent<TextMeshPro>();
        bubble.text = "HIC!";
        bubble.alignment = TextAlignmentOptions.Center;
        bubble.fontSize = values.hiccupBubbleFontSize;
        bubble.fontStyle = FontStyles.Bold;
        bubble.color = new Color32(255, 244, 119, 255);
        bubble.outlineWidth = .25f;
        bubble.outlineColor = Color.black;
        DrawOrder.Put(bubble.GetComponent<Renderer>(), DrawOrder.WorldBars, 2);

        Sprite barSprite = health && health.transform.Find("MaxHealth")
            ? health.transform.Find("MaxHealth").GetComponent<SpriteRenderer>().sprite
            : null;
        CreateBarPart("Background", visualRoot.transform, barSprite,
            new Color32(20, 13, 35, 230), values.hiccupBarWidth, 100);
        barFill = CreateBarPart("Fill", visualRoot.transform, barSprite,
            new Color32(255, 225, 63, 255), values.hiccupBarWidth, 101).transform;
    }

    private SpriteRenderer CreateBarPart(string name, Transform parent, Sprite sprite,
        Color color, float width, int sortingOrder)
    {
        GameObject part = new GameObject(name);
        part.transform.SetParent(parent, false);
        part.transform.localPosition = new Vector3(0f, values.hiccupBarOffsetY, 0f);
        part.transform.localScale = new Vector3(width, values.hiccupBarHeight, 1f);
        SpriteRenderer renderer = part.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.color = color;
        DrawOrder.Put(renderer, DrawOrder.WorldBars, sortingOrder);
        return renderer;
    }

    private void UpdateBar(float elapsed)
    {
        if (!barFill) return;
        float remaining = 1f - Mathf.Clamp01(elapsed / Mathf.Max(.0001f, values.hiccupDuration));
        barFill.localScale = new Vector3(values.hiccupBarWidth * remaining,
            values.hiccupBarHeight, 1f);
        barFill.localPosition = new Vector3(-values.hiccupBarWidth * (1f - remaining) * .5f,
            values.hiccupBarOffsetY, 0f);
    }

    private void EnsureAudio()
    {
        if (audioSource) return;
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;
    }

    private void RecordHitWhileStuck()
    {
        if (IsStuck) RunTelemetryRecorder.Active?.RecordHiccupHit();
    }

    public void End()
    {
        if (health) health.OnDamageTaken -= RecordHitWhileStuck;
        active = false;
        IsStuck = false;
        if (hitFeedback) hitFeedback.SetBaseColor(normalColor);
        else if (hero) hero.color = normalColor;
        if (visualRoot) Destroy(visualRoot);
        visualRoot = null;
        bubble = null;
        barFill = null;
    }

    private void OnDisable() => End();
}
