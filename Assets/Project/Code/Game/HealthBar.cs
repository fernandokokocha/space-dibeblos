using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealthBar : MonoBehaviour
{
    [SerializeField] Transform maxHPtransform;
    [SerializeField] Transform currentHPtransform;
    Health health;

    void Start()
    {
        health = GetComponent<Health>();
        health.OnHPChanged += ResizeCurrent;
    }
    void ResizeCurrent(float currentHP)
    {
        float percentage = Mathf.Clamp01(currentHP / health.maxHP);
        float missingPercentage = 1.0f - percentage;

        currentHPtransform.localPosition = new Vector3(
            (
                maxHPtransform.localPosition.x
                - (missingPercentage / 2.0f * maxHPtransform.localScale.x)
            ),
            maxHPtransform.localPosition.y,
            0.0f
        );
        currentHPtransform.localScale = new Vector3(
            maxHPtransform.localScale.x * percentage,
            maxHPtransform.localScale.y,
            maxHPtransform.localScale.z
        );
    }
}
