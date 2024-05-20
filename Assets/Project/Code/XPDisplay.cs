using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class XPDisplay : MonoBehaviour
{
    public Transform player;
    [SerializeField] RectTransform maxXP;
    [SerializeField] RectTransform currentXP;

    private TMP_Text text;


    void Start()
    {
        text = GetComponent<TMP_Text>();
        player.GetComponent<XP>().OnXPChanged += UpdateText;
    }

    void UpdateText(int level, int xp, int maxXPInLevel)
    {
        text.text = $"lvl {level}";
        ResizeCurrentXP(xp, maxXPInLevel);
    }


    void ResizeCurrentXP(int xp, int maxXPInLevel)
    {
        Debug.Log("ResizeCurrentXP");
        float precentage = Mathf.Clamp01((float)xp / (float)maxXPInLevel);
        float missingPercentage = 1.0f - precentage;

        Debug.Log($"precentage={precentage}");
        float width = precentage * maxXP.sizeDelta.x;
        Debug.Log($"width={width}");
        currentXP.sizeDelta = new Vector2(width, currentXP.sizeDelta.y);

        currentXP.anchoredPosition = new Vector3(
            maxXP.anchoredPosition.x - (missingPercentage / 2.0f * maxXP.sizeDelta.x),
            currentXP.anchoredPosition.y,
            0);
    }
}
