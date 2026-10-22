using NUnit.Framework;

public class RunDirectorTests
{
    [Test]
    public void PhaseAt_UsesAuthoredTimeWindows()
    {
        RunDirector.Phase[] phases =
        {
            new RunDirector.Phase { startTime = 0f, endTime = 120f },
            new RunDirector.Phase { startTime = 120f, endTime = 240f },
            new RunDirector.Phase { startTime = 240f, endTime = 600f }
        };

        Assert.That(RunDirector.PhaseAt(phases, 0f), Is.EqualTo(0));
        Assert.That(RunDirector.PhaseAt(phases, 119.99f), Is.EqualTo(0));
        Assert.That(RunDirector.PhaseAt(phases, 120f), Is.EqualTo(1));
        Assert.That(RunDirector.PhaseAt(phases, 599f), Is.EqualTo(2));
        Assert.That(RunDirector.PhaseAt(phases, 600f), Is.EqualTo(-1));
    }

    [Test]
    public void WeightedPick_UsesTheWholeAuthoredWeightTable()
    {
        int[] weights = { 2, 3, 5 };

        Assert.That(RunDirector.WeightedIndex(weights, 0), Is.EqualTo(0));
        Assert.That(RunDirector.WeightedIndex(weights, 1), Is.EqualTo(0));
        Assert.That(RunDirector.WeightedIndex(weights, 2), Is.EqualTo(1));
        Assert.That(RunDirector.WeightedIndex(weights, 4), Is.EqualTo(1));
        Assert.That(RunDirector.WeightedIndex(weights, 5), Is.EqualTo(2));
        Assert.That(RunDirector.WeightedIndex(weights, 9), Is.EqualTo(2));
    }

    [Test]
    public void SpawnCount_FillsVacanciesWithoutBreakingGroupOrPopulationTarget()
    {
        Assert.That(RunDirector.SpawnCount(10, 14, 5), Is.EqualTo(4));
        Assert.That(RunDirector.SpawnCount(4, 14, 5), Is.EqualTo(5));
        Assert.That(RunDirector.SpawnCount(14, 14, 5), Is.Zero);
    }

    [Test]
    public void PlanText_ListsEveryTwoMinutePhaseAndMarksTheCurrentOne()
    {
        RunDirector.Phase[] phases =
        {
            new RunDirector.Phase { title = "Dock Rats", startTime = 0f, endTime = 120f, populationTarget = 14 },
            new RunDirector.Phase { title = "Mite Shower", startTime = 120f, endTime = 240f, populationTarget = 24 }
        };
        RunDirector.ScheduledEvent[] events =
        {
            new RunDirector.ScheduledEvent { label = "Meteor Ram", time = 120f },
            new RunDirector.ScheduledEvent { label = "THE BOSS", time = 600f, isBoss = true }
        };

        string plan = RunDirector.BuildPlanText(phases, events, 130f);

        StringAssert.Contains("NOW 02:10", plan);
        StringAssert.Contains("00:00-02:00  Dock Rats  [14]", plan);
        StringAssert.Contains("<color=#FFE66D>02:00-04:00  Mite Shower  [24]</color>", plan);
        StringAssert.Contains("ELITES 02:00 Meteor Ram", plan);
        StringAssert.Contains("10:00 THE BOSS", plan);
    }
}
