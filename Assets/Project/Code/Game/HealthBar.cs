using UnityEngine;

public class HealthBar : MonoBehaviour
{
    [SerializeField] Transform maxHPtransform;
    [SerializeField] Transform currentHPtransform;
    Health health;
    WorldBar bar;
    bool initialized;
    bool heroStyle;

    void Start()
    {
        EnsureInitialized();
        ResizeCurrent(health.currentHP);
    }

    public bool UsesHeroStyle => heroStyle;

    public void UseHeroStyle(HeroBarLayout layout)
    {
        heroStyle = true;
        EnsureInitialized();
        if (!bar)
        {
            SpriteRenderer track = maxHPtransform.GetComponent<SpriteRenderer>();
            Color mobHealthColor = currentHPtransform.GetComponent<SpriteRenderer>().color;
            GameObject root = new GameObject("Hero health bar");
            bar = root.AddComponent<WorldBar>();
            bar.Initialize(track.sprite, WorldBar.HeroSize, mobHealthColor, false);
            layout.Register(HeroBarKind.Health, root);
        }

        SetLegacyRenderersVisible(false);
        ResizeCurrent(health.currentHP);
    }

    private void EnsureInitialized()
    {
        if (initialized) return;
        initialized = true;
        health = GetComponent<Health>();
        health.OnHPChanged += ResizeCurrent;
    }

    public static bool ShouldShow(float currentHP, float maxHP)
    {
        return maxHP > 0f && currentHP > 0f;
    }

    void ResizeCurrent(float currentHP)
    {
        float percentage = Mathf.Clamp01(currentHP / health.maxHP);
        bool visible = ShouldShow(currentHP, health.maxHP);
        if (heroStyle && bar)
        {
            bar.SetValue(percentage, false);
            bar.SetVisible(visible);
            return;
        }

        float missingPercentage = 1f - percentage;
        currentHPtransform.localPosition = new Vector3(
            maxHPtransform.localPosition.x - missingPercentage * .5f * maxHPtransform.localScale.x,
            maxHPtransform.localPosition.y, 0f);
        currentHPtransform.localScale = new Vector3(maxHPtransform.localScale.x * percentage,
            maxHPtransform.localScale.y, maxHPtransform.localScale.z);
        SetLegacyRenderersVisible(visible);
    }

    private void SetLegacyRenderersVisible(bool visible)
    {
        maxHPtransform.GetComponent<SpriteRenderer>().enabled = visible;
        currentHPtransform.GetComponent<SpriteRenderer>().enabled = visible;
    }

    void OnDestroy()
    {
        if (health)
            health.OnHPChanged -= ResizeCurrent;
    }
}
