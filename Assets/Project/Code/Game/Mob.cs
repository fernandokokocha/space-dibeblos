using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class MobPushSlide
{
    private Vector2 start;
    private Vector2 target;
    private float duration;
    private float elapsed;

    public bool IsActive { get; private set; }
    public Vector2 Target => target;

    public void Begin(Vector2 from, Vector2 to, float seconds)
    {
        start = from;
        target = to;
        duration = Mathf.Max(.01f, seconds);
        elapsed = 0f;
        IsActive = Vector2.Distance(from, to) > .0001f;
    }

    public Vector2 Step(float deltaTime)
    {
        if (!IsActive) return target;
        elapsed = Mathf.Min(duration, elapsed + Mathf.Max(0f, deltaTime));
        float progress = Mathf.Clamp01(elapsed / duration);
        Vector2 position = Vector2.Lerp(start, target, Mathf.SmoothStep(0f, 1f, progress));
        if (elapsed >= duration - .00001f) IsActive = false;
        return position;
    }
}

public class Mob : MonoBehaviour
{
    private const float BlobScale = 1.5f;
    private static readonly Vector2 BlobColliderSize = new Vector2(.55f, .64f);
    private static readonly Vector2 BlobBodyOffset = new Vector2(-.0039765835f, .037014246f);
    private static readonly Vector2 BlobContactOffset = new Vector2(.004608631f, .013220251f);

    private sealed class ColliderGeometry
    {
        public Collider2D collider;
        public Vector2 size;
        public Vector2 offset;
    }

    public EnemyDefinition definition;

    // you can't set Transforms in Prefabs in the editor - these fields are public for other scripts
    public Transform player;
    public Transform gemsXPContainer;
    public Transform gemsUpgradeContainer;
    public DibeblosCamera dibeblosCamera;

    public float speed;
    public float pGemXP;
    public int xpGemsPerDrop = 1;
    public float pGemUpgrade;
    public bool upgradeReplacesXp = true;
    public GameObject gemXPPrefab;
    public GameObject gemUpgradePrefab;
    [NonSerialized] public Func<float, int> upgradeDropsOnDeath;
    [System.NonSerialized] public Health myHealth;
    [System.NonSerialized] public bool isBoss;
    [System.NonSerialized] public bool isShrineGuard;
    [System.NonSerialized] public bool bossMovementPaused;
    [System.NonSerialized] public bool bossLastGasp;

    private SpriteRenderer sr;
    private Rigidbody2D rb;
    private ChargerController charger;
    private SpitterController spitter;
    private MobVisualFeedback visualFeedback;
    private float perkFrozenUntil;
    private float sheepUntil;
    private float switchedUntil;
    private float nextWanderTurn;
    private Vector2 sheepWanderDirection;
    private readonly List<ColliderGeometry> normalColliders = new List<ColliderGeometry>();
    private readonly MobPushSlide pushSlide = new MobPushSlide();

    public bool IsSheep { get; private set; }
    public bool IsSwitched { get; private set; }
    public bool CanAttack => !IsSheep && !IsSwitched;
    public bool IsFrozen => ShrineEffectRuntime.IsFrozen || Time.time < perkFrozenUntil;
    public float DamageTakenMultiplier => (IsSheep ? 2f : 1f) *
        (IsFrozen ? Calibration.Current.perks.frozenDamageMultiplier : 1f);
    public bool IsPushSliding => pushSlide.IsActive;
    public Vector2 PushSlideTarget => pushSlide.Target;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        charger = GetComponent<ChargerController>();
        spitter = GetComponent<SpitterController>();
        visualFeedback = GetComponent<MobVisualFeedback>();
        ConfigureCrowdBody(rb, transform.lossyScale);

        myHealth = transform.GetChild(0).GetComponent<Health>();
        if (definition)
        {
            definition.ApplyTo(this, myHealth, GetComponentInChildren<DealDamage>());
            gameObject.name = definition.displayName;
        }
        myHealth.OnDeath += PlayDeathSound;
        myHealth.OnDeath += MaybeSpawnGems;
        myHealth.OnDeath += RestoreFromSwitched;
    }
    public void SetOnDeath(Action OnDeath)
    {
        myHealth = transform.GetChild(0).GetComponent<Health>();
        myHealth.OnDeath += OnDeath;
    }

    public void RemoveWithoutDrops()
    {
        Destroy(gameObject);
    }

    void FixedUpdate()
    {
        TickSwitchedState(Time.time);

        if (pushSlide.IsActive)
        {
            rb.velocity = Vector2.zero;
            rb.MovePosition(pushSlide.Step(Time.fixedDeltaTime));
            return;
        }

        if (IsSheep)
        {
            if (Time.time >= sheepUntil)
            {
                RestoreFromSheep();
            }
            else
            {
                WanderAsSheep();
                return;
            }
        }

        if (IsSwitched)
        {
            Mob target = NearestHostileMob(this, FindObjectsOfType<Mob>());
            if (!target)
            {
                rb.velocity = Vector2.zero;
                return;
            }
            Vector2 next = CalculateNextPosition(rb.position, target.transform.position,
                speed, Time.fixedDeltaTime);
            rb.MovePosition(next);
            sr.flipX = transform.position.x > target.transform.position.x;
            TryOpposingContact(target);
            return;
        }

        bool frozen = IsFrozen;
        visualFeedback?.SetControlFrozen(frozen);
        if (frozen)
        {
            rb.velocity = Vector2.zero;
            return;
        }

        if (bossMovementPaused)
        {
            rb.velocity = Vector2.zero;
            return;
        }

        if (IsWayOffCamera() &&
            (!charger || charger.AllowsCameraTeleport) &&
            (!spitter || spitter.AllowsCameraTeleport))
        {
            TeleportToCameraEdge();
        }

        if (player)
        {
            Mob switchedTarget = bossLastGasp
                ? null
                : NearestSwitchedMob(this, FindObjectsOfType<Mob>());
            Transform target = switchedTarget ? switchedTarget.transform : player;
            float movementMultiplier = MovementMultiplier() * (bossLastGasp
                ? Calibration.Current.boss.lastGaspSpeedMultiplier
                : 1f);
            if (charger)
            {
                charger.Move(rb, target, sr, Time.fixedDeltaTime, movementMultiplier);
                TryOpposingContact(switchedTarget);
                return;
            }

            if (spitter)
            {
                spitter.Move(rb, target, sr, Time.fixedDeltaTime, movementMultiplier);
                TryOpposingContact(switchedTarget);
                return;
            }

            Vector2 newPosition = CalculateNextPosition(
                rb.transform.position,
                target.position,
                speed * movementMultiplier,
                Time.fixedDeltaTime
            );
            rb.MovePosition(newPosition);
            sr.flipX = transform.position.x > target.position.x;
            TryOpposingContact(switchedTarget);
        }
    }

    public bool TrySwitch(Transform touchingPlayer, float roll, float now)
    {
        PoliticianSwitchRuntime politician = touchingPlayer
            ? touchingPlayer.GetComponent<PoliticianSwitchRuntime>()
            : null;
        if (!enabled || IsSwitched || isBoss || isShrineGuard || !politician)
            return false;

        HeroCalibration values = Calibration.Current.Hero("Politician");
        if (HasLivingSwitchedMob(this, FindObjectsOfType<Mob>()))
            return false;
        if (values.switchChance < 1f && (roll < 0f || roll >= values.switchChance))
            return false;

        IsSwitched = true;
        switchedUntil = now + politician.SwitchDuration;
        visualFeedback?.SetSwitched(true);
        charger?.SetSwitched(true);
        spitter?.SetSwitched(true);
        RunTelemetryRecorder.Active?.RecordMobSwitched();
        return true;
    }

    public void TickSwitchedState(float now)
    {
        if (IsSwitched && now >= switchedUntil)
            RestoreFromSwitched();
    }

    public void RestoreFromSwitched()
    {
        if (!IsSwitched)
            return;
        IsSwitched = false;
        switchedUntil = 0f;
        visualFeedback?.SetSwitched(false);
        charger?.SetSwitched(false);
        spitter?.SetSwitched(false);
    }

    public void SetSwitchedStateForTests(bool switched, float until)
    {
        IsSwitched = switched;
        switchedUntil = switched ? until : 0f;
    }

    public static Mob NearestHostileMob(Mob source, IEnumerable<Mob> mobs)
    {
        if (!source || mobs == null)
            return null;
        Mob nearest = null;
        float nearestDistance = float.PositiveInfinity;
        foreach (Mob candidate in mobs)
        {
            if (!candidate || candidate == source || candidate.IsSwitched)
                continue;
            Health candidateHealth = candidate.myHealth ? candidate.myHealth :
                candidate.GetComponentInChildren<Health>();
            if (candidateHealth && candidateHealth.currentHP <= 0f)
                continue;
            float distance = ((Vector2)candidate.transform.position -
                (Vector2)source.transform.position).sqrMagnitude;
            if (distance >= nearestDistance)
                continue;
            nearest = candidate;
            nearestDistance = distance;
        }
        return nearest;
    }

    public static Mob NearestSwitchedMob(Mob source, IEnumerable<Mob> mobs)
    {
        if (!source || mobs == null)
            return null;
        Mob nearest = null;
        float nearestDistance = float.PositiveInfinity;
        foreach (Mob candidate in mobs)
        {
            if (!candidate || candidate == source || !candidate.IsSwitched ||
                !IsAlive(candidate))
                continue;
            float distance = ((Vector2)candidate.transform.position -
                (Vector2)source.transform.position).sqrMagnitude;
            if (distance >= nearestDistance)
                continue;
            nearest = candidate;
            nearestDistance = distance;
        }
        return nearest;
    }

    public static bool HasLivingSwitchedMob(Mob except, IEnumerable<Mob> mobs)
    {
        if (mobs == null)
            return false;
        foreach (Mob mob in mobs)
            if (mob && mob != except && mob.IsSwitched && IsAlive(mob))
                return true;
        return false;
    }

    private static bool IsAlive(Mob mob)
    {
        Health health = mob.myHealth ? mob.myHealth : mob.GetComponentInChildren<Health>();
        return !health || health.currentHP > 0f;
    }

    private void TryOpposingContact(Mob target)
    {
        DealDamage contact = GetComponentInChildren<DealDamage>();
        Collider2D sourceCollider = contact ? contact.GetComponent<Collider2D>() : null;
        Collider2D targetCollider = target ? target.GetComponent<Collider2D>() : null;
        if (!sourceCollider || !targetCollider)
            return;
        if (sourceCollider.Distance(targetCollider).isOverlapped)
            contact.TryDamageMob(target);
    }
    public bool Polymorph(float seconds, Sprite sheepSprite)
    {
        if (!enabled || isBoss || IsSheep || seconds <= 0f)
            return false;

        IsSheep = true;
        sheepUntil = Time.time + seconds;
        PickWanderDirection();
        NormalizeSheepColliders();
        float visualScale = SheepVisualScale(transform.localScale.x);
        visualFeedback?.SetPolymorphed(sheepSprite, true, visualScale);
        charger?.SetPolymorphed(true);
        spitter?.SetPolymorphed(true);
        return true;
    }

    public static float SheepVisualScale(float mobScale)
    {
        return BlobScale / Mathf.Max(.001f, Mathf.Abs(mobScale));
    }

    public void SetSheepStateForTests(bool sheep)
    {
        IsSheep = sheep;
    }

    private void WanderAsSheep()
    {
        bool frozen = IsFrozen;
        visualFeedback?.SetControlFrozen(frozen);
        if (frozen)
        {
            rb.velocity = Vector2.zero;
            return;
        }

        if (Time.time >= nextWanderTurn)
            PickWanderDirection();
        float speed = Calibration.Current.Hero("Druid").sheepWanderSpeed;
        rb.MovePosition(rb.position + sheepWanderDirection * speed * Time.fixedDeltaTime);
        sr.flipX = sheepWanderDirection.x < 0f;
    }

    private void PickWanderDirection()
    {
        sheepWanderDirection = UnityEngine.Random.insideUnitCircle.normalized;
        if (sheepWanderDirection.sqrMagnitude < .01f)
            sheepWanderDirection = Vector2.right;
        nextWanderTurn = Time.time + UnityEngine.Random.Range(.8f, 1.8f);
    }

    public void RestoreFromSheep()
    {
        IsSheep = false;
        RestoreColliders();
        visualFeedback?.SetPolymorphed(null, false, 1f);
        charger?.SetPolymorphed(false);
        spitter?.SetPolymorphed(false);
    }

    private void NormalizeSheepColliders()
    {
        normalColliders.Clear();
        float rootLocalX = Mathf.Max(.001f, Mathf.Abs(transform.localScale.x));
        float rootLocalY = Mathf.Max(.001f, Mathf.Abs(transform.localScale.y));
        float containerScaleX = Mathf.Abs(transform.lossyScale.x) / rootLocalX;
        float containerScaleY = Mathf.Abs(transform.lossyScale.y) / rootLocalY;
        Vector2 targetWorldSize = new Vector2(BlobColliderSize.x * BlobScale * containerScaleX,
            BlobColliderSize.y * BlobScale * containerScaleY);

        foreach (Collider2D collider in GetComponentsInChildren<Collider2D>())
        {
            Vector2 size;
            if (collider is BoxCollider2D box)
                size = box.size;
            else if (collider is CapsuleCollider2D capsule)
                size = capsule.size;
            else
                continue;

            normalColliders.Add(new ColliderGeometry
            {
                collider = collider,
                size = size,
                offset = collider.offset
            });

            float scaleX = Mathf.Max(.001f, Mathf.Abs(collider.transform.lossyScale.x));
            float scaleY = Mathf.Max(.001f, Mathf.Abs(collider.transform.lossyScale.y));
            Vector2 normalizedSize = new Vector2(targetWorldSize.x / scaleX,
                targetWorldSize.y / scaleY);
            Vector2 blobOffset = collider.GetComponent<DealDamage>()
                ? BlobContactOffset
                : BlobBodyOffset;
            collider.offset = new Vector2(blobOffset.x * BlobScale * containerScaleX / scaleX,
                blobOffset.y * BlobScale * containerScaleY / scaleY);
            if (collider is BoxCollider2D normalizedBox)
                normalizedBox.size = normalizedSize;
            else if (collider is CapsuleCollider2D normalizedCapsule)
                normalizedCapsule.size = normalizedSize;
        }
    }

    private void RestoreColliders()
    {
        foreach (ColliderGeometry geometry in normalColliders)
        {
            if (!geometry.collider)
                continue;
            geometry.collider.offset = geometry.offset;
            if (geometry.collider is BoxCollider2D box)
                box.size = geometry.size;
            else if (geometry.collider is CapsuleCollider2D capsule)
                capsule.size = geometry.size;
        }
        normalColliders.Clear();
    }
    public void FreezeFor(float seconds)
    {
        perkFrozenUntil = Mathf.Max(perkFrozenUntil, Time.time + Mathf.Max(0f, seconds));
    }
    public void Thaw()
    {
        perkFrozenUntil = 0f;
    }
    public void PushAway(Vector2 origin, float distance)
    {
        ControlEffects.BeginPushSlide(this, origin, distance);
    }
    public bool BeginPushSlide(Vector2 target, float duration)
    {
        if (isBoss || isShrineGuard) return false;
        Vector2 start = rb ? rb.position : (Vector2)transform.position;
        pushSlide.Begin(start, target, duration);
        if (rb) rb.velocity = Vector2.zero;
        return pushSlide.IsActive;
    }
    public static float CrowdMassForScale(Vector2 scale)
    {
        float footprint = Mathf.Max(1f, Mathf.Abs(scale.x * scale.y));
        return .0001f * footprint * footprint;
    }
    public static void ConfigureCrowdBody(Rigidbody2D body, Vector2 scale)
    {
        if (!body) return;
        body.constraints = RigidbodyConstraints2D.FreezeRotation;
        body.mass = CrowdMassForScale(scale);
    }
    private float MovementMultiplier()
    {
        Stats playerStats = player ? player.GetComponent<Stats>() : null;
        if (!playerStats || playerStats.nearbyMobSlow <= 0f) return 1f;
        return ControlEffects.MovementMultiplier(Vector2.Distance(transform.position, player.position),
            ControlEffects.AuraRadius(playerStats.area), playerStats.nearbyMobSlow);
    }
    public static Vector2 CalculateNextPosition(Vector2 currentPosition, Vector2 targetPosition, float speed, float deltaTime)
    {
        return Vector2.MoveTowards(currentPosition, targetPosition, speed * deltaTime);
    }
    private void MaybeSpawnGems()
    {
        float r = UnityEngine.Random.Range(0f, 1f);
        int upgradeDropCount = upgradeDropsOnDeath != null
            ? Mathf.Max(0, upgradeDropsOnDeath(r))
            : (r < pGemUpgrade ? 1 : 0);
        if (upgradeDropCount > 0)
        {
            Quaternion rotation = gemUpgradePrefab.transform.rotation;
            for (int i = 0; i < upgradeDropCount; i++)
            {
                Vector3 spawnPosition = transform.position +
                    (Vector3)CalculateGemOffset(i, upgradeDropCount, 0.35f);
                GameObject gem = Instantiate(gemUpgradePrefab, spawnPosition, rotation, gemsUpgradeContainer);
                GemUpgrade upgrade = gem.GetComponent<GemUpgrade>();
                if (upgrade)
                    upgrade.isBossDrop = isBoss;
                RunTelemetryRecorder.Active?.RecordUpgradeGemDropped(isBoss);
            }
            if (upgradeReplacesXp)
                return;
        }

        r = UnityEngine.Random.Range(0f, 1f);
        if (r < pGemXP)
        {
            Quaternion rotation = gemXPPrefab.transform.rotation;
            int gemCount = Mathf.Max(1, xpGemsPerDrop);
            RunTelemetryRecorder.Active?.RecordXpGemsDropped(gemCount);
            for (int i = 0; i < gemCount; i++)
            {
                Vector3 spawnPosition = transform.position + (Vector3)CalculateGemOffset(i, gemCount, 0.35f);
                GameObject gemObject = Instantiate(gemXPPrefab, spawnPosition, rotation,
                    gemsXPContainer);
                Stats playerStats = player ? player.GetComponent<Stats>() : null;
                bool worthDouble = playerStats && GreedEffects.IsDoubleGem(
                    playerStats.doubleGemChance, UnityEngine.Random.Range(0f, 1f));
                GemXP gem = gemObject.GetComponent<GemXP>();
                if (gem) gem.ConfigureDouble(worthDouble);
                if (worthDouble) RunTelemetryRecorder.Active?.RecordDoubleXpGemDropped();
            }
        }
    }
    public static Vector2 CalculateGemOffset(int index, int count, float radius)
    {
        if (count <= 1 || radius <= 0f)
            return Vector2.zero;

        float angle = Mathf.PI * 2f * Mathf.Clamp(index, 0, count - 1) / count;
        return new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;
    }
    private void PlayDeathSound()
    {
        if (definition)
            SoundEffectPlayer.PlayOneShot(transform.parent.GetComponent<AudioSource>(), definition.deathSound);
    }
    private bool IsWayOffCamera()
    {
        Vector3 inCameraPosition = Camera.main.WorldToViewportPoint(transform.position);
        return inCameraPosition.x < -0.30f || inCameraPosition.x > 1.30f || inCameraPosition.y < -0.30f || inCameraPosition.y > 1.30f;
    }
    private void TeleportToCameraEdge()
    {
        transform.position = dibeblosCamera.GetOffCameraPoint();
    }
}
