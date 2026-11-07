using System;
using UnityEngine;

public enum PlayerMovementDirection
{
    Idle,
    Right,
    UpRight,
    Up,
    UpLeft,
    Left,
    DownLeft,
    Down,
    DownRight
}

public class PlayerMovement : MonoBehaviour
{
    public Grid grid;
    public GameManager gameManager;
    public MessageManager messageManager;
    public GameSetup gameSetup;

    public GameObject druidPrefab;
    public GameObject dibeblosPrefab;
    public GameObject welderPrefab;
    public GameObject virusPrefab;
    public GameObject developerPrefab;
    public GameObject politicianPrefab;

    public GameObject normalWeaponPrefab;
    public GameObject druidWeaponPrefab;
    public GameObject dibeblosWeaponPrefab;
    public GameObject plasmaGrenadeWeaponPrefab;

    public GameObject statsPanelPrefab;

    private Appearance appearance;
    private EightDirectionAppearance eightDirectionAppearance;
    private Stats stats;
    private Health health;
    private StatsPanel statsPanel;
    private Rigidbody2D rb;
    private Vector3Int cell = new Vector3Int(100, 100, 100);
    private bool autoAttack = false;
    private bool paused = false;
    private bool showPull = false;
    private bool showStats = false;
    private Transform pullGems;
    private Color pullGemsColor;
    private Color transparent = new Color(0, 0, 0, 0);
    private DashAbility dash;
    private GameObject dashIndicator;
    private Transform dashIndicatorFill;
    private SpriteRenderer dashReadyDot;
    private AudioSource dashAudio;
    private Vector2 lastMovementDirection;
    private StandingStillAttackSpeed standingStillAttackSpeed;
    private SpriteRenderer heroRenderer;
    private SpriteRenderer fullSpeedGlow;
    private HiccupEffect hiccups;

    public event Action<bool> OnAutoAttackToggle;
    public event Action<int, int> OnTileChange;

    void Start()
    {
        SetupClass();

        rb = GetComponent<Rigidbody2D>();
        ConfigureBodyForDirectMovement(rb);
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        dash = new DashAbility(stats);
        CreateDashIndicator();
        dashAudio = gameObject.AddComponent<AudioSource>();
        dashAudio.playOnAwake = false;
        dashAudio.spatialBlend = 0f;

        gameManager.OnTogglePause += TogglePaused;
        paused = gameManager.paused;
    }

    private void SetupClass()
    {
        gameSetup.Setup();

        stats = GetComponent<Stats>();
        stats.Setup(gameSetup);

        health = transform.GetChild(0).GetComponent<Health>();
        Vector3 healthPosition = health.transform.localPosition;
        healthPosition.y = HealthBarOffset(gameSetup.klass, healthPosition.y);
        health.transform.localPosition = healthPosition;
        health.playerInvulnerabilityDuration = Calibration.Current.player.invulnerability;
        health.SetMaxHP(stats.baseHP);

        pullGems = transform.GetChild(1);
        pullGemsColor = pullGems.GetComponent<SpriteRenderer>().color;
        RescalePullGems();
        ToogleShowPull(showPull);

        GameObject prefab;
        switch (gameSetup.klass)
        {
            case "Dibeblos":
                prefab = dibeblosPrefab; break;
            case "Druid":
                prefab = druidPrefab; break;
            case "Welder":
                prefab = welderPrefab; break;
            case "Virus":
                prefab = virusPrefab; break;
            case "Developer":
                prefab = developerPrefab; break;
            case "Politician":
                prefab = politicianPrefab; break;
            default:
                prefab = dibeblosPrefab; break;
        }

        GameObject appInstance = Instantiate(prefab, new Vector3(0, 0, 0), Quaternion.identity, gameObject.transform);
        appearance = appInstance.GetComponent<Appearance>();
        eightDirectionAppearance = appearance as EightDirectionAppearance;
        heroRenderer = appInstance.GetComponent<SpriteRenderer>();
        standingStillAttackSpeed = new StandingStillAttackSpeed(stats);
        CreateFullSpeedGlow(appInstance.transform);
        PlayerHitFeedback hitFeedback = gameObject.AddComponent<PlayerHitFeedback>();
        hitFeedback.Setup(health, heroRenderer);

        GameObject weaponPrefab;
        switch (gameSetup.weapon)
        {
            case Loadout.PlasmaGrenade:
                weaponPrefab = plasmaGrenadeWeaponPrefab; break;
            case Loadout.Laser:
                weaponPrefab = dibeblosWeaponPrefab; break;
            case Loadout.DogLauncher:
                weaponPrefab = druidWeaponPrefab; break;
            default:
                weaponPrefab = normalWeaponPrefab; break;
        }

        GameObject weapon = Instantiate(weaponPrefab, new Vector3(0, 0, 0), Quaternion.identity, gameObject.transform);
        weapon.GetComponent<Weapon>().Setup(transform, gameManager, messageManager);

        if (stats.petRock)
            gameObject.AddComponent<PetRockRuntime>().Initialize(stats, messageManager);

        BoxCollider2D hitbox = GetComponent<BoxCollider2D>();
        hitbox.size *= Calibration.Current.Hero(gameSetup.klass).hitboxScale;

        if (gameSetup.klass == "Druid")
            gameObject.AddComponent<DruidPolymorphRuntime>().Initialize(
                gameSetup.LevelOf(HeroLevels.Kind, "Druid"));
        else if (gameSetup.klass == "Developer")
            DeveloperDuckRuntime.AddForHero(gameObject, stats, gameSetup.klass,
                gameSetup.LevelOf(HeroLevels.Kind, "Developer"));
        else if (gameSetup.klass == "Politician")
            PoliticianSwitchRuntime.AddForHero(gameObject, gameSetup.klass,
                gameSetup.LevelOf(HeroLevels.Kind, "Politician"));
        else if (gameSetup.klass == "Welder")
        {
            HeroCalibration welder = Calibration.Current.Hero("Welder");
            gameObject.AddComponent<PlayerShield>().Initialize(health,
                HeroLevels.PerkValue("Welder", gameSetup.LevelOf(HeroLevels.Kind, "Welder")));
        }
    }

    public static float HealthBarOffset(string hero, float defaultOffset) =>
        hero == "Druid" ? 1.55f : defaultOffset;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            showStats = !showStats;
            ToggleShowStats(showStats);
        }
        if (paused) return;
        if (Input.GetKeyDown(KeyCode.Q))
        {
            autoAttack = !autoAttack;
            OnAutoAttackToggle?.Invoke(autoAttack);
        }
        if (Input.GetKeyDown(KeyCode.P))
        {
            showPull = !showPull;
            ToogleShowPull(showPull);
        }
        UpdateAnimation();
        UpdateMovement();
        UpdateTileData();
    }
    private void ToggleShowStats(bool newValue)
    {
        if (newValue)
        {
            gameManager.PauseGame();
            statsPanel = Instantiate(statsPanelPrefab, transform.position, Quaternion.identity).GetComponent<StatsPanel>();
            statsPanel.Show(stats, GetComponent<XP>(), health, gameSetup);
        }
        else
        {
            statsPanel.Hide();
            gameManager.ResumeGame();
        }
    }

    public void RescalePullGems()
    {
        float range = stats ? stats.pullGemsRange : Calibration.Current.player.pullRange;
        pullGems.transform.localScale = new Vector3(range, range, 0);
    }

    private void UpdateAnimation()
    {
        float x = IsHiccupStuck ? 0f : Input.GetAxis("Horizontal");
        float y = IsHiccupStuck ? 0f : Input.GetAxis("Vertical");
        PlayerMovementDirection direction = DirectionFor(new Vector2(x, y), eightDirectionAppearance != null);

        switch (direction)
        {
            case PlayerMovementDirection.Right: appearance.TurnRight(); break;
            case PlayerMovementDirection.UpRight: eightDirectionAppearance.TurnUpRight(); break;
            case PlayerMovementDirection.Up: appearance.TurnUp(); break;
            case PlayerMovementDirection.UpLeft: eightDirectionAppearance.TurnUpLeft(); break;
            case PlayerMovementDirection.Left: appearance.TurnLeft(); break;
            case PlayerMovementDirection.DownLeft: eightDirectionAppearance.TurnDownLeft(); break;
            case PlayerMovementDirection.Down: appearance.TurnDown(); break;
            case PlayerMovementDirection.DownRight: eightDirectionAppearance.TurnDownRight(); break;
            default: appearance.GoIdle(); break;
        }
    }

    public static PlayerMovementDirection DirectionFor(Vector2 movement, bool supportsDiagonals)
    {
        if (movement.sqrMagnitude <= 0f)
            return PlayerMovementDirection.Idle;

        if (!supportsDiagonals)
        {
            if (movement.x > 0f) return PlayerMovementDirection.Right;
            if (movement.x < 0f) return PlayerMovementDirection.Left;
            return movement.y > 0f ? PlayerMovementDirection.Up : PlayerMovementDirection.Down;
        }

        int sector = Mathf.RoundToInt(Mathf.Atan2(movement.y, movement.x) * Mathf.Rad2Deg / 45f);
        switch (sector)
        {
            case 0: return PlayerMovementDirection.Right;
            case 1: return PlayerMovementDirection.UpRight;
            case 2: return PlayerMovementDirection.Up;
            case 3: return PlayerMovementDirection.UpLeft;
            case 4:
            case -4: return PlayerMovementDirection.Left;
            case -3: return PlayerMovementDirection.DownLeft;
            case -2: return PlayerMovementDirection.Down;
            default: return PlayerMovementDirection.DownRight;
        }
    }

    private void UpdateMovement()
    {
        Vector2 input = new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"));
        if (input.sqrMagnitude > 0f)
            lastMovementDirection = input.normalized;

        if (Input.GetKeyDown(KeyCode.Space) && dash.TryStart(lastMovementDirection, Time.time))
        {
            RunTelemetryRecorder.Active?.RecordDash(dash.LastDashUsedShrineCharge);
            if (IsHiccupStuck)
                RunTelemetryRecorder.Active?.RecordHiccupDash();
            SoundEffectPlayer.PlayOneShot(dashAudio, SoundEffect.Dash);
        }

        bool movedByDash = dash.Advance(Time.deltaTime, out Vector3 dashMovement);
        if (movedByDash)
            rb.transform.Translate(dashMovement, Space.World);
        else
            rb.transform.Translate(CalculateMovement(input, stats.movementSpeed, Time.deltaTime,
                IsHiccupStuck));
        UpdateStandingStillAttackSpeed(input.sqrMagnitude > 0f || movedByDash);
        UpdateDashIndicator(Time.time);
    }

    private void UpdateStandingStillAttackSpeed(bool moved)
    {
        standingStillAttackSpeed.Advance(Time.deltaTime, moved);
        stats.heroAttackSpeedMultiplier = standingStillAttackSpeed.AttackSpeedMultiplier;
        fullSpeedGlow.enabled = standingStillAttackSpeed.AtFullSpeed;
        fullSpeedGlow.sprite = heroRenderer.sprite;
        fullSpeedGlow.flipX = heroRenderer.flipX;
        RunTelemetryRecorder.Active?.RecordDibeblosFullSpeedTime(
            standingStillAttackSpeed.FullSpeedSecondsLastAdvance);
    }

    private void CreateFullSpeedGlow(Transform hero)
    {
        PerkCalibration values = Calibration.Current.perks;
        GameObject glow = new GameObject("Full speed glow");
        glow.transform.SetParent(hero, false);
        glow.transform.localScale = Vector3.one * values.firepowerFullSpeedGlowScale;
        fullSpeedGlow = glow.AddComponent<SpriteRenderer>();
        DrawOrder.Put(fullSpeedGlow, DrawOrder.Effects);
        fullSpeedGlow.color = new Color(values.firepowerFullSpeedGlowRed / 255f,
            values.firepowerFullSpeedGlowGreen / 255f, values.firepowerFullSpeedGlowBlue / 255f,
            values.firepowerFullSpeedGlowAlpha);
        fullSpeedGlow.enabled = false;
    }

    public static Vector3 CalculateMovement(Vector2 input, float speed, float deltaTime)
        => CalculateMovement(input, speed, deltaTime, false);

    public static Vector3 CalculateMovement(Vector2 input, float speed, float deltaTime, bool suppressed)
    {
        if (!HiccupRestrictions.AllowsMovement(suppressed)) return Vector3.zero;
        Vector2 normalizedInput = Vector2.ClampMagnitude(input, 1f);
        return normalizedInput * speed * deltaTime;
    }

    public bool IsHiccupStuck => hiccups && hiccups.IsStuck;

    public void BeginHiccups(BossCalibration calibration)
    {
        if (!hiccups) hiccups = gameObject.AddComponent<HiccupEffect>();
        hiccups.Begin(this, health, heroRenderer, calibration);
    }

    public void EndHiccups()
    {
        if (hiccups) hiccups.End();
    }

    public static void ConfigureBodyForDirectMovement(Rigidbody2D body)
    {
        body.velocity = Vector2.zero;
        body.angularVelocity = 0f;
        body.bodyType = RigidbodyType2D.Kinematic;
    }

    private void UpdateTileData()
    {
        Vector3Int nextCell = grid.LocalToCell(transform.position);
        if (nextCell != cell)
        {
            cell = nextCell;
            OnTileChange?.Invoke(cell.x, cell.y);
        }
    }
    private void TogglePaused(bool newValue)
    {
        paused = newValue;
    }
    private void ToogleShowPull(bool newValue)
    {
        pullGems.GetComponent<SpriteRenderer>().color = newValue ? pullGemsColor : transparent;
    }


    private void CreateDashIndicator()
    {
        DashCalibration values = Calibration.Current.dash;
        Sprite barSprite = health.transform.Find("MaxHealth").GetComponent<SpriteRenderer>().sprite;
        dashIndicator = new GameObject("Dash recharge bar");
        dashIndicator.transform.SetParent(transform, false);
        dashIndicator.transform.localPosition = new Vector3(values.indicatorOffsetX, values.indicatorOffsetY, 0f);

        CreateDashBarPart("Background", dashIndicator.transform, barSprite,
            new Color32(14, 25, 28, 220), Vector3.zero,
            new Vector3(values.indicatorWidth, values.indicatorHeight, 1f), 20);
        dashIndicatorFill = CreateDashBarPart("Fill", dashIndicator.transform, barSprite,
            new Color32(75, 255, 135, 255), Vector3.zero,
            new Vector3(values.indicatorWidth, values.indicatorHeight, 1f), 21).transform;
        dashReadyDot = CreateDashBarPart("Ready dot", dashIndicator.transform, barSprite,
            new Color32(75, 255, 135, 255),
            new Vector3(values.indicatorWidth * .5f + values.indicatorDotGap, 0f, 0f),
            new Vector3(values.indicatorDotSize, values.indicatorDotSize, 1f), 21);
        dashIndicator.SetActive(false);
    }

    public void GrantSwiftShrineDash()
    {
        dash?.GrantShrineCharges(ShrineSettings.SwiftDashCharges);
        UpdateDashIndicator(Time.time);
    }

    private void UpdateDashIndicator(float now)
    {
        dashIndicator.SetActive(dash.IsAvailable);
        if (!dash.IsAvailable) return;

        DashCalibration values = Calibration.Current.dash;
        float progress = dash.ShrineCharges > 0 ? 1f : dash.RechargeProgress(now);
        dashIndicatorFill.localScale = new Vector3(values.indicatorWidth * progress,
            values.indicatorHeight, 1f);
        dashIndicatorFill.localPosition = new Vector3(-values.indicatorWidth * (1f - progress) * .5f,
            0f, 0f);
        dashReadyDot.enabled = progress >= 1f;
    }

    private static SpriteRenderer CreateDashBarPart(string name, Transform parent, Sprite sprite,
        Color color, Vector3 localPosition, Vector3 localScale, int sortingOrder)
    {
        GameObject part = new GameObject(name);
        part.transform.SetParent(parent, false);
        part.transform.localPosition = localPosition;
        part.transform.localScale = localScale;
        SpriteRenderer renderer = part.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.color = color;
        DrawOrder.Put(renderer, DrawOrder.WorldBars, sortingOrder);
        return renderer;
    }
}

public sealed class StandingStillAttackSpeed
{
    private readonly Stats stats;
    private readonly float rampSeconds;
    private readonly bool legacyEnabled;
    private readonly float legacyMaximumMultiplier;
    private float standingSeconds;

    public float AttackSpeedMultiplier { get; private set; } = 1f;
    public float FullSpeedSecondsLastAdvance { get; private set; }
    public bool AtFullSpeed => MaximumMultiplier > 1f && standingSeconds >= rampSeconds;

    private float MaximumMultiplier => stats
        ? Mathf.Max(1f, stats.firepowerStandingStillMaxMultiplier)
        : legacyEnabled ? legacyMaximumMultiplier : 1f;

    public StandingStillAttackSpeed(Stats stats)
    {
        this.stats = stats;
        rampSeconds = Mathf.Max(.0001f,
            Calibration.Current.perks.firepowerStandingStillRampSeconds);
    }

    public StandingStillAttackSpeed(bool isEnabled, HeroCalibration values, int level = 1)
    {
        legacyEnabled = isEnabled && values != null &&
            values.standingStillRampSeconds > 0f && values.standingStillMaxAttackSpeedMultiplier > 1f;
        rampSeconds = legacyEnabled ? values.standingStillRampSeconds : 1f;
        legacyMaximumMultiplier = legacyEnabled ? values.standingStillMaxAttackSpeedMultiplier : 1f;
    }

    public void Advance(float deltaTime, bool moved)
    {
        FullSpeedSecondsLastAdvance = 0f;
        float maximumMultiplier = MaximumMultiplier;
        if (maximumMultiplier <= 1f)
        {
            standingSeconds = 0f;
            AttackSpeedMultiplier = 1f;
            return;
        }
        if (moved)
        {
            standingSeconds = 0f;
        }
        else
        {
            float before = standingSeconds;
            standingSeconds += Mathf.Max(0f, deltaTime);
            FullSpeedSecondsLastAdvance = Mathf.Max(0f,
                standingSeconds - Mathf.Max(before, rampSeconds));
        }
        AttackSpeedMultiplier = Mathf.Lerp(1f, maximumMultiplier,
            Mathf.Clamp01(standingSeconds / rampSeconds));
    }
}

public sealed class DashAbility
{
    private readonly Stats stats;
    private float lastUsedAt = float.NegativeInfinity;
    private float elapsed;
    private Vector2 direction;
    private float distance;

    public bool IsDashing { get; private set; }
    public bool IsAvailable => stats != null && (stats.dashUnlocked || ShrineCharges > 0);
    public int ShrineCharges { get; private set; }
    public bool LastDashUsedShrineCharge { get; private set; }

    public DashAbility(Stats stats) => this.stats = stats;

    public void GrantShrineCharges(int charges)
    {
        ShrineCharges += Mathf.Max(0, charges);
    }

    public bool TryStart(Vector2 requestedDirection, float now)
    {
        LastDashUsedShrineCharge = false;
        bool useShrineCharge = ShrineCharges > 0;
        if (stats == null || (!stats.dashUnlocked && !useShrineCharge) || IsDashing ||
            requestedDirection.sqrMagnitude <= 0f ||
            (!useShrineCharge && now < lastUsedAt + stats.dashRecharge))
            return false;

        if (useShrineCharge)
        {
            ShrineCharges--;
            LastDashUsedShrineCharge = true;
        }
        else
        {
            lastUsedAt = now;
        }
        direction = requestedDirection.normalized;
        distance = (useShrineCharge ? Calibration.Current.dash.distance : stats.dashDistance) *
            stats.dashDistanceMultiplier;
        elapsed = 0f;
        IsDashing = true;
        return true;
    }

    public bool Advance(float deltaTime, out Vector3 displacement)
    {
        displacement = Vector3.zero;
        if (!IsDashing) return false;

        float duration = Mathf.Max(.0001f, Calibration.Current.dash.duration);
        float before = Mathf.Clamp01(elapsed / duration);
        elapsed = Mathf.Min(duration, elapsed + Mathf.Max(0f, deltaTime));
        float after = Mathf.Clamp01(elapsed / duration);
        displacement = direction * distance * (EaseOut(after) - EaseOut(before));
        if (elapsed >= duration) IsDashing = false;
        return true;
    }

    public float RechargeProgress(float now)
    {
        if (stats == null || !stats.dashUnlocked || float.IsNegativeInfinity(lastUsedAt)) return 1f;
        if (stats.dashRecharge <= 0f) return 1f;
        return Mathf.Clamp01((now - lastUsedAt) / stats.dashRecharge);
    }

    private static float EaseOut(float progress)
    {
        float remaining = 1f - progress;
        return 1f - remaining * remaining * remaining;
    }
}
