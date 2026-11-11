using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class RunSummaryView : MonoBehaviour
{
    private TMP_Text submissionStatus;

    public static string HistoryLabel(int number, Run run)
    {
        string weapon = run.items != null && run.items.Count > 0
            ? run.items[0]
            : run.item ?? "N/A";
        return $"{run.ended:dd.MM.yyyy} · {run.ended:HH:mm} · " +
            $"{run.klass ?? "N/A"} · {weapon} · Level {run.level}";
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
            $"Dodges\n{run.DodgesText()}\n\n" +
            $"Perk freezes\n{run.PerkFreezesText()}\n\n" +
            $"Area\n{run.AreaText()}\n\n" +
            $"Projectiles\n{(run.telemetry == null ? 0 : run.telemetry.projectileCount)}\n\n" +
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
        GameObject backdrop = UiBlocks.Overlay(transform, "Backdrop", !windowed);
        RectTransform card = UiBlocks.Window(backdrop.transform, "Summary card");
        if (windowed)
            MenuWindowFrame.Apply(card, MenuWindowFrame.SummarySize);
        else
        {
            card.anchorMin = new Vector2(.04f, .04f);
            card.anchorMax = new Vector2(.96f, .96f);
            card.offsetMin = card.offsetMax = Vector2.zero;
        }

        UiBlocks.Header(card, "Run summary", windowed ? onClose : null);
        RectTransform body = UiBlocks.Body(card);
        RectTransform sections = UiBlocks.List(body, "Summary scroll");
        BuildResult(sections, run, runNumber);
        BuildSummarySection(sections, run);
        BuildSchoolsSection(sections, run);
        BuildLoadoutSection(sections, run);
        BuildSourceSection(sections, "Kills by mob", run.telemetry?.kills,
            value => value.source, value => value.count.ToString("N0"));
        BuildSourceSection(sections, "Damage", run.telemetry?.damageDealt,
            value => RunTelemetryNames.Display(value.source), value => value.value.ToString("N0"));
        BuildShrinesSection(sections, run);
        BuildBossSection(sections, run);
        BuildUnlocksSection(sections, run);

        if (windowed) return;
        RectTransform footer = UiBlocks.Row(body, string.Empty);
        submissionStatus = footer.GetComponentInChildren<TMP_Text>();
        UiBlocks.Button(footer, buttonLabel, UiPalette.Yellow).onClick.AddListener(onClose);
    }

    private static void BuildResult(Transform parent, Run run, int runNumber)
    {
        string title = (runNumber > 0 ? $"Run {runNumber} · " : string.Empty) +
            run.ended.ToString("dd.MM.yyyy HH:mm");
        RectTransform section = UiBlocks.Section(parent, title);
        UiBlocks.Banner(section, $"{(run.success ? "Victory" : "Run over")} · {run.PlayTime()}",
            run.success ? UiPalette.Win : UiPalette.Lose);
    }

    private static void BuildSummarySection(Transform parent, Run run)
    {
        RectTransform section = UiBlocks.Section(parent, "Summary");
        UiBlocks.Row(section, "Hero", $"{run.klass} · Level {run.heroLevel}");
        UiBlocks.Row(section, "Run level", run.level.ToString("N0"));
        UiBlocks.Row(section, "Total kills", TotalKills(run).ToString("N0"));
        UiBlocks.Row(section, "Total damage", TotalDamage(run).ToString("N0"));
        UiBlocks.Row(section, "Currency", run.UpgradesGatheredText());
        UiBlocks.Row(section, "Projectiles", (run.telemetry?.projectileCount ?? 0).ToString("N0"));
        UiBlocks.Row(section, "Rerolls",
            run.telemetry == null ? "0" : run.telemetry.rerollsUsed.ToString("N0"));
        if (!run.success) UiBlocks.Row(section, "What killed you", run.killedBy);
    }

    private static void BuildSchoolsSection(Transform parent, Run run)
    {
        if (run.telemetry?.schools == null || run.telemetry.schools.Count == 0) return;
        RectTransform section = UiBlocks.Section(parent, "Schools");
        foreach (SchoolCommitment school in run.telemetry.schools)
            UiBlocks.Row(section, RunTelemetryNames.Display(school.school), $"Level {school.level}");
    }

    private static void BuildLoadoutSection(Transform parent, Run run)
    {
        RectTransform section = UiBlocks.Section(parent, "Loadout");
        List<string> items = run.items ?? new List<string>();
        if (items.Count == 0)
        {
            UiBlocks.Row(section, "Weapon", $"{run.item ?? "N/A"} · Level {run.weaponLevel}");
            return;
        }
        UiBlocks.Row(section, "Weapon", $"{items[0]} · Level {run.weaponLevel}");
        foreach (string item in items.Skip(1))
        {
            ThingLevel level = run.telemetry?.levels?.items?.FirstOrDefault(value => value.name == item);
            UiBlocks.Row(section, "Item", level == null ? item : $"{item} · Level {level.level}");
        }
    }

    private static void BuildSourceSection<T>(Transform parent, string title, IEnumerable<T> values,
        Func<T, string> label, Func<T, string> amount)
    {
        List<T> rows = values == null ? new List<T>() : values.ToList();
        if (rows.Count == 0) return;
        RectTransform section = UiBlocks.Section(parent, title);
        foreach (T row in rows) UiBlocks.Row(section, label(row), amount(row));
    }

    private static void BuildShrinesSection(Transform parent, Run run)
    {
        if (run.telemetry?.shrines == null || run.telemetry.shrines.Count == 0) return;
        RectTransform section = UiBlocks.Section(parent, "Shrines");
        foreach (ShrineTelemetry shrine in run.telemetry.shrines)
        {
            string value = shrine.claimed ? "Picked" : "Found, not picked";
            if (shrine.claimed && shrine.perkPicked != null) value += $" · {shrine.perkPicked.name}";
            UiBlocks.Row(section,
                RunTelemetryNames.Display(shrine.type).Replace(" Shrine", string.Empty), value);
        }
    }

    private static void BuildBossSection(Transform parent, Run run)
    {
        if (run.telemetry == null || run.telemetry.bossSpawnTime < 0f) return;
        RectTransform section = UiBlocks.Section(parent, "Boss fight");
        UiBlocks.Row(section, "Started", FormatTime(run.telemetry.bossSpawnTime));
        if (run.BossFightText() != null) UiBlocks.Row(section, "Result", run.BossFightText());
        if (run.ChestRewardText() != null) UiBlocks.Row(section, "Chest", run.ChestRewardText());
        if (run.BossLootText() != null) UiBlocks.Row(section, "Loot", run.BossLootText());
    }

    private static void BuildUnlocksSection(Transform parent, Run run)
    {
        bool hasUnlocks = run.newUnlocks != null && run.newUnlocks.Count > 0;
        if (!hasUnlocks && run.HeroFreedText() == null) return;
        RectTransform section = UiBlocks.Section(parent, "New unlocks");
        if (run.HeroFreedText() != null) UiBlocks.Row(section, "Hero", run.telemetry.heroFreed);
        if (hasUnlocks)
            foreach (string unlocked in run.newUnlocks)
                UiBlocks.Row(section, Loadout.CanEquip(run.klass, unlocked) ? "Weapon" : "Item", unlocked);
    }

    private static int TotalKills(Run run) => run.telemetry?.kills == null
        ? 0 : run.telemetry.kills.Sum(value => value.count);
    private static float TotalDamage(Run run) => run.telemetry?.damageDealt == null
        ? 0f : run.telemetry.damageDealt.Sum(value => value.value);
    private static string FormatTime(float seconds) =>
        TimeSpan.FromSeconds(Math.Max(0, Math.Round(seconds))).ToString(@"m\:ss");

    public void MarkSent()
    {
        if (submissionStatus)
            submissionStatus.text = "Run sent to Dibeblos Headquarter";
    }
}
