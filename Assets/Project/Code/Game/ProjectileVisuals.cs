using UnityEngine;

public static class ProjectileVisuals
{
    public const string BodyName = "Projectile Body";

    public static readonly Color BeamColor = new Color32(255, 238, 82, 255);
    public static readonly Color DogColor = Color.white;

    private const float PrimaryScale = 1f;
    private const float SecondaryScale = 0.72f;

    public static void Apply(GameObject projectile, string weaponName, bool isPrimary)
    {
        Color color = weaponName == Loadout.DogLauncher ? DogColor : BeamColor;
        CreateVisualBody(projectile, isPrimary, color);
        TrailRenderer trail = projectile.GetComponent<TrailRenderer>();
        if (trail) trail.enabled = false;
    }

    private static SpriteRenderer CreateVisualBody(GameObject projectile, bool isPrimary, Color color)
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
        body.color = color;
        source.enabled = false;
        return body;
    }
}
