using UnityEngine;

/// <summary>
/// The game's single back-to-front draw order. Use these named layers for broad
/// categories; sortingOrder is only for small, local ordering inside a category.
/// </summary>
public static class DrawOrder
{
    public const string Background = "Background";
    public const string Pickups = "Pickups";
    public const string WorldObjects = "World objects";
    public const string Mobs = "Mobs";
    public const string Effects = "Effects";
    public const string Projectiles = "Projectiles";
    public const string Hero = "Hero";
    public const string WorldBars = "World bars";
    public const string Hud = "HUD";
    public const string Panels = "Panels";

    public static void Put(Renderer renderer, string layer, int order = 0)
    {
        renderer.sortingLayerName = layer;
        renderer.sortingOrder = order;
    }

    public static void Put(Canvas canvas, string layer, int order = 0)
    {
        canvas.sortingLayerName = layer;
        canvas.sortingOrder = order;
    }
}
