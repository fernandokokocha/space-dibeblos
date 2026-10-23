using NUnit.Framework;
using UnityEditor;
using UnityEngine;

public class MobReadabilityTests
{
    private static readonly string[] PrefabPaths =
    {
        "Assets/Project/Prefabs/MobSwarmer.prefab",
        "Assets/Project/Prefabs/Mob1.prefab",
        "Assets/Project/Prefabs/Mob2.prefab",
        "Assets/Project/Prefabs/MobSpitter.prefab",
        "Assets/Project/Prefabs/MobElite.prefab",
        "Assets/Project/Prefabs/MobBrute.prefab"
    };

    private static readonly string[] ExpectedNames =
    {
        "Swarmer", "Blob", "Rogue", "Leakwalker", "Charger", "Brute"
    };

    private static readonly float[] ExpectedScales =
    {
        1.171429f, 1.5f, 0.542857f, 1.285714f, 1.642857f, 2.142857f
    };

    private static readonly float[] ExpectedHealthBarHeights =
    {
        0.741f, 0.774667f, 3.026316f, 0.914f, 0.509f, 0.6305f
    };

    [Test]
    public void RegularMobDisplayNames_AreThePlayerFacingNames()
    {
        for (int i = 0; i < PrefabPaths.Length; i++)
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPaths[i]);
            Assert.That(prefab.GetComponent<Mob>().definition.displayName,
                Is.EqualTo(ExpectedNames[i]), PrefabPaths[i]);
        }
    }

    [Test]
    public void MobSizes_RespectTheSelectedHalfSizeBlobOrder()
    {
        string[] sizeOrder =
        {
            "Assets/Project/Prefabs/Mob1.prefab",
            "Assets/Project/Prefabs/MobSwarmer.prefab",
            "Assets/Project/Prefabs/Mob2.prefab",
            "Assets/Project/Prefabs/MobSpitter.prefab",
            "Assets/Project/Prefabs/MobElite.prefab",
            "Assets/Project/Prefabs/MobBrute.prefab"
        };

        float previousWidth = 0f;
        for (int i = 0; i < sizeOrder.Length; i++)
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(sizeOrder[i]);
            CapsuleCollider2D contact = prefab.GetComponentInChildren<DealDamage>()
                .GetComponent<CapsuleCollider2D>();
            float width = contact.size.x * Mathf.Abs(contact.transform.lossyScale.x);
            Assert.That(width, Is.GreaterThan(previousWidth), sizeOrder[i]);
            previousWidth = width;
        }
    }

    [Test]
    public void MobBodies_AreGrownWithoutGrowingTheirHealthBars()
    {
        for (int i = 0; i < PrefabPaths.Length; i++)
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPaths[i]);
            Assert.That(prefab.transform.localScale.x,
                Is.EqualTo(ExpectedScales[i]).Within(0.001f), PrefabPaths[i]);

            Health health = prefab.GetComponentInChildren<Health>();
            float healthBarWorldScale = prefab.transform.localScale.x * health.transform.localScale.x;
            Assert.That(healthBarWorldScale,
                Is.EqualTo(0.32f).Within(0.001f), PrefabPaths[i]);
        }
    }

    [Test]
    public void HealthBars_SitAtARogueSizedGapAboveVisibleArt()
    {
        for (int i = 0; i < PrefabPaths.Length; i++)
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPaths[i]);
            Health health = prefab.GetComponentInChildren<Health>();
            Assert.That(health.transform.localPosition.y,
                Is.EqualTo(ExpectedHealthBarHeights[i]).Within(0.001f), PrefabPaths[i]);
        }
    }

    [Test]
    public void AppliedPaletteChoices_ArePickleBlobAndCobaltCharger()
    {
        GameObject blob = AssetDatabase.LoadAssetAtPath<GameObject>(
            "Assets/Project/Prefabs/Mob1.prefab");
        GameObject charger = AssetDatabase.LoadAssetAtPath<GameObject>(
            "Assets/Project/Prefabs/MobElite.prefab");

        MobVisualFeedback blobVisuals = blob.GetComponent<MobVisualFeedback>();
        MobVisualFeedback chargerVisuals = charger.GetComponent<MobVisualFeedback>();
        Assert.That(blobVisuals.paletteShader, Is.Not.Null);
        Assert.That(chargerVisuals.paletteShader, Is.SameAs(blobVisuals.paletteShader));
        Assert.That(blobVisuals.hueShiftDegrees, Is.EqualTo(82f));
        Assert.That(blobVisuals.paletteSaturation, Is.EqualTo(1.25f));
        Assert.That(chargerVisuals.hueShiftDegrees, Is.EqualTo(176f));
        Assert.That(chargerVisuals.paletteSaturation, Is.EqualTo(1.2f));
    }

    [Test]
    public void RegularMobHealthBars_AreSlimAndStayRed()
    {
        GameObject healthPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(
            "Assets/Project/Prefabs/UI/Health.prefab");
        Transform maximum = healthPrefab.transform.Find("MaxHealth");
        Transform current = healthPrefab.transform.Find("CurrentHealth");

        Assert.That(maximum.localScale.x, Is.EqualTo(3.2f).Within(0.001f));
        Assert.That(maximum.localScale.y, Is.EqualTo(0.36f).Within(0.001f));
        Color fill = current.GetComponent<SpriteRenderer>().color;
        Assert.That(fill.r, Is.EqualTo(1f).Within(0.001f));
        Assert.That(fill.g, Is.Zero.Within(0.001f));
        Assert.That(fill.b, Is.Zero.Within(0.001f));
    }

    [TestCase(10f, 10f, false)]
    [TestCase(9.99f, 10f, true)]
    [TestCase(0f, 10f, true)]
    public void HealthBarVisibility_OnlyShowsAfterHealthIsMissing(float current, float maximum, bool expected)
    {
        Assert.That(HealthBar.ShouldShow(current, maximum), Is.EqualTo(expected));
    }
}
