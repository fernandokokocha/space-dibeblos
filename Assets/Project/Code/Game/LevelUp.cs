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
    private void ShowChoice()
    {
        Assert.IsTrue(gameManager.paused, "LevelUp.ShowChoice: Expected game to be paused but it is not.");

        SoundEffectPlayer.PlayOneShot(GetComponent<AudioSource>(), SoundEffect.LevelUp);
        PreparePerks();
        canvas.enabled = true;
    }
    public void PreparePerks(bool isReroll = false)
    {
        IPerk[] perksRolled = perkList.RollPerks(3, stats.luck, choiceQueue.CurrentLevel,
            committedSchools, null).ToArray();
        if (isReroll)
            RunTelemetryRecorder.Active?.RecordReroll(perksRolled);
        else
            RunTelemetryRecorder.Active?.BeginLevelUp(perksRolled);
        for (int i = 0; i < choices.Length; i++)
        {
            bool hasOffer = i < perksRolled.Length;
            choices[i].gameObject.SetActive(hasOffer);
            if (hasOffer)
                choices[i].Decorate(perksRolled[i], stats, Clean,
                    committedSchools.Contains(perksRolled[i].school));
        }

        rerollButton.transform.GetChild(0).GetComponent<TMP_Text>().text = $"Reroll ({stats.rerollsLeft}) left";
        rerollButton.gameObject.SetActive(stats.rerollsLeft > 0);
    }
    public void Clean(IPerk pickedPerk)
    {
        if (pickedPerk.school == PerkSchool.Control)
            stats.controlPerksHeld++;
        if (!committedSchools.Contains(pickedPerk.school) && committedSchools.Count < 3)
            committedSchools.Add(pickedPerk.school);
        RunTelemetryRecorder.Active?.RecordPerkPicked(pickedPerk, choiceQueue.CurrentLevel);
        pickedPerk.DisableIfNeeded(stats);
        canvas.enabled = false;
        choiceQueue.CompleteChoice();
    }
    public void Reroll()
    {
        stats.rerollsLeft--;
        PreparePerks(true);
    }
}
