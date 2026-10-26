using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PerkButton : MonoBehaviour
{
    private IPerk perk;
    private Stats stats;
    private Action<IPerk> Clean;
    public void Decorate(IPerk perk, Stats stats, Action<IPerk> Clean)
    {
        this.perk = perk;
        this.stats = stats;
        this.Clean = Clean;
        transform.Find("Desc").GetComponent<TMP_Text>().text = perk.GetNameWithRarity();
        GetComponent<Image>().color = perk.color;

        switch (perk.rarity)
        {
            case Rarity.Common:
                transform.Find("Rarity").GetComponent<TMP_Text>().text = $"<size=16>Common</size>";
                transform.Find("Backdrop").GetComponent<Image>().color = Color.white;
                break;
            case Rarity.Rare:
                transform.Find("Rarity").GetComponent<TMP_Text>().text = $"<size=18><color=white>Rare</color></size>";
                transform.Find("Backdrop").GetComponent<Image>().color = Color.blue;
                break;
            case Rarity.Epic:
                transform.Find("Rarity").GetComponent<TMP_Text>().text = $"<size=20>Epic</size>";
                transform.Find("Backdrop").GetComponent<Image>().color = Color.magenta;
                break;
        }
        TMP_Text rarityText = transform.Find("Rarity").GetComponent<TMP_Text>();
        rarityText.text = $"<size=13>{perk.school}</size>\n" + rarityText.text;
    }
    public void Pick()
    {
        perk.callback(stats, perk);
        Clean(perk);
    }
}
