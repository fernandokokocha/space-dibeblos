using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class ChestRewards : MonoBehaviour
{
    public static readonly Vector2 WindowSize = new Vector2(420f, 300f);
    private const float ButtonWidth = 226f;
    private const float PictureSize = 80f;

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
            ShowView(parent => Shrug(parent, () => Close(afterOpened)));
            return;
        }

        string unlocked = locked[UnityEngine.Random.Range(0, locked.Count)];
        Unlock(unlocked);
        ShowView(parent => Unlocked(parent, unlocked, () => Close(afterOpened)));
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

    public static RectTransform Unlocked(Transform parent, string item, UnityAction ok) =>
        Notice(parent, "Chest coughed up", $"{item} unlocked!", ok, item);

    public static RectTransform Shrug(Transform parent, UnityAction ok) =>
        Notice(parent, "The box shrugged", "+1 currency\n(you already know all its secrets)", ok);

    private void ShowView(Action<Transform> build)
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
        build(openView.transform);
    }

    private static RectTransform Notice(Transform parent, string title, string message, UnityAction ok,
        string unlocked = null)
    {
        GameObject overlay = UiBlocks.Overlay(parent, "Vacuum", true);
        RectTransform window = UiBlocks.Window(overlay.transform, "Not remotely regulation chest");
        window.anchorMin = window.anchorMax = window.pivot = Vector2.one * .5f;
        window.anchoredPosition = Vector2.zero;
        window.sizeDelta = WindowSize;
        UiBlocks.Header(window, title);
        RectTransform body = UiBlocks.Body(window);
        if (unlocked != null)
            AddUnlock(body, unlocked, message);
        else
        {
            TMP_Text text = UiBlocks.Label(body, message, UiBlocks.TitleSize, TextAlignmentOptions.Center);
            text.name = "Message";
            text.enableWordWrapping = true;
            text.gameObject.AddComponent<LayoutElement>().flexibleHeight = 1f;
        }

        Button button = UiBlocks.Button(Centered(body, "Buttons"), "OK, weird box", UiPalette.Yellow, ButtonWidth);
        button.onClick.AddListener(ok);
        return window;
    }

    private static void AddUnlock(Transform body, string item, string message)
    {
        RectTransform unlock = UiBlocks.Cell(body, "Unlock", UiPalette.Card);
        unlock.gameObject.AddComponent<LayoutElement>().flexibleHeight = 1f;
        AddPicture(unlock, item);

        RectTransform details = UiBlocks.Column(unlock, "Details", UiBlocks.Gap / 2f);
        details.GetComponent<VerticalLayoutGroup>().childAlignment = TextAnchor.MiddleLeft;

        TMP_Text name = UiBlocks.Label(details, message, UiBlocks.TitleSize);
        name.name = "Message";
        name.enableWordWrapping = true;

        TMP_Text kind = UiBlocks.Label(details, CatalogData.UnlockKind(item));
        kind.name = "Kind";

        TMP_Text description = UiBlocks.Label(details, CatalogData.UnlockDescription(item));
        description.name = "Description";
        description.enableWordWrapping = true;
    }

    private static Transform Centered(Transform body, string name)
    {
        GameObject row = new GameObject(name, typeof(RectTransform));
        row.transform.SetParent(body, false);
        HorizontalLayoutGroup layout = row.AddComponent<HorizontalLayoutGroup>();
        layout.childAlignment = TextAnchor.MiddleCenter;
        layout.childControlWidth = layout.childControlHeight = true;
        layout.childForceExpandWidth = layout.childForceExpandHeight = false;
        return row.transform;
    }

    private static void AddPicture(Transform row, string item)
    {
        WeaponPictures.Picture weapon = WeaponPictures.Load().For(item);
        Sprite sprite = weapon != null ? weapon.sprite : Resources.Load<Sprite>(Loadout.PassiveIcon(item));
        Color tint = weapon != null ? weapon.tint : UiPalette.Untinted;
        RectTransform frame = UiBlocks.Cell(row, "Model box", UiPalette.Paper);
        frame.GetComponent<HorizontalLayoutGroup>().padding =
            new RectOffset((int)UiBlocks.Gap, (int)UiBlocks.Gap, (int)UiBlocks.Gap, (int)UiBlocks.Gap);
        UiBlocks.Picture(frame, sprite, tint, PictureSize).name = item;
    }

    private void Close(Action afterClose)
    {
        if (openView)
            Destroy(openView);
        openView = null;
        gameManager.ResumeGame();
        afterClose?.Invoke();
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
