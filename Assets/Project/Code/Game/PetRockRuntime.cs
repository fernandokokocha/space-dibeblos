using System.Collections.Generic;
using UnityEngine;

public sealed class PetRockHitCooldown
{
    private readonly float duration;
    private readonly Dictionary<int, float> nextHitAt = new Dictionary<int, float>();

    public PetRockHitCooldown(float duration)
    {
        this.duration = Mathf.Max(0f, duration);
    }

    public bool TryUse(Transform mob, float now)
    {
        if (!mob) return false;
        int id = mob.GetInstanceID();
        if (nextHitAt.TryGetValue(id, out float next) && now < next)
            return false;
        nextHitAt[id] = now + duration;
        return true;
    }
}

[DisallowMultipleComponent]
public sealed class PetRockRuntime : MonoBehaviour
{
    private const string SpriteResource = "PassiveItems/pet-rock";

    private Stats stats;
    private MessageManager messageManager;
    private Transform[] rocks;
    private PetRockHitCooldown hitCooldown;
    private AudioSource audioSource;

    public void Initialize(Stats playerStats, MessageManager messages)
    {
        stats = playerStats;
        messageManager = messages;
        hitCooldown = new PetRockHitCooldown(Calibration.Current.passives.petRockHitCooldown);
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;
        CreateRocks(Mathf.Max(1, stats.petRockCount));
        UpdateOrbit(Time.time);
    }

    private void Update()
    {
        if (!stats || rocks == null) return;
        UpdateOrbit(Time.time);
        HitOverlaps(Time.time);
    }

    private void CreateRocks(int count)
    {
        Sprite sprite = Resources.Load<Sprite>(SpriteResource);
        rocks = new Transform[count];
        for (int i = 0; i < count; i++)
        {
            GameObject rock = new GameObject(count == 1 ? Loadout.PetRock : $"{Loadout.PetRock} {i + 1}");
            rock.transform.SetParent(transform, false);
            SpriteRenderer renderer = rock.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            DrawOrder.Put(renderer, DrawOrder.Projectiles);
            if (sprite)
            {
                float width = Mathf.Max(.01f, sprite.bounds.size.x);
                rock.transform.localScale = Vector3.one *
                    (Calibration.Current.passives.petRockVisualDiameter / width);
            }
            rocks[i] = rock.transform;
        }
    }

    private void UpdateOrbit(float now)
    {
        float duration = Mathf.Max(.01f, Calibration.Current.passives.petRockLapDuration);
        float baseAngle = now / duration * Mathf.PI * 2f;
        float radius = OrbitRadius(stats);
        for (int i = 0; i < rocks.Length; i++)
        {
            float angle = baseAngle + Mathf.PI * 2f * i / rocks.Length;
            rocks[i].localPosition = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f) * radius;
            rocks[i].localRotation = Quaternion.Euler(0f, 0f, angle * Mathf.Rad2Deg + 90f);
        }
    }

    public static float OrbitRadius(Stats stats) =>
        Calibration.Current.passives.petRockOrbitRadius *
        ControlEffects.AreaMultiplier(AreaEffect.PetRockOrbit, stats ? stats.area : 0f);

    private void HitOverlaps(float now)
    {
        var seenThisFrame = new HashSet<Mob>();
        foreach (Transform rock in rocks)
        {
            Collider2D[] colliders = Physics2D.OverlapCircleAll(
                rock.position, Calibration.Current.passives.petRockHitRadius);
            foreach (Collider2D collider in colliders)
            {
                if (!collider.CompareTag("MobsToPlayer")) continue;
                Mob mob = collider.GetComponentInParent<Mob>();
                if (!mob || !seenThisFrame.Add(mob) ||
                    !hitCooldown.TryUse(mob.transform, now)) continue;
                if (Hit(stats, mob, transform, messageManager))
                    SoundEffectPlayer.PlayOneShot(audioSource, SoundEffect.PetRockBonk,
                        Random.Range(Calibration.Current.passives.petRockBonkPitchMin,
                            Calibration.Current.passives.petRockBonkPitchMax),
                        Calibration.Current.passives.petRockBonkVolume);
            }
        }
    }

    public static bool Hit(Stats stats, Mob mob, Transform player,
        MessageManager messageManager, bool? naturalCrit = null)
    {
        if (!stats || !mob || !player || PoliticianSwitchRuntime.Protects(mob)) return false;
        Health mobHealth = mob.myHealth ? mob.myHealth : mob.GetComponentInChildren<Health>();
        if (!mobHealth || mobHealth.currentHP <= 0f) return false;

        bool rolledCrit = naturalCrit ?? (Random.value < stats.critChance);
        float baseDamage = stats.damage * Calibration.Current.passives.petRockDamageMultiplier;
        CritResult crit = CritResolver.Resolve(mob.transform, rolledCrit, baseDamage,
            stats.critMultiplier);
        float hpBeforeHit = mobHealth.currentHP;
        mobHealth.DealDamage(-Mathf.Min(crit.damage, hpBeforeHit), null, Loadout.PetRock);
        float damageDealt = hpBeforeHit - mobHealth.currentHP;

        CritResolver.RecordForcedCritBonus(crit, hpBeforeHit, mob);
        PrecisionEffects.AfterHit(stats, mob.transform, crit.isCrit,
            mobHealth.currentHP <= 0f, crit.damage);
        if (mobHealth.currentHP > 0f)
            ControlEffects.TryFreeze(stats, mob);

        Health playerHealth = player.childCount > 0 ? player.GetChild(0).GetComponent<Health>() : null;
        if (playerHealth)
            playerHealth.Heal(damageDealt * stats.lifesteal, Loadout.VampireFangs);
        if (crit.isCrit && messageManager)
            messageManager.SpawnCritMessage(mob.transform.position);

        DogFetch.ApplyKnockback(mob.transform, player.position,
            Calibration.Current.passives.petRockKnockback);
        BigShot.ApplyKnockback(stats, mob.transform, player.position, false);
        return true;
    }
}
