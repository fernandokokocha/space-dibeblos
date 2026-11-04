using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

public class DrawOrderTests
{
    [Test]
    public void SortingLayers_FollowTheCanonicalBackToFrontOrder()
    {
        string[] expected =
        {
            DrawOrder.Background,
            DrawOrder.Pickups,
            DrawOrder.WorldObjects,
            DrawOrder.Mobs,
            DrawOrder.Effects,
            DrawOrder.Projectiles,
            DrawOrder.Hero,
            DrawOrder.WorldBars,
            DrawOrder.Hud,
            DrawOrder.Panels
        };

        for (int i = 1; i < expected.Length; i++)
        {
            Assert.That(SortingLayer.GetLayerValueFromName(expected[i]),
                Is.GreaterThan(SortingLayer.GetLayerValueFromName(expected[i - 1])),
                $"{expected[i]} must draw in front of {expected[i - 1]}");
        }
    }

    [TestCaseSource(nameof(ProjectilePrefabs))]
    public void ProjectilePrefabs_UseProjectileLayer(string path)
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);

        Assert.That(prefab, Is.Not.Null, path);
        Assert.That(prefab.GetComponentsInChildren<Renderer>(true), Is.Not.Empty, path);
        foreach (Renderer renderer in prefab.GetComponentsInChildren<Renderer>(true))
            Assert.That(renderer.sortingLayerName, Is.EqualTo(DrawOrder.Projectiles),
                $"{path}: {renderer.name}");
    }

    [TestCaseSource(nameof(PanelPrefabs))]
    public void PanelPrefabs_UsePanelLayer(string path)
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);

        Assert.That(prefab, Is.Not.Null, path);
        Canvas canvas = prefab.GetComponentInChildren<Canvas>(true);
        Assert.That(canvas, Is.Not.Null, path);
        Assert.That(canvas.sortingLayerName, Is.EqualTo(DrawOrder.Panels), path);
    }

    private static IEnumerable<string> ProjectilePrefabs()
    {
        yield return "Assets/Project/Prefabs/Bullet.prefab";
        yield return "Assets/Project/Prefabs/Bullet Boss.prefab";
        yield return "Assets/Project/Prefabs/Bullet Dog.prefab";
        yield return "Assets/Project/Prefabs/Plasma Grenade.prefab";
        yield return "Assets/Project/Prefabs/Spitter Projectile.prefab";
    }

    private static IEnumerable<string> PanelPrefabs()
    {
        yield return "Assets/Project/Prefabs/UI/Canvas LevelUp.prefab";
        yield return "Assets/Project/Prefabs/UI/Canvas Stats.prefab";
        yield return "Assets/Project/Prefabs/UI/Canvas History.prefab";
        yield return "Assets/Project/Prefabs/UI/Canvas Pick Hero.prefab";
    }
}
