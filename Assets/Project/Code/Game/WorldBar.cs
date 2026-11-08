using UnityEngine;

/// <summary>
/// Shared, sharp-edged world bar used for health, shield recharge and dash recharge.
/// </summary>
public sealed class WorldBar : MonoBehaviour
{
    // The mockup's 112 x 9 bar, scaled to the existing 1.28-unit hero-bar width.
    public static readonly Vector2 HeroSize = new Vector2(1.28f, 1.28f * 9f / 112f);
    public const float HeroBorder = 1.28f * 3f / 112f;

    private static readonly Color TrackColor = new Color32(215, 208, 215, 255);
    private static readonly Color OutlineColor = new Color32(23, 17, 38, 255);

    private Transform fill;
    private SpriteRenderer[] renderers;
    private GameObject readyBeacon;
    private SpriteRenderer outline;
    private Vector2 size;
    private bool showsReady;

    public float Value { get; private set; }
    public bool IsReady { get; private set; }
    public Transform FillTransform => fill;
    public GameObject ReadyBeacon => readyBeacon;
    public SpriteRenderer OutlineRenderer => outline;

    public void Initialize(Sprite sprite, Vector2 barSize, Color fillColor,
        bool showReadyState, int sortingOrder = 0)
    {
        size = barSize;
        showsReady = showReadyState;

        outline = CreatePart("Border", transform, sprite, OutlineColor,
            Vector3.zero, new Vector3(size.x + HeroBorder * 2f,
                size.y + HeroBorder * 2f, 1f), sortingOrder);
        CreatePart("Track", transform, sprite, TrackColor,
            Vector3.zero, new Vector3(size.x, size.y, 1f), sortingOrder + 1);
        SpriteRenderer fillRenderer = CreatePart("Fill", transform, sprite, fillColor,
            Vector3.zero, new Vector3(size.x, size.y, 1f), sortingOrder + 2);
        fill = fillRenderer.transform;

        if (showsReady)
            readyBeacon = CreateReadyBeacon(sprite, fillColor, sortingOrder + 3);

        renderers = GetComponentsInChildren<SpriteRenderer>(true);
        SetValue(0f, false);
    }

    public void SetValue(float value, bool ready)
    {
        Value = Mathf.Clamp01(value);
        IsReady = showsReady && ready && Value >= 1f;

        if (outline)
            outline.color = IsReady ? Color.white : OutlineColor;

        if (fill)
        {
            fill.localScale = new Vector3(size.x * Value, size.y, 1f);
            fill.localPosition = new Vector3(-size.x * (1f - Value) * .5f, 0f, 0f);
        }

        if (readyBeacon)
            readyBeacon.SetActive(IsReady);
    }

    public void SetVisible(bool visible)
    {
        if (renderers == null)
            renderers = GetComponentsInChildren<SpriteRenderer>(true);
        foreach (SpriteRenderer renderer in renderers)
            renderer.enabled = visible;
    }

    private GameObject CreateReadyBeacon(Sprite sprite, Color fillColor, int sortingOrder)
    {
        GameObject beacon = new GameObject("Ready diamond");
        beacon.transform.SetParent(transform, false);
        float pip = size.x * 6f / 112f;
        beacon.transform.localPosition = new Vector3(
            size.x * .5f + HeroBorder * 2.6f + pip * 1.3f, 0f, 0f);
        beacon.transform.localRotation = Quaternion.Euler(0f, 0f, 45f);

        CreatePart("Dark outline", beacon.transform, sprite, OutlineColor, Vector3.zero,
            new Vector3(pip + HeroBorder * 4f, pip + HeroBorder * 4f, 1f), sortingOrder);
        CreatePart("White outline", beacon.transform, sprite, Color.white, Vector3.zero,
            new Vector3(pip + HeroBorder * 2f, pip + HeroBorder * 2f, 1f), sortingOrder + 1);
        CreatePart("Diamond", beacon.transform, sprite, fillColor, Vector3.zero,
            new Vector3(pip, pip, 1f), sortingOrder + 2);
        return beacon;
    }

    private static SpriteRenderer CreatePart(string name, Transform parent, Sprite sprite,
        Color color, Vector3 localPosition, Vector3 localScale, int sortingOrder)
    {
        GameObject part = new GameObject(name);
        part.transform.SetParent(parent, false);
        part.transform.localPosition = localPosition;
        part.transform.localScale = localScale;
        SpriteRenderer renderer = part.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.color = color;
        DrawOrder.Put(renderer, DrawOrder.WorldBars, sortingOrder);
        return renderer;
    }
}

public enum HeroBarKind
{
    Health,
    Shield,
    Dash
}

/// <summary>Stacks the available hero bars without leaving holes for unavailable abilities.</summary>
public sealed class HeroBarLayout : MonoBehaviour
{
    public const float Gap = 1.28f * 4f / 112f;
    public static float Step => WorldBar.HeroSize.y + WorldBar.HeroBorder * 2f + Gap;

    private readonly GameObject[] bars = new GameObject[3];
    private readonly bool[] shown = new bool[3];
    private float topY;

    public void Initialize(float healthBarY)
    {
        topY = healthBarY;
        Reflow();
    }

    public void Register(HeroBarKind kind, GameObject bar, bool isShown = true)
    {
        int index = (int)kind;
        bars[index] = bar;
        shown[index] = isShown;
        bar.transform.SetParent(transform, false);
        bar.SetActive(isShown);
        Reflow();
    }

    public void SetShown(HeroBarKind kind, bool isShown)
    {
        int index = (int)kind;
        shown[index] = isShown;
        if (bars[index])
            bars[index].SetActive(isShown);
        Reflow();
    }

    public GameObject Bar(HeroBarKind kind) => bars[(int)kind];

    private void Reflow()
    {
        int visibleIndex = 0;
        for (int i = 0; i < bars.Length; i++)
        {
            if (!bars[i] || !shown[i]) continue;
            bars[i].transform.localPosition = new Vector3(0f, topY - Step * visibleIndex, 0f);
            visibleIndex++;
        }
    }
}
