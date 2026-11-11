using NUnit.Framework;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class LevelUpFlowTests
{
    [Test]
    public void EveryLevelUpType_UsesTheSamePerkCardPositions()
    {
        CollectionAssert.AreEqual(
            new[] { new UnityEngine.Vector2(-220f, -18f), new UnityEngine.Vector2(0f, -18f), new UnityEngine.Vector2(220f, -18f) },
            new[] { LevelUpPresentation.CardPosition(0), LevelUpPresentation.CardPosition(1), LevelUpPresentation.CardPosition(2) });
    }

    [Test]
    public void SharedDescription_ClearsTheTopOfThePerkCards()
    {
        Assert.That(LevelUpPresentation.CardTop,
            Is.GreaterThan(LevelUpPresentation.SubtitleBottom + 20f));
    }

    [Test]
    public void EveryLevelUpType_DimsTheGameLikeTheOtherWindows()
    {
        GameObject instance = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(
            "Assets/Project/Prefabs/UI/Canvas LevelUp.prefab"));
        try
        {
            instance.GetComponent<LevelUp>().Build();
            Assert.That(instance.transform.Find("Panel").GetComponent<Image>().color, Is.EqualTo(UiPalette.Shade));
            Assert.That(instance.transform.Find("Level-up window/Header"), Is.Not.Null);
        }
        finally
        {
            Object.DestroyImmediate(instance);
        }
    }

    [TestCase(LevelUpScreen.Normal, "Level 12")]
    [TestCase(LevelUpScreen.Special, "Level 12 · special")]
    public void TitleSaysTheLevel(LevelUpScreen screen, string expected)
    {
        Assert.That(LevelUpPresentation.Title(12, null, screen), Is.EqualTo(expected));
    }

    [Test]
    public void SpecialLevelsHaveAGoldHeaderAndShrinesTheirSchoolsColour()
    {
        Assert.That(LevelUpPresentation.HeaderFill(null, LevelUpScreen.Normal), Is.EqualTo(UiPalette.Yellow));
        Assert.That(LevelUpPresentation.HeaderFill(null, LevelUpScreen.Special), Is.EqualTo(UiPalette.Special));
        Assert.That(LevelUpPresentation.HeaderFill(ShrineType.Bulk, LevelUpScreen.Normal),
            Is.EqualTo(UiPalette.School(ShrineSettings.School(ShrineType.Bulk))));
    }

    [Test]
    public void EligibleSpecials_UseTheSpecialScreenWithoutReroll()
    {
        IPerk[] offer = RollSpecial("Druid", PerkSchool.Control);

        Assert.That(offer, Is.Not.Empty);
        Assert.That(offer.All(perk => perk.isSpecial), Is.True);
        LevelUpScreen screen = LevelUpPresentation.ScreenFor(offer, false);
        Assert.That(screen, Is.EqualTo(LevelUpScreen.Special));
        Assert.That(LevelUpPresentation.CanReroll(screen, false, 1), Is.False);
    }

    [TestCase("Druid", PerkSchool.Control, typeof(ShockwavePerk))]
    [TestCase("Welder", PerkSchool.Bulk, typeof(BulkBurnPerk))]
    public void ExhaustedOnlySpecial_FallsBackToNormalScreenWithReroll(
        string heroName, PerkSchool heldSchool, System.Type specialType)
    {
        GameObject player = new GameObject(heroName);
        try
        {
            Stats stats = player.AddComponent<Stats>();
            stats.klass = heroName;
            var list = new PerkList(stats);
            IPerk taken = list.RollPerks(3, 5, new[] { heldSchool },
                new System.Random(1)).Single(perk => perk.GetType() == specialType);
            taken.callback(stats, taken);
            taken.DisableIfNeeded(stats);

            IPerk[] fallback = list.RollPerks(3, 10, new[] { heldSchool },
                new System.Random(2)).ToArray();

            Assert.That(fallback, Has.Length.EqualTo(3));
            Assert.That(fallback.All(perk => !perk.isSpecial), Is.True);
            LevelUpScreen screen = LevelUpPresentation.ScreenFor(fallback, false);
            Assert.That(screen, Is.EqualTo(LevelUpScreen.Normal));
            Assert.That(LevelUpPresentation.Title(10, null, screen), Is.EqualTo("Level 10"));
            Assert.That(LevelUpPresentation.HeaderFill(null, screen), Is.EqualTo(UiPalette.Yellow));
            Assert.That(LevelUpPresentation.CanReroll(screen, false, 1), Is.True);
        }
        finally
        {
            Object.DestroyImmediate(player);
        }
    }

    [Test]
    public void ShrineOffer_NeverUsesTheSpecialScreenOrReroll()
    {
        IPerk[] offer = RollSpecial("Druid", PerkSchool.Control);

        LevelUpScreen screen = LevelUpPresentation.ScreenFor(offer, true);

        Assert.That(screen, Is.EqualTo(LevelUpScreen.Normal));
        Assert.That(LevelUpPresentation.CanReroll(screen, true, 1), Is.False);
    }

    private static IPerk[] RollSpecial(string heroName, PerkSchool heldSchool)
    {
        GameObject player = new GameObject(heroName);
        try
        {
            Stats stats = player.AddComponent<Stats>();
            stats.klass = heroName;
            return new PerkList(stats).RollPerks(3, 5, new[] { heldSchool },
                new System.Random(1)).ToArray();
        }
        finally
        {
            Object.DestroyImmediate(player);
        }
    }

    [Test]
    public void ExtraChoice_DoesNotAdvanceTheRealLevelSequence()
    {
        var shown = new System.Collections.Generic.List<int>();
        LevelUpChoiceQueue queue = null;
        queue = new LevelUpChoiceQueue(() => { }, () => shown.Add(queue.CurrentLevel), () => { });

        queue.EnqueueLevels(5, 1);
        queue.EnqueueExtra();
        queue.CompleteChoice();
        queue.CompleteChoice();
        queue.Enqueue(1);

        CollectionAssert.AreEqual(new[] { 5, LevelUpChoiceQueue.ExtraChoiceLevel, 6 }, shown);
    }

    [Test]
    public void CalculateLevelUps_CarriesExperiencePastThreshold()
    {
        int level = 1;
        float xp = 2.5f;
        int maxXPInLevel = 2;

        int levelsGained = XP.CalculateLevelUps(ref level, ref xp, ref maxXPInLevel, 1);

        Assert.That(levelsGained, Is.EqualTo(1));
        Assert.That(level, Is.EqualTo(2));
        Assert.That(xp, Is.EqualTo(0.5f));
        Assert.That(maxXPInLevel, Is.EqualTo(3));
    }

    [Test]
    public void CalculateLevelUps_OneGainCanCrossThreeThresholds()
    {
        int level = 1;
        float xp = 9.5f;
        int maxXPInLevel = 2;

        int levelsGained = XP.CalculateLevelUps(ref level, ref xp, ref maxXPInLevel, 1);

        Assert.That(levelsGained, Is.EqualTo(3));
        Assert.That(level, Is.EqualTo(4));
        Assert.That(xp, Is.EqualTo(0.5f));
        Assert.That(maxXPInLevel, Is.EqualTo(5));
    }

    [Test]
    public void ChoiceQueue_ShowsEveryChoiceAndResumesAfterLastOne()
    {
        int pauses = 0;
        int shows = 0;
        int resumes = 0;
        LevelUpChoiceQueue queue = new LevelUpChoiceQueue(
            () => pauses++,
            () => shows++,
            () => resumes++);

        queue.Enqueue(3);

        Assert.That(pauses, Is.EqualTo(1));
        Assert.That(shows, Is.EqualTo(1));
        Assert.That(resumes, Is.Zero);

        queue.CompleteChoice();
        queue.CompleteChoice();

        Assert.That(shows, Is.EqualTo(3));
        Assert.That(resumes, Is.Zero);

        queue.CompleteChoice();

        Assert.That(resumes, Is.EqualTo(1));
        Assert.That(queue.PendingChoices, Is.Zero);
    }

    [Test]
    public void ChoiceQueue_AdditionalGainWhileOpenDoesNotAddAnotherPause()
    {
        int pauses = 0;
        int shows = 0;
        int resumes = 0;
        LevelUpChoiceQueue queue = new LevelUpChoiceQueue(
            () => pauses++,
            () => shows++,
            () => resumes++);

        queue.Enqueue(1);
        queue.Enqueue(1);

        Assert.That(pauses, Is.EqualTo(1));
        Assert.That(shows, Is.EqualTo(1));

        queue.CompleteChoice();
        queue.CompleteChoice();

        Assert.That(shows, Is.EqualTo(2));
        Assert.That(resumes, Is.EqualTo(1));
    }

    [Test]
    public void ChoiceQueue_TracksTheLevelBelongingToEachQueuedChoice()
    {
        var levelsShown = new System.Collections.Generic.List<int>();
        LevelUpChoiceQueue queue = null;
        queue = new LevelUpChoiceQueue(() => { }, () => levelsShown.Add(queue.CurrentLevel), () => { });

        queue.EnqueueLevels(4, 3);
        queue.CompleteChoice();
        queue.CompleteChoice();
        queue.CompleteChoice();

        CollectionAssert.AreEqual(new[] { 4, 5, 6 }, levelsShown);
    }
}
