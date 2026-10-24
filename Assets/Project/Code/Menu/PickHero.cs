using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PickHero : MonoBehaviour
{
    public event Action<string, string> OnLoadoutConfirmed;

    private string hero;
    private string weapon;
    private GameObject loadoutPanel;
    private TMP_Text firstSlotText;
    private Button confirmButton;
    private Button[] weaponButtons;

    public void Pick(string klass)
    {
        hero = klass;
        weapon = null;
        ShowLoadout();
    }

    public void SelectWeapon(string item)
    {
        if (!Loadout.CanEquip(hero, item))
            return;

        weapon = item;
        firstSlotText.text = "SLOT 1\n" + item.ToUpperInvariant();
        confirmButton.interactable = true;

        string[] items = { Loadout.PeaShooter, Loadout.DogLauncher, Loadout.Laser };
        for (int i = 0; i < weaponButtons.Length; i++)
            weaponButtons[i].image.color = items[i] == item
                ? new Color32(250, 205, 72, 255)
                : new Color32(65, 76, 102, 255);
    }

    public void ConfirmLoadout()
    {
        if (!Loadout.CanEquip(hero, weapon))
            return;

        OnLoadoutConfirmed?.Invoke(hero, weapon);
    }

    private void ShowLoadout()
    {
        foreach (Transform child in transform)
            child.gameObject.SetActive(false);

        loadoutPanel = Rect("Loadout", transform, Vector2.zero, new Vector2(720, 520));
        loadoutPanel.AddComponent<Image>().color = new Color32(25, 31, 49, 250);

        Text("PICK YOUR WEAPON", loadoutPanel.transform,
            new Vector2(0, 215), new Vector2(650, 55), 30, Color.white);

        firstSlotText = Slot("SLOT 1\nEMPTY", -210, new Color32(65, 76, 102, 255),
            new Color32(255, 231, 145, 255));
        Slot("SLOT 2\n[LOCKED]", 0, new Color32(43, 48, 61, 255),
            new Color32(125, 132, 148, 255));
        Slot("SLOT 3\n[LOCKED]", 210, new Color32(43, 48, 61, 255),
            new Color32(125, 132, 148, 255));

        Text("CHOOSE AN ITEM FOR SLOT 1", loadoutPanel.transform,
            new Vector2(0, 45), new Vector2(650, 36), 16, new Color32(185, 196, 220, 255));

        weaponButtons = new Button[3];
        weaponButtons[0] = WeaponButton(Loadout.PeaShooter, "plain • medium range", -210, true);
        weaponButtons[1] = WeaponButton(Loadout.DogLauncher, "slow dog • short range", 0, true);
        bool laserAllowed = Loadout.CanEquip(hero, Loadout.Laser);
        weaponButtons[2] = WeaponButton(Loadout.Laser,
            laserAllowed ? "fast • piercing • long range" : "DIBEBLOS ONLY", 210, laserAllowed);

        Button back = Button("BACK", loadoutPanel.transform, new Vector2(-105, -205),
            new Vector2(190, 50), new Color32(73, 82, 103, 255));
        back.onClick.AddListener(BackToHeroes);
        confirmButton = Button("START RUN", loadoutPanel.transform, new Vector2(105, -205),
            new Vector2(190, 50), new Color32(64, 151, 105, 255));
        confirmButton.interactable = false;
        confirmButton.onClick.AddListener(ConfirmLoadout);
    }

    private TMP_Text Slot(string label, float x, Color background, Color foreground)
    {
        GameObject slot = Rect(label, loadoutPanel.transform, new Vector2(x, 120), new Vector2(190, 90));
        slot.AddComponent<Image>().color = background;
        return Text(label, slot.transform, Vector2.zero, new Vector2(174, 74), 17, foreground);
    }

    private Button WeaponButton(string item, string detail, float x, bool available)
    {
        Button button = Button(item.ToUpperInvariant() + "\n" + detail, loadoutPanel.transform,
            new Vector2(x, -25), new Vector2(190, 90), new Color32(65, 76, 102, 255));
        button.interactable = available;
        if (available)
            button.onClick.AddListener(() => SelectWeapon(item));
        return button;
    }

    private void BackToHeroes()
    {
        Destroy(loadoutPanel);
        foreach (Transform child in transform)
            child.gameObject.SetActive(true);
    }

    private static GameObject Rect(string objectName, Transform parent, Vector2 position, Vector2 size)
    {
        GameObject gameObject = new GameObject(objectName, typeof(RectTransform));
        gameObject.layer = 5;
        RectTransform rect = gameObject.GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        return gameObject;
    }

    private static TMP_Text Text(string value, Transform parent, Vector2 position, Vector2 size,
        float fontSize, Color color)
    {
        GameObject gameObject = Rect(value, parent, position, size);
        TextMeshProUGUI text = gameObject.AddComponent<TextMeshProUGUI>();
        text.text = value;
        text.fontSize = fontSize;
        text.color = color;
        text.alignment = TextAlignmentOptions.Center;
        text.raycastTarget = false;
        return text;
    }

    private static Button Button(string label, Transform parent, Vector2 position, Vector2 size, Color color)
    {
        GameObject gameObject = Rect(label, parent, position, size);
        Image image = gameObject.AddComponent<Image>();
        image.color = color;
        Button button = gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        Text(label, gameObject.transform, Vector2.zero, size - new Vector2(12, 8), 15, Color.white);
        return button;
    }
}
