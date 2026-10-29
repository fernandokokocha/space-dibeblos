using UnityEngine;

public class PlayerHitFeedback : MonoBehaviour
{
    [Min(0.01f)] public float dodgeFlashDuration = 0.18f;
    public Color hitColor = new Color(1f, 0.2f, 0.25f, 1f);
    public Color dodgeColor = new Color(0.2f, 0.9f, 1f, 1f);

    private Health health;
    private SpriteRenderer playerRenderer;
    private Color baseColor;
    private float feedbackUntil;
    private float flashDuration;
    private Color flashColor;

    public Color BaseColor => baseColor;

    public void Setup(Health playerHealth, SpriteRenderer appearanceRenderer)
    {
        Unsubscribe();
        health = playerHealth;
        playerRenderer = appearanceRenderer;
        if (!health || !playerRenderer)
            return;

        baseColor = playerRenderer.color;
        health.OnDamageTaken += ShowHit;
        health.OnDamageDodged += ShowDodge;
    }

    private void ShowHit()
    {
        ShowFlash(hitColor, health.playerInvulnerabilityDuration);
    }

    private void ShowDodge(Health source)
    {
        ShowFlash(dodgeColor, dodgeFlashDuration);
    }

    private void ShowFlash(Color color, float duration)
    {
        flashColor = color;
        flashDuration = Mathf.Max(duration, 0.01f);
        feedbackUntil = Time.time + flashDuration;
        playerRenderer.color = flashColor;
    }

    public void SetBaseColor(Color color)
    {
        baseColor = color;
        if (feedbackUntil <= Time.time && playerRenderer)
            playerRenderer.color = baseColor;
    }

    private void Update()
    {
        if (!playerRenderer || feedbackUntil <= 0f)
            return;

        float remaining = feedbackUntil - Time.time;
        if (remaining <= 0f)
        {
            playerRenderer.color = baseColor;
            feedbackUntil = 0f;
            return;
        }

        // A fast pulse makes the entire protected window readable in a busy crowd.
        float pulse = Mathf.PingPong(remaining * 14f, 1f);
        playerRenderer.color = Color.Lerp(baseColor, flashColor, 0.35f + pulse * 0.65f);
    }

    private void OnDestroy()
    {
        Unsubscribe();
    }

    private void Unsubscribe()
    {
        if (!health)
            return;

        health.OnDamageTaken -= ShowHit;
        health.OnDamageDodged -= ShowDodge;
    }
}
