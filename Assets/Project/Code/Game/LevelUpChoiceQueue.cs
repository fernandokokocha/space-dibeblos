using System;
using System.Collections.Generic;

public sealed class LevelUpChoiceQueue
{
    public const int ExtraChoiceLevel = -1;
    private readonly Action pause;
    private readonly Action showChoice;
    private readonly Action resume;

    public int PendingChoices { get; private set; }
    public int CurrentLevel { get; private set; }
    private readonly Queue<int> levels = new Queue<int>();
    private int lastRealLevel;

    public LevelUpChoiceQueue(Action pause, Action showChoice, Action resume)
    {
        this.pause = pause;
        this.showChoice = showChoice;
        this.resume = resume;
    }

    public void Enqueue(int choiceCount)
    {
        EnqueueLevels(lastRealLevel + 1, choiceCount);
    }

    public void EnqueueExtra() => EnqueueLevels(ExtraChoiceLevel, 1);

    public void EnqueueLevels(int firstLevel, int choiceCount)
    {
        if (choiceCount <= 0)
            return;

        bool shouldStart = PendingChoices == 0;
        for (int i = 0; i < choiceCount; i++)
        {
            int level = firstLevel == ExtraChoiceLevel ? ExtraChoiceLevel : firstLevel + i;
            levels.Enqueue(level);
            if (level != ExtraChoiceLevel) lastRealLevel = Math.Max(lastRealLevel, level);
        }
        PendingChoices += choiceCount;

        if (!shouldStart)
            return;

        pause();
        CurrentLevel = levels.Peek();
        showChoice();
    }

    public void CompleteChoice()
    {
        if (PendingChoices == 0)
            return;

        PendingChoices--;
        if (levels.Count > 0) levels.Dequeue();
        if (PendingChoices > 0)
        {
            CurrentLevel = levels.Peek();
            showChoice();
        }
        else
            resume();
    }
}

public sealed class SchoolCommitments
{
    private readonly List<PerkSchool> schools = new List<PerkSchool>();

    public IReadOnlyList<PerkSchool> Schools => schools;
    public event Action Changed;
    public bool Contains(PerkSchool school) => schools.Contains(school);

    public SchoolCommitments(PerkSchool homeSchool)
    {
        schools.Add(homeSchool);
    }

    public bool RecordPick(PerkSchool school, bool isShrine)
    {
        if (isShrine || schools.Contains(school) || schools.Count >= 3)
            return false;
        schools.Add(school);
        Changed?.Invoke();
        return true;
    }
}
