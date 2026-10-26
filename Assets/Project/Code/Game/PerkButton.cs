using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PerkButton : MonoBehaviour
{
    private IPerk perk;
    private Stats stats;
    private Action<IPerk> Clean;
    public void Decorate(IPerk perk, Stats stats, Action<IPerk> Clean, bool schoolLocked = false)
    {
        this.perk = perk;
        this.stats = stats;
        this.Clean = Clean;
        transform.Find("Desc").GetComponent<TMP_Text>().text = perk.GetNameWithRarity();
        Color schoolColor = PerkSchoolVisuals.SchoolColor(perk.school);
        GetComponent<Image>().color = PerkSchoolVisuals.PerkColor(perk);
        DecorateSchoolBorder(schoolColor, schoolLocked);

        string rarityLabel = string.Empty;
        switch (perk.rarity)
        {
            case Rarity.Common:
                rarityLabel = "<size=16>Common</size>";
                transform.Find("Backdrop").GetComponent<Image>().color = Color.white;
                break;
            case Rarity.Rare:
                rarityLabel = "<size=18><color=white>Rare</color></size>";
                transform.Find("Backdrop").GetComponent<Image>().color = Color.blue;
                break;
            case Rarity.Epic:
                rarityLabel = "<size=20>Epic</size>";
                transform.Find("Backdrop").GetComponent<Image>().color = Color.magenta;
                break;
        }
        TMP_Text rarityText = transform.Find("Rarity").GetComponent<TMP_Text>();
        if (perk.isSpecial)
        {
            transform.Find("Backdrop").GetComponent<Image>().color = PerkSchoolVisuals.SpecialColor;
            rarityText.text = $"<size=18><b><color=#FFF1A3>SPECIAL</color></b></size>\n" +
                $"<size=13>{perk.school} · LOCKED</size>";
        }
        else
        {
            string state = schoolLocked ? "LOCKED" : "OPEN SCHOOL";
            rarityText.text = $"<size=13>{perk.school} · {state}</size>\n{rarityLabel}";
        }
    }

    private void DecorateSchoolBorder(Color color, bool locked)
    {
        float thickness = locked ? 7f : 3f;
        SetBorderPart("School border top", color, new Vector2(0f, 1f), Vector2.one,
            new Vector2(0f, -thickness), Vector2.zero);
        SetBorderPart("School border bottom", color, Vector2.zero, new Vector2(1f, 0f),
            Vector2.zero, new Vector2(0f, thickness));
        SetBorderPart("School border left", color, Vector2.zero, new Vector2(0f, 1f),
            Vector2.zero, new Vector2(thickness, 0f));
        SetBorderPart("School border right", color, new Vector2(1f, 0f), Vector2.one,
            new Vector2(-thickness, 0f), Vector2.zero);
    }

    private void SetBorderPart(string name, Color color, Vector2 anchorMin, Vector2 anchorMax,
        Vector2 offsetMin, Vector2 offsetMax)
    {
        Transform existing = transform.Find(name);
        GameObject border = existing ? existing.gameObject : new GameObject(name,
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        if (!existing) border.transform.SetParent(transform, false);
        RectTransform rect = border.GetComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.offsetMin = offsetMin;
        rect.offsetMax = offsetMax;
        Image image = border.GetComponent<Image>();
        image.color = color;
        image.raycastTarget = false;
        border.transform.SetAsLastSibling();
    }
    public void Pick()
    {
        perk.callback(stats, perk);
        Clean(perk);
    }
}
