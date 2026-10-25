using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class ChestRewards : MonoBehaviour
{
    public const float BlobChestDropChance = .05f;

    private static readonly Color Ink = new Color32(247, 244, 218, 255);
    private static readonly Color Void = new Color32(15, 10, 35, 248);
    private static readonly Color Slime = new Color32(121, 241, 113, 255);
    private static readonly Color CosmicPink = new Color32(239, 75, 181, 255);

    private GameSetup gameSetup;
    private GameManager gameManager;
    private Transform player;
    private GameObject openView;

    public void Initialize(GameSetup setup, GameManager manager, Transform playerTransform)
    {
        gameSetup = setup;
        gameManager = manager;
        player = playerTransform;
    }

    public static bool ShouldDropMobChest(float roll)
    {
        return roll < BlobChestDropChance;
    }

    public static IEnumerable<string> LockedItems(GameSetup setup)
    {
        return Loadout.UnlockableItems.Where(item => !setup.IsItemUnlocked(item));
    }

    public static IEnumerable<string> BossChoices(GameSetup setup, System.Random random)
    {
        List<string> candidates = LockedItems(setup).ToList();
        for (int i = candidates.Count - 1; i > 0; i--)
        {
            int other = random.Next(i + 1);
            string value = candidates[i];
            candidates[i] = candidates[other];
            candidates[other] = value;
        }
        return candidates.Take(3);
    }

    public void SpawnMobChest(Vector3 position)
    {
        GameObject chest = new GameObject("Blob's suspicious space chest");
        chest.transform.position = position;
        CircleCollider2D collider = chest.AddComponent<CircleCollider2D>();
        collider.isTrigger = true;
        collider.radius = .7f;
        Rigidbody2D body = chest.AddComponent<Rigidbody2D>();
        body.bodyType = RigidbodyType2D.Kinematic;
        body.gravityScale = 0;
        ChestPickup pickup = chest.AddComponent<ChestPickup>();
        pickup.Initialize(this);
        BuildChestVisual(chest.transform);
    }

    public void OpenMobChest()
    {
        List<string> locked = LockedItems(gameSetup).ToList();
        if (locked.Count == 0)
        {
            GiveUpgrade();
            ShowNotice("THE BOX SHRUGGED", "+1 upgrade\n(you already know all its secrets)", null);
            return;
        }

        string unlocked = locked[UnityEngine.Random.Range(0, locked.Count)];
        Unlock(unlocked);
        ShowNotice("CHEST COUGHED UP", unlocked.ToUpperInvariant() + "\nUNLOCKED!", null);
    }

    public void OpenBossChest(Action afterChoice)
    {
        List<string> choices = BossChoices(gameSetup,
            new System.Random(UnityEngine.Random.Range(0, int.MaxValue))).ToList();
        if (choices.Count == 0)
        {
            GiveUpgrade();
            ShowNotice("SOLBEBID'S FINAL POCKET", "+1 upgrade\n(the item cupboard is already full)", afterChoice);
            return;
        }

        ShowChoice("SOLBEBID'S QUESTIONABLE CHEST", "PICK ONE NEW THING", choices, afterChoice);
    }

    private void Unlock(string item)
    {
        if (gameSetup.UnlockItem(item))
            ProgressPersistence.SaveProgression(gameSetup);
    }

    private void GiveUpgrade()
    {
        XP xp = player ? player.GetComponent<XP>() : null;
        if (xp)
            xp.AddUpgrade(1);
        else
        {
            gameSetup.upgrades++;
            ProgressPersistence.SaveProgression(gameSetup);
        }
    }

    private void ShowChoice(string title, string subtitle, IList<string> choices, Action afterChoice)
    {
        RectTransform card = BeginView(title, subtitle);
        float spacing = 180f;
        float start = -(choices.Count - 1) * spacing * .5f;
        for (int i = 0; i < choices.Count; i++)
        {
            string item = choices[i];
            Button button = CreateButton(card, item.ToUpperInvariant(), new Vector2(start + i * spacing, -30),
                new Vector2(165, 165), i % 2 == 0 ? Slime : CosmicPink);
            button.onClick.AddListener(() =>
            {
                Unlock(item);
                Close(afterChoice);
            });
            AddItemDetail(button.transform, item);
        }
    }

    private void ShowNotice(string title, string message, Action afterClose)
    {
        RectTransform card = BeginView(title, message);
        Button button = CreateButton(card, "OK, WEIRD BOX", new Vector2(0, -150), new Vector2(250, 58), Slime);
        button.onClick.AddListener(() => Close(afterClose));
    }

    private RectTransform BeginView(string title, string subtitle)
    {
        if (openView)
            Destroy(openView);
        gameManager.PauseGame();

        openView = new GameObject("Canvas Chest Reward", typeof(RectTransform), typeof(Canvas),
            typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = openView.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 110;
        CanvasScaler scaler = openView.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(800, 600);
        scaler.matchWidthOrHeight = 1f;

        RectTransform shade = Panel("Vacuum", openView.transform, new Color32(4, 3, 13, 235));
        Stretch(shade);
        RectTransform card = Panel("Not remotely regulation chest", shade, Void);
        card.anchorMin = card.anchorMax = card.pivot = new Vector2(.5f, .5f);
        card.sizeDelta = new Vector2(650, 440);
        card.anchoredPosition = Vector2.zero;

        TMP_Text heading = Text(card, title, new Vector2(0, 164), new Vector2(590, 58), 31, Slime);
        heading.fontStyle = FontStyles.Bold;
        Text(card, "✦  " + subtitle + "  ✦", new Vector2(0, 110), new Vector2(590, 65), 20, Ink);
        Text(card, "PROPERTY OF SOMEONE WITH TOO MANY TENTACLES", new Vector2(0, -202),
            new Vector2(590, 26), 12, new Color32(155, 140, 183, 255));
        return card;
    }

    private void Close(Action afterClose)
    {
        if (openView)
            Destroy(openView);
        openView = null;
        gameManager.ResumeGame();
        afterClose?.Invoke();
    }

    private static void AddItemDetail(Transform parent, string item)
    {
        string detail = item == Loadout.PlasmaGrenade ? "weapon" : Loadout.PassiveDescription(item);
        TMP_Text text = Text(parent, detail, new Vector2(0, -43), new Vector2(145, 62), 14,
            new Color32(28, 22, 42, 255));
        text.alignment = TextAlignmentOptions.Center;
    }

    private static void BuildChestVisual(Transform root)
    {
        AddBlock(root, "box", Vector2.zero, new Vector2(1.25f, .72f), new Color32(43, 24, 75, 255), 4);
        AddBlock(root, "slimy rim", new Vector2(0, .34f), new Vector2(1.42f, .18f), Slime, 5);
        AddBlock(root, "crooked lid", new Vector2(.08f, .58f), new Vector2(1.18f, .38f), CosmicPink, 4, 7f);
        AddBlock(root, "mouth latch", new Vector2(0, .02f), new Vector2(.28f, .27f), new Color32(255, 215, 75, 255), 6);
        AddBlock(root, "left foot", new Vector2(-.43f, -.43f), new Vector2(.2f, .18f), Slime, 3, -12f);
        AddBlock(root, "right foot", new Vector2(.43f, -.43f), new Vector2(.2f, .18f), Slime, 3, 12f);
        AddBlock(root, "antenna", new Vector2(.46f, .94f), new Vector2(.09f, .45f), Slime, 3, -18f);
        AddBlock(root, "antenna eyeball", new Vector2(.52f, 1.13f), new Vector2(.21f, .21f), CosmicPink, 4);
    }

    private static void AddBlock(Transform parent, string name, Vector2 position, Vector2 scale,
        Color color, int order, float angle = 0)
    {
        GameObject block = new GameObject(name, typeof(SpriteRenderer));
        block.transform.SetParent(parent, false);
        block.transform.localPosition = position;
        block.transform.localScale = scale;
        block.transform.localRotation = Quaternion.Euler(0, 0, angle);
        SpriteRenderer renderer = block.GetComponent<SpriteRenderer>();
        renderer.sprite = WhiteSprite.Value;
        renderer.color = color;
        renderer.sortingOrder = order;
    }

    private static Button CreateButton(Transform parent, string label, Vector2 position, Vector2 size, Color color)
    {
        RectTransform rect = Panel("Button " + label, parent, color);
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(.5f, .5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        Button button = rect.gameObject.AddComponent<Button>();
        button.targetGraphic = rect.GetComponent<Image>();
        TMP_Text text = Text(rect, label, new Vector2(0, 38), new Vector2(size.x - 16, 52), 17, Color.black);
        text.fontStyle = FontStyles.Bold;
        return button;
    }

    private static RectTransform Panel(string name, Transform parent, Color color)
    {
        GameObject panel = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        panel.transform.SetParent(parent, false);
        panel.GetComponent<Image>().color = color;
        return panel.GetComponent<RectTransform>();
    }

    private static TMP_Text Text(Transform parent, string value, Vector2 position, Vector2 size,
        float fontSize, Color color)
    {
        GameObject textObject = new GameObject(value, typeof(RectTransform), typeof(CanvasRenderer),
            typeof(TextMeshProUGUI));
        textObject.transform.SetParent(parent, false);
        RectTransform rect = textObject.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(.5f, .5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        TMP_Text text = textObject.GetComponent<TMP_Text>();
        text.text = value;
        text.fontSize = fontSize;
        text.color = color;
        text.alignment = TextAlignmentOptions.Center;
        text.enableWordWrapping = true;
        return text;
    }

    private static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
    }

    private static class WhiteSprite
    {
        public static readonly Sprite Value = Create();

        private static Sprite Create()
        {
            Texture2D texture = new Texture2D(1, 1) { name = "Chest pixel" };
            texture.SetPixel(0, 0, Color.white);
            texture.Apply();
            return Sprite.Create(texture, new Rect(0, 0, 1, 1), new Vector2(.5f, .5f), 1);
        }
    }
}

public class ChestPickup : MonoBehaviour
{
    private ChestRewards rewards;
    private bool opened;

    public void Initialize(ChestRewards chestRewards)
    {
        rewards = chestRewards;
    }

    private void Update()
    {
        transform.Rotate(0, 0, Mathf.Sin(Time.time * 2f) * 8f * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (opened || !other.CompareTag("Player"))
            return;
        opened = true;
        rewards.OpenMobChest();
        Destroy(gameObject);
    }
}
