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

}
#endif
