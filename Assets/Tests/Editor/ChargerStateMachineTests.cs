using NUnit.Framework;
using UnityEngine;

public class ChargerStateMachineTests
{
    [Test]
    public void Warning_LocksChargeDirectionBeforePlayerCanSidestep()
    {
        ChargerStateMachine machine = CreateMachine();

        Vector2 position = machine.Step(Vector2.zero, new Vector2(4f, 0f), 1f);
        Assert.That(machine.State, Is.EqualTo(ChargerState.Warning));
        Assert.That(machine.LockedDirection, Is.EqualTo(Vector2.right));

        position = machine.Step(position, new Vector2(0f, 4f), 0.5f);
        position = machine.Step(position, new Vector2(0f, 4f), 0.5f);
        Assert.That(machine.State, Is.EqualTo(ChargerState.Charge));

        position = machine.Step(position, new Vector2(0f, 4f), 0.1f);
        Assert.That(position.x, Is.EqualTo(1.5f).Within(0.001f));
        Assert.That(position.y, Is.EqualTo(0f).Within(0.001f));
    }

    [Test]
    public void FullCycle_RequiresRecoveryAndFreshApproachBeforeAnotherWarning()
    {
        ChargerStateMachine machine = CreateMachine();
        Vector2 position = Vector2.zero;
        Vector2 player = Vector2.right * 4f;

        position = machine.Step(position, player, 1f);
        position = machine.Step(position, player, 1f);
        position = machine.Step(position, player, 1f);
        Assert.That(machine.State, Is.EqualTo(ChargerState.Recovery));

        position = machine.Step(position, player, 1.2f);
        Assert.That(machine.State, Is.EqualTo(ChargerState.Approach));

        position = machine.Step(position, player, 0.5f);
        Assert.That(machine.State, Is.EqualTo(ChargerState.Approach));
        position = machine.Step(position, player, 0.5f);
        Assert.That(machine.State, Is.EqualTo(ChargerState.Warning));
    }

    [Test]
    public void DamageMultiplier_IsStrongOnlyDuringChargeAndSafeDuringRecovery()
    {
        Assert.That(ChargerStateMachine.DamageMultiplier(ChargerState.Approach), Is.EqualTo(1f));
        Assert.That(ChargerStateMachine.DamageMultiplier(ChargerState.Warning), Is.EqualTo(1f));
        Assert.That(ChargerStateMachine.DamageMultiplier(ChargerState.Charge), Is.EqualTo(2.5f));
        Assert.That(ChargerStateMachine.DamageMultiplier(ChargerState.Recovery), Is.EqualTo(0f));
    }

    [Test]
    public void LandedCharge_LeavesFreshUnarmoredHeroBarelyAlive()
    {
        const float freshHeroHealth = 3f;
        const float chargerContactDamage = 1f;
        float remainingHealth = freshHeroHealth -
            chargerContactDamage * ChargerStateMachine.DamageMultiplier(ChargerState.Charge);

        Assert.That(remainingHealth, Is.GreaterThan(0f));
        Assert.That(remainingHealth, Is.LessThanOrEqualTo(0.5f));
    }

    [Test]
    public void ChargeEffects_UseEffectLayerAboveMobs()
    {
        GameObject mobObject = new GameObject("Meteor Ram");
        GameObject effectObject = new GameObject("Charge Lane");
        SpriteRenderer mobRenderer = mobObject.AddComponent<SpriteRenderer>();
        LineRenderer effectRenderer = effectObject.AddComponent<LineRenderer>();

        try
        {
            mobRenderer.sortingLayerName = DrawOrder.Mobs;
            mobRenderer.sortingOrder = 4;

            ChargerController.MatchMobSorting(effectRenderer, mobRenderer, 1);

            Assert.That(effectRenderer.sortingLayerName, Is.EqualTo(DrawOrder.Effects));
            Assert.That(effectRenderer.sortingOrder, Is.EqualTo(1));
            Assert.That(SortingLayer.GetLayerValueFromName(effectRenderer.sortingLayerName),
                Is.GreaterThan(SortingLayer.GetLayerValueFromName(mobRenderer.sortingLayerName)));
        }
        finally
        {
            Object.DestroyImmediate(effectObject);
            Object.DestroyImmediate(mobObject);
        }
    }

    private static ChargerStateMachine CreateMachine()
    {
        return new ChargerStateMachine(
            approachSpeed: 2f,
            triggerDistance: 5f,
            approachCooldown: 1f,
            warningDuration: 1f,
            chargeSpeed: 15f,
            chargeDistance: 9f,
            recoveryDuration: 1.2f);
    }
}
