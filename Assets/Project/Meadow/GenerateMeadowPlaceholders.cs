#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class GenerateMeadowPlaceholders
{
    private const string Folder = "Assets/Project/Meadow";

    [MenuItem("Space Dibeblos/Generate Meadow Placeholders")]
    public static void Generate()
    {
        WriteSprite("Meadow Patch Light", 256, DrawLightPatch);
        WriteSprite("Meadow Patch Dark", 256, DrawDarkPatch);
        WriteSprite("Meadow Crater", 96, DrawCrater);
        WriteSprite("Meadow Rock", 80, DrawRock);
        WriteSprite("Meadow Mushroom", 80, DrawMushroom);
        WriteSprite("Meadow Grass", 80, DrawGrass);
        WriteSprite("Meadow Pebbles", 80, DrawPebbles);
        AssetDatabase.Refresh();
    }

    public static void GenerateAndConfigureScene()
    {
        Generate();

        var scene = EditorSceneManager.OpenScene("Assets/Project/Scenes/Game.unity", OpenSceneMode.Single);
        GameObject grid = GameObject.Find("Grid");
        GameObject oldTilemap = GameObject.Find("Tilemap");
        GameObject oldManager = GameObject.Find("TilesManager");
        if (oldTilemap != null)
            Object.DestroyImmediate(oldTilemap);
        if (oldManager != null)
            Object.DestroyImmediate(oldManager);

        var meadowObject = new GameObject("Alien Meadow");
        meadowObject.transform.SetParent(grid.transform, false);
        var meadow = meadowObject.AddComponent<MeadowManager>();
        meadow.playerMovement = GameObject.Find("Player").GetComponent<PlayerMovement>();
        meadow.lightPatch = Load("Meadow Patch Light");
        meadow.darkPatch = Load("Meadow Patch Dark");
        meadow.crater = Load("Meadow Crater");
        meadow.rock = Load("Meadow Rock");
        meadow.mushroom = Load("Meadow Mushroom");
        meadow.grass = Load("Meadow Grass");
        meadow.pebbles = Load("Meadow Pebbles");

        Camera.main.backgroundColor = new Color32(22, 20, 52, 255);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    private static Sprite Load(string name)
    {
        return AssetDatabase.LoadAssetAtPath<Sprite>($"{Folder}/{name}.png");
    }

    private static void WriteSprite(string name, int size, System.Func<int, int, int, Color32> painter)
    {
        var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        var pixels = new Color32[size * size];
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
                pixels[y * size + x] = painter(x, y, size);
        texture.SetPixels32(pixels);
        texture.Apply();

        string path = $"{Folder}/{name}.png";
        File.WriteAllBytes(path, texture.EncodeToPNG());
        Object.DestroyImmediate(texture);
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType = TextureImporterType.Sprite;
        importer.spritePixelsPerUnit = 64f;
        importer.mipmapEnabled = false;
        importer.filterMode = FilterMode.Bilinear;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.SaveAndReimport();
    }

    private static Color32 DrawLightPatch(int x, int y, int size)
    {
        return SoftOval(x, y, size, new Color32(76, 72, 126, 82), 0.83f, 0.59f, 0.16f);
    }

    private static Color32 DrawDarkPatch(int x, int y, int size)
    {
        return SoftOval(x, y, size, new Color32(8, 10, 35, 90), 0.72f, 0.88f, -0.22f);
    }

    private static Color32 SoftOval(int x, int y, int size, Color32 color, float radiusX, float radiusY, float skew)
    {
        float nx = (x + 0.5f) / size * 2f - 1f;
        float ny = (y + 0.5f) / size * 2f - 1f;
        nx += ny * skew;
        float distance = Mathf.Sqrt(nx * nx / (radiusX * radiusX) + ny * ny / (radiusY * radiusY));
        float alpha = 1f - Mathf.SmoothStep(0.58f, 1f, distance);
        color.a = (byte)(color.a * Mathf.Clamp01(alpha));
        return color;
    }

    private static Color32 DrawCrater(int x, int y, int size)
    {
        Vector2 p = Normalized(x, y, size);
        float d = new Vector2(p.x, p.y * 1.45f).magnitude;
        if (d > 0.78f) return Clear;
        if (d > 0.58f) return new Color32(78, 68, 112, 230);
        if (d > 0.44f) return new Color32(29, 26, 65, 245);
        return new Color32(12, 13, 39, 238);
    }

    private static Color32 DrawRock(int x, int y, int size)
    {
        Vector2 p = Normalized(x, y, size);
        float edge = Mathf.Abs(p.x) * 0.78f + Mathf.Abs(p.y) * 0.62f;
        if (p.y < -0.57f || edge > 0.78f || p.y > 0.68f - Mathf.Abs(p.x) * 0.28f) return Clear;
        return p.x + p.y > 0.2f ? new Color32(120, 117, 154, 255) : new Color32(63, 61, 94, 255);
    }

    private static Color32 DrawMushroom(int x, int y, int size)
    {
        Vector2 p = Normalized(x, y, size);
        if (Mathf.Abs(p.x) < 0.12f && p.y > -0.68f && p.y < 0.12f)
            return new Color32(116, 231, 219, 255);
        Vector2 cap = new Vector2(p.x / 0.56f, (p.y - 0.2f) / 0.34f);
        if (cap.sqrMagnitude < 1f && p.y > 0.05f)
            return new Color32(97, 255, 207, 255);
        if (new Vector2(p.x / 0.18f, (p.y - 0.27f) / 0.11f).sqrMagnitude < 1f)
            return new Color32(222, 255, 180, 255);
        return Clear;
    }

    private static Color32 DrawGrass(int x, int y, int size)
    {
        Vector2 p = Normalized(x, y, size);
        bool blade = Line(p, new Vector2(-0.45f, -0.6f), new Vector2(-0.23f, 0.48f), 0.055f) ||
            Line(p, new Vector2(-0.1f, -0.6f), new Vector2(0.03f, 0.62f), 0.055f) ||
            Line(p, new Vector2(0.23f, -0.6f), new Vector2(0.5f, 0.35f), 0.055f);
        return blade ? new Color32(79, 135, 145, 255) : Clear;
    }

    private static Color32 DrawPebbles(int x, int y, int size)
    {
        Vector2 p = Normalized(x, y, size);
        bool pebble = Ellipse(p, new Vector2(-0.42f, -0.25f), 0.2f, 0.13f) ||
            Ellipse(p, new Vector2(0.05f, 0.18f), 0.15f, 0.11f) ||
            Ellipse(p, new Vector2(0.43f, -0.12f), 0.13f, 0.09f);
        return pebble ? new Color32(111, 105, 144, 255) : Clear;
    }

    private static Vector2 Normalized(int x, int y, int size)
    {
        return new Vector2((x + 0.5f) / size * 2f - 1f, (y + 0.5f) / size * 2f - 1f);
    }

    private static bool Ellipse(Vector2 p, Vector2 center, float rx, float ry)
    {
        Vector2 q = p - center;
        return q.x * q.x / (rx * rx) + q.y * q.y / (ry * ry) <= 1f;
    }

    private static bool Line(Vector2 p, Vector2 a, Vector2 b, float width)
    {
        Vector2 ab = b - a;
        float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude);
        return Vector2.Distance(p, a + ab * t) <= width;
    }

    private static readonly Color32 Clear = new Color32(0, 0, 0, 0);
}
#endif
