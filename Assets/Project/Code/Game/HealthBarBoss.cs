using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealthBarBoss : MonoBehaviour
{
    [SerializeField] Transform maxHPtransform;
    [SerializeField] Transform currentHPtransform;
    Health health;

    public void Setup(Health health)
    {
        this.health = health;
        this.health.OnHPChanged += ResizeCurrent;
    }
    void ResizeCurrent(float currentHP)
    {
        float precentage = Mathf.Clamp01(currentHP / health.maxHP);
        float missingPercentage = 1.0f - precentage;

        currentHPtransform.localPosition = new Vector3(
            (
                maxHPtransform.localPosition.x
                - (missingPercentage / 2.0f * maxHPtransform.localScale.x)
            ),
            maxHPtransform.localPosition.y,
            0.0f
        );
        currentHPtransform.localScale = new Vector3(
            maxHPtransform.localScale.x * precentage,
            maxHPtransform.localScale.y,
            maxHPtransform.localScale.z
        );
    }
}
