using UnityEngine;

public static class MeadowPlaceholderSprites
{
    public static void FillMissing(MeadowManager meadow)
    {
        if (meadow.lightPatch == null) meadow.lightPatch = MakePatch(new Color32(76, 72, 126, 82), false);
        if (meadow.darkPatch == null) meadow.darkPatch = MakePatch(new Color32(8, 10, 35, 90), true);
        if (meadow.crater == null) meadow.crater = MakeProp(DrawCrater);
        if (meadow.rock == null) meadow.rock = MakeProp(DrawRock);
        if (meadow.mushroom == null) meadow.mushroom = MakeProp(DrawMushroom);
        if (meadow.grass == null) meadow.grass = MakeProp(DrawGrass);
        if (meadow.pebbles == null) meadow.pebbles = MakeProp(DrawPebbles);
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
                float rx = tall ? 0.72f : 0.88f;
                float ry = tall ? 0.9f : 0.62f;
                float distance = Mathf.Sqrt(p.x * p.x / (rx * rx) + p.y * p.y / (ry * ry));
                Color32 pixel = color;
                pixel.a = (byte)(color.a * (1f - Mathf.SmoothStep(0.56f, 1f, distance)));
                pixels[y * size + x] = pixel;
            }
        }
        return Finish(texture, pixels, 32f);
    }

    private static Sprite MakeProp(System.Func<Vector2, Color32> draw)
    {
        const int size = 64;
        var texture = NewTexture(size);
        var pixels = new Color32[size * size];
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
                pixels[y * size + x] = draw(Point(x, y, size));
        return Finish(texture, pixels, 64f);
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

    private static Color32 DrawCrater(Vector2 p)
    {
        float d = new Vector2(p.x, p.y * 1.45f).magnitude;
        if (d > 0.78f) return Clear;
        if (d > 0.58f) return new Color32(78, 68, 112, 230);
        if (d > 0.44f) return new Color32(29, 26, 65, 245);
        return new Color32(12, 13, 39, 238);
    }

    private static Color32 DrawRock(Vector2 p)
    {
        float edge = Mathf.Abs(p.x) * 0.78f + Mathf.Abs(p.y) * 0.62f;
        if (p.y < -0.57f || edge > 0.78f || p.y > 0.68f - Mathf.Abs(p.x) * 0.28f) return Clear;
        return p.x + p.y > 0.2f ? new Color32(120, 117, 154, 255) : new Color32(63, 61, 94, 255);
    }

    private static Color32 DrawMushroom(Vector2 p)
    {
        if (Mathf.Abs(p.x) < 0.12f && p.y > -0.68f && p.y < 0.12f) return new Color32(116, 231, 219, 255);
        Vector2 cap = new Vector2(p.x / 0.56f, (p.y - 0.2f) / 0.34f);
        if (cap.sqrMagnitude < 1f && p.y > 0.05f) return new Color32(97, 255, 207, 255);
        if (new Vector2(p.x / 0.18f, (p.y - 0.27f) / 0.11f).sqrMagnitude < 1f) return new Color32(222, 255, 180, 255);
        return Clear;
    }

    private static Color32 DrawGrass(Vector2 p)
    {
        bool blade = Line(p, new Vector2(-0.45f, -0.6f), new Vector2(-0.23f, 0.48f)) ||
            Line(p, new Vector2(-0.1f, -0.6f), new Vector2(0.03f, 0.62f)) ||
            Line(p, new Vector2(0.23f, -0.6f), new Vector2(0.5f, 0.35f));
        return blade ? new Color32(79, 135, 145, 255) : Clear;
    }

    private static Color32 DrawPebbles(Vector2 p)
    {
        bool pebble = Ellipse(p, new Vector2(-0.42f, -0.25f), 0.2f, 0.13f) ||
            Ellipse(p, new Vector2(0.05f, 0.18f), 0.15f, 0.11f) ||
            Ellipse(p, new Vector2(0.43f, -0.12f), 0.13f, 0.09f);
        return pebble ? new Color32(111, 105, 144, 255) : Clear;
    }

    private static bool Ellipse(Vector2 p, Vector2 c, float rx, float ry)
    {
        Vector2 q = p - c;
        return q.x * q.x / (rx * rx) + q.y * q.y / (ry * ry) <= 1f;
    }

    private static bool Line(Vector2 p, Vector2 a, Vector2 b)
    {
        Vector2 ab = b - a;
        float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude);
        return Vector2.Distance(p, a + ab * t) <= 0.055f;
    }

    private static readonly Color32 Clear = new Color32(0, 0, 0, 0);
}
