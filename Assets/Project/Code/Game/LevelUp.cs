using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.Assertions;
using System.Collections.Generic;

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
    private Color headingColor;
    private TextMeshProUGUI shrineSubtitle;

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
        heading.enableWordWrapping = false;
        headingColor = heading.color;
        shrineSubtitle = CreateShrineSubtitle();
        shrineSubtitle.gameObject.SetActive(false);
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
        IPerk[] perksRolled = activeShrine.HasValue
            ? perkList.RollShrinePerks(ShrineSettings.School(activeShrine.Value)).ToArray()
            : perkList.RollPerks(3, choiceQueue.CurrentLevel,
                committedSchools.Schools, null).ToArray();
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

        heading.text = Heading(activeShrine);
        heading.color = activeShrine.HasValue ? ShrineArt.ColorFor(activeShrine.Value) : headingColor;
        shrineSubtitle.gameObject.SetActive(activeShrine.HasValue);
        if (activeShrine.HasValue)
            shrineSubtitle.text = ShrineSettings.LevelUpSubtitle(activeShrine.Value, hero);

        rerollButton.transform.GetChild(0).GetComponent<TMP_Text>().text = $"Reroll ({stats.rerollsLeft}) left";
        rerollButton.gameObject.SetActive(!activeShrine.HasValue && stats.rerollsLeft > 0);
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

    private TextMeshProUGUI CreateShrineSubtitle()
    {
        GameObject subtitle = new GameObject("Shrine Level-Up Subtitle", typeof(RectTransform), typeof(CanvasRenderer));
        subtitle.transform.SetParent(canvas.transform, false);
        RectTransform rect = subtitle.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(.5f, 1f);
        rect.pivot = new Vector2(.5f, 1f);
        rect.anchoredPosition = new Vector2(0f, -118f);
        rect.sizeDelta = new Vector2(760f, 48f);
        TextMeshProUGUI text = subtitle.AddComponent<TextMeshProUGUI>();
        text.alignment = TextAlignmentOptions.Center;
        text.fontSize = 23f;
        text.fontStyle = FontStyles.Bold;
        text.color = Color.white;
        return text;
    }
}
