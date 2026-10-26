using UnityEngine;

public sealed class VictoryLap
{
    private readonly float startedAt;
    private readonly float duration;

    public VictoryLap(float startedAt, float duration)
    {
        this.startedAt = Mathf.Max(0f, startedAt);
        this.duration = Mathf.Max(0f, duration);
    }

    public float Remaining(float elapsed) => Mathf.Max(0f, duration - (elapsed - startedAt));

    public bool IsComplete(float elapsed) => elapsed >= startedAt + duration;
}
