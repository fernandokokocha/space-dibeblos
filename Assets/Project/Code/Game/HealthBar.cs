using UnityEngine;

public class HealthBar : MonoBehaviour
{
    [SerializeField] Transform maxHPtransform;
    [SerializeField] Transform currentHPtransform;
    Health health;

    void Start()
    {
        health = GetComponent<Health>();
        health.OnHPChanged += ResizeCurrent;
        ResizeCurrent(health.currentHP);
    }

    public static bool ShouldShow(float currentHP, float maxHP)
    {
        return maxHP > 0f && currentHP < maxHP;
    }

    void ResizeCurrent(float currentHP)
    {
        float percentage = Mathf.Clamp01(currentHP / health.maxHP);
        float missingPercentage = 1.0f - percentage;

        currentHPtransform.localPosition = new Vector3(
            (
                maxHPtransform.localPosition.x
                - (missingPercentage / 2.0f * maxHPtransform.localScale.x)
            ),
            maxHPtransform.localPosition.y,
            0.0f
        );
        currentHPtransform.localScale = new Vector3(
            maxHPtransform.localScale.x * percentage,
            maxHPtransform.localScale.y,
            maxHPtransform.localScale.z
        );

        bool visible = ShouldShow(currentHP, health.maxHP);
        foreach (SpriteRenderer renderer in GetComponentsInChildren<SpriteRenderer>(true))
            renderer.enabled = visible;
    }

    void OnDestroy()
    {
        if (health)
            health.OnHPChanged -= ResizeCurrent;
    }
}
