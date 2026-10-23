using UnityEngine;

public class SoundAudition : MonoBehaviour
{
    private const float SecondsBetweenClips = 1.5f;
    private const float AloneEffectVolume = 0.5f;

    public AudioClip music;
    public SoundEffect[] events = { SoundEffect.XpPickup, SoundEffect.LevelUp };

    private AudioSource musicSource;
    private AudioSource effectSource;
    private AudioClip[] clips;
    private int eventIndex;
    private int clipIndex = -1;
    private float nextPlayAt;
    private bool autoplay = true;

    private void Start()
    {
        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.clip = music;
        musicSource.loop = true;
        musicSource.Play();
        effectSource = gameObject.AddComponent<AudioSource>();
        LoadEvent(0);
    }

    private void LoadEvent(int index)
    {
        eventIndex = (index + events.Length) % events.Length;
        clips = Resources.LoadAll<AudioClip>("Sounds/Approved/" + events[eventIndex]);
        System.Array.Sort(clips, (a, b) => string.CompareOrdinal(a.name, b.name));
        clipIndex = -1;
        nextPlayAt = Time.time + 0.5f;
    }

    private void Play(int index)
    {
        clipIndex = (index + clips.Length) % clips.Length;
        effectSource.PlayOneShot(clips[clipIndex], AloneEffectVolume);
        nextPlayAt = Time.time + SecondsBetweenClips;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space)) autoplay = !autoplay;
        if (Input.GetKeyDown(KeyCode.RightArrow)) Play(clipIndex + 1);
        if (Input.GetKeyDown(KeyCode.LeftArrow)) Play(clipIndex - 1);
        if (Input.GetKeyDown(KeyCode.Return)) Play(Mathf.Max(0, clipIndex));
        if (Input.GetKeyDown(KeyCode.Tab)) LoadEvent(eventIndex + 1);
        if (Input.GetKeyDown(KeyCode.M)) musicSource.mute = !musicSource.mute;
        if (autoplay && Time.time >= nextPlayAt) Play(clipIndex + 1);
    }

    private void OnGUI()
    {
        GUIStyle style = new GUIStyle(GUI.skin.label) { fontSize = 22, richText = true };
        GUILayout.BeginArea(new Rect(30, 20, Screen.width - 60, Screen.height - 40));
        GUILayout.Label($"<b>{events[eventIndex]}</b>   (Tab: next group · Space: autoplay {(autoplay ? "on" : "off")} · Left/Right: step · Enter: replay · M: music {(musicSource.mute ? "off" : "on")})", style);
        for (int i = 0; i < clips.Length; i++)
        {
            string line = $"#{i + 1}  {clips[i].name}";
            GUILayout.Label(i == clipIndex ? $"<color=#FFE66D>> {line}</color>" : $"   {line}", style);
        }
        GUILayout.EndArea();
    }
}
