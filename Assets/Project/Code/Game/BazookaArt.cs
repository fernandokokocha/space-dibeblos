using UnityEngine;

public static class BazookaArt
{
    private const string ResourcePath = "Bazooka/bazooka";
    private static Sprite sprite;

    public static Sprite Sprite
    {
        get
        {
            if (sprite) return sprite;
            Texture2D texture = Resources.Load<Texture2D>(ResourcePath);
            if (!texture) return null;
            texture.filterMode = FilterMode.Point;
            sprite = UnityEngine.Sprite.Create(texture,
                new Rect(0f, 0f, texture.width, texture.height), Vector2.one * .5f, 96f);
            sprite.name = "Bazooka rocket";
            return sprite;
        }
    }
}
