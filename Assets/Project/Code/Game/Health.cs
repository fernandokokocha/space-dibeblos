using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Health : MonoBehaviour
{
    public float maxHP;
    public float currentHP;

    public event Action<float> OnHPChanged;
    public event Action OnDeath;

    public void SetMaxHP(float hp)
    {
        maxHP = currentHP = hp;
        OnHPChanged?.Invoke(currentHP);
    }

    public void UpdateHP(float diff)
    {
        if (diff == 0.0f)
            return;

        currentHP = Mathf.Clamp(currentHP + diff, 0.0f, maxHP);
        OnHPChanged?.Invoke(currentHP);

        if (currentHP <= 0.0f)
        {
            OnDeath?.Invoke();
            Destroy(transform.parent.gameObject);
        }
    }
}
