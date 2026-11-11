using UnityEngine;

public class Weapon : MonoBehaviour
{
    public GameObject bulletPrefab;

    private MessageManager messageManager;
    private Transform player;
    private GameManager gameManager;
    private AudioSource audio;
    private Stats stats;
    private int weaponLevel = 1;

    public string itemName = Loadout.Beam;
    public float speed = 50.0f;
    public bool hasPiercing;
    public float range = 8.0f;
    public float cooldown = 1.0f;
    public SoundEffect attackSound = SoundEffect.NormalAttack;
    private float currentCooldown = 0;
    private bool autoattack = false;
    private bool paused = false;
    public void Start()
    {
        WeaponCalibration values = Calibration.Current.Weapon(itemName);
        speed = values.speed;
        range = values.range;
        cooldown = values.cooldown;
        hasPiercing = values.piercing;
        weaponLevel = gameManager.gameSetup.LevelOf(WeaponLevels.Kind, itemName);
        audio = transform.GetChild(0).GetComponent<AudioSource>();
        player.GetComponent<PlayerMovement>().OnAutoAttackToggle += ToggleAutoAttack;
        stats = player.GetComponent<Stats>();
        ApplyWeaponStats(stats, range, WeaponLevels.Cooldown(itemName, weaponLevel));
        gameManager.OnTogglePause += TogglePaused;
    }
    public void Update()
    {
        if (paused) return;
        if (currentCooldown > 0)
        {
            float shrineMultiplier = ShrineEffectRuntime.FrenzyActive
                ? ShrineSettings.FrenzyAttackSpeedMultiplier
                : 1f;
            currentCooldown -= Time.deltaTime * Mathf.Max(1f, stats.heroAttackSpeedMultiplier) *
                shrineMultiplier;
        }

        if (currentCooldown <= 0)
        {
            if (Input.GetMouseButtonDown(0))
            {
                Vector3 mousePositionInScreen = Input.mousePosition;
                Vector3 mousePosition = Camera.main.ScreenToWorldPoint(new Vector3(mousePositionInScreen.x, mousePositionInScreen.y, -Camera.main.transform.position.z));
                mousePosition.z = 0;

                SpawnBullets(mousePosition);
            }
            else if (autoattack)
            {
                Transform closestMob = GetClosestMob(stats.range);
                if (closestMob) SpawnBullets(closestMob.position);
            }
        }
    }
    public void Setup(Transform player, GameManager gameManager, MessageManager messageManager)
    {
        this.player = player;
        this.gameManager = gameManager;
        this.messageManager = messageManager;
    }
    public static void ApplyWeaponStats(Stats stats, float weaponRange, float weaponCooldown)
    {
        stats.baseRange = weaponRange;
        stats.range = weaponRange;
        stats.baseCooldown = weaponCooldown;
        stats.cooldown = weaponCooldown;
        stats.baseAttackSpeed = 1f / weaponCooldown;
        stats.attackSpeed = stats.baseAttackSpeed;
    }
    private void SpawnBullets(Vector3 targetPosition)
    {
        if (itemName != Loadout.PlasmaGrenade)
            SoundEffectPlayer.PlayOneShot(audio, attackSound);

        Vector3 baseVelocity = (targetPosition - player.position).normalized;
        int baseProjectileCount = Mathf.Max(0, stats.projectiles);
        int projectileCount = ProjectileCount(baseProjectileCount, stats.magicMirror);
        int mainIndex = MainProjectileIndex(baseProjectileCount);
        float[] wanderAngles = new float[baseProjectileCount];
        for (int i = 0; i < baseProjectileCount; i++)
            wanderAngles[i] = AimWanderAngle(stats.aimWander, Random.value);
        bool isBigShot = BigShot.BeginVolley(stats);

        for (int i = 0; i < projectileCount; i++)
        {
            bool isMainProjectile = i == mainIndex;
            int originalIndex = i % baseProjectileCount;
            float angle = VolleyAngle(i, baseProjectileCount, stats.magicMirror,
                stats.projectileFanDegrees, Calibration.Current.player.projectileMaxFanDegrees);
            float wander = wanderAngles[originalIndex];
            Vector3 direction = Quaternion.Euler(0, 0, angle + wander) * baseVelocity;
            FireProjectile(direction, targetPosition, isMainProjectile,
                ProjectileDamageMultiplier(i, baseProjectileCount, stats.magicMirrorDamageMultiplier),
                isBigShot);
        }

        currentCooldown = stats.cooldown;
    }

    private void FireProjectile(Vector3 direction, Vector3 targetPosition, bool isMainProjectile,
        float damageMultiplier, bool isBigShot)
    {
        damageMultiplier *= WeaponLevels.DamageMultiplier(itemName, weaponLevel) *
            WeaponLevels.BaseDamageMultiplier(itemName);

        if (itemName == Loadout.PlasmaGrenade)
        {
            Vector3 landingPoint = PlasmaGrenade.LandingPoint(player.position,
                player.position + direction * Vector3.Distance(player.position, targetPosition), stats.range);
            var grenadeObject = Instantiate(bulletPrefab, player.position, Quaternion.identity);
            grenadeObject.GetComponent<PlasmaGrenade>().Setup(landingPoint, stats, speed,
                player, messageManager, damageMultiplier, weaponLevel, isBigShot);
            return;
        }

        if (itemName == Loadout.Laser)
        {
            LaserShot.Fire(player.position, direction, stats, isMainProjectile, player,
                messageManager, damageMultiplier, weaponLevel, isBigShot);
            return;
        }

        var newBullet = Instantiate(bulletPrefab, player.position, Quaternion.identity);
        Rigidbody2D rb = newBullet.GetComponent<Rigidbody2D>();
        Bullet bullet = newBullet.GetComponent<Bullet>();
        bullet.Setup(stats, speed, isMainProjectile, hasPiercing, messageManager, itemName,
            damageMultiplier, weaponLevel, isBigShot);
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        if (itemName == Loadout.Binzooka)
            newBullet.transform.right = direction;
        rb.velocity = direction * speed;
    }

    public static int ProjectileCount(int baseProjectileCount, bool magicMirror)
    {
        return Mathf.Max(0, baseProjectileCount) * (magicMirror ? 2 : 1);
    }

    public static int MainProjectileIndex(int count)
    {
        return (count - 1) / 2;
    }

    public static float ProjectileDamageMultiplier(int index, int baseProjectileCount,
        float mirroredDamageMultiplier)
    {
        return index < baseProjectileCount ? 1f : Mathf.Max(0f, mirroredDamageMultiplier);
    }

    public static float SpreadAngle(int index, int count, float step)
    {
        return SpreadAngle(index, count, step, float.PositiveInfinity);
    }

    public static float SpreadAngle(int index, int count, float step, float maximumSpread)
    {
        float spacing = count <= 1
            ? 0f
            : Mathf.Min(Mathf.Max(0f, step), Mathf.Max(0f, maximumSpread) / (count - 1));
        return spacing * (index - MainProjectileIndex(count));
    }

    public static float VolleyAngle(int index, int baseProjectileCount, bool magicMirror, float step)
    {
        return VolleyAngle(index, baseProjectileCount, magicMirror, step,
            float.PositiveInfinity);
    }

    public static float VolleyAngle(int index, int baseProjectileCount, bool magicMirror,
        float step, float maximumSpread)
    {
        int count = Mathf.Max(0, baseProjectileCount);
        if (count == 0) return 0f;

        int originalIndex = index % count;
        float angle = SpreadAngle(originalIndex, count, step, maximumSpread);
        return magicMirror && index >= count ? angle + 180f : angle;
    }

    public static float AimWanderAngle(float wanderDegrees, float roll)
    {
        float wander = Mathf.Max(0f, wanderDegrees);
        float unitRoll = Mathf.Clamp01(roll);
        float distanceFromCenter = unitRoll < .5f ? unitRoll * 2f : (unitRoll - .5f) * 2f;
        float sign = unitRoll < .5f ? -1f : 1f;
        return sign * wander * distanceFromCenter * distanceFromCenter;
    }
    private Transform GetClosestMob(float maxRange)
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Mob");
        Transform tMin = null;
        float minDist = Mathf.Infinity;
        Vector3 currentPos = player.position;
        foreach (GameObject t in enemies)
        {
            if (!IsAutoTarget(t)) continue;
            float dist = Vector3.Distance(t.transform.position, currentPos);

            if (dist <= maxRange && dist < minDist)
            {
                tMin = t.transform;
                minDist = dist;
            }
        }

        return tMin;
    }
    public static bool IsAutoTarget(GameObject candidate)
    {
        if (!candidate) return false;
        Mob mob = candidate.GetComponent<Mob>();
        return !mob || !mob.IsSwitched;
    }
    private void ToggleAutoAttack(bool newValue)
    {
        autoattack = newValue;
    }

    private void TogglePaused(bool newValue)
    {
        paused = newValue;
    }
}
