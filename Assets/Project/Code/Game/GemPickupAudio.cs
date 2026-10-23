using UnityEngine;

public class GemPickupAudio : MonoBehaviour
{
    private static readonly int[] StreakSemitones = { 0, 2, 4, 5, 7 };
    private const float StreakWindowSeconds = 0.5f;
    private const int Voices = 8;

    private readonly PickupStreak streak = new PickupStreak(StreakSemitones, StreakWindowSeconds);
    private AudioSource[] voices;
    private int nextVoice;

    private void Awake()
    {
        voices = new AudioSource[Voices];
        for (int i = 0; i < Voices; i++)
        {
            voices[i] = gameObject.AddComponent<AudioSource>();
            voices[i].playOnAwake = false;
        }
    }

    public void Play()
    {
        AudioSource voice = voices[nextVoice];
        nextVoice = (nextVoice + 1) % Voices;
        voice.Stop();
        SoundEffectPlayer.PlayOneShot(voice, SoundEffect.XpPickup, PickupStreak.Pitch(streak.Next(Time.time)));
    }
}
