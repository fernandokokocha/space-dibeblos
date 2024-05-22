using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Stats : MonoBehaviour
{
    public float baseCooldown = 0.7f;
    public float cooldown = 0.7f;

    public float baseAttackSpeed = 1.42f;
    public float attackSpeed = 1.42f;

    public float baseDamage = 1.0f;
    public float damage = 1.0f;

    public int baseProjectiles = 1;
    public int projectiles = 1;

    public float baseLifesteal = 0.0f;
    public float lifesteal = 0.0f;

    public float baseRange = 10.0f;
    public float range = 10.0f;

    public float baseMovementSpeed = 10.0f;
    public float movementSpeed = 10.0f;
}
