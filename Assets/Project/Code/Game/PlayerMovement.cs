using System;
using UnityEngine;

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

    public GameObject normalWeaponPrefab;
    public GameObject druidWeaponPrefab;
    public GameObject dibeblosWeaponPrefab;
    public GameObject plasmaGrenadeWeaponPrefab;

    public GameObject statsPanelPrefab;

    private Appearance appearance;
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
    private LineRenderer dashIndicator;
    private Vector2 lastMovementDirection;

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

        gameManager.OnTogglePause += TogglePaused;
        paused = gameManager.paused;
    }

    private void SetupClass()
    {
        gameSetup.Setup();

        stats = GetComponent<Stats>();
        stats.Setup(gameSetup);

        health = transform.GetChild(0).GetComponent<Health>();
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
            default:
                prefab = dibeblosPrefab; break;
        }

        GameObject appInstance = Instantiate(prefab, new Vector3(0, 0, 0), Quaternion.identity, gameObject.transform);
        appearance = appInstance.GetComponent<Appearance>();
        PlayerHitFeedback hitFeedback = gameObject.AddComponent<PlayerHitFeedback>();
        hitFeedback.Setup(health, appInstance.GetComponent<SpriteRenderer>());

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

        BoxCollider2D hitbox = GetComponent<BoxCollider2D>();
        hitbox.size *= Calibration.Current.Hero(gameSetup.klass).hitboxScale;
    }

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
        float range = stats ? stats.pullGemsRange : gameSetup.pullRange;
        pullGems.transform.localScale = new Vector3(range, range, 0);
    }

    private void UpdateAnimation()
    {
        float x = Input.GetAxis("Horizontal");
        float y = Input.GetAxis("Vertical");

        bool isMovingLeft = x < 0.0f;
        bool isMovingRight = x > 0.0f;
        bool isMovingUp = y > 0.0f;
        bool isMovingDown = y < 0.0f;

        bool isMovingHorizontally = isMovingLeft | isMovingRight;
        bool isMovingVertically = isMovingUp | isMovingDown;
        bool isMoving = isMovingHorizontally | isMovingVertically;

        if (!isMoving)
        {
            appearance.GoIdle();
            return;
        }
        if (isMovingRight)
        {
            appearance.TurnRight();
            return;
        }
        if (isMovingLeft)
        {
            appearance.TurnLeft();
            return;
        }
        if (isMovingUp)
        {
            appearance.TurnUp();
            return;
        }
        if (isMovingDown)
        {
            appearance.TurnDown();
            return;
        }
    }

    private void UpdateMovement()
    {
        Vector2 input = new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"));
        if (input.sqrMagnitude > 0f)
            lastMovementDirection = input.normalized;

        if (Input.GetKeyDown(KeyCode.Space) &&
            dash.TryUse(lastMovementDirection, Time.time, out Vector3 dashMovement))
        {
            rb.transform.Translate(dashMovement, Space.World);
            RunTelemetryRecorder.Active?.RecordDash();
        }

        rb.transform.Translate(CalculateMovement(input, stats.movementSpeed, Time.deltaTime));
        UpdateDashIndicator(Time.time);
    }

    public static Vector3 CalculateMovement(Vector2 input, float speed, float deltaTime)
    {
        Vector2 normalizedInput = Vector2.ClampMagnitude(input, 1f);
        return normalizedInput * speed * deltaTime;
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
        GameObject indicator = new GameObject("Dash recharge indicator");
        indicator.transform.SetParent(transform, false);
        indicator.transform.localPosition = new Vector3(values.indicatorOffsetX, values.indicatorOffsetY, 0f);
        dashIndicator = indicator.AddComponent<LineRenderer>();
        dashIndicator.useWorldSpace = false;
        dashIndicator.loop = false;
        dashIndicator.startWidth = dashIndicator.endWidth = values.indicatorWidth;
        dashIndicator.numCapVertices = 2;
        dashIndicator.sortingOrder = 20;
        dashIndicator.material = new Material(Shader.Find("Sprites/Default"));
        dashIndicator.enabled = false;
    }

    private void UpdateDashIndicator(float now)
    {
        dashIndicator.enabled = stats.dashUnlocked;
        if (!stats.dashUnlocked) return;

        DashCalibration values = Calibration.Current.dash;
        float progress = dash.RechargeProgress(now);
        int segmentCount = Mathf.Max(3, values.indicatorSegments);
        int visibleSegments = Mathf.Max(1, Mathf.CeilToInt(segmentCount * progress));
        dashIndicator.positionCount = visibleSegments + 1;
        dashIndicator.startColor = dashIndicator.endColor = progress >= 1f
            ? new Color32(75, 255, 135, 255)
            : new Color32(35, 225, 205, 255);
        for (int i = 0; i <= visibleSegments; i++)
        {
            float angle = (Mathf.PI * 2f * i / segmentCount) + Mathf.PI * .5f;
            dashIndicator.SetPosition(i, new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f) * values.indicatorRadius);
        }
    }

    private void OnDestroy()
    {
        if (dashIndicator && dashIndicator.material)
            Destroy(dashIndicator.material);
    }
}

public sealed class DashAbility
{
    private readonly Stats stats;
    private float lastUsedAt = float.NegativeInfinity;

    public DashAbility(Stats stats) => this.stats = stats;

    public bool TryUse(Vector2 direction, float now, out Vector3 displacement)
    {
        displacement = Vector3.zero;
        if (stats == null || !stats.dashUnlocked || direction.sqrMagnitude <= 0f ||
            now < lastUsedAt + stats.dashRecharge)
            return false;

        displacement = direction.normalized * stats.dashDistance;
        lastUsedAt = now;
        return true;
    }

    public float RechargeProgress(float now)
    {
        if (stats == null || !stats.dashUnlocked || float.IsNegativeInfinity(lastUsedAt)) return 1f;
        if (stats.dashRecharge <= 0f) return 1f;
        return Mathf.Clamp01((now - lastUsedAt) / stats.dashRecharge);
    }
}
