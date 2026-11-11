using System.Collections.Generic;
using UnityEngine;

public enum SoundEffect
{
    XpPickup,
    UpgradePickup,
    PlayerHurt,
    Dodge,
    LevelUp,
    MenuClick,
    NormalAttack,
    DibeblosAttack,
    DruidAttack,
    BossAttack,
    BlobDeath,
    RogueDeath,
    SwarmerDeath,
    LeakwalkerDeath,
    BruteDeath,
    ChargerDeath,
    PlasmaGrenadeBlast,
    Dash,
    ShieldBreak,
    Shockwave,
    SheepBaa,
    BossBigOne,
    BossTantrum,
    BossTantrumLoop,
    BossRush,
    BossLastGasp,
    BossSlamImpact,
    Hiccup,
    PetRockBonk,
    ShrineLevelUp,
    ShrineAppears,
    ChestPickup,
    HeroUnlock,
    PlayerDeath,
    BazookaShot,
    ShrineBomb
}

public static class SoundEffectPlayer
{
    private const string ApprovedSoundsRoot = "Sounds/Approved/";
    private const float BaseEffectVolume = 0.5f;

    private static readonly Dictionary<SoundEffect, AudioClip[]> ClipsByEffect = new Dictionary<SoundEffect, AudioClip[]>();
    private static readonly Dictionary<SoundEffect, int> LastIndexByEffect = new Dictionary<SoundEffect, int>();

    public static float PlayOneShot(AudioSource source, SoundEffect effect, float pitch = 1f)
    {
        if (!source)
            return 0.0f;

        return Play(source, effect, pitch, 1f);
    }

    public static float PlayOneShot(AudioSource source, SoundEffect effect, float pitch,
        float volumeMultiplier)
    {
        if (!source)
            return 0.0f;

        return Play(source, effect, pitch, volumeMultiplier);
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

    public static float Duration(SoundEffect effect)
    {
        AudioClip[] clips = GetApprovedClips(effect);
        float duration = 0f;
        foreach (AudioClip clip in clips)
            duration = Mathf.Max(duration, clip.length);
        return duration;
    }

    private static float Play(AudioSource source, SoundEffect effect, float pitch,
        float volumeMultiplier)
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

        source.volume = 1.0f;
        source.pitch = pitch;
        source.PlayOneShot(clips[clipIndex], BaseEffectVolume * Mathf.Clamp01(volumeMultiplier));
        return clips[clipIndex].length;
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
