using NUnit.Framework;
using UnityEngine;

public class MobVisualFeedbackTests
{
    [Test]
    public void Death_HidesHealthBarBeforeVisualAnimation()
    {
        GameObject healthObject = new GameObject("Health");
        GameObject healthBar = new GameObject("Health Bar");
        healthBar.transform.SetParent(healthObject.transform);
        SpriteRenderer healthBarRenderer = healthBar.AddComponent<SpriteRenderer>();

        MobVisualFeedback.HideRenderers(healthObject.transform);

        Assert.That(healthBarRenderer.enabled, Is.False);

        Object.DestroyImmediate(healthObject);
    }

    [Test]
    public void MovementPose_BobsAndSquashesWithoutChangingPhysicsTransform()
    {
        MobVisualFeedback.VisualPose pose = MobVisualFeedback.EvaluateMovement(
            Mathf.PI * 0.5f,
            0.08f,
            0.06f);

        Assert.That(pose.localPosition.x, Is.Zero);
        Assert.That(pose.localPosition.y, Is.EqualTo(0.08f).Within(0.0001f));
        Assert.That(pose.localScale.x, Is.EqualTo(1.06f).Within(0.0001f));
        Assert.That(pose.localScale.y, Is.EqualTo(0.94f).Within(0.0001f));
    }

    [Test]
    public void DeathPose_ShrinksFadesAndFloatsUp()
    {
        MobVisualFeedback.VisualPose pose = MobVisualFeedback.EvaluateDeath(0.5f, 1f);

        Assert.That(pose.localPosition.y, Is.EqualTo(0.18f).Within(0.0001f));
        Assert.That(pose.localScale.x, Is.EqualTo(0.55f).Within(0.0001f));
        Assert.That(pose.alpha, Is.EqualTo(0.5f).Within(0.0001f));
        Assert.That(pose.rotationDegrees, Is.EqualTo(14f).Within(0.0001f));
    }

    [Test]
    public void DeathPose_ClampsProgress()
    {
        MobVisualFeedback.VisualPose pose = MobVisualFeedback.EvaluateDeath(4f, -1f);

        Assert.That(pose.localScale.x, Is.EqualTo(0.1f).Within(0.0001f));
        Assert.That(pose.alpha, Is.Zero);
        Assert.That(pose.rotationDegrees, Is.EqualTo(-28f).Within(0.0001f));
    }
}
