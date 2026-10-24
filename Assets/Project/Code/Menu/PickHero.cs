using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PickHero : MonoBehaviour
{
    public event Action<string, string> OnLoadoutConfirmed;

    public GameObject beamProjectilePrefab;
    public GameObject dogProjectilePrefab;
    public GameObject laserProjectilePrefab;
    public GameObject plasmaGrenadeProjectilePrefab;

    private string hero;
    private string weapon;
    private GameObject loadoutPanel;
    private TMP_Text firstSlotText;
    private Button confirmButton;
    private Button[] weaponButtons;
    private AudioSource audio;

    public void Setup(AudioSource audioSource)
    {
        audio = audioSource;
    }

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
        if (audio) audio.Stop();
        SoundEffectPlayer.PlayOneShot(audio, SoundForWeapon(item));
        firstSlotText.text = "SLOT 1\n" + item.ToUpperInvariant();
        confirmButton.interactable = true;

        string[] items = { Loadout.Beam, Loadout.DogLauncher, Loadout.Laser, Loadout.PlasmaGrenade };
        for (int i = 0; i < weaponButtons.Length; i++)
            weaponButtons[i].image.color = items[i] == item
                ? new Color32(250, 205, 72, 255)
                : Color.white;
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
        loadoutPanel.AddComponent<Image>().color = new Color32(18, 22, 34, 255);

        Text("PICK YOUR WEAPON\n<size=18>" + hero.ToUpperInvariant() + "</size>", loadoutPanel.transform,
            new Vector2(0, 205), new Vector2(650, 70), 30, Color.white);

        firstSlotText = Slot("SLOT 1\nEMPTY", -210, new Color32(65, 76, 102, 255),
            new Color32(255, 231, 145, 255));
        Slot("SLOT 2\n[LOCKED]", 0, new Color32(43, 48, 61, 255),
            new Color32(125, 132, 148, 255));
        Slot("SLOT 3\n[LOCKED]", 210, new Color32(43, 48, 61, 255),
            new Color32(125, 132, 148, 255));

        Text("CHOOSE AN ITEM FOR SLOT 1", loadoutPanel.transform,
            new Vector2(0, 45), new Vector2(650, 36), 16, Color.white);

        weaponButtons = new Button[4];
        weaponButtons[0] = WeaponButton(Loadout.Beam, -240, true,
            ProjectileSprite(beamProjectilePrefab), ProjectileColor(beamProjectilePrefab));
        weaponButtons[1] = WeaponButton(Loadout.DogLauncher, -80, true,
            ProjectileSprite(dogProjectilePrefab), ProjectileColor(dogProjectilePrefab));
        bool laserAllowed = Loadout.CanEquip(hero, Loadout.Laser);
        weaponButtons[2] = WeaponButton(Loadout.Laser, 80, laserAllowed,
            ProjectileSprite(laserProjectilePrefab), new Color32(0, 225, 255, 255));
        weaponButtons[3] = WeaponButton(Loadout.PlasmaGrenade, 240, true,
            ProjectileSprite(plasmaGrenadeProjectilePrefab), ProjectileColor(plasmaGrenadeProjectilePrefab));

        Button back = Button("BACK", loadoutPanel.transform, new Vector2(-105, -205),
            new Vector2(190, 50), Color.white, Color.black);
        back.onClick.AddListener(BackToHeroes);
        confirmButton = Button("START RUN", loadoutPanel.transform, new Vector2(105, -205),
            new Vector2(190, 50), new Color32(50, 255, 90, 255), Color.black);
        confirmButton.interactable = false;
        confirmButton.onClick.AddListener(ConfirmLoadout);
    }

    private TMP_Text Slot(string label, float x, Color background, Color foreground)
    {
        GameObject slot = Rect(label, loadoutPanel.transform, new Vector2(x, 120), new Vector2(190, 90));
        slot.AddComponent<Image>().color = background;
        return Text(label, slot.transform, Vector2.zero, new Vector2(174, 74), 17, foreground);
    }

    private Button WeaponButton(string item, float x, bool available,
        Sprite projectileSprite, Color projectileColor)
    {
        Button button = Button(item.ToUpperInvariant(), loadoutPanel.transform,
            new Vector2(x, -25), new Vector2(150, 90), Color.white, Color.black);
        RectTransform label = button.GetComponentInChildren<TMP_Text>().rectTransform;
        label.anchoredPosition = new Vector2(28, 0);
        label.sizeDelta = new Vector2(94, 78);
        label.GetComponent<TMP_Text>().fontSize = 14;
        ProjectilePreview(button.transform, projectileSprite, projectileColor);
        button.interactable = available;
        if (available)
            button.onClick.AddListener(() => SelectWeapon(item));
        return button;
    }

    public static SoundEffect SoundForWeapon(string item)
    {
        switch (item)
        {
            case Loadout.DogLauncher: return SoundEffect.DruidAttack;
            case Loadout.Laser: return SoundEffect.DibeblosAttack;
            case Loadout.PlasmaGrenade: return SoundEffect.PlasmaGrenadeBlast;
            default: return SoundEffect.NormalAttack;
        }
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

    private static Button Button(string label, Transform parent, Vector2 position, Vector2 size,
        Color background, Color foreground)
    {
        GameObject gameObject = Rect(label, parent, position, size);
        Image image = gameObject.AddComponent<Image>();
        image.color = background;
        Button button = gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        Text(label, gameObject.transform, Vector2.zero, size - new Vector2(12, 8), 15, foreground);
        return button;
    }

    private static Sprite ProjectileSprite(GameObject prefab)
    {
        SpriteRenderer renderer = prefab ? prefab.GetComponent<SpriteRenderer>() : null;
        return renderer ? renderer.sprite : null;
    }

    private static Color ProjectileColor(GameObject prefab)
    {
        SpriteRenderer renderer = prefab ? prefab.GetComponent<SpriteRenderer>() : null;
        return renderer ? renderer.color : Color.white;
    }

    private static void ProjectilePreview(Transform parent, Sprite sprite, Color color)
    {
        GameObject preview = Rect("Projectile", parent, new Vector2(-48, 0), new Vector2(38, 38));
        Image image = preview.AddComponent<Image>();
        image.sprite = sprite;
        image.color = color;
        image.preserveAspect = true;
        image.raycastTarget = false;
    }
}
