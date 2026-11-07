using UnityEngine;

public enum BossVisualClip
{
    Move,
    Shot,
    SlamWindup,
    SlamImpact,
    Tantrum,
    Rush,
    Hiccups,
    Recovery,
    Death
}

[DisallowMultipleComponent]
[RequireComponent(typeof(MobVisualFeedback))]
public sealed class BossVisualAnimator : MonoBehaviour
{
    public Sprite[] moveFrames;
    public Sprite[] shotFrames;
    public Sprite[] slamWindupFrames;
    public Sprite[] slamImpactFrames;
    public Sprite[] tantrumFrames;
    public Sprite[] rushFrames;
    public Sprite[] hiccupFrames;
    public Sprite[] recoveryFrames;
    public Sprite[] deathFrames;
    [Min(.1f)] public float moveFramesPerSecond = 5f;
    [Min(.1f)] public float actionFramesPerSecond = 8f;
    [Min(.1f)] public float deathFramesPerSecond = 4f;

    private MobVisualFeedback feedback;
    private bool eventLocked;

    private void Awake()
    {
        feedback = GetComponent<MobVisualFeedback>();
        feedback.walkFrames = moveFrames;
        feedback.walkFramesPerSecond = moveFramesPerSecond;
        feedback.SetDeathAnimation(deathFrames, deathFramesPerSecond);
    }

    public void PlayShot()
    {
        if (!eventLocked)
            Play(BossVisualClip.Shot, false);
    }

    public void StartEvent(BossEventType type)
    {
        eventLocked = true;
        Play(EventClip(type, false), true);
    }

    public void BeginEvent(BossEventType type)
    {
        Play(EventClip(type, true), type != BossEventType.BigOne);
    }

    public void BeginRecovery()
    {
        Play(BossVisualClip.Recovery, true);
    }

    public void FinishEvent()
    {
        eventLocked = false;
        feedback.ClearFrames();
    }

    public void StartLastGaspWarning()
    {
        eventLocked = true;
        Play(BossVisualClip.Rush, true);
    }

    public void BeginLastGasp()
    {
        eventLocked = true;
        Play(BossVisualClip.Rush, true);
    }

    public static BossVisualClip EventClip(BossEventType type, bool action)
    {
        switch (type)
        {
            case BossEventType.BigOne:
                return action ? BossVisualClip.SlamImpact : BossVisualClip.SlamWindup;
            case BossEventType.Tantrum:
                return BossVisualClip.Tantrum;
            case BossEventType.Rush:
                return BossVisualClip.Rush;
            case BossEventType.Hiccups:
                return BossVisualClip.Hiccups;
            default:
                return BossVisualClip.Move;
        }
    }

    private void Play(BossVisualClip clip, bool loop)
    {
        Sprite[] frames = Frames(clip);
        feedback.PlayFrames(frames, actionFramesPerSecond, loop);
    }

    private Sprite[] Frames(BossVisualClip clip)
    {
        switch (clip)
        {
            case BossVisualClip.Shot: return shotFrames;
            case BossVisualClip.SlamWindup: return slamWindupFrames;
            case BossVisualClip.SlamImpact: return slamImpactFrames;
            case BossVisualClip.Tantrum: return tantrumFrames;
            case BossVisualClip.Rush: return rushFrames;
            case BossVisualClip.Hiccups: return hiccupFrames;
            case BossVisualClip.Recovery: return recoveryFrames;
            case BossVisualClip.Death: return deathFrames;
            default: return moveFrames;
        }
    }
}
