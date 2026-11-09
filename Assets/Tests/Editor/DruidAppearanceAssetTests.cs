using NUnit.Framework;
using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class DruidAppearanceAssetTests
{
    private const string AppearancePath = "Assets/Project/Prefabs/Appearance Druid.prefab";
    private const string PickerPath = "Assets/Project/Prefabs/UI/Canvas Pick Hero.prefab";

    [Test]
    public void GameSceneDruidReference_StillTargetsTheGeneratedPrefabRoot()
    {
        GameObject appearance = AssetDatabase.LoadAssetAtPath<GameObject>(AppearancePath);

        Assert.That(appearance, Is.Not.Null);
        Assert.That(AssetDatabase.TryGetGUIDAndLocalFileIdentifier(
            appearance, out string guid, out long localId), Is.True);
        Assert.That(guid, Is.EqualTo("dde182f8acf93ec4fb17cd1848ec712e"));
        Assert.That(localId, Is.EqualTo(3096277343389369540L),
            "Game.unity serializes this local file ID in its Druid prefab reference.");
        Assert.That(appearance.GetComponent<Appearance>(), Is.Not.Null);
        Assert.That(appearance.GetComponent<SpriteRenderer>().color, Is.EqualTo(Color.white));
    }

    [Test]
    public void PickerDruidPortrait_IsUntintedAndUsesTheApprovedSmallerScale()
    {
        GameObject picker = AssetDatabase.LoadAssetAtPath<GameObject>(PickerPath);
        Transform portrait = picker.transform.Find("Panel Class/Button Druid/Pic");
        RawImage image = portrait.GetComponent<RawImage>();

        Assert.That(image.color, Is.EqualTo(Color.white));
        Assert.That(portrait.localScale, Is.EqualTo(Vector3.one));
    }

    [Test]
    public void DruidHeadFix_PreservesBodyBaselineAndOverallSpriteBounds()
    {
        Texture2D sheet = LoadPng("Assets/Project/Art/Heroes/Druid.png");
        string[] directions = { "idle", "up", "up-right", "down", "down-right", "side" };
        int[] headCutoffs = { 39, 36, 38, 36, 38, 40 };

        try
        {
            for (int row = 0; row < directions.Length; row++)
            {
                Texture2D original = LoadPng(
                    $"Design/HeroSpritePack/druid-head/source/druid-{directions[row]}.png");
                try
                {
                    int frameCount = directions[row] == "idle" ? 1 : 4;
                    for (int frame = 0; frame < frameCount; frame++)
                    {
                        RectInt before = ContentBounds(original, frame * 96, 0);
                        RectInt after = ContentBounds(sheet, frame * 96, row * 96);

                        int boundsTolerance = directions[row] == "side" ? 8 : 5;
                        Assert.That(Math.Abs(after.width - before.width),
                            Is.LessThanOrEqualTo(boundsTolerance),
                            $"{directions[row]} frame {frame}: width changed too much");
                        Assert.That(Math.Abs(after.height - before.height),
                            Is.LessThanOrEqualTo(boundsTolerance),
                            $"{directions[row]} frame {frame}: height changed too much");
                        Assert.That(after.yMax, Is.EqualTo(before.yMax),
                            $"{directions[row]} frame {frame}: foot baseline moved");

                        RectInt head = ContentBounds(sheet, frame * 96, row * 96,
                            headCutoffs[row]);
                        if (directions[row] == "side")
                            Assert.That(head.height, Is.InRange(23, 25),
                                $"side frame {frame}: profile and hair still read too large");
                        else
                            Assert.That(head.height, Is.InRange(26, 29),
                                $"{directions[row]} frame {frame}: head is out of scale with the other animations");

                        for (int y = headCutoffs[row]; y < 96; y++)
                        for (int x = 0; x < 96; x++)
                            Assert.That(Pixel(original, frame * 96 + x, y),
                                Is.EqualTo(Pixel(sheet, frame * 96 + x, row * 96 + y)),
                                $"{directions[row]} frame {frame}: body changed at {x},{y}");
                    }
                }
                finally
                {
                    UnityEngine.Object.DestroyImmediate(original);
                }
            }
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(sheet);
        }
    }

    private static Texture2D LoadPng(string path)
    {
        var texture = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        Assert.That(texture.LoadImage(File.ReadAllBytes(path)), Is.True, path);
        return texture;
    }

    private static RectInt ContentBounds(Texture2D texture, int left, int top)
    {
        return ContentBounds(texture, left, top, 96);
    }

    private static RectInt ContentBounds(Texture2D texture, int left, int top, int height)
    {
        Color32 background = Pixel(texture, left, top);
        int minX = 96, minY = 96, maxX = -1, maxY = -1;
        for (int y = 0; y < height; y++)
        for (int x = 0; x < 96; x++)
        {
            Color32 pixel = Pixel(texture, left + x, top + y);
            bool isBackground = background.a < 16
                ? pixel.a < 16
                : Math.Abs(pixel.r - background.r) + Math.Abs(pixel.g - background.g) +
                  Math.Abs(pixel.b - background.b) < 24;
            if (isBackground) continue;

            minX = Math.Min(minX, x);
            minY = Math.Min(minY, y);
            maxX = Math.Max(maxX, x);
            maxY = Math.Max(maxY, y);
        }

        Assert.That(maxX, Is.GreaterThanOrEqualTo(minX), "sprite frame has no visible pixels");
        return new RectInt(minX, minY, maxX - minX + 1, maxY - minY + 1);
    }

    private static Color32 Pixel(Texture2D texture, int x, int fileY)
    {
        return texture.GetPixel(x, texture.height - 1 - fileY);
    }
}
