using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngineInternal;

public class Run
{
    public DateTime ended;
    public string klass;
    public int level;
    public int secondsSurvived;
    public int upgradesGathered;
    public bool success;

    public Run(DateTime ended, string klass, int level, int secondsSurvived, int upgradesGathered, bool success)
    {
        this.ended = ended;
        this.klass = klass;
        this.level = level;
        this.secondsSurvived = secondsSurvived;
        this.upgradesGathered = upgradesGathered;
        this.success = success;
    }

    public string PlayTime()
    {
        TimeSpan ts = TimeSpan.FromSeconds(secondsSurvived);
        return $"{ts.Minutes}:{ts.Seconds:00}";
    }
}

[CreateAssetMenu(menuName = "Dibeblos/Game History")]
public class GameHistory : ScriptableObject
{
    public List<Run> runs = new List<Run>();
}
