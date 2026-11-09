using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class RunSummaryView : MonoBehaviour
{
    private static readonly Color WinColor = new Color32(86, 222, 111, 255);
    private static readonly Color LoseColor = new Color32(215, 141, 148, 255);
    private static readonly Color Ink = new Color32(32, 25, 54, 255);
    private static readonly Color Muted = new Color32(92, 83, 108, 255);
    private static readonly Color Paper = Color.white;
    private static readonly Color Night = new Color32(18, 22, 40, 255);
    private static readonly Color Line = new Color32(23, 17, 38, 255);
    private static readonly Color Yellow = new Color32(255, 232, 135, 255);
    private static readonly Color Pink = new Color32(240, 166, 195, 255);
    private TMP_Text submissionStatus;

    public static string HistoryLabel(int number, Run run)
    {
        string weapon = run.items != null && run.items.Count > 0
            ? run.items[0]
            : run.item ?? "N/A";
        string outcome = run.success ? "BOSS KILLED" : "DIED";
        bool chestDropped = run.telemetry != null &&
            (run.telemetry.chestDropTime >= 0f ||
             !string.IsNullOrWhiteSpace(run.telemetry.chestDroppedBy));
        string chest = chestDropped ? "CHEST DROPPED" : "NO CHEST";
        string currency = run.upgradesGathered.ToString("N0", CultureInfo.InvariantCulture);
        return $"RUN {number} · {run.ended:dd.MM.yyyy HH:mm}\n" +
            $"{(run.klass ?? "N/A").ToUpperInvariant()} · {weapon.ToUpperInvariant()}\n" +
            $"{run.PlayTime()} · {outcome} · LEVEL {run.level}\n" +
            $"{currency} CURRENCY · {chest}\n" +
            "OPEN FULL SUMMARY ›";
    }

    public static string SummaryText(Run run)
    {
        string result = run.success ? "VICTORY!" : "RUN OVER";
        string chestReward = run.ChestRewardText() == null
            ? string.Empty
            : $"\n\nCHEST REWARD\n{run.ChestRewardText()}";
        string heroFreed = run.HeroFreedText() == null
            ? string.Empty
            : $"\n\n{run.HeroFreedText()}";
        string bossLoot = run.BossLootText() == null
            ? string.Empty
            : $"\n\nBoss loot\n{run.BossLootText()}";
        string bossFight = run.BossFightText() == null
            ? string.Empty
            : $"\n\nBoss fight\n{run.BossFightText()}";
        string cooledGems = run.WoreGreedyWig()
            ? $"\n\nGems that cooled down: {run.CooledGemsText()}"
            : string.Empty;
        string feather = run.WoreFeather()
            ? $"\n\nFeather absorbed {run.FeatherAbsorbedText()}"
            : string.Empty;
        string fangs = run.WoreVampireFangs()
            ? $"\n\nFangs healed {run.FangsHealingText()} HP\n\nHealing blocked by Fangs\n{run.BlockedHealingText()}"
            : string.Empty;
        return $"{result}\n\n" +
            $"Hero\n{run.klass} · Level {run.heroLevel}\n\n" +
            $"Items\n{run.ItemsWithWeaponLevelText()}\n\n" +
            $"Survival time\n{run.PlayTime()}\n\n" +
            $"Level\n{run.level}\n\n" +
            $"Rerolls used / gained from perks\n{run.RerollsText()}\n\n" +
            $"Dashes used\n{run.DashesUsedText()}\n\n" +
            $"Swift Shrine dashes used\n{run.SwiftShrineDashesUsedText()}\n\n" +
            $"Hits taken while hiccup-stuck\n{run.HiccupHitsTakenText()}\n\n" +
            $"Dashes used while hiccup-stuck\n{run.HiccupDashesUsedText()}\n\n" +
            $"Hits blocked by shield\n{run.ShieldHitsBlockedText()}" + feather + "\n\n" +
            $"Rubber duck crits\n{run.DuckCritsText()}\n\n" +
            $"First-hit crits\n{run.FirstHitCritsText()}\n\n" +
            $"Dodges\n{run.DodgesText()}\n\n" +
            $"Perk freezes\n{run.PerkFreezesText()}\n\n" +
            $"Area\n{run.AreaText()}\n\n" +
            $"Aim wander\n{run.AimWanderText()}\n\n" +
            $"Standing-still maximum\n{run.StandingStillMaximumText()}\n\n" +
            $"Shockwaves fired\n{run.ShockwavesFiredText()}\n\n" +
            $"Big shots fired\n{run.BigShotsFiredText()}\n\n" +
            (run.CopiesMadeText() == null ? string.Empty :
                $"Copies made\n{run.CopiesMadeText()}\n\n") +
            $"Mobs turned into sheep\n{run.MobsTurnedIntoSheepText()}\n\n" +
            $"Mobs switched\n{run.MobsSwitchedText()}\n\n" +
            $"Sheep killed\n{run.SheepKilledText()}\n\n" +
            $"Time at full speed\n{run.DibeblosFullSpeedTimeText()}\n\n" +
            $"HP healed by crits\n{run.CritHealingText()}\n\n" +
            $"HP healed by gems\n{run.GemHealingText()}" + fangs + cooledGems + "\n\n" +
            $"Double gems dropped\n{run.DoubleGemsDroppedText()}\n\n" +
            $"Schools\n{run.SchoolsText()}\n\n" +
            $"Shrines\n{run.ShrinesText()}\n\n" +
            $"What killed you\n{run.killedBy}\n\n" +
            $"Upgrades gathered\n{run.UpgradesGatheredText()}\n\n" +
            $"Damage\n{run.DamageText()}\n\n" +
            $"Kills\n{run.KillsText()}\n\n" +
            $"Level-ups\n{run.LevelUpTimesText()}\n\n" +
            $"NEW UNLOCKS\n{run.UnlocksText()}" + chestReward + heroFreed + bossFight + bossLoot;
    }

    public static RunSummaryView Show(Run run, UnityAction onClose, string buttonLabel,
        Transform parent = null, int runNumber = 0)
    {
        GameObject canvasObject = new GameObject("Canvas Run Summary", typeof(RectTransform),
            typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        if (parent)
        {
            canvasObject.transform.SetParent(parent, false);
            canvasObject.GetComponent<Canvas>().overrideSorting = true;
            RectTransform root = canvasObject.GetComponent<RectTransform>();
            root.anchorMin = Vector2.zero;
            root.anchorMax = Vector2.one;
            root.offsetMin = Vector2.zero;
            root.offsetMax = Vector2.zero;
            root.localScale = Vector3.one;
        }

        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        DrawOrder.Put(canvas, DrawOrder.Panels);
        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(800, 600);
        scaler.matchWidthOrHeight = 1f;

        RunSummaryView view = canvasObject.AddComponent<RunSummaryView>();
        view.Build(run, onClose, buttonLabel, runNumber, parent != null);
        return view;
    }

    private void Build(Run run, UnityAction onClose, string buttonLabel, int runNumber,
        bool windowed)
    {
        RectTransform backdrop = CreatePanel("Backdrop", transform,
            windowed ? Color.clear : Night);
        Stretch(backdrop);
        if (windowed)
            backdrop.GetComponent<Image>().raycastTarget = false;

        RectTransform card = CreatePanel("Summary card", backdrop, Paper, true);
        if (windowed)
            MenuWindowFrame.Apply(card, MenuWindowFrame.SummarySize);
        else
        {
            card.anchorMin = new Vector2(.04f, .04f);
            card.anchorMax = new Vector2(.96f, .96f);
            card.offsetMin = card.offsetMax = Vector2.zero;
        }

        RectTransform footer = CreatePanel("Footer", card, Paper);
        footer.anchorMin = new Vector2(0f, 0f);
        footer.anchorMax = new Vector2(1f, 0f);
        footer.pivot = new Vector2(.5f, 0f);
        footer.sizeDelta = new Vector2(0f, windowed ? 54f : 74f);
        footer.anchoredPosition = Vector2.zero;
        AddBorder(footer.gameObject);

        GameObject scrollObject = new GameObject("Summary scroll", typeof(RectTransform),
            typeof(CanvasRenderer), typeof(Image), typeof(Mask), typeof(ScrollRect));
        scrollObject.transform.SetParent(card, false);
        RectTransform viewport = scrollObject.GetComponent<RectTransform>();
        viewport.anchorMin = new Vector2(0f, 0f);
        viewport.anchorMax = Vector2.one;
        viewport.offsetMin = new Vector2(22f, windowed ? 64f : 84f);
        viewport.offsetMax = new Vector2(-22f, windowed ? -68f : -18f);
        scrollObject.GetComponent<Image>().color = Paper;
        scrollObject.GetComponent<Mask>().showMaskGraphic = true;

        RectTransform content = new GameObject("Sections", typeof(RectTransform),
            typeof(VerticalLayoutGroup), typeof(ContentSizeFitter)).GetComponent<RectTransform>();
        content.SetParent(viewport, false);
        content.anchorMin = new Vector2(0f, 1f);
        content.anchorMax = new Vector2(1f, 1f);
        content.pivot = new Vector2(.5f, 1f);
        content.sizeDelta = Vector2.zero;
        VerticalLayoutGroup layout = content.GetComponent<VerticalLayoutGroup>();
        layout.spacing = 18f;
        layout.padding = new RectOffset(8, 8, 8, 20);
        layout.childControlWidth = true;
        layout.childForceExpandWidth = true;
        layout.childControlHeight = true;
        layout.childForceExpandHeight = false;
        content.GetComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        ScrollRect scroll = scrollObject.GetComponent<ScrollRect>();
        scroll.viewport = viewport;
        scroll.content = content;
        scroll.horizontal = false;
        scroll.vertical = true;
        scroll.movementType = ScrollRect.MovementType.Clamped;
        scroll.scrollSensitivity = 32f;

        BuildHeader(content, run, runNumber);
        BuildSummarySection(content, run);
        BuildLoadoutSection(content, run);
        BuildSourceSection(content, "KILLS BY MOB", run.telemetry?.kills,
            value => value.source, value => value.count.ToString("N0"));
        BuildSourceSection(content, "DAMAGE", run.telemetry?.damageDealt,
            value => RunTelemetryNames.Display(value.source), value => value.value.ToString("N0"));
        BuildShrinesSection(content, run);
        BuildBossSection(content, run);
        BuildUnlocksSection(content, run);

        submissionStatus = CreateText("Submission status", footer, string.Empty, 15,
            new Color32(50, 121, 76, 255), FontStyles.Bold);
        submissionStatus.alignment = TextAlignmentOptions.Left;
        submissionStatus.rectTransform.anchorMin = new Vector2(0f, 0f);
        submissionStatus.rectTransform.anchorMax = new Vector2(windowed ? 1f : .55f, 1f);
        submissionStatus.rectTransform.offsetMin = new Vector2(20f, 0f);
        submissionStatus.rectTransform.offsetMax = new Vector2(windowed ? -20f : 0f, 0f);

        if (windowed)
            BuildDialogHeader(card, onClose);
        else
            BuildFooterButton(footer, onClose, buttonLabel);
    }

    private static void BuildDialogHeader(RectTransform card, UnityAction onClose)
    {
        RectTransform header = CreatePanel("Dialog header", card, Yellow);
        header.anchorMin = new Vector2(0f, 1f);
        header.anchorMax = Vector2.one;
        header.pivot = new Vector2(.5f, 1f);
        header.sizeDelta = new Vector2(0f, 58f);
        header.anchoredPosition = Vector2.zero;

        TMP_Text title = CreateText("Title", header, "RUN SUMMARY", 26f, Ink, FontStyles.Bold);
        title.alignment = TextAlignmentOptions.Left;
        Stretch(title.rectTransform);
        title.rectTransform.offsetMin = new Vector2(18f, 0f);
        title.rectTransform.offsetMax = new Vector2(-82f, 0f);

        GameObject closeObject = new GameObject("Button ×", typeof(RectTransform),
            typeof(CanvasRenderer), typeof(Image), typeof(Button));
        closeObject.transform.SetParent(header, false);
        RectTransform closeRect = closeObject.GetComponent<RectTransform>();
        closeRect.anchorMin = closeRect.anchorMax = new Vector2(1f, .5f);
        closeRect.pivot = new Vector2(1f, .5f);
        closeRect.anchoredPosition = new Vector2(-8f, 0f);
        closeRect.sizeDelta = new Vector2(50f, 46f);
        Image image = closeObject.GetComponent<Image>();
        image.color = Pink;
        AddBorder(closeObject);
        Button close = closeObject.GetComponent<Button>();
        close.targetGraphic = image;
        close.onClick.AddListener(onClose);
        TMP_Text label = CreateText("Label", closeRect, "×", 28f, Ink, FontStyles.Bold);
        Stretch(label.rectTransform);
    }

    private static void BuildFooterButton(RectTransform footer, UnityAction onClose,
        string buttonLabel)
    {
        GameObject buttonObject = new GameObject("Button " + buttonLabel, typeof(RectTransform),
            typeof(CanvasRenderer), typeof(Image), typeof(Button));
        buttonObject.transform.SetParent(footer, false);
        RectTransform buttonRect = buttonObject.GetComponent<RectTransform>();
        buttonRect.anchorMin = buttonRect.anchorMax = new Vector2(1f, .5f);
        buttonRect.pivot = new Vector2(1f, .5f);
        buttonRect.anchoredPosition = new Vector2(-18f, 0f);
        buttonRect.sizeDelta = new Vector2(290f, 50f);
        Image image = buttonObject.GetComponent<Image>();
        image.color = Yellow;
        AddBorder(buttonObject);
        Button button = buttonObject.GetComponent<Button>();
        button.targetGraphic = image;
        button.onClick.AddListener(onClose);
        TMP_Text label = CreateText("Label", buttonRect, buttonLabel, 22, Color.black,
            FontStyles.Bold);
        Stretch(label.rectTransform);
    }

    private static void BuildHeader(Transform parent, Run run, int runNumber)
    {
        RectTransform header = CreateLayoutPanel("Run header", parent, Paper, 108f);
        string eyebrow = (runNumber > 0 ? $"RUN {runNumber} · " : string.Empty) +
            run.ended.ToString("dd.MM.yyyy HH:mm");
        TMP_Text meta = CreateText("Run and date", header, eyebrow.ToUpperInvariant(), 16,
            Ink, FontStyles.Bold);
        meta.alignment = TextAlignmentOptions.Left;
        PlaceFromTop(meta.rectTransform, 18f, 12f, -160f, 25f);

        TMP_Text result = CreateText("Result", header, run.success ? "VICTORY" : "RUN OVER",
            32, run.success ? new Color32(50, 121, 76, 255) : LoseColor, FontStyles.Bold);
        result.alignment = TextAlignmentOptions.Left;
        PlaceFromTop(result.rectTransform, 18f, 40f, -160f, 54f);

        TMP_Text time = CreateText("Survival time", header, run.PlayTime(), 30, Ink, FontStyles.Bold);
        time.alignment = TextAlignmentOptions.Right;
        time.rectTransform.anchorMin = new Vector2(1f, 0f);
        time.rectTransform.anchorMax = Vector2.one;
        time.rectTransform.offsetMin = new Vector2(-150f, 0f);
        time.rectTransform.offsetMax = new Vector2(-18f, 0f);
    }

    private static void BuildSummarySection(Transform parent, Run run)
    {
        RectTransform section = CreateSection(parent, "SUMMARY");
        AddRow(section, "Hero", $"{run.klass} · Level {run.heroLevel}");
        AddRow(section, "Schools", SchoolsWithLevels(run));
        AddRow(section, "Run level", run.level.ToString("N0"));
        AddRow(section, "Total kills", TotalKills(run).ToString("N0"));
        AddRow(section, "Total damage", TotalDamage(run).ToString("N0"));
        AddRow(section, "Currency", run.UpgradesGatheredText());
        AddRow(section, "Upgrades", UpgradeCount(run).ToString("N0"));
        AddRow(section, "Rerolls", run.telemetry == null ? "0" : run.telemetry.rerollsUsed.ToString("N0"));
        if (!run.success) AddRow(section, "What killed you", run.killedBy);
    }

    private static void BuildLoadoutSection(Transform parent, Run run)
    {
        RectTransform section = CreateSection(parent, "LOADOUT");
        List<string> items = run.items ?? new List<string>();
        if (items.Count == 0)
        {
            AddRow(section, "Weapon", $"{run.item ?? "N/A"} · Level {run.weaponLevel}");
            return;
        }
        AddRow(section, "Weapon", $"{items[0]} · Level {run.weaponLevel}");
        foreach (string item in items.Skip(1))
        {
            ThingLevel level = run.telemetry?.levels?.items?.FirstOrDefault(value => value.name == item);
            AddRow(section, "Item", level == null ? item : $"{item} · Level {level.level}");
        }
    }

    private static void BuildSourceSection<T>(Transform parent, string title, IEnumerable<T> values,
        Func<T, string> label, Func<T, string> amount)
    {
        List<T> rows = values == null ? new List<T>() : values.ToList();
        if (rows.Count == 0) return;
        RectTransform section = CreateSection(parent, title);
        foreach (T row in rows) AddRow(section, label(row), amount(row));
    }

    private static void BuildShrinesSection(Transform parent, Run run)
    {
        if (run.telemetry?.shrines == null || run.telemetry.shrines.Count == 0) return;
        RectTransform section = CreateSection(parent, "SHRINES");
        foreach (ShrineTelemetry shrine in run.telemetry.shrines)
        {
            string value = shrine.claimed ? "Picked" : "Found, not picked";
            if (shrine.claimed && shrine.perkPicked != null) value += $" · {shrine.perkPicked.name}";
            AddRow(section, RunTelemetryNames.Display(shrine.type).Replace(" Shrine", string.Empty), value);
        }
    }

    private static void BuildBossSection(Transform parent, Run run)
    {
        if (run.telemetry == null || run.telemetry.bossSpawnTime < 0f) return;
        RectTransform section = CreateSection(parent, "BOSS FIGHT");
        AddRow(section, "Started", FormatTime(run.telemetry.bossSpawnTime));
        if (run.BossFightText() != null) AddRow(section, "Result", run.BossFightText());
        if (run.ChestRewardText() != null) AddRow(section, "Chest", run.ChestRewardText());
        if (run.BossLootText() != null) AddRow(section, "Loot", run.BossLootText());
    }

    private static void BuildUnlocksSection(Transform parent, Run run)
    {
        bool hasUnlocks = run.newUnlocks != null && run.newUnlocks.Count > 0;
        if (!hasUnlocks && run.HeroFreedText() == null) return;
        RectTransform section = CreateSection(parent, "NEW UNLOCKS");
        if (run.HeroFreedText() != null) AddRow(section, "Hero", run.telemetry.heroFreed);
        if (hasUnlocks)
            foreach (string unlocked in run.newUnlocks)
                AddRow(section, Loadout.CanEquip(run.klass, unlocked) ? "Weapon" : "Item", unlocked);
    }

    private static RectTransform CreateSection(Transform parent, string title)
    {
        RectTransform section = CreateLayoutPanel(title, parent, Paper, -1f);
        AddBorder(section.gameObject);
        VerticalLayoutGroup layout = section.gameObject.AddComponent<VerticalLayoutGroup>();
        layout.childControlHeight = true;
        layout.childControlWidth = true;
        layout.childForceExpandHeight = false;
        layout.childForceExpandWidth = true;
        section.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        RectTransform heading = CreateLayoutPanel("Heading", section, Yellow, 52f);
        TMP_Text text = CreateText("Title", heading, title, 25, Ink, FontStyles.Bold);
        text.alignment = TextAlignmentOptions.Left;
        text.rectTransform.anchorMin = Vector2.zero;
        text.rectTransform.anchorMax = Vector2.one;
        text.rectTransform.offsetMin = new Vector2(16f, 0f);
        text.rectTransform.offsetMax = new Vector2(-16f, 0f);
        return section;
    }

    private static void AddRow(Transform section, string label, string value)
    {
        RectTransform row = CreateLayoutPanel(label, section, Paper, 50f);
        TMP_Text labelText = CreateText("Label", row, label.ToUpperInvariant(), 17, Muted, FontStyles.Bold);
        labelText.alignment = TextAlignmentOptions.Left;
        labelText.rectTransform.anchorMin = Vector2.zero;
        labelText.rectTransform.anchorMax = new Vector2(.35f, 1f);
        labelText.rectTransform.offsetMin = new Vector2(16f, 0f);
        labelText.rectTransform.offsetMax = new Vector2(-8f, 0f);
        TMP_Text valueText = CreateText("Value", row, value, 19, Ink, FontStyles.Bold);
        valueText.alignment = TextAlignmentOptions.Left;
        valueText.rectTransform.anchorMin = new Vector2(.35f, 0f);
        valueText.rectTransform.anchorMax = Vector2.one;
        valueText.rectTransform.offsetMin = new Vector2(8f, 0f);
        valueText.rectTransform.offsetMax = new Vector2(-16f, 0f);
        GameObject divider = new GameObject("Divider", typeof(RectTransform), typeof(Image));
        divider.transform.SetParent(row, false);
        RectTransform dividerRect = divider.GetComponent<RectTransform>();
        dividerRect.anchorMin = new Vector2(0f, 0f);
        dividerRect.anchorMax = new Vector2(1f, 0f);
        dividerRect.sizeDelta = new Vector2(0f, 2f);
        dividerRect.anchoredPosition = Vector2.zero;
        divider.GetComponent<Image>().color = new Color32(201, 195, 207, 255);
    }

    private static RectTransform CreateLayoutPanel(string name, Transform parent, Color color, float height)
    {
        RectTransform panel = CreatePanel(name, parent, color);
        LayoutElement element = panel.gameObject.AddComponent<LayoutElement>();
        if (height >= 0f) element.preferredHeight = height;
        return panel;
    }

    private static int TotalKills(Run run) => run.telemetry?.kills == null
        ? 0 : run.telemetry.kills.Sum(value => value.count);
    private static float TotalDamage(Run run) => run.telemetry?.damageDealt == null
        ? 0f : run.telemetry.damageDealt.Sum(value => value.value);
    private static int UpgradeCount(Run run) => run.telemetry?.levelUps == null
        ? 0 : run.telemetry.levelUps.Count(value => !value.isShrine);
    private static string SchoolsWithLevels(Run run) => run.telemetry?.schools == null ||
        run.telemetry.schools.Count == 0 ? "None" : string.Join("   ", run.telemetry.schools.Select(
            value => $"{RunTelemetryNames.Display(value.school)} · {value.level}"));
    private static string FormatTime(float seconds) =>
        TimeSpan.FromSeconds(Math.Max(0, Math.Round(seconds))).ToString(@"m\:ss");

    public void MarkSent()
    {
        if (submissionStatus)
            submissionStatus.text = "Run sent to Dibeblos Headquarter";
    }

    private static RectTransform CreatePanel(string name, Transform parent, Color color,
        bool border = false)
    {
        GameObject panel = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        panel.transform.SetParent(parent, false);
        panel.GetComponent<Image>().color = color;
        if (border) AddBorder(panel);
        return panel.GetComponent<RectTransform>();
    }

    private static void AddBorder(GameObject target)
    {
        Outline outline = target.GetComponent<Outline>() ?? target.AddComponent<Outline>();
        outline.effectColor = Line;
        outline.effectDistance = new Vector2(4f, -4f);
        outline.useGraphicAlpha = false;
    }

    private static TMP_Text CreateText(string name, Transform parent, string value, float size,
        Color color, FontStyles style)
    {
        GameObject textObject = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer),
            typeof(TextMeshProUGUI));
        textObject.transform.SetParent(parent, false);
        TMP_Text text = textObject.GetComponent<TMP_Text>();
        text.text = value;
        text.fontSize = size;
        text.color = color;
        text.fontStyle = style;
        text.alignment = TextAlignmentOptions.Center;
        text.enableWordWrapping = true;
        return text;
    }

    private static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    private static void PlaceFromTop(RectTransform rect, float left, float top, float right,
        float height)
    {
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(1f, 1f);
        rect.pivot = new Vector2(.5f, 1f);
        rect.offsetMin = new Vector2(left, -top - height);
        rect.offsetMax = new Vector2(right, -top);
    }
}
