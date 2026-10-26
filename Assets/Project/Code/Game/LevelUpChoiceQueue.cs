using System;
using System.Collections.Generic;

public sealed class LevelUpChoiceQueue
{
    private readonly Action pause;
    private readonly Action showChoice;
    private readonly Action resume;

    public int PendingChoices { get; private set; }
    public int CurrentLevel { get; private set; }
    private readonly Queue<int> levels = new Queue<int>();

    public LevelUpChoiceQueue(Action pause, Action showChoice, Action resume)
    {
        this.pause = pause;
        this.showChoice = showChoice;
        this.resume = resume;
    }

    public void Enqueue(int choiceCount)
    {
        EnqueueLevels(CurrentLevel + 1, choiceCount);
    }

    public void EnqueueLevels(int firstLevel, int choiceCount)
    {
        if (choiceCount <= 0)
            return;

        bool shouldStart = PendingChoices == 0;
        for (int i = 0; i < choiceCount; i++) levels.Enqueue(firstLevel + i);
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
