using System.Linq;
using UnityEngine;

[DisallowMultipleComponent]
public class DruidPolymorphRuntime : MonoBehaviour
{
    private const string SheepSpriteResource = "Sheep/sheep";

    private Stats stats;
    private HeroCalibration values;
    private Sprite sheepSprite;
    private AudioSource audioSource;
    private float elapsed;

    public void Initialize(Stats playerStats)
    {
        stats = playerStats;
        values = Calibration.Current.Hero("Druid");
        sheepSprite = Resources.Load<Sprite>(SheepSpriteResource);
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;
    }

    private void Update()
    {
        if (stats == null || values == null)
            return;

        elapsed += Time.deltaTime;
        if (elapsed < values.polymorphInterval)
            return;

        elapsed -= values.polymorphInterval;
        TryPolymorphRandomMob();
    }

    public static float SheepDuration(HeroCalibration hero, int controlPerksHeld)
    {
        if (hero == null)
            return 0f;

        return Mathf.Min(hero.polymorphMaxDuration,
            hero.polymorphBaseDuration + Mathf.Max(0, controlPerksHeld) *
            hero.polymorphDurationPerControlPerk);
    }

    public static bool CanPolymorph(Mob mob)
    {
        return mob && !mob.isBoss && !mob.IsSheep;
    }

    private void TryPolymorphRandomMob()
    {
        Camera camera = Camera.main;
        Mob[] candidates = FindObjectsOfType<Mob>()
            .Where(mob => CanPolymorph(mob) && IsOnScreen(mob.transform.position, camera))
            .ToArray();
        if (candidates.Length == 0)
            return;

        Mob chosen = candidates[Random.Range(0, candidates.Length)];
        if (!chosen.Polymorph(SheepDuration(values, stats.controlPerksHeld), sheepSprite))
            return;

        RunTelemetryRecorder.Active?.RecordMobTurnedIntoSheep();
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
