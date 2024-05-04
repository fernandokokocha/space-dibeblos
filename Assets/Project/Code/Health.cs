using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField]
    Transform maxHPtransform;

    [SerializeField]
    Transform currentHPtransform;

    [SerializeField]
    public float maxHP;

    [SerializeField]
    public float currentHP;

    void SetMax(float hp)
    {
        maxHP = hp;
    }

    void SetCurrent(float hp)
    {
        currentHP = hp;
        ResizeCurrent();
    }

    void ResizeCurrent()
    {
        float precentage = Mathf.Clamp(currentHP / maxHP, 0.0f, 1.0f);
        float missingPercentage = 1.0f - precentage;

        // currentHPtransform = maxHPtransform;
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
