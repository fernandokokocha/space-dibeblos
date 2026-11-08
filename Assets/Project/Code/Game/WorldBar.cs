using UnityEngine;

/// <summary>
/// Shared, sharp-edged world bar used for health, shield recharge and dash recharge.
/// </summary>
public sealed class WorldBar : MonoBehaviour
{
    private static readonly Color TrackColor = new Color32(215, 208, 215, 255);
    private static readonly Color OutlineColor = new Color32(23, 17, 38, 255);

    private Transform fill;
    private SpriteRenderer[] renderers;
    private GameObject readyBeacon;
    private Vector2 size;
    private bool showsReady;

    public float Value { get; private set; }
    public bool IsReady { get; private set; }
    public Transform FillTransform => fill;
    public GameObject ReadyBeacon => readyBeacon;

    public void Initialize(Sprite sprite, Vector2 barSize, Color fillColor,
        bool showReadyState, int sortingOrder = 0)
    {
        size = barSize;
        showsReady = showReadyState;

        SpriteRenderer outline = CreatePart("Outline", transform, sprite, OutlineColor,
            Vector3.zero, new Vector3(size.x + size.y * .45f, size.y * 1.45f, 1f),
            sortingOrder);
        SpriteRenderer track = CreatePart("Track", transform, sprite, TrackColor,
            Vector3.zero, new Vector3(size.x, size.y, 1f), sortingOrder + 1);
        SpriteRenderer fillRenderer = CreatePart("Fill", transform, sprite, fillColor,
            Vector3.zero, new Vector3(size.x, size.y, 1f), sortingOrder + 2);
        fill = fillRenderer.transform;

        if (showsReady)
            readyBeacon = CreateReadyBeacon(sprite, fillColor, sortingOrder + 3);

        renderers = GetComponentsInChildren<SpriteRenderer>(true);
        SetValue(0f, false);
    }

    public void InitializeExisting(SpriteRenderer track, SpriteRenderer fillRenderer,
        bool showReadyState, int sortingOrder = 0)
    {
        size = new Vector2(track.transform.localScale.x, track.transform.localScale.y);
        showsReady = showReadyState;
        fill = fillRenderer.transform;

        track.color = TrackColor;
        DrawOrder.Put(track, DrawOrder.WorldBars, sortingOrder + 1);
        DrawOrder.Put(fillRenderer, DrawOrder.WorldBars, sortingOrder + 2);
        CreatePart("Outline", transform, track.sprite, OutlineColor, track.transform.localPosition,
            new Vector3(size.x + size.y * .45f, size.y * 1.45f, 1f), sortingOrder);

        if (showsReady)
            readyBeacon = CreateReadyBeacon(track.sprite, fillRenderer.color, sortingOrder + 3);

        renderers = GetComponentsInChildren<SpriteRenderer>(true);
    }

    public void SetValue(float value, bool ready)
    {
        Value = Mathf.Clamp01(value);
        IsReady = showsReady && ready && Value >= 1f;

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
        GameObject beacon = new GameObject("Ready beacon");
        beacon.transform.SetParent(transform, false);
        beacon.transform.localPosition = new Vector3(size.x * .5f + size.y * .9f, 0f, 0f);

        float outer = size.y * 1.35f;
        CreatePart("Dark ring", beacon.transform, sprite, OutlineColor, Vector3.zero,
            new Vector3(outer, outer, 1f), sortingOrder);
        CreatePart("White ring", beacon.transform, sprite, Color.white, Vector3.zero,
            new Vector3(outer * .72f, outer * .72f, 1f), sortingOrder + 1);
        CreatePart("Ready color", beacon.transform, sprite, fillColor, Vector3.zero,
            new Vector3(outer * .42f, outer * .42f, 1f), sortingOrder + 2);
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
