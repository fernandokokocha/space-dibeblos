using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Stats : MonoBehaviour
{
    [System.NonSerialized] public string klass = "N/A";

    [System.NonSerialized] public float baseCooldown = 1.0f;
    [System.NonSerialized] public float cooldown = 1.0f;

    [System.NonSerialized] public float baseAttackSpeed = 1.0f;
    [System.NonSerialized] public float attackSpeed = 1.0f;

    [System.NonSerialized] public float baseDamage = 1.0f;
    [System.NonSerialized] public float damage = 1.0f;

    [System.NonSerialized] public int baseProjectiles = 1;
    [System.NonSerialized] public int projectiles = 1;

    [System.NonSerialized] public float baseLifesteal = 0.0f;
    [System.NonSerialized] public float lifesteal = 0.0f;

    [System.NonSerialized] public float baseRange = 10.0f;
    [System.NonSerialized] public float range = 10.0f;

    [System.NonSerialized] public float baseMovementSpeed = 10.0f;
    [System.NonSerialized] public float movementSpeed = 10.0f;

    [System.NonSerialized] public int baseHP = 6;

    public void Setup(GameSetup gameSetup)
    {
        klass = gameSetup.klass;

        baseHP += gameSetup.bonusHP;

        baseDamage += gameSetup.bonusDamage;
        damage = baseDamage;

        baseMovementSpeed += gameSetup.bonusMS;
        movementSpeed = baseMovementSpeed;

        baseAttackSpeed += gameSetup.bonusAS;
        attackSpeed = baseAttackSpeed;

        baseCooldown = 1 / baseAttackSpeed;
        cooldown = baseCooldown;

        baseRange += gameSetup.bonusRange;
        range = baseRange;
    }
}
