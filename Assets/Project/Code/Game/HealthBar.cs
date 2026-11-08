using UnityEngine;

public class HealthBar : MonoBehaviour
{
    [SerializeField] Transform maxHPtransform;
    [SerializeField] Transform currentHPtransform;
    Health health;
    WorldBar bar;

    void Start()
    {
        health = GetComponent<Health>();
        bar = gameObject.AddComponent<WorldBar>();
        bar.InitializeExisting(maxHPtransform.GetComponent<SpriteRenderer>(),
            currentHPtransform.GetComponent<SpriteRenderer>(), false);
        health.OnHPChanged += ResizeCurrent;
        ResizeCurrent(health.currentHP);
    }

    public static bool ShouldShow(float currentHP, float maxHP)
    {
        return maxHP > 0f && currentHP > 0f;
    }

    void ResizeCurrent(float currentHP)
    {
        float percentage = Mathf.Clamp01(currentHP / health.maxHP);
        bar.SetValue(percentage, false);

        bool visible = ShouldShow(currentHP, health.maxHP);
        bar.SetVisible(visible);
    }

    void OnDestroy()
    {
        if (health)
            health.OnHPChanged -= ResizeCurrent;
    }
}
