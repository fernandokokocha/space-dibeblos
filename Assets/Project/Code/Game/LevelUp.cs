using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.Assertions;
using System.Collections.Generic;

public enum LevelUpScreen
{
    Normal,
    Special
}

public static class LevelUpPresentation
{
    public static readonly Color NormalBackground = new Color32(18, 22, 40, 218);
    public static readonly Color SpecialBackground = new Color32(91, 67, 19, 218);
    public const float SubtitleTop = 102f;
    public const float SubtitleHeight = 32f;
    public const float SubtitleBottom = SubtitleTop + SubtitleHeight;
    public const float CardRowY = -18f;
    public const float CardHeight = 310f;
    public const float CardTop = 600f / 2f - CardRowY - CardHeight / 2f;

    public static Vector2 CardPosition(int index) => new Vector2((index - 1) * 220f, CardRowY);

    public static LevelUpScreen ScreenFor(int level, int specialLevelInterval, bool isShrine) =>
        !isShrine && level > 0 && specialLevelInterval > 0 && level % specialLevelInterval == 0
            ? LevelUpScreen.Special
            : LevelUpScreen.Normal;

    public static string Eyebrow(int level, bool isShrine, LevelUpScreen screen)
    {
        if (isShrine) return "SHRINE LEVEL-UP";
        return screen == LevelUpScreen.Special
            ? $"LEVEL {level}  ·  SPECIAL"
            : $"LEVEL {level}";
    }
}

public class LevelUp : MonoBehaviour
{
    public Canvas canvas;
    public Button rerollButton;

    private GameManager gameManager;
    private Stats stats;
    private PerkList perkList;
    private PerkButton[] choices;
    private LevelUpChoiceQueue choiceQueue;
    private SchoolCommitments committedSchools;
    private HeroCalibration hero;
    private readonly Queue<ShrineType> shrineChoices = new Queue<ShrineType>();
    private ShrineType? activeShrine;
    private TMP_Text heading;
    private TMP_Text eyebrow;
    private TextMeshProUGUI subtitle;
    private TextMeshProUGUI rerollCount;
    private Image background;

    void Awake()
    {
        canvas.worldCamera = Camera.main;
        canvas.enabled = false;

        choices = new PerkButton[]
        {
            transform.Find("Choice 1").GetComponent<PerkButton>(),
            transform.Find("Choice 2").GetComponent<PerkButton>(),
            transform.Find("Choice 3").GetComponent<PerkButton>()
        };
        heading = transform.Find("Level Up").GetComponent<TMP_Text>();
        background = transform.Find("Panel").GetComponent<Image>();
        BuildLayout();
        subtitle = CreateSubtitle();
    }
    private void Update()
    {
        if (!canvas.enabled) return;

        if (Input.GetKeyDown(KeyCode.Alpha1) || Input.GetKeyDown(KeyCode.Keypad1))
        {
            if (choices[0].gameObject.activeSelf) choices[0].Pick();
        }
        else if (Input.GetKeyDown(KeyCode.Alpha2) || Input.GetKeyDown(KeyCode.Keypad2))
        {
            if (choices[1].gameObject.activeSelf) choices[1].Pick();
        }
        else if (Input.GetKeyDown(KeyCode.Alpha3) || Input.GetKeyDown(KeyCode.Keypad3))
        {
            if (choices[2].gameObject.activeSelf) choices[2].Pick();
        }
    }
    public void Initialize(Transform player, GameManager gameManager)
    {
        this.stats = player.GetComponent<Stats>();
        this.gameManager = gameManager;
        hero = Calibration.Current.Hero(gameManager.gameSetup.klass);
        perkList = new PerkList(stats, hero);
        committedSchools = new SchoolCommitments(hero.HomeSchool);
        CurrentSchools currentSchools = player.GetComponent<CurrentSchools>() ??
            player.gameObject.AddComponent<CurrentSchools>();
        currentSchools.Initialize(committedSchools);
        choiceQueue = new LevelUpChoiceQueue(gameManager.PauseGame, ShowChoice, gameManager.ResumeGame);
        canvas.enabled = false;
    }
    public void EnqueueChoices(int choiceCount)
    {
        choiceQueue.Enqueue(choiceCount);
    }
    public void EnqueueChoices(int firstLevel, int choiceCount)
    {
        choiceQueue.EnqueueLevels(firstLevel, choiceCount);
    }
    public void EnqueueShrineChoice(ShrineType type)
    {
        shrineChoices.Enqueue(type);
        choiceQueue.EnqueueExtra();
    }
    private void ShowChoice()
    {
        Assert.IsTrue(gameManager.paused, "LevelUp.ShowChoice: Expected game to be paused but it is not.");

        activeShrine = choiceQueue.CurrentLevel == LevelUpChoiceQueue.ExtraChoiceLevel
            ? shrineChoices.Dequeue()
            : (ShrineType?)null;
        SoundEffectPlayer.PlayOneShot(GetComponent<AudioSource>(), ChoiceSound(activeShrine.HasValue));
        PreparePerks();
        canvas.enabled = true;
    }
    public static SoundEffect ChoiceSound(bool isShrine) =>
        isShrine ? SoundEffect.ShrineLevelUp : SoundEffect.LevelUp;

    public static string Heading(ShrineType? shrine) =>
        shrine.HasValue ? ShrineSettings.DisplayName(shrine.Value) : "Level Up";

    public void PreparePerks(bool isReroll = false)
    {
        LevelUpScreen screen = LevelUpPresentation.ScreenFor(choiceQueue.CurrentLevel,
            Calibration.Current.perks.specialLevelInterval, activeShrine.HasValue);
        IPerk[] perksRolled = activeShrine.HasValue
            ? perkList.RollShrinePerks(ShrineSettings.School(activeShrine.Value)).ToArray()
            : perkList.RollPerks(3, choiceQueue.CurrentLevel,
                committedSchools.Schools, null).ToArray();
        if (CatalogDiscovery.OfferPerks(gameManager.gameSetup, perksRolled))
            ProgressPersistence.SaveProgression(gameManager.gameSetup);
        if (isReroll)
            RunTelemetryRecorder.Active?.RecordReroll(perksRolled);
        else if (activeShrine.HasValue)
            RunTelemetryRecorder.Active?.BeginShrineLevelUp(activeShrine.Value, perksRolled);
        else
            RunTelemetryRecorder.Active?.BeginLevelUp(perksRolled);
        for (int i = 0; i < choices.Length; i++)
        {
            bool hasOffer = i < perksRolled.Length;
            choices[i].gameObject.SetActive(hasOffer);
            if (hasOffer)
                choices[i].Decorate(perksRolled[i], stats, Clean,
                    !activeShrine.HasValue && committedSchools.Contains(perksRolled[i].school));
        }

        ApplyScreen(screen);
        subtitle.text = activeShrine.HasValue
            ? ShrineSettings.LevelUpSubtitle(activeShrine.Value, hero)
            : screen == LevelUpScreen.Special
                ? "A special perk from one of your committed schools."
                : "Choose one perk.";

        rerollCount.text = $"{stats.rerollsLeft} LEFT";
        rerollButton.gameObject.SetActive(screen == LevelUpScreen.Normal &&
            !activeShrine.HasValue && stats.rerollsLeft > 0);
        rerollCount.gameObject.SetActive(rerollButton.gameObject.activeSelf);
    }
    public void Clean(IPerk pickedPerk)
    {
        bool isShrine = activeShrine.HasValue;
        committedSchools.RecordPick(pickedPerk.school, isShrine);
        RunTelemetryRecorder.Active?.RecordPerkPicked(pickedPerk, choiceQueue.CurrentLevel, isShrine);
        pickedPerk.DisableIfNeeded(stats);
        canvas.enabled = false;
        activeShrine = null;
        choiceQueue.CompleteChoice();
    }
    public void Reroll()
    {
        stats.rerollsLeft--;
        RunTelemetryRecorder.Active?.RecordRerollUsed();
        PreparePerks(true);
    }

    private TextMeshProUGUI CreateSubtitle()
    {
        GameObject subtitleObject = new GameObject("Level-Up Subtitle", typeof(RectTransform), typeof(CanvasRenderer));
        subtitleObject.transform.SetParent(canvas.transform, false);
        RectTransform rect = subtitleObject.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(.5f, 1f);
        rect.pivot = new Vector2(.5f, 1f);
        rect.anchoredPosition = new Vector2(0f, -LevelUpPresentation.SubtitleTop);
        rect.sizeDelta = new Vector2(680f, LevelUpPresentation.SubtitleHeight);
        TextMeshProUGUI text = subtitleObject.AddComponent<TextMeshProUGUI>();
        text.alignment = TextAlignmentOptions.Center;
        text.fontSize = 14f;
        text.fontStyle = FontStyles.Bold;
        text.color = Color.white;
        return text;
    }

    private void BuildLayout()
    {
        RectTransform backgroundRect = background.rectTransform;
        backgroundRect.localScale = Vector3.one;
        backgroundRect.anchorMin = Vector2.zero;
        backgroundRect.anchorMax = Vector2.one;
        backgroundRect.offsetMin = Vector2.zero;
        backgroundRect.offsetMax = Vector2.zero;
        background.sprite = null;
        background.raycastTarget = true;

        eyebrow = CreateText("Level Eyebrow", 12f, FontStyles.Bold);
        heading.enableWordWrapping = false;
        heading.fontSize = 32f;
        heading.fontStyle = FontStyles.Bold;
        heading.color = Color.white;

        for (int i = 0; i < choices.Length; i++)
        {
            RectTransform card = (RectTransform)choices[i].transform;
            card.localScale = Vector3.one;
            card.anchorMin = card.anchorMax = new Vector2(.5f, .5f);
            card.sizeDelta = new Vector2(205f, LevelUpPresentation.CardHeight);
            card.anchoredPosition = LevelUpPresentation.CardPosition(i);
        }

        RectTransform reroll = (RectTransform)rerollButton.transform;
        reroll.anchorMin = reroll.anchorMax = new Vector2(1f, 0f);
        reroll.pivot = new Vector2(1f, 0f);
        reroll.anchoredPosition = new Vector2(-62f, 44f);
        reroll.sizeDelta = new Vector2(112f, 44f);
        Image buttonImage = rerollButton.GetComponent<Image>();
        buttonImage.sprite = null;
        buttonImage.color = Color.white;
        TMP_Text buttonLabel = rerollButton.transform.GetChild(0).GetComponent<TMP_Text>();
        buttonLabel.text = "REROLL";
        buttonLabel.fontSize = 16f;
        buttonLabel.fontStyle = FontStyles.Bold;
        buttonLabel.color = PerkSchoolVisuals.Ink;
        AddOutline(buttonImage, PerkSchoolVisuals.Ink, 3f);

        rerollCount = CreateText("Rerolls Left", 14f, FontStyles.Bold);
        RectTransform countRect = rerollCount.rectTransform;
        countRect.anchorMin = countRect.anchorMax = new Vector2(1f, 0f);
        countRect.pivot = new Vector2(1f, 0f);
        countRect.anchoredPosition = new Vector2(-188f, 44f);
        countRect.sizeDelta = new Vector2(90f, 44f);
        rerollCount.alignment = TextAlignmentOptions.MidlineRight;
    }

    private void ApplyScreen(LevelUpScreen screen)
    {
        bool shrine = activeShrine.HasValue;
        bool special = screen == LevelUpScreen.Special;
        background.color = special ? LevelUpPresentation.SpecialBackground : LevelUpPresentation.NormalBackground;
        heading.text = shrine ? Heading(activeShrine) : special ? "CHOOSE A PERK" : "LEVEL UP";
        eyebrow.text = LevelUpPresentation.Eyebrow(choiceQueue.CurrentLevel, shrine, screen);

        Vector2 headingAnchor = new Vector2(.5f, 1f);
        heading.rectTransform.anchorMin = heading.rectTransform.anchorMax = headingAnchor;
        heading.rectTransform.pivot = new Vector2(.5f, 1f);
        heading.rectTransform.anchoredPosition = new Vector2(0f, -56f);
        heading.rectTransform.sizeDelta = new Vector2(520f, 42f);
        heading.alignment = TextAlignmentOptions.Top;

        eyebrow.rectTransform.anchorMin = eyebrow.rectTransform.anchorMax = headingAnchor;
        eyebrow.rectTransform.pivot = new Vector2(.5f, 1f);
        eyebrow.rectTransform.anchoredPosition = new Vector2(0f, -36f);
        eyebrow.rectTransform.sizeDelta = new Vector2(520f, 22f);
        eyebrow.alignment = TextAlignmentOptions.Top;
    }

    private TextMeshProUGUI CreateText(string name, float fontSize, FontStyles style)
    {
        GameObject textObject = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer));
        textObject.transform.SetParent(canvas.transform, false);
        TextMeshProUGUI text = textObject.AddComponent<TextMeshProUGUI>();
        text.fontSize = fontSize;
        text.fontStyle = style;
        text.color = Color.white;
        text.enableWordWrapping = false;
        return text;
    }

    private static void AddOutline(Graphic graphic, Color color, float thickness)
    {
        Outline outline = graphic.GetComponent<Outline>();
        if (!outline) outline = graphic.gameObject.AddComponent<Outline>();
        outline.effectColor = color;
        outline.effectDistance = new Vector2(thickness, -thickness);
        outline.useGraphicAlpha = false;
    }
}
