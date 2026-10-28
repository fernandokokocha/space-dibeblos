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
    private AudioSource audioSource;
    private float elapsed;

    public void Initialize()
    {
        values = Calibration.Current.Hero("Druid");
        sheepSprite = Resources.Load<Sprite>(SheepSpriteResource);
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;
    }

    private void Update()
    {
        if (values == null)
            return;

        elapsed += Time.deltaTime;
        if (elapsed < values.polymorphInterval)
            return;

        elapsed -= values.polymorphInterval;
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
        SoundEffectPlayer.PlayOneShot(audioSource, SoundEffect.SheepBaa,
            Random.Range(0.92f, 1.09f));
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
