using NUnit.Framework;
using UnityEngine;

public class SpitterStateMachineTests
{
    [Test]
    public void Positioning_ApproachesRetreatsAndStopsInsideMediumRangeBand()
    {
        SpitterStateMachine machine = CreateMachine();

        SpitterStep approach = machine.Step(Vector2.zero, Vector2.right * 10f, 1f);
        Assert.That(approach.position.x, Is.EqualTo(2f).Within(0.001f));

        SpitterStep retreat = machine.Step(Vector2.zero, Vector2.right * 2f, 1f);
        Assert.That(retreat.position.x, Is.EqualTo(-2f).Within(0.001f));

        SpitterStep hold = machine.Step(Vector2.zero, Vector2.right * 6f, 0.2f);
        Assert.That(hold.position, Is.EqualTo(Vector2.zero));
    }

    [Test]
    public void Warning_LocksAimSoSidesteppingPlayerCanDodgeShot()
    {
        SpitterStateMachine machine = CreateMachine(initialCooldown: 0f);

        SpitterStep warning = machine.Step(Vector2.zero, Vector2.right * 6f, 0.01f);
        Assert.That(warning.state, Is.EqualTo(SpitterState.Warning));
        Assert.That(warning.lockedDirection, Is.EqualTo(Vector2.right));
        Assert.That(warning.lockedTarget, Is.EqualTo(Vector2.right * 6f));

        SpitterStep shot = machine.Step(Vector2.zero, Vector2.up * 6f, 0.8f);
        Assert.That(shot.shouldFire, Is.True);
        Assert.That(shot.lockedDirection, Is.EqualTo(Vector2.right));
        Assert.That(shot.lockedTarget, Is.EqualTo(Vector2.right * 6f));
        Assert.That(shot.state, Is.EqualTo(SpitterState.Cooldown));
    }

    [Test]
    public void Cooldown_PreventsProjectileSpamInMixedWaves()
    {
        SpitterStateMachine machine = CreateMachine(initialCooldown: 0f);
        Vector2 player = Vector2.right * 6f;

        machine.Step(Vector2.zero, player, 0.01f);
        Assert.That(machine.Step(Vector2.zero, player, 0.8f).shouldFire, Is.True);
        Assert.That(machine.Step(Vector2.zero, player, 2f).shouldFire, Is.False);
        Assert.That(machine.State, Is.EqualTo(SpitterState.Cooldown));
        Assert.That(machine.Step(Vector2.zero, player, 0.4f).state, Is.EqualTo(SpitterState.Positioning));
    }

    [Test]
    public void ProjectileLifetime_IsDerivedFromReadableSpeedAndRange()
    {
        Assert.That(SpitterProjectile.CalculateLifetime(15f, 6f), Is.EqualTo(2.5f).Within(0.001f));
        Assert.That(SpitterProjectile.CalculateLifetime(15f, 0f), Is.EqualTo(0f));
    }

    private static SpitterStateMachine CreateMachine(float initialCooldown = 1f)
    {
        return new SpitterStateMachine(
            movementSpeed: 2f,
            minimumRange: 4.5f,
            preferredRange: 6f,
            maximumRange: 7.5f,
            warningDuration: 0.8f,
            shotCooldown: 2.4f,
            initialCooldown: initialCooldown);
    }
}
