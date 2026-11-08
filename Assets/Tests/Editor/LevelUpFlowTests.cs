using NUnit.Framework;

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
    public void EveryLevelUpType_UsesATranslucentBackdrop()
    {
        Assert.That(LevelUpPresentation.NormalBackground.a, Is.InRange(.5f, .99f));
        Assert.That(LevelUpPresentation.SpecialBackground.a, Is.EqualTo(
            LevelUpPresentation.NormalBackground.a).Within(.001f));
    }

    [TestCase(40, false, ExpectedResult = LevelUpScreen.Special)]
    [TestCase(39, false, ExpectedResult = LevelUpScreen.Normal)]
    [TestCase(41, false, ExpectedResult = LevelUpScreen.Normal)]
    [TestCase(LevelUpChoiceQueue.ExtraChoiceLevel, true, ExpectedResult = LevelUpScreen.Normal)]
    public LevelUpScreen SpecialLevel_UsesItsOwnScreen_AndEveryOtherChoiceUsesNormal(
        int level, bool isShrine)
    {
        return LevelUpPresentation.ScreenFor(level, 10, isShrine);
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
