using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class RunSummaryView : MonoBehaviour
{
    private static readonly Color WinColor = new Color32(86, 222, 111, 255);
    private static readonly Color LoseColor = new Color32(255, 111, 111, 255);
    private static readonly Color Ink = new Color32(245, 242, 222, 255);
    private static readonly Color Panel = new Color32(27, 22, 45, 248);
    private static readonly Color ButtonColor = new Color32(173, 164, 0, 255);
    private TMP_Text submissionStatus;

    public static string HistoryLabel(int number, Run run)
    {
        return $"Run {number} – {run.ended:dd.MM.yyyy HH:mm}";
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
        Transform parent = null)
    {
        GameObject canvasObject = new GameObject("Canvas Run Summary", typeof(RectTransform),
            typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        if (parent)
        {
            canvasObject.transform.SetParent(parent, false);
            canvasObject.GetComponent<Canvas>().overrideSorting = true;
        }

        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        DrawOrder.Put(canvas, DrawOrder.Panels);
        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(800, 600);
        scaler.matchWidthOrHeight = 1f;

        RunSummaryView view = canvasObject.AddComponent<RunSummaryView>();
        view.Build(run, onClose, buttonLabel);
        return view;
    }

    private void Build(Run run, UnityAction onClose, string buttonLabel)
    {
        RectTransform backdrop = CreatePanel("Backdrop", transform, new Color32(7, 5, 18, 245));
        Stretch(backdrop);

        RectTransform card = CreatePanel("Summary card", backdrop, Panel);
        card.anchorMin = card.anchorMax = new Vector2(.5f, .5f);
        card.sizeDelta = new Vector2(620, 590);
        card.anchoredPosition = Vector2.zero;

        TMP_Text title = CreateText("Result", card, run.success ? "VICTORY!" : "RUN OVER",
            42, run.success ? WinColor : LoseColor, FontStyles.Bold);
        Place(title.rectTransform, 0, -42, 500, 58);

        TMP_Text details = CreateText("Details", card,
            $"<color=#AAA6B8>HERO</color>  {run.klass} · Level {run.heroLevel}\n" +
            $"<color=#AAA6B8>ITEMS</color>  {run.ItemsWithWeaponLevelText()}\n\n" +
            $"<color=#AAA6B8>SURVIVAL TIME</color>  {run.PlayTime()}     " +
            $"<color=#AAA6B8>LEVEL</color>  {run.level}     " +
            $"<color=#AAA6B8>REROLLS USED / GAINED</color>  {run.RerollsText()}     " +
            $"<color=#AAA6B8>DASHES</color>  {run.DashesUsedText()}     " +
            $"<color=#AAA6B8>SWIFT SHRINE DASHES</color>  {run.SwiftShrineDashesUsedText()}     " +
            $"<color=#AAA6B8>HICCUP HITS</color>  {run.HiccupHitsTakenText()}     " +
            $"<color=#AAA6B8>HICCUP DASHES</color>  {run.HiccupDashesUsedText()}     " +
            $"<color=#AAA6B8>SHIELD BLOCKS</color>  {run.ShieldHitsBlockedText()}     " +
            (run.WoreFeather()
                ? $"<color=#AAA6B8>FEATHER ABSORBED</color>  {run.FeatherAbsorbedText()}     "
                : string.Empty) +
            $"<color=#AAA6B8>RUBBER DUCK CRITS</color>  {run.DuckCritsText()}     " +
            $"<color=#AAA6B8>FIRST-HIT CRITS</color>  {run.FirstHitCritsText()}     " +
            $"<color=#AAA6B8>DODGES</color>  {run.DodgesText()}     " +
            $"<color=#AAA6B8>FREEZES</color>  {run.PerkFreezesText()}     " +
            $"<color=#AAA6B8>AREA</color>  {run.AreaText()}     " +
            $"<color=#AAA6B8>AIM WANDER</color>  {run.AimWanderText()}     " +
            $"<color=#AAA6B8>STANDING-STILL MAX</color>  {run.StandingStillMaximumText()}     " +
            $"<color=#AAA6B8>SHOCKWAVES</color>  {run.ShockwavesFiredText()}     " +
            $"<color=#AAA6B8>BIG SHOTS</color>  {run.BigShotsFiredText()}     " +
            (run.CopiesMadeText() == null ? string.Empty :
                $"<color=#AAA6B8>COPIES</color>  {run.CopiesMadeText()}     ") +
            $"<color=#AAA6B8>SHEEP MADE</color>  {run.MobsTurnedIntoSheepText()}     " +
            $"<color=#AAA6B8>MOBS SWITCHED</color>  {run.MobsSwitchedText()}     " +
            $"<color=#AAA6B8>SHEEP KILLED</color>  {run.SheepKilledText()}     " +
            $"<color=#AAA6B8>FULL SPEED</color>  {run.DibeblosFullSpeedTimeText()}     " +
            $"<color=#AAA6B8>CRIT HEALING</color>  {run.CritHealingText()}\n\n" +
            $"<color=#AAA6B8>GEM HEALING</color>  {run.GemHealingText()}\n" +
            $"<color=#AAA6B8>DOUBLE GEMS DROPPED</color>  {run.DoubleGemsDroppedText()}\n" +
            (run.WoreVampireFangs()
                ? $"<color=#AAA6B8>FANGS HEALED</color>  {run.FangsHealingText()} HP\n" +
                  $"<color=#AAA6B8>HEALING BLOCKED BY FANGS</color>  {run.BlockedHealingText()}\n"
                : string.Empty) +
            (run.WoreGreedyWig()
                ? $"<color=#AAA6B8>GEMS THAT COOLED DOWN</color>  {run.CooledGemsText()}\n"
                : string.Empty) +
            $"<color=#AAA6B8>SCHOOLS</color>  {run.SchoolsText()}\n\n" +
            $"<color=#AAA6B8>SHRINES</color>  {run.ShrinesText()}\n\n" +
            $"<color=#AAA6B8>WHAT KILLED YOU</color>  {run.killedBy}\n" +
            $"<color=#AAA6B8>UPGRADES GATHERED</color>  {run.UpgradesGatheredText()}\n\n" +
            $"<color=#AAA6B8>DAMAGE</color>  {run.DamageText()}\n" +
            $"<color=#AAA6B8>KILLS</color>  {run.KillsText()}\n" +
            $"<color=#AAA6B8>LEVEL-UPS</color>  {run.LevelUpTimesText()}\n\n" +
            $"<color=#6BE890>NEW UNLOCKS</color>\n{run.UnlocksText()}" +
            (run.ChestRewardText() == null ? string.Empty :
                $"\n<color=#6BE890>CHEST REWARD</color>  {run.ChestRewardText()}") +
            (run.HeroFreedText() == null ? string.Empty :
                $"\n<color=#6BE890>{run.HeroFreedText()}</color>") +
            (run.BossFightText() == null ? string.Empty :
                $"\n<color=#6BE890>BOSS FIGHT</color>  {run.BossFightText()}") +
            (run.BossLootText() == null ? string.Empty :
                $"\n<color=#6BE890>BOSS LOOT</color>  {run.BossLootText()}"),
            19, Ink, FontStyles.Normal);
        details.alignment = TextAlignmentOptions.TopLeft;
        details.lineSpacing = 3;
        Place(details.rectTransform, 0, -104, 550, 425);

        submissionStatus = CreateText("Submission status", card, string.Empty, 16,
            WinColor, FontStyles.Bold);
        Place(submissionStatus.rectTransform, 0, -490, 550, 28);

        GameObject buttonObject = new GameObject("Button " + buttonLabel, typeof(RectTransform),
            typeof(CanvasRenderer), typeof(Image), typeof(Button));
        buttonObject.transform.SetParent(card, false);
        RectTransform buttonRect = buttonObject.GetComponent<RectTransform>();
        Place(buttonRect, 0, -530, 310, 52);
        Image image = buttonObject.GetComponent<Image>();
        image.color = ButtonColor;
        Button button = buttonObject.GetComponent<Button>();
        button.targetGraphic = image;
        button.onClick.AddListener(onClose);

        TMP_Text label = CreateText("Label", buttonRect, buttonLabel, 22, Color.black, FontStyles.Bold);
        Stretch(label.rectTransform);
    }

    public void MarkSent()
    {
        if (submissionStatus)
            submissionStatus.text = "Run sent to Dibeblos Headquarter";
    }

    private static RectTransform CreatePanel(string name, Transform parent, Color color)
    {
        GameObject panel = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        panel.transform.SetParent(parent, false);
        panel.GetComponent<Image>().color = color;
        return panel.GetComponent<RectTransform>();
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

    private static void Place(RectTransform rect, float x, float y, float width, float height)
    {
        rect.anchorMin = rect.anchorMax = new Vector2(.5f, 1f);
        rect.pivot = new Vector2(.5f, 1f);
        rect.anchoredPosition = new Vector2(x, y);
        rect.sizeDelta = new Vector2(width, height);
    }
}
