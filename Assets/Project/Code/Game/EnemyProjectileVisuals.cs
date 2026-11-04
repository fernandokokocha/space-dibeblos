using UnityEngine;

/// <summary>
/// A shared danger signature for every projectile that can hurt the player.
/// The dark rim separates it from bright effects; the white-hot core remains
/// readable over dark mobs and backgrounds.
/// </summary>
public static class EnemyProjectileVisuals
{
    public const string OutlineName = "Danger Outline";
    public const string CoreName = "Danger Core";

    public static readonly Color OutlineColor = new Color32(48, 6, 72, 255);
    public static readonly Color CoreColor = new Color32(255, 250, 202, 255);

    private const float OutlineScale = 1.55f;
    private const float CoreScale = 0.36f;

    public static void Apply(GameObject projectile)
    {
        if (!projectile || projectile.transform.Find(OutlineName))
            return;

        SpriteRenderer source = projectile.GetComponent<SpriteRenderer>();
        if (!source || !source.sprite)
            return;

        CreateLayer(projectile.transform, source, OutlineName, OutlineColor,
            OutlineScale, source.sortingOrder - 1);
        CreateLayer(projectile.transform, source, CoreName, CoreColor,
            CoreScale, source.sortingOrder + 1);
    }

    private static void CreateLayer(Transform parent, SpriteRenderer source, string name,
        Color color, float scale, int order)
    {
        GameObject layerObject = new GameObject(name);
        layerObject.transform.SetParent(parent, false);
        layerObject.transform.localScale = new Vector3(scale, scale, 1f);

        SpriteRenderer layer = layerObject.AddComponent<SpriteRenderer>();
        layer.sprite = source.sprite;
        layer.sharedMaterial = source.sharedMaterial;
        layer.flipX = source.flipX;
        layer.flipY = source.flipY;
        layer.color = color;
        layer.sortingLayerID = source.sortingLayerID;
        layer.sortingOrder = order;
    }
}
