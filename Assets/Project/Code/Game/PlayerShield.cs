using UnityEngine;

// Shared player shield used by the Welder and, later, by one-shot shrine rewards.
public sealed class PlayerShield : MonoBehaviour
{
    private Health health;
    private float rechargeSeconds;
    private float timeSinceHit;
    private LineRenderer bubble;
    private Transform indicatorFill;
    private SpriteRenderer readyDot;
    private AudioSource breakAudio;
    private int oneShotBlocks;

    public bool IsCharged { get; private set; }
    public float RechargeProgress => IsCharged || rechargeSeconds <= 0f
        ? 1f
        : Mathf.Clamp01(timeSinceHit / rechargeSeconds);

    public void Initialize(Health playerHealth, float rechargeDelay, bool createVisual = true)
    {
        Unsubscribe();
        health = playerHealth;
        rechargeSeconds = Mathf.Max(0f, rechargeDelay);
        timeSinceHit = 0f;
        oneShotBlocks = 0;
        IsCharged = true;
        if (health)
        {
            health.AttachShield(this);
            health.OnDamageTaken += RestartRecharge;
        }
        if (createVisual && Application.isPlaying)
            CreateVisuals();
        RefreshVisual();
    }

    private void Update()
    {
        Advance(Time.deltaTime);
    }

    public void Advance(float elapsedSeconds)
    {
        if (IsCharged || rechargeSeconds <= 0f || elapsedSeconds <= 0f) return;
        timeSinceHit += elapsedSeconds;
        if (timeSinceHit >= rechargeSeconds)
            IsCharged = true;
        RefreshVisual();
    }

    public bool TryBlockHit()
    {
        if (oneShotBlocks > 0)
        {
            oneShotBlocks--;
            timeSinceHit = 0f;
            if (!IsCharged && oneShotBlocks == 0)
                SoundEffectPlayer.PlayOneShot(breakAudio, SoundEffect.ShieldBreak);
            RefreshVisual();
            ShieldPopEffects.Trigger(this, health);
            return true;
        }
        if (!IsCharged) return false;
        IsCharged = false;
        timeSinceHit = 0f;
        SoundEffectPlayer.PlayOneShot(breakAudio, SoundEffect.ShieldBreak);
        RefreshVisual();
        ShieldPopEffects.Trigger(this, health);
        return true;
    }

    public void GrantOneShotBlocks(int count)
    {
        oneShotBlocks += Mathf.Max(0, count);
        RefreshVisual();
    }

    private void RestartRecharge()
    {
        if (IsCharged) return;
        timeSinceHit = 0f;
        RefreshVisual();
    }

    private void CreateVisuals()
    {
        HeroCalibration values = Calibration.Current.Hero("Welder");
        bubble = gameObject.AddComponent<LineRenderer>();
        bubble.name = "Welder Shield Bubble";
        bubble.useWorldSpace = false;
        bubble.loop = true;
        bubble.positionCount = 48;
        bubble.startWidth = bubble.endWidth = values.shieldVisualWidth;
        bubble.startColor = new Color32(90, 225, 255, 210);
        bubble.endColor = new Color32(130, 115, 255, 210);
        bubble.material = new Material(Shader.Find("Sprites/Default"));
        bubble.sortingLayerName = "Bullet";
        bubble.sortingOrder = -1;
        for (int i = 0; i < bubble.positionCount; i++)
        {
            float angle = Mathf.PI * 2f * i / bubble.positionCount;
            bubble.SetPosition(i, new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f) *
                values.shieldVisualRadius);
        }

        breakAudio = gameObject.AddComponent<AudioSource>();
        breakAudio.playOnAwake = false;
        breakAudio.spatialBlend = 0f;
        if (rechargeSeconds > 0f)
            CreateRechargeIndicator();
    }

    private void CreateRechargeIndicator()
    {
        Transform maxHealth = health ? health.transform.Find("MaxHealth") : null;
        SpriteRenderer healthBar = maxHealth ? maxHealth.GetComponent<SpriteRenderer>() : null;
        if (!healthBar || !healthBar.sprite) return;

        DashCalibration values = Calibration.Current.dash;
        GameObject indicator = new GameObject("Shield recharge bar");
        indicator.transform.SetParent(transform, false);
        indicator.transform.localPosition = new Vector3(values.indicatorOffsetX,
            values.indicatorOffsetY, 0f);

        CreateBarPart("Background", indicator.transform, healthBar.sprite,
            new Color32(14, 25, 28, 220), Vector3.zero,
            new Vector3(values.indicatorWidth, values.indicatorHeight, 1f), 20);
        indicatorFill = CreateBarPart("Fill", indicator.transform, healthBar.sprite,
            new Color32(90, 225, 255, 255), Vector3.zero,
            new Vector3(values.indicatorWidth, values.indicatorHeight, 1f), 21).transform;
        readyDot = CreateBarPart("Ready dot", indicator.transform, healthBar.sprite,
            new Color32(90, 225, 255, 255),
            new Vector3(values.indicatorWidth * .5f + values.indicatorDotGap, 0f, 0f),
            new Vector3(values.indicatorDotSize, values.indicatorDotSize, 1f), 21);
    }

    private void RefreshVisual()
    {
        if (bubble) bubble.enabled = IsCharged || oneShotBlocks > 0;
        if (!indicatorFill) return;
        DashCalibration values = Calibration.Current.dash;
        float progress = RechargeProgress;
        indicatorFill.localScale = new Vector3(values.indicatorWidth * progress,
            values.indicatorHeight, 1f);
        indicatorFill.localPosition = new Vector3(
            -values.indicatorWidth * (1f - progress) * .5f, 0f, 0f);
        readyDot.enabled = IsCharged;
    }

    private static SpriteRenderer CreateBarPart(string name, Transform parent, Sprite sprite,
        Color color, Vector3 localPosition, Vector3 localScale, int sortingOrder)
    {
        GameObject part = new GameObject(name);
        part.transform.SetParent(parent, false);
        part.transform.localPosition = localPosition;
        part.transform.localScale = localScale;
        SpriteRenderer renderer = part.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.color = color;
        renderer.sortingOrder = sortingOrder;
        return renderer;
    }

    private void OnDestroy()
    {
        Unsubscribe();
    }

    private void Unsubscribe()
    {
        if (!health) return;
        health.OnDamageTaken -= RestartRecharge;
        health.DetachShield(this);
        health = null;
    }
}
