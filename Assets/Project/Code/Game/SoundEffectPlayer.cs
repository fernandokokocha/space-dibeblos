using System.Collections.Generic;
using UnityEngine;

public enum SoundEffect
{
    XpPickup,
    UpgradePickup,
    EnemyDeath,
    PlayerHurt,
    Dodge,
    LevelUp,
    MenuClick,
    NormalAttack,
    DibeblosAttack,
    DruidAttack,
    BossAttack
}

public static class SoundEffectPlayer
{
    private const string ApprovedSoundsRoot = "Sounds/Approved/";
    private const float EffectVolume = 0.75f;
    private const float MinimumPitch = 0.96f;
    private const float MaximumPitch = 1.04f;

    private static readonly Dictionary<SoundEffect, AudioClip[]> ClipsByEffect = new Dictionary<SoundEffect, AudioClip[]>();
    private static readonly Dictionary<SoundEffect, int> LastIndexByEffect = new Dictionary<SoundEffect, int>();

    public static float PlayOneShot(AudioSource source, SoundEffect effect)
    {
        if (!source)
            return 0.0f;

        return Play(source, effect);
    }

    public static int ChooseIndex(int clipCount, int lastIndex, int randomIndex)
    {
        if (clipCount <= 1)
            return 0;

        if (lastIndex < 0 || lastIndex >= clipCount)
            return Mathf.Clamp(randomIndex, 0, clipCount - 1);

        int chosenIndex = Mathf.Clamp(randomIndex, 0, clipCount - 2);
        return chosenIndex >= lastIndex ? chosenIndex + 1 : chosenIndex;
    }

    private static float Play(AudioSource source, SoundEffect effect)
    {
        AudioClip[] clips = GetApprovedClips(effect);
        if (clips.Length == 0)
        {
            Debug.LogWarning("No approved clips found for " + effect + ".", source);
            return 0.0f;
        }

        int lastIndex = LastIndexByEffect.TryGetValue(effect, out int previousIndex) ? previousIndex : -1;
        int randomIndex = Random.Range(0, lastIndex < 0 ? clips.Length : Mathf.Max(1, clips.Length - 1));
        int clipIndex = ChooseIndex(clips.Length, lastIndex, randomIndex);
        LastIndexByEffect[effect] = clipIndex;

        source.volume = EffectVolume;
        source.pitch = Random.Range(MinimumPitch, MaximumPitch);
        source.PlayOneShot(clips[clipIndex]);
        return clips[clipIndex].length / Mathf.Abs(source.pitch);
    }

    private static AudioClip[] GetApprovedClips(SoundEffect effect)
    {
        if (!ClipsByEffect.TryGetValue(effect, out AudioClip[] clips))
        {
            clips = Resources.LoadAll<AudioClip>(ApprovedSoundsRoot + effect);
            ClipsByEffect.Add(effect, clips);
        }

        return clips;
    }
}
