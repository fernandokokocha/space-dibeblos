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
    private readonly List<PerkSchool> committedSchools = new List<PerkSchool>();
    private readonly Queue<ShrineType> shrineChoices = new Queue<ShrineType>();
    private ShrineType? activeShrine;
    private TextMeshProUGUI shrineTitle;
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
        shrineTitle = CreateShrineHeading("Shrine Level-Up Title", new Vector2(0f, -42f), 38f);
        shrineSubtitle = CreateShrineHeading("Shrine Level-Up Subtitle", new Vector2(0f, -82f), 23f);
        HideShrineHeading();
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
        HeroCalibration hero = Calibration.Current.Hero(gameManager.gameSetup.klass);
        perkList = new PerkList(stats, hero);
        committedSchools.Clear();
        committedSchools.Add(hero.HomeSchool);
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

        SoundEffectPlayer.PlayOneShot(GetComponent<AudioSource>(), SoundEffect.LevelUp);
        activeShrine = choiceQueue.CurrentLevel == LevelUpChoiceQueue.ExtraChoiceLevel
            ? shrineChoices.Dequeue()
            : (ShrineType?)null;
        PreparePerks();
        canvas.enabled = true;
    }
    public void PreparePerks(bool isReroll = false)
    {
        IPerk[] perksRolled = activeShrine.HasValue
            ? perkList.RollShrinePerks(ShrineSettings.School(activeShrine.Value)).ToArray()
            : perkList.RollPerks(3, stats.luck, choiceQueue.CurrentLevel,
                committedSchools, null).ToArray();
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

        if (activeShrine.HasValue)
        {
            string school = ShrineSettings.School(activeShrine.Value).ToString();
            shrineTitle.text = ShrineSettings.DisplayName(activeShrine.Value);
            shrineSubtitle.text = $"one free {school} perk";
            shrineTitle.gameObject.SetActive(true);
            shrineSubtitle.gameObject.SetActive(true);
        }
        else
            HideShrineHeading();

        rerollButton.transform.GetChild(0).GetComponent<TMP_Text>().text = $"Reroll ({stats.rerollsLeft}) left";
        rerollButton.gameObject.SetActive(!activeShrine.HasValue && stats.rerollsLeft > 0);
    }
    public void Clean(IPerk pickedPerk)
    {
        bool isShrine = activeShrine.HasValue;
        if (!isShrine && !committedSchools.Contains(pickedPerk.school) && committedSchools.Count < 3)
            committedSchools.Add(pickedPerk.school);
        RunTelemetryRecorder.Active?.RecordPerkPicked(pickedPerk, choiceQueue.CurrentLevel, isShrine);
        pickedPerk.DisableIfNeeded(stats);
        canvas.enabled = false;
        activeShrine = null;
        choiceQueue.CompleteChoice();
    }
    public void Reroll()
    {
        stats.rerollsLeft--;
        PreparePerks(true);
    }

    private TextMeshProUGUI CreateShrineHeading(string name, Vector2 position, float size)
    {
        GameObject heading = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer));
        heading.transform.SetParent(canvas.transform, false);
        RectTransform rect = heading.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(.5f, 1f);
        rect.pivot = new Vector2(.5f, 1f);
        rect.anchoredPosition = position;
        rect.sizeDelta = new Vector2(760f, 48f);
        TextMeshProUGUI text = heading.AddComponent<TextMeshProUGUI>();
        text.alignment = TextAlignmentOptions.Center;
        text.fontSize = size;
        text.fontStyle = FontStyles.Bold;
        text.color = Color.white;
        return text;
    }

    private void HideShrineHeading()
    {
        if (shrineTitle) shrineTitle.gameObject.SetActive(false);
        if (shrineSubtitle) shrineSubtitle.gameObject.SetActive(false);
    }
}
