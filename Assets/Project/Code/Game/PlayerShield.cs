using UnityEngine;

// Shared player shield used by the Welder and, later, by one-shot shrine rewards.
public sealed class PlayerShield : MonoBehaviour
{
    private Health health;
    private float rechargeSeconds;
    private float timeSinceHit;
    private LineRenderer bubble;

    public bool IsCharged { get; private set; }

    public void Initialize(Health playerHealth, float rechargeDelay, bool createVisual = true)
    {
        Unsubscribe();
        health = playerHealth;
        rechargeSeconds = Mathf.Max(0f, rechargeDelay);
        timeSinceHit = 0f;
        IsCharged = true;
        if (health)
        {
            health.AttachShield(this);
            health.OnDamageTaken += RestartRecharge;
        }
        if (createVisual && Application.isPlaying)
            CreateBubble();
        RefreshVisual();
    }

    private void Update()
    {
        Advance(Time.deltaTime);
    }

    public void Advance(float elapsedSeconds)
    {
        if (IsCharged || elapsedSeconds <= 0f) return;
        timeSinceHit += elapsedSeconds;
        if (timeSinceHit < rechargeSeconds) return;
        IsCharged = true;
        RefreshVisual();
    }

    public bool TryBlockHit()
    {
        if (!IsCharged) return false;
        IsCharged = false;
        timeSinceHit = 0f;
        RefreshVisual();
        return true;
    }

    private void RestartRecharge()
    {
        if (IsCharged) return;
        timeSinceHit = 0f;
    }

    private void CreateBubble()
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
    }

    private void RefreshVisual()
    {
        if (bubble) bubble.enabled = IsCharged;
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
