#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

[ExecuteAlways, RequireComponent(typeof(Camera))]
public sealed class WindowPreview : MonoBehaviour
{
    public static readonly Vector2 ScreenSize = new Vector2(1066.67f, 600f);
    private const float Spacing = 80f;
    private const float CaptionHeight = 40f;
    private const int Columns = 3;
    private const string BackgroundPath = "Assets/Project/Textures/MainMenu.png";
    private const string HeroPickPath = "Assets/Project/Prefabs/UI/Canvas Pick Hero.prefab";
    private const string LevelUpPath = "Assets/Project/Prefabs/UI/Canvas LevelUp.prefab";

    private static readonly (string name, Action<Transform> build)[] Windows =
    {
        ("Settings", ShowSettings),
        ("History", ShowHistory),
        ("Run summary", ShowRunSummary),
        ("Catalog", ShowCatalog),
        ("Catalog: mobs", ShowCatalogMobs),
        ("What's new", ShowWhatsNew),
        ("Stats (TAB)", ShowStats),
        ("Hero pick", screen => ShowHeroPick(screen, setup => setup.UnlockEverything())),
        ("Hero pick: fresh save", screen => ShowHeroPick(screen, setup => setup.LockEverything())),
        ("Chest", screen => ChestRewards.Unlocked(screen, Loadout.UnlockableItems.OrderByDescending(item => item.Length).First(), () => { })),
        ("Chest: all known", screen => ChestRewards.Shrug(screen, () => { })),
        ("Level-up", screen => ShowLevelUp(screen, LevelUpScreen.Normal, null)),
        ("Level-up: special", screen => ShowLevelUp(screen, LevelUpScreen.Special, null)),
        ("Level-up: shrine", screen => ShowLevelUp(screen, LevelUpScreen.Normal, ShrineType.Bulk)),
        ("Banner", ShowBanner),
    };

    private static readonly List<UnityEngine.Object> Scratch = new List<UnityEngine.Object>();

    private GameObject board;
    private Rect bounds;

    private void OnEnable() => Rebuild();

    private void OnDisable()
    {
        if (board) DestroyImmediate(board);
        foreach (UnityEngine.Object value in Scratch)
            if (value) DestroyImmediate(value);
        Scratch.Clear();
    }

    [ContextMenu("Rebuild")]
    public void Rebuild()
    {
        OnDisable();
        board = new GameObject("Preview board", typeof(RectTransform), typeof(Canvas));
        Canvas canvas = board.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        Texture background = AssetDatabase.LoadAssetAtPath<Texture>(BackgroundPath);

        var screens = new List<RectTransform>();
        foreach ((string name, Action<Transform> build) in Windows)
        {
            RectTransform screen = Screen(name, board.transform);
            try { build(screen); }
            catch (Exception error) { Debug.LogException(error); }
            screens.Add(screen);
        }
        PutBoardBackInTheWorld(canvas);
        foreach (RectTransform screen in screens)
        {
            GrowToShowWholeLists(screen);
            CoverWithArt(screen, background);
        }
        bounds = Arrange(screens);
        Canvas.ForceUpdateCanvases();
        foreach (AreaIconText icon in board.GetComponentsInChildren<AreaIconText>(true))
            icon.Refresh();
        foreach (Transform child in board.GetComponentsInChildren<Transform>(true))
            child.gameObject.hideFlags = HideFlags.DontSave;
        Fit();
    }

    // Windows set renderMode on their own canvas, and Unity applies a nested canvas's
    // renderMode to the root one: here, the board.
    private static void PutBoardBackInTheWorld(Canvas board)
    {
        board.renderMode = RenderMode.WorldSpace;
        foreach (Canvas nested in board.GetComponentsInChildren<Canvas>(true))
            nested.overrideSorting = false;
        RectTransform rect = (RectTransform)board.transform;
        rect.position = Vector3.zero;
        rect.localScale = Vector3.one;
        rect.sizeDelta = Vector2.zero;
    }

    private static void GrowToShowWholeLists(RectTransform screen)
    {
        foreach (ScrollRect list in screen.GetComponentsInChildren<ScrollRect>(true))
        {
            if (list.transform.parent.name != "Body") continue;
            list.verticalScrollbar.gameObject.SetActive(false);
            RectTransform window = (RectTransform)list.transform.parent.parent;
            LayoutRebuilder.ForceRebuildLayoutImmediate(window);
            LayoutRebuilder.ForceRebuildLayoutImmediate(list.content);
            float hidden = list.content.rect.height - list.viewport.rect.height;
            if (hidden <= 0f) continue;
            window.sizeDelta += Vector2.up * hidden;
            screen.sizeDelta += Vector2.up * hidden;
        }
    }

    private static void CoverWithArt(RectTransform screen, Texture art)
    {
        RawImage backdrop = screen.GetComponent<RawImage>();
        backdrop.texture = art;
        float visibleWidth = screen.sizeDelta.x / screen.sizeDelta.y * art.height / art.width;
        backdrop.uvRect = new Rect((1f - visibleWidth) / 2f, 0f, visibleWidth, 1f);
    }

    private static Rect Arrange(List<RectTransform> screens)
    {
        float top = 0f;
        float right = 0f;
        for (int row = 0; row * Columns < screens.Count; row++)
        {
            float tallest = 0f;
            for (int column = 0; column < Columns && row * Columns + column < screens.Count; column++)
            {
                RectTransform screen = screens[row * Columns + column];
                screen.anchoredPosition = new Vector2(column * (ScreenSize.x + Spacing), top - CaptionHeight);
                tallest = Mathf.Max(tallest, screen.sizeDelta.y);
                right = Mathf.Max(right, screen.anchoredPosition.x + screen.sizeDelta.x);
            }
            top -= CaptionHeight + tallest + Spacing;
        }
        return Rect.MinMaxRect(0f, top + Spacing, right, 0f);
    }

    public void Fit()
    {
        Camera view = GetComponent<Camera>();
        view.orthographic = true;
        view.clearFlags = CameraClearFlags.SolidColor;
        view.backgroundColor = UiPalette.Paper;
        Vector2 size = bounds.size + Vector2.one * Spacing;
        view.orthographicSize = Mathf.Max(size.y, size.x / view.aspect) / 2f;
        transform.position = new Vector3(bounds.center.x, bounds.center.y, -100f);
    }

    private static RectTransform Screen(string name, Transform parent)
    {
        GameObject screen = new GameObject(name, typeof(RectTransform), typeof(RawImage));
        RectTransform rect = (RectTransform)screen.transform;
        rect.SetParent(parent, false);
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0f, 1f);
        rect.sizeDelta = ScreenSize;

        RectTransform caption = (RectTransform)UiBlocks.Label(rect, name, UiBlocks.TitleSize).transform;
        caption.anchorMin = caption.anchorMax = new Vector2(0f, 1f);
        caption.pivot = Vector2.zero;
        caption.sizeDelta = new Vector2(ScreenSize.x, CaptionHeight);
        caption.anchoredPosition = Vector2.zero;
        return rect;
    }

    private static void ShowSettings(Transform screen)
    {
        MenuColumn(screen);
        MainMenuView.CreateSettingsOverlay(screen).ToggleSettings();
    }

    private static void ShowHistory(Transform screen)
    {
        MenuColumn(screen);
        History history = Stretched("History", screen, typeof(Canvas)).AddComponent<History>();
        history.games = LongestHistory();
        history.Show();
    }

    private static void ShowRunSummary(Transform screen)
    {
        MenuColumn(screen);
        RunSummaryView.Show(LongestRun(), () => { }, "Close", screen, ProgressPersistence.MaxRunHistory);
    }

    public static Run LongestRun()
    {
        string[] items = { Loadout.PlasmaGrenade, Loadout.GreedyWig, Loadout.MagicMirror,
            Loadout.VampireFangs };
        var telemetry = new RunTelemetry
        {
            projectileCount = 12480, rerollsUsed = 3, bossSpawnTime = 600f, bossDeathTime = 637f,
            bossFightDuration = 37f,
            bossDropsCollected = true, chestReward = "+1 currency", heroFreed = "Developer"
        };
        foreach (MobCalibration mob in Calibration.Current.mobs)
            telemetry.kills.Add(new SourceCount { source = mob.name, count = 12480 });
        foreach (string item in items)
            telemetry.damageDealt.Add(new SourceFloat { source = item, value = 1248000f });
        foreach (PerkSchool school in Enum.GetValues(typeof(PerkSchool)))
            telemetry.schools.Add(new SchoolCommitment { school = school.ToString(), level = 12 });
        foreach (ShrineType shrine in Enum.GetValues(typeof(ShrineType)))
            telemetry.shrines.Add(new ShrineTelemetry
            {
                type = shrine.ToString(), claimed = true,
                perkPicked = new PerkOffer { name = "Every 5th shot is a big one" }
            });
        foreach (string item in items.Skip(1))
            telemetry.levels.items.Add(new ThingLevel { name = item, level = 5 });
        return new Run(new DateTime(2026, 11, 8, 23, 59, 0), "Politician", items, 42, 638, 12480,
            false, "Brute", Loadout.UnlockableItems, telemetry, null, null, 5, 5);
    }

    private static void ShowCatalog(Transform screen)
    {
        MenuColumn(screen);
        GameSetup setup = Keep(ScriptableObject.CreateInstance<GameSetup>());
        foreach (CatalogPerkEntry perk in CatalogData.Perks) setup.DiscoverPerk(perk.id);
        foreach (MobCalibration mob in Calibration.Current.mobs) setup.DiscoverMob(mob.name);
        CatalogView catalog = CatalogView.Create(screen, setup);
        catalog.Toggle();
        catalog.ShowSchools();
    }

    private static void ShowCatalogMobs(Transform screen)
    {
        ShowCatalog(screen);
        screen.GetComponentInChildren<CatalogView>().ShowMobs();
    }

    private static void ShowWhatsNew(Transform screen)
    {
        MenuColumn(screen);
        WhatsNewView.Create(screen).Open();
    }

    private static void ShowStats(Transform screen)
    {
        StatsView.Create(screen).Render(LongestStats());
    }

    public static StatsViewData LongestStats()
    {
        GameSetup setup = ScriptableObject.CreateInstance<GameSetup>();
        GameObject player = new GameObject("Longest stats preview player");
        try
        {
            setup.klass = "Politician";
            setup.weapon = Loadout.DogLauncher;
            setup.passiveItem = Loadout.GreedyWig;
            setup.passiveItemSlot3 = Loadout.PetRock;
            setup.SetLevels(new[]
            {
                new ThingLevel { kind = HeroLevels.Kind, name = setup.klass, level = 5 },
                new ThingLevel { kind = WeaponLevels.Kind, name = setup.weapon, level = 5 },
                new ThingLevel { kind = ItemLevels.Kind, name = setup.passiveItem, level = 5 },
                new ThingLevel { kind = ItemLevels.Kind, name = setup.passiveItemSlot3, level = 5 }
            });
            Stats stats = player.AddComponent<Stats>();
            stats.Setup(setup);
            stats.bigShotBonus = 9.99f;
            stats.critKillPopDamageShare = 9.99f;
            stats.critHealingRanks = 99;
            stats.closeCallRanks = 99;
            stats.gemPopDamage = 9999.99f;
            stats.gemHealingRanks = 99;
            stats.nearbyMobSlow = .99f;
            stats.shockwaveUnlocked = true;
            stats.bulkBurnUnlocked = true;
            return StatsViewData.ForRun(stats, 999, null, setup,
                new[] { PerkSchool.Firepower, PerkSchool.Precision, PerkSchool.Control });
        }
        finally
        {
            DestroyImmediate(player);
            DestroyImmediate(setup);
        }
    }

    private static void ShowHeroPick(Transform screen, Action<GameSetup> progress)
    {
        GameObject picker = Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(HeroPickPath), screen);
        Vector2 reference = picker.GetComponent<CanvasScaler>().referenceResolution;
        RectTransform rect = (RectTransform)picker.transform;
        rect.anchorMin = rect.anchorMax = rect.pivot = Vector2.one * .5f;
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = reference;
        rect.localScale = Vector3.one * (ScreenSize.y / reference.y);
        UpgradesPanel upgrades = picker.transform.Find("Panel Upgrades").GetComponent<UpgradesPanel>();
        upgrades.gameSetup = Keep(Instantiate(upgrades.gameSetup));
        progress(upgrades.gameSetup);
        picker.GetComponent<PickHero>().Setup(null);
    }

    private static void ShowLevelUp(Transform screen, LevelUpScreen kind, ShrineType? shrine)
    {
        GameObject layer = Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(LevelUpPath), screen);
        Vector2 reference = layer.GetComponent<CanvasScaler>().referenceResolution;
        RectTransform rect = (RectTransform)layer.transform;
        rect.anchorMin = rect.anchorMax = rect.pivot = Vector2.one * .5f;
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = new Vector2(ScreenSize.x * reference.y / ScreenSize.y, reference.y);
        rect.localScale = Vector3.one * (ScreenSize.y / reference.y);

        GameSetup setup = Keep(ScriptableObject.CreateInstance<GameSetup>());
        setup.klass = "Druid";
        Stats stats = Keep(new GameObject("Preview player")).AddComponent<Stats>();
        stats.Setup(setup);
        stats.rerollsLeft = 2;
        IEnumerable<IPerk> all = new PerkList(stats).AllPerks;
        IPerk[] offer = kind == LevelUpScreen.Special
            ? all.Where(perk => perk.isSpecial).OrderByDescending(Longest).Take(3).ToArray()
            : shrine.HasValue
                ? all.Where(perk => !perk.isSpecial && perk.school == ShrineSettings.School(shrine.Value))
                    .OrderByDescending(Longest).Take(3).ToArray()
                : all.Where(perk => !perk.isSpecial).OrderByDescending(Longest).Take(3).ToArray();
        if (kind == LevelUpScreen.Normal && !shrine.HasValue)
            for (int i = 0; i < offer.Length; i++) offer[i].ApplyRarity((Rarity)i);
        LevelUp levelUp = layer.GetComponent<LevelUp>();
        levelUp.Build();
        levelUp.Preview(stats, Calibration.Current.Hero(setup.klass), offer, kind,
            kind == LevelUpScreen.Special ? 40 : 39, shrine);
    }

    private static int Longest(IPerk perk) => perk.GetNameWithRarity().Length;

    private static void ShowBanner(Transform screen)
    {
        GameObject column = Stretched("Banners", screen);
        VerticalLayoutGroup layout = column.AddComponent<VerticalLayoutGroup>();
        layout.childAlignment = TextAnchor.MiddleCenter;
        layout.childControlWidth = layout.childControlHeight = true;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = false;
        layout.spacing = UiBlocks.Gap;
        layout.padding = new RectOffset(350, 350, 0, 0);
        foreach (ShrineType type in Enum.GetValues(typeof(ShrineType)))
            ShrineBanner.Create(column.transform, type + " banner").Show(type);
    }

    private static void MenuColumn(Transform screen)
    {
        RectTransform column = (RectTransform)new GameObject("Menu column", typeof(RectTransform)).transform;
        column.SetParent(screen, false);
        column.anchorMin = Vector2.zero;
        column.anchorMax = Vector2.up;
        column.pivot = new Vector2(0f, .5f);
        column.sizeDelta = new Vector2(MenuLayout.ColumnWidth, 0f);
        column.gameObject.AddComponent<Image>().color = UiPalette.Shade;
    }

    private static GameHistory LongestHistory()
    {
        GameHistory games = Keep(ScriptableObject.CreateInstance<GameHistory>());
        for (int i = 1; i <= ProgressPersistence.MaxRunHistory; i++)
            games.runs.Add(new Run(new DateTime(2026, 11, 8).AddMinutes(i), "Politician",
                new[] { Loadout.PlasmaGrenade, Loadout.GreedyWig, Loadout.MagicMirror,
                    Loadout.VampireFangs }, 42, 638, 12480, i % 2 == 0, i % 2 == 0 ? "Nobody" : "Blob"));
        return games;
    }

    private static T Keep<T>(T value) where T : UnityEngine.Object
    {
        value.hideFlags = HideFlags.DontSave;
        Scratch.Add(value);
        return value;
    }

    private static GameObject Stretched(string name, Transform parent, params Type[] components)
    {
        GameObject root = new GameObject(name, typeof(RectTransform));
        root.transform.SetParent(parent, false);
        foreach (Type component in components) root.AddComponent(component);
        Stretch((RectTransform)root.transform);
        return root;
    }

    private static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        rect.localScale = Vector3.one;
    }
}
#endif
