using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class ChestRewards : MonoBehaviour
{
    private static readonly Color Ink = new Color32(247, 244, 218, 255);
    private static readonly Color Void = new Color32(15, 10, 35, 248);
    private static readonly Color Slime = new Color32(121, 241, 113, 255);
    private static readonly Color CosmicPink = new Color32(239, 75, 181, 255);

    private GameSetup gameSetup;
    private GameManager gameManager;
    private Transform player;
    private GameObject openView;
    private ChestDropSchedule schedule;
    private AudioSource audioSource;

    public void Initialize(GameSetup setup, GameManager manager, Transform playerTransform)
    {
        gameSetup = setup;
        gameManager = manager;
        player = playerTransform;
        schedule = new ChestDropSchedule(Calibration.Current.chests);
        audioSource = gameObject.AddComponent<AudioSource>();
    }

    public void UpdateSchedule(float elapsed)
    {
        if (schedule != null && schedule.Update(elapsed, () => UnityEngine.Random.value))
            RunTelemetryRecorder.Active?.RecordChestReady(schedule.ReadyAt);
    }

    public static IEnumerable<string> LockedItems(GameSetup setup)
    {
        return Loadout.UnlockableItems.Where(item => !setup.IsItemUnlocked(item));
    }

    public bool TryDropFromMob(string mobName, Vector3 position)
    {
        if (schedule == null || !schedule.TryDropFrom(mobName))
            return false;
        SpawnChest(position, mobName, null);
        return true;
    }

    public bool TryDropFromBoss(Vector3 position, Action afterOpened)
    {
        if (schedule == null || !schedule.TryDropFromBoss())
            return false;
        SpawnChest(position, "Boss", afterOpened);
        return true;
    }

    private void SpawnChest(Vector3 position, string droppedBy, Action afterOpened)
    {
        RunTelemetryRecorder.Active?.RecordChestDropped(droppedBy);
        GameObject chest = new GameObject(droppedBy + "'s suspicious space chest");
        chest.transform.position = position;
        CircleCollider2D collider = chest.AddComponent<CircleCollider2D>();
        collider.isTrigger = true;
        collider.radius = .7f;
        Rigidbody2D body = chest.AddComponent<Rigidbody2D>();
        body.bodyType = RigidbodyType2D.Kinematic;
        body.gravityScale = 0;
        ChestPickup pickup = chest.AddComponent<ChestPickup>();
        pickup.Initialize(this, droppedBy, afterOpened);
        BuildChestVisual(chest.transform);
    }

    public void OpenChest(string droppedBy, Action afterOpened)
    {
        RunTelemetryRecorder.Active?.RecordChestOpened(droppedBy);
        SoundEffectPlayer.PlayOneShot(audioSource, SoundEffect.ChestPickup);
        List<string> locked = LockedItems(gameSetup).ToList();
        if (locked.Count == 0)
        {
            GiveUpgrade();
            RunTelemetryRecorder.Active?.RecordChestReward("+1 currency");
            ShowNotice("THE BOX SHRUGGED", "+1 currency\n(you already know all its secrets)", afterOpened);
            return;
        }

        string unlocked = locked[UnityEngine.Random.Range(0, locked.Count)];
        Unlock(unlocked);
        ShowNotice("CHEST COUGHED UP", unlocked.ToUpperInvariant() + "\nUNLOCKED!", afterOpened);
    }

    private void Unlock(string item)
    {
        if (gameSetup.UnlockItem(item))
        {
            RunTelemetryRecorder.Active?.RecordUnlock(item);
            ProgressPersistence.SaveProgression(gameSetup);
        }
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
        DrawOrder.Put(canvas, DrawOrder.Panels);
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
        Text(card, "*  " + subtitle + "  *", new Vector2(0, 110), new Vector2(590, 65), 20, Ink);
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
        Texture2D texture = Resources.Load<Texture2D>("Chest/chest");
        texture.filterMode = FilterMode.Point;
        SpriteRenderer renderer = root.gameObject.AddComponent<SpriteRenderer>();
        renderer.sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height),
            new Vector2(.5f, .5f), 128f);
        DrawOrder.Put(renderer, DrawOrder.WorldObjects);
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

}

public class ChestPickup : MonoBehaviour
{
    private ChestRewards rewards;
    private string droppedBy;
    private Action afterOpened;
    private bool opened;

    public void Initialize(ChestRewards chestRewards, string source, Action callback)
    {
        rewards = chestRewards;
        droppedBy = source;
        afterOpened = callback;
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
        rewards.OpenChest(droppedBy, afterOpened);
        Destroy(gameObject);
    }
}

public sealed class ChestDropSchedule
{
    private readonly ChestCalibration values;
    private int nextRollSecond;

    public bool IsReady { get; private set; }
    public bool HasDropped { get; private set; }
    public float ReadyAt { get; private set; } = -1f;

    public ChestDropSchedule(ChestCalibration calibration)
    {
        values = calibration ?? throw new ArgumentNullException(nameof(calibration));
        nextRollSecond = Mathf.FloorToInt(values.readyAfter) + 1;
    }

    public bool Update(float elapsed, Func<float> roll)
    {
        if (IsReady || HasDropped || elapsed < values.readyAfter)
            return false;

        int throughSecond = Mathf.FloorToInt(elapsed);
        while (nextRollSecond <= throughSecond)
        {
            float chance = 1f - Mathf.Exp(-values.readyGrowth * (nextRollSecond - values.readyAfter));
            if (roll() < chance)
            {
                IsReady = true;
                ReadyAt = nextRollSecond;
                return true;
            }
            nextRollSecond++;
        }
        return false;
    }

    public bool TryDropFrom(string mobName)
    {
        if (!IsReady || HasDropped || values.droppedBy == null ||
            Array.IndexOf(values.droppedBy, mobName) < 0)
            return false;
        HasDropped = true;
        return true;
    }

    public bool TryDropFromBoss()
    {
        if (HasDropped)
            return false;
        HasDropped = true;
        return true;
    }

    public static float CumulativeReadyChance(float elapsed, ChestCalibration calibration)
    {
        if (calibration == null || elapsed <= calibration.readyAfter)
            return 0f;
        int seconds = Mathf.FloorToInt(elapsed - calibration.readyAfter);
        float accumulatedHazard = calibration.readyGrowth * seconds * (seconds + 1) * .5f;
        return 1f - Mathf.Exp(-accumulatedHazard);
    }
}
