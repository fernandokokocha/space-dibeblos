using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UpgradeDisplay : MonoBehaviour
{
    public Transform player;
    public GameSetup gameSetup;
    private int upgradesAtStart;

    public void Awake()
    {
        player.GetComponent<XP>().OnUpgradesChanged += UpdateText;
        upgradesAtStart = gameSetup.upgrades;
        UpdateText();
    }

    public void UpdateText()
    {
        string text = $"Upgrades: {gameSetup.upgrades}";
        if (gameSetup.upgrades != upgradesAtStart)
        {
            int diff = gameSetup.upgrades - upgradesAtStart;
            text += $" (+{diff})";
        }
        GetComponent<TMP_Text>().text = text;
    }
}
