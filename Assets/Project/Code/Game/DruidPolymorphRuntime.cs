using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[DisallowMultipleComponent]
public class DruidPolymorphRuntime : MonoBehaviour
{
    private const string SheepSpriteResource = "Sheep/sheep";

    private HeroCalibration values;
    private Sprite sheepSprite;
    private float elapsed;
    private float interval;

    public void Initialize(int level = 1)
    {
        values = Calibration.Current.Hero("Druid");
        interval = HeroLevels.PerkValue("Druid", level);
        sheepSprite = Resources.Load<Sprite>(SheepSpriteResource);
    }

    private void Update()
    {
        if (values == null)
            return;

        elapsed += Time.deltaTime;
        if (elapsed < interval)
            return;

        elapsed -= interval;
        TryPolymorphRandomMob();
    }

    public static float SheepDuration(HeroCalibration hero)
    {
        return hero == null ? 0f : Mathf.Max(0f, hero.polymorphDuration);
    }

    public static bool CanPolymorph(Mob mob)
    {
        return mob && mob.enabled && !mob.isBoss && !mob.IsSheep;
    }

    public static Mob[] MobsInBurst(Vector2 center, float radius, IEnumerable<Mob> mobs)
    {
        float squaredRadius = Mathf.Max(0f, radius) * Mathf.Max(0f, radius);
        return mobs == null ? new Mob[0] : mobs
            .Where(mob => CanPolymorph(mob) &&
                ((Vector2)mob.transform.position - center).sqrMagnitude <= squaredRadius)
            .ToArray();
    }

    private void TryPolymorphRandomMob()
    {
        Camera camera = Camera.main;
        Mob[] candidates = FindObjectsOfType<Mob>()
            .Where(mob => CanPolymorph(mob) && IsOnScreen(mob.transform.position, camera))
            .ToArray();
        if (candidates.Length == 0)
            return;

        Vector2 center = candidates[Random.Range(0, candidates.Length)].transform.position;
        Mob[] burst = MobsInBurst(center, values.polymorphRadius, FindObjectsOfType<Mob>());
        int transformed = 0;
        foreach (Mob mob in burst)
        {
            if (!mob.Polymorph(SheepDuration(values), sheepSprite))
                continue;
            transformed++;
            RunTelemetryRecorder.Active?.RecordMobTurnedIntoSheep();
        }
        if (transformed == 0)
            return;

        DruidPolymorphBurstVisual.Show(center, values.polymorphRadius,
            values.polymorphVisualDuration);
        StartCoroutine(SheepBurstAudio.PlayChorus(center, transformed));
    }

    private static bool IsOnScreen(Vector3 worldPosition, Camera camera)
    {
        if (!camera)
            return false;

        Vector3 viewport = camera.WorldToViewportPoint(worldPosition);
        return viewport.z > 0f && viewport.x >= 0f && viewport.x <= 1f &&
            viewport.y >= 0f && viewport.y <= 1f;
    }
}

public static class SheepBurstAudio
{
    public const float PeakVolume = .5f;
    public const float VoiceStagger = .08f;
    public const float MinimumPitch = .88f;
    public const float MaximumPitch = 1.18f;
    public const int MaximumVoices = 8;
    public const int RoboticHerdSize = 5;
    public const int EchoRepeats = 4;
    public const float EchoDelay = .13f;
    public const float EchoDecay = .4f;
    public const float RingModulationFrequency = 140f;

    private const string BaaResource = "Sounds/Approved/SheepBaa/space_baa";
    private static AudioClip roboticEcho;

    public static int VoiceCount(int sheepCount) =>
        Mathf.Clamp(sheepCount, 0, MaximumVoices);

    public static float VoiceVolume(int voiceCount) =>
        voiceCount > 0 ? PeakVolume / voiceCount : 0f;

    public static float PitchForRoll(float roll) =>
        Mathf.Lerp(MinimumPitch, MaximumPitch, Mathf.Clamp01(roll));

    public static float DelayForVoice(int voiceIndex) =>
        Mathf.Max(0, voiceIndex) * VoiceStagger;

    public static IEnumerator PlayChorus(Vector2 position, int sheepCount)
    {
        int voices = VoiceCount(sheepCount);
        if (voices == 0)
            yield break;

        AudioClip normal = Resources.Load<AudioClip>(BaaResource);
        if (!normal)
            yield break;
        AudioClip clip = sheepCount >= RoboticHerdSize ? RoboticClip(normal) : normal;
        float volume = VoiceVolume(voices);

        for (int i = 0; i < voices; i++)
        {
            GameObject voice = new GameObject("Sheep Baa Voice");
            voice.transform.position = position;
            AudioSource source = voice.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0f;
            source.pitch = PitchForRoll(Random.value);
            source.PlayOneShot(clip, volume);
            Object.Destroy(voice, clip.length / MinimumPitch + .1f);
            if (i + 1 < voices)
                yield return new WaitForSeconds(VoiceStagger);
        }
    }

    public static float[] BuildRoboticEcho(float[] dry, int sampleRate)
    {
        if (dry == null || dry.Length == 0 || sampleRate <= 0)
            return new float[0];

        int delaySamples = Mathf.Max(1, Mathf.RoundToInt(EchoDelay * sampleRate));
        float[] result = new float[dry.Length + delaySamples * EchoRepeats];
        System.Array.Copy(dry, result, dry.Length);
        for (int repeat = 1; repeat <= EchoRepeats; repeat++)
        {
            int offset = repeat * delaySamples;
            float repeatGain = Mathf.Pow(EchoDecay, repeat);
            for (int i = 0; i < dry.Length; i++)
            {
                float ring = .82f + .18f * Mathf.Sin(2f * Mathf.PI *
                    RingModulationFrequency * i / sampleRate);
                result[offset + i] += dry[i] * repeatGain * ring;
            }
        }

        float dryPeak = dry.Max(value => Mathf.Abs(value));
        float resultPeak = result.Max(value => Mathf.Abs(value));
        if (dryPeak > 0f && resultPeak > dryPeak)
        {
            float normalization = dryPeak / resultPeak;
            for (int i = 0; i < result.Length; i++)
                result[i] *= normalization;
        }
        return result;
    }

    private static AudioClip RoboticClip(AudioClip normal)
    {
        if (roboticEcho)
            return roboticEcho;

        if (normal.loadState == AudioDataLoadState.Unloaded)
            normal.LoadAudioData();
        float[] dry = new float[normal.samples * normal.channels];
        if (!normal.GetData(dry, 0))
            return normal;
        float[] processed = BuildRoboticEcho(dry, normal.frequency);
        roboticEcho = AudioClip.Create("space_baa_robotic_echo",
            processed.Length / normal.channels, normal.channels, normal.frequency, false);
        roboticEcho.SetData(processed, 0);
        return roboticEcho;
    }
}

public sealed class DruidPolymorphBurstVisual : MonoBehaviour
{
    private const int PuffCount = 10;

    public static void Show(Vector2 center, float radius, float duration)
    {
        if (!Application.isPlaying)
            return;

        GameObject visual = new GameObject("Polymorph Wool Puff");
        visual.transform.position = center;
        DruidPolymorphBurstVisual burst = visual.AddComponent<DruidPolymorphBurstVisual>();
        burst.StartCoroutine(burst.Animate(Mathf.Max(0f, radius), Mathf.Max(.05f, duration)));
    }

    private IEnumerator Animate(float radius, float duration)
    {
        SpriteRenderer haze = CreatePuff("Wool haze", transform, Vector2.zero,
            new Color(1f, .88f, .66f, .28f), -1);
        var puffs = new SpriteRenderer[PuffCount];
        var directions = new Vector2[PuffCount];
        for (int i = 0; i < PuffCount; i++)
        {
            float angle = i * Mathf.PI * 2f / PuffCount;
            directions[i] = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
            Color color = i % 2 == 0
                ? new Color(1f, .95f, .78f, .92f)
                : new Color(.78f, .55f, 1f, .82f);
            puffs[i] = CreatePuff("Wool puff", transform, Vector2.zero, color, 1);
        }

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsed / duration);
            float eased = Mathf.SmoothStep(0f, 1f, progress);
            haze.transform.localScale = Vector3.one * radius * 2f * Mathf.Lerp(.55f, 1f, eased);
            SetAlpha(haze, .28f * (1f - progress));
            for (int i = 0; i < puffs.Length; i++)
            {
                puffs[i].transform.localPosition = directions[i] * radius *
                    Mathf.Lerp(.38f, 1f, eased);
                puffs[i].transform.localScale = Vector3.one * radius *
                    Mathf.Lerp(.34f, .18f, progress);
                SetAlpha(puffs[i], (i % 2 == 0 ? .92f : .82f) * (1f - progress));
            }
            yield return null;
        }

        Destroy(gameObject);
    }

    private static SpriteRenderer CreatePuff(string name, Transform parent, Vector2 position,
        Color color, int sortingOrder)
    {
        GameObject puff = new GameObject(name);
        puff.transform.SetParent(parent, false);
        puff.transform.localPosition = position;
        SpriteRenderer renderer = puff.AddComponent<SpriteRenderer>();
        renderer.sprite = ShrineArt.CircleSprite;
        renderer.color = color;
        renderer.sortingLayerName = "Bullet";
        renderer.sortingOrder = 18 + sortingOrder;
        return renderer;
    }

    private static void SetAlpha(SpriteRenderer renderer, float alpha)
    {
        Color color = renderer.color;
        color.a = alpha;
        renderer.color = color;
    }
}
