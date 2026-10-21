using System;
using UnityEngine;

public class Health : MonoBehaviour
{
    public float maxHP;
    public float currentHP;
    public Stats stats;
    public MessageManager messageManager;
    [Min(0f)] public float deathDelay;

    public event Action<float> OnHPChanged;
    public event Action OnDeath;

    private bool isDead;

    public void SetMaxHP(float hp)
    {
        maxHP = currentHP = hp;
        OnHPChanged?.Invoke(currentHP);
    }

    public bool Heal(float diff)
    {
        currentHP = Mathf.Clamp(currentHP + diff, 0.0f, maxHP);
        OnHPChanged?.Invoke(currentHP);

        return true;
    }

    public bool DealDamage(float diff)
    {
        if (diff == 0.0f || isDead)
            return false;

        // dodge can work only on player and Stats and MessageManager are attached only to player
        // also only when diff is negative - we don't show dodge / play sound when lifesteal
        if (stats)
        {
            float r = UnityEngine.Random.Range(0f, 1f);
            if (r < stats.dodge)
            {
                // dodge
                messageManager.SpawnDodgeMessage();
                return false;
            }

            // armor also aplies to player only
            diff *= (1f - stats.damageReduction);
        }

        currentHP = Mathf.Clamp(currentHP + diff, 0.0f, maxHP);
        OnHPChanged?.Invoke(currentHP);

        if (currentHP <= 0.0f)
        {
            isDead = true;
            OnDeath?.Invoke();
            Destroy(transform.parent.gameObject, deathDelay);
        }

        return true;
    }
}
