using UnityEngine;

public class PickupStreak
{
    private readonly int[] steps;
    private readonly float window;
    private int stepIndex = -1;
    private float lastPickupTime = float.NegativeInfinity;

    public PickupStreak(int[] steps, float window)
    {
        this.steps = steps;
        this.window = window;
    }

    public int Next(float time)
    {
        bool continues = time - lastPickupTime <= window;
        stepIndex = continues ? Mathf.Min(stepIndex + 1, steps.Length - 1) : 0;
        lastPickupTime = time;
        return steps[stepIndex];
    }

    public static float Pitch(int semitones)
    {
        return Mathf.Pow(2f, semitones / 12f);
    }
}
