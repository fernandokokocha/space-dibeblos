using NUnit.Framework;
using UnityEditor;
using UnityEngine;

public class WorldBarTests
{
    [TestCase(0f, 0f, false)]
    [TestCase(.42f, .42f, false)]
    [TestCase(1f, 1f, true)]
    public void FillAndReadyStateFollowValue(float value, float expectedFill, bool expectedReady)
    {
        GameObject owner = new GameObject("Bar test");
        Sprite sprite = Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, 1, 1),
            new Vector2(.5f, .5f), 1f);
        try
        {
            WorldBar bar = owner.AddComponent<WorldBar>();
            bar.Initialize(sprite, WorldBar.HeroSize, Color.green, true);

            bar.SetValue(value, value >= 1f);

            Assert.That(bar.Value, Is.EqualTo(expectedFill).Within(.001f));
            Assert.That(bar.FillTransform.localScale.x,
                Is.EqualTo(WorldBar.HeroSize.x * expectedFill).Within(.001f));
            Assert.That(bar.IsReady, Is.EqualTo(expectedReady));
            Assert.That(bar.ReadyBeacon.activeSelf, Is.EqualTo(expectedReady));
            Assert.That(bar.OutlineRenderer.color,
                Is.EqualTo((Color)new Color32(23, 17, 38, 255)));
            Assert.That(owner.transform.Find("Track").GetComponent<SpriteRenderer>().color,
                Is.EqualTo((Color)new Color32(75, 67, 92, 255)),
                "missing value uses the dark track, not a white background");
        }
        finally
        {
            Object.DestroyImmediate(sprite);
            Object.DestroyImmediate(owner);
        }
    }

    [Test]
    public void ReadyRequiresAFullBar()
    {
        GameObject owner = new GameObject("Not quite ready");
        Sprite sprite = Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, 1, 1),
            new Vector2(.5f, .5f), 1f);
        try
        {
            WorldBar bar = owner.AddComponent<WorldBar>();
            bar.Initialize(sprite, WorldBar.HeroSize, Color.cyan, true);

            bar.SetValue(.99f, true);

            Assert.That(bar.IsReady, Is.False);
            Assert.That(bar.ReadyBeacon.activeSelf, Is.False);
        }
        finally
        {
            Object.DestroyImmediate(sprite);
            Object.DestroyImmediate(owner);
        }
    }

    [Test]
    public void ReadyMarkerIsAnOutlinedDiamond()
    {
        GameObject owner = new GameObject("Diamond ready marker");
        Sprite sprite = Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, 1, 1),
            new Vector2(.5f, .5f), 1f);
        try
        {
            WorldBar bar = owner.AddComponent<WorldBar>();
            bar.Initialize(sprite, WorldBar.HeroSize, Color.green, true);
            bar.SetValue(1f, true);

            Assert.That(bar.ReadyBeacon.name, Is.EqualTo("Ready diamond"));
            Assert.That(bar.ReadyBeacon.transform.localEulerAngles.z, Is.EqualTo(45f).Within(.01f));
            Assert.That(bar.ReadyBeacon.transform.Find("Dark outline"), Is.Not.Null);
            Assert.That(bar.ReadyBeacon.transform.Find("White outline"), Is.Not.Null);
            Assert.That(bar.ReadyBeacon.transform.Find("Diamond"), Is.Not.Null);
            Assert.That(bar.OutlineRenderer.color,
                Is.EqualTo((Color)new Color32(23, 17, 38, 255)),
                "ready only adds the diamond; it does not change the bar border");
        }
        finally
        {
            Object.DestroyImmediate(sprite);
            Object.DestroyImmediate(owner);
        }
    }

    [Test]
    public void LayoutStacksAvailableBarsAndClosesMissingShieldGap()
    {
        GameObject hero = new GameObject("Hero bar layout");
        try
        {
            HeroBarLayout layout = hero.AddComponent<HeroBarLayout>();
            layout.Initialize(1.5f);
            GameObject health = new GameObject("Health");
            GameObject shield = new GameObject("Shield");
            GameObject dash = new GameObject("Dash");
            layout.Register(HeroBarKind.Health, health);
            layout.Register(HeroBarKind.Shield, shield);
            layout.Register(HeroBarKind.Dash, dash);

            Assert.That(health.transform.localPosition.y, Is.EqualTo(1.5f).Within(.001f));
            Assert.That(shield.transform.localPosition.y,
                Is.EqualTo(1.5f - HeroBarLayout.Step).Within(.001f));
            Assert.That(dash.transform.localPosition.y,
                Is.EqualTo(1.5f - HeroBarLayout.Step * 2f).Within(.001f));

            layout.SetShown(HeroBarKind.Shield, false);

            Assert.That(shield.activeSelf, Is.False);
            Assert.That(dash.transform.localPosition.y,
                Is.EqualTo(1.5f - HeroBarLayout.Step).Within(.001f));
        }
        finally
        {
            Object.DestroyImmediate(hero);
        }
    }

    [Test]
    public void HeroStyleIsOptInAndDoesNotAlterMobOrBossPrefabs()
    {
        GameObject mobHealth = AssetDatabase.LoadAssetAtPath<GameObject>(
            "Assets/Project/Prefabs/UI/Health.prefab");
        GameObject bossHealth = AssetDatabase.LoadAssetAtPath<GameObject>(
            "Assets/Project/Prefabs/UI/HealthBarBoss.prefab");

        Assert.That(mobHealth.GetComponent<HealthBar>().UsesHeroStyle, Is.False);
        Assert.That(mobHealth.GetComponent<WorldBar>(), Is.Null);
        Assert.That(mobHealth.transform.Find("MaxHealth").localScale,
            Is.EqualTo(new Vector3(3.2f, .36f, 1f)));
        Assert.That(bossHealth.GetComponent<WorldBar>(), Is.Null);
        Assert.That(bossHealth.GetComponent<HealthBarBoss>(), Is.Not.Null);
    }

    [Test]
    public void HeroHealthUsesTheExactMobHealthFillColor()
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(
            "Assets/Project/Prefabs/UI/Health.prefab");
        GameObject health = Object.Instantiate(prefab);
        GameObject hero = new GameObject("Hero");
        try
        {
            Color mobColor = health.transform.Find("CurrentHealth")
                .GetComponent<SpriteRenderer>().color;
            HeroBarLayout layout = hero.AddComponent<HeroBarLayout>();
            layout.Initialize(1.5f);

            health.GetComponent<HealthBar>().UseHeroStyle(layout);

            Color heroColor = layout.Bar(HeroBarKind.Health).transform.Find("Fill")
                .GetComponent<SpriteRenderer>().color;
            Assert.That(heroColor, Is.EqualTo(mobColor));
            Assert.That(WorldBar.HeroSize.x, Is.EqualTo(1.6f).Within(.001f));
        }
        finally
        {
            Object.DestroyImmediate(health);
            Object.DestroyImmediate(hero);
        }
    }
}
