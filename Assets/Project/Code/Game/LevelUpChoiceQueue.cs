using System;

public sealed class LevelUpChoiceQueue
{
    private readonly Action pause;
    private readonly Action showChoice;
    private readonly Action resume;

    public int PendingChoices { get; private set; }

    public LevelUpChoiceQueue(Action pause, Action showChoice, Action resume)
    {
        this.pause = pause;
        this.showChoice = showChoice;
        this.resume = resume;
    }

    public void Enqueue(int choiceCount)
    {
        if (choiceCount <= 0)
            return;

        bool shouldStart = PendingChoices == 0;
        PendingChoices += choiceCount;

        if (!shouldStart)
            return;

        pause();
        showChoice();
    }

    public void CompleteChoice()
    {
        if (PendingChoices == 0)
            return;

        PendingChoices--;
        if (PendingChoices > 0)
            showChoice();
        else
            resume();
    }
}
