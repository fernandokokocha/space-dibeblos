using UnityEngine;

public static class MeadowPlaceholderSprites
{
    public static void FillMissing(MeadowManager meadow)
    {
        if (meadow.lightPatch == null) meadow.lightPatch = MakePatch(new Color32(34, 34, 78, 255), false);
        if (meadow.darkPatch == null) meadow.darkPatch = MakePatch(new Color32(13, 14, 43, 255), true);
    }

    private static Sprite MakePatch(Color32 color, bool tall)
    {
        const int size = 128;
        var texture = NewTexture(size);
        var pixels = new Color32[size * size];
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                Vector2 p = Point(x, y, size);
                float rx = tall ? 0.72f : 0.9f;
                float ry = tall ? 0.92f : 0.7f;
                float angle = Mathf.Atan2(p.y / ry, p.x / rx);
                float distance = Mathf.Sqrt(p.x * p.x / (rx * rx) + p.y * p.y / (ry * ry));
                float edge = 0.88f
                    + Mathf.Sin(angle * 3f + (tall ? 1.3f : 0.2f)) * 0.07f
                    + Mathf.Sin(angle * 5f + (tall ? -0.4f : 1.7f)) * 0.045f;
                Color32 pixel = color;
                pixel.a = (byte)(color.a * (1f - Mathf.SmoothStep(edge - 0.025f, edge + 0.025f, distance)));
                pixels[y * size + x] = pixel;
            }
        }
        return Finish(texture, pixels, 32f);
    }

    private static Texture2D NewTexture(int size)
    {
        var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        texture.name = "Generated meadow placeholder";
        texture.filterMode = FilterMode.Bilinear;
        texture.wrapMode = TextureWrapMode.Clamp;
        return texture;
    }

    private static Sprite Finish(Texture2D texture, Color32[] pixels, float pixelsPerUnit)
    {
        texture.SetPixels32(pixels);
        texture.Apply();
        return Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), Vector2.one * 0.5f, pixelsPerUnit);
    }

    private static Vector2 Point(int x, int y, int size) =>
        new Vector2((x + 0.5f) / size * 2f - 1f, (y + 0.5f) / size * 2f - 1f);

}
