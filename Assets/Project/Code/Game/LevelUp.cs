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
    public static readonly Vector2 WindowSize = new Vector2(700f, 500f);
    public const float SubtitleTop = (600f - 500f) / 2f + UiBlocks.HeaderHeight + UiBlocks.Padding;
    public const float SubtitleHeight = 22f;
    public const float SubtitleBottom = SubtitleTop + SubtitleHeight;
    public const float CardRowY = -18f;
    public const float CardHeight = 310f;
    public const float CardTop = 600f / 2f - CardRowY - CardHeight / 2f;

    public static Vector2 CardPosition(int index) => new Vector2((index - 1) * 220f, CardRowY);

    public static LevelUpScreen ScreenFor(IEnumerable<IPerk> offers, bool isShrine)
    {
        if (isShrine || offers == null) return LevelUpScreen.Normal;
        foreach (IPerk perk in offers)
            if (perk != null && perk.isSpecial) return LevelUpScreen.Special;
        return LevelUpScreen.Normal;
    }

    public static bool CanReroll(LevelUpScreen screen, bool isShrine, int rerollsLeft) =>
        screen == LevelUpScreen.Normal && !isShrine && rerollsLeft > 0;

    public static string Title(int level, ShrineType? shrine, LevelUpScreen screen)
    {
        if (shrine.HasValue) return ShrineSettings.DisplayName(shrine.Value);
        return screen == LevelUpScreen.Special ? $"Level {level} · special" : $"Level {level}";
    }

    public static string Subtitle(ShrineType? shrine, LevelUpScreen screen)
    {
        if (shrine.HasValue) return ShrineSettings.LevelUpSubtitle(shrine.Value);
        return screen == LevelUpScreen.Special
            ? "A special perk from one of your committed schools."
            : "Choose one perk.";
    }

    public static Color HeaderFill(ShrineType? shrine, LevelUpScreen screen)
    {
        if (shrine.HasValue) return UiPalette.School(ShrineSettings.School(shrine.Value));
        return screen == LevelUpScreen.Special ? UiPalette.Special : UiPalette.Yellow;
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
    private RectTransform header;
    private TMP_Text heading;
    private TMP_Text subtitle;
    private TMP_Text rerollCount;
    private Image background;

    void Awake()
    {
        canvas.worldCamera = Camera.main;
        canvas.enabled = false;
        Build();
    }

    public void Build()
    {
        choices = new PerkButton[]
        {
            transform.Find("Choice 1").GetComponent<PerkButton>(),
            transform.Find("Choice 2").GetComponent<PerkButton>(),
            transform.Find("Choice 3").GetComponent<PerkButton>()
        };
        transform.Find("Level Up").gameObject.SetActive(false);
        background = transform.Find("Panel").GetComponent<Image>();
        BuildLayout();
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

    public void PreparePerks(bool isReroll = false)
    {
        IPerk[] perksRolled = activeShrine.HasValue
            ? perkList.RollShrinePerks(ShrineSettings.School(activeShrine.Value)).ToArray()
            : perkList.RollPerks(3, choiceQueue.CurrentLevel,
                committedSchools.Schools, null).ToArray();
        LevelUpScreen screen = LevelUpPresentation.ScreenFor(perksRolled, activeShrine.HasValue);
        if (CatalogDiscovery.OfferPerks(gameManager.gameSetup, perksRolled))
            ProgressPersistence.SaveProgression(gameManager.gameSetup);
        if (isReroll)
            RunTelemetryRecorder.Active?.RecordReroll(perksRolled);
        else if (activeShrine.HasValue)
            RunTelemetryRecorder.Active?.BeginShrineLevelUp(activeShrine.Value, perksRolled);
        else
            RunTelemetryRecorder.Active?.BeginLevelUp(perksRolled);
        Present(perksRolled, screen, choiceQueue.CurrentLevel, activeShrine);
    }

    private void Present(IPerk[] perks, LevelUpScreen screen, int level, ShrineType? shrine)
    {
        for (int i = 0; i < choices.Length; i++)
        {
            bool hasOffer = i < perks.Length;
            choices[i].gameObject.SetActive(hasOffer);
            if (hasOffer)
                choices[i].Decorate(perks[i], stats, Clean,
                    !shrine.HasValue && committedSchools.Contains(perks[i].school));
        }

        heading.text = LevelUpPresentation.Title(level, shrine, screen);
        subtitle.text = LevelUpPresentation.Subtitle(shrine, screen);
        UiBlocks.Paint(header.gameObject, LevelUpPresentation.HeaderFill(shrine, screen));
        rerollCount.text = $"{stats.rerollsLeft} left";
        bool canReroll = LevelUpPresentation.CanReroll(screen, shrine.HasValue, stats.rerollsLeft);
        rerollButton.transform.parent.gameObject.SetActive(canReroll);
    }

#if UNITY_EDITOR
    public void Preview(Stats stats, HeroCalibration hero, IPerk[] perks, LevelUpScreen screen, int level,
        ShrineType? shrine)
    {
        this.stats = stats;
        committedSchools = new SchoolCommitments(hero.HomeSchool);
        Present(perks, screen, level, shrine);
    }
#endif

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

    private void BuildLayout()
    {
        RectTransform backgroundRect = background.rectTransform;
        backgroundRect.localScale = Vector3.one;
        backgroundRect.anchorMin = Vector2.zero;
        backgroundRect.anchorMax = Vector2.one;
        backgroundRect.offsetMin = Vector2.zero;
        backgroundRect.offsetMax = Vector2.zero;
        background.sprite = null;
        background.color = UiPalette.Shade;
        background.raycastTarget = true;

        RectTransform window = UiBlocks.Window(transform, "Level-up window");
        window.SetSiblingIndex(background.transform.GetSiblingIndex() + 1);
        window.anchorMin = window.anchorMax = window.pivot = Vector2.one * .5f;
        window.anchoredPosition = Vector2.zero;
        window.sizeDelta = LevelUpPresentation.WindowSize;
        header = UiBlocks.Header(window, string.Empty);
        heading = header.Find("Title").GetComponent<TMP_Text>();
        RectTransform body = UiBlocks.Body(window);
        subtitle = UiBlocks.Label(body, string.Empty);
        subtitle.name = "Subtitle";
        subtitle.enableWordWrapping = true;

        GameObject cardsRoom = new GameObject("Cards room", typeof(RectTransform));
        cardsRoom.transform.SetParent(body, false);
        cardsRoom.AddComponent<LayoutElement>().flexibleHeight = 1f;

        RectTransform footer = UiBlocks.Row(body, string.Empty);
        footer.name = "Reroll row";
        rerollCount = footer.GetComponentInChildren<TMP_Text>();
        rerollCount.alignment = TextAlignmentOptions.Right;
        rerollCount.name = "Rerolls left";
        rerollButton.gameObject.SetActive(false);
        rerollButton = UiBlocks.Button(footer, "Reroll");
        rerollButton.onClick.AddListener(Reroll);

        for (int i = 0; i < choices.Length; i++)
        {
            RectTransform card = (RectTransform)choices[i].transform;
            card.SetAsLastSibling();
            card.localScale = Vector3.one;
            card.anchorMin = card.anchorMax = new Vector2(.5f, .5f);
            card.sizeDelta = new Vector2(205f, LevelUpPresentation.CardHeight);
            card.anchoredPosition = LevelUpPresentation.CardPosition(i);
        }
    }
}
