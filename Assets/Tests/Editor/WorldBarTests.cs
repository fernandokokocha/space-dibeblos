using NUnit.Framework;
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
            bar.Initialize(sprite, new Vector2(4f, .5f), Color.green, true);

            bar.SetValue(value, value >= 1f);

            Assert.That(bar.Value, Is.EqualTo(expectedFill).Within(.001f));
            Assert.That(bar.FillTransform.localScale.x,
                Is.EqualTo(4f * expectedFill).Within(.001f));
            Assert.That(bar.IsReady, Is.EqualTo(expectedReady));
            Assert.That(bar.ReadyBeacon.activeSelf, Is.EqualTo(expectedReady));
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
            bar.Initialize(sprite, new Vector2(4f, .5f), Color.cyan, true);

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
}
