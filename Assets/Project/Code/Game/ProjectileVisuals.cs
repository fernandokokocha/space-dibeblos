using UnityEngine;

public static class ProjectileVisuals
{
    public const string BodyName = "Projectile Body";
    public const string LifestealMarkerName = "Lifesteal Core";
    public const string CriticalMarkerName = "Critical Halo";

    public static readonly Color PrimaryColor = new Color32(255, 238, 82, 255);
    public static readonly Color SecondaryColor = new Color32(105, 205, 255, 255);
    public static readonly Color LifestealColor = new Color32(255, 74, 170, 255);
    public static readonly Color CriticalColor = new Color32(255, 250, 205, 180);

    private const float PrimaryScale = 1.15f;
    private const float SecondaryScale = 0.82f;

    public static void Apply(GameObject projectile, bool isPrimary, bool hasLifesteal, bool hasPiercing, bool isCritical)
    {
        SpriteRenderer body = CreateVisualBody(projectile, isPrimary);

        if (hasLifesteal && body)
        {
            AddMarker(body.transform, body, LifestealMarkerName, LifestealColor, 0.46f, 1);
        }

        if (isCritical && body)
        {
            AddMarker(body.transform, body, CriticalMarkerName, CriticalColor, 1.55f, -1);
        }

        ConfigurePiercingTrail(projectile.GetComponent<TrailRenderer>(), hasPiercing);
    }

    private static SpriteRenderer CreateVisualBody(GameObject projectile, bool isPrimary)
    {
        SpriteRenderer source = projectile.GetComponent<SpriteRenderer>();
        if (!source) return null;

        GameObject bodyObject = new GameObject(BodyName);
        bodyObject.transform.SetParent(projectile.transform, false);
        float roleScale = isPrimary ? PrimaryScale : SecondaryScale;
        bodyObject.transform.localScale = new Vector3(roleScale, roleScale, 1f);

        SpriteRenderer body = bodyObject.AddComponent<SpriteRenderer>();
        body.sprite = source.sprite;
        body.sharedMaterial = source.sharedMaterial;
        body.flipX = source.flipX;
        body.flipY = source.flipY;
        body.sortingLayerID = source.sortingLayerID;
        body.sortingOrder = source.sortingOrder;
        body.color = isPrimary ? PrimaryColor : SecondaryColor;
        source.enabled = false;
        return body;
    }

    private static void AddMarker(Transform parent, SpriteRenderer body, string markerName, Color color, float scale, int orderOffset)
    {
        GameObject marker = new GameObject(markerName);
        marker.transform.SetParent(parent, false);
        marker.transform.localScale = new Vector3(scale, scale, 1f);

        SpriteRenderer renderer = marker.AddComponent<SpriteRenderer>();
        renderer.sprite = body.sprite;
        renderer.sharedMaterial = body.sharedMaterial;
        renderer.color = color;
        renderer.sortingLayerID = body.sortingLayerID;
        renderer.sortingOrder = body.sortingOrder + orderOffset;
    }

    private static void ConfigurePiercingTrail(TrailRenderer trail, bool hasPiercing)
    {
        if (!trail) return;

        trail.enabled = hasPiercing;
        if (!hasPiercing) return;

        trail.time = 0.07f;
        trail.widthMultiplier = 0.55f;
        trail.colorGradient = new Gradient
        {
            colorKeys = new[]
            {
                new GradientColorKey(new Color32(85, 255, 245, 255), 0f),
                new GradientColorKey(new Color32(75, 145, 255, 255), 1f)
            },
            alphaKeys = new[]
            {
                new GradientAlphaKey(0.8f, 0f),
                new GradientAlphaKey(0f, 1f)
            }
        };
    }
}
