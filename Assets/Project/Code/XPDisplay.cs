using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class XPDisplay : MonoBehaviour
{
    public Transform player;
    private TMP_Text text;

    void Start()
    {
        text = GetComponent<TMP_Text>();

        player.GetComponent<XP>().OnXPChanged += UpdateText;
    }

    void UpdateText(int level, int xp, int maxXPInLevel)
    {
        text.text = $"lvl {level}, xp: {xp}/{maxXPInLevel}";
    }
}
