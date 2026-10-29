using UnityEngine;

public enum SpitterState
{
    Positioning,
    Warning,
    Cooldown
}

public readonly struct SpitterStep
{
    public readonly Vector2 position;
    public readonly Vector2 lockedDirection;
    public readonly Vector2 lockedTarget;
    public readonly SpitterState state;
    public readonly bool shouldFire;

    public SpitterStep(Vector2 position, Vector2 lockedDirection, Vector2 lockedTarget, SpitterState state, bool shouldFire)
    {
        this.position = position;
        this.lockedDirection = lockedDirection;
        this.lockedTarget = lockedTarget;
        this.state = state;
        this.shouldFire = shouldFire;
    }
}

public sealed class SpitterStateMachine
{
    private readonly float movementSpeed;
    private readonly float minimumRange;
    private readonly float maximumRange;
    private readonly float warningDuration;
    private readonly float shotCooldown;

    private float timer;

    public SpitterState State { get; private set; } = SpitterState.Positioning;
    public Vector2 LockedDirection { get; private set; } = Vector2.right;
    public Vector2 LockedTarget { get; private set; }

    public SpitterStateMachine(
        float movementSpeed,
        float minimumRange,
        float preferredRange,
        float maximumRange,
        float warningDuration,
        float shotCooldown,
        float initialCooldown)
    {
        this.movementSpeed = Mathf.Max(0f, movementSpeed);
        float preferred = Mathf.Max(0f, preferredRange);
        this.minimumRange = Mathf.Min(Mathf.Max(0f, minimumRange), preferred);
        this.maximumRange = Mathf.Max(preferred, maximumRange);
        this.warningDuration = Mathf.Max(0.05f, warningDuration);
        this.shotCooldown = Mathf.Max(0.05f, shotCooldown);
        timer = Mathf.Max(0f, initialCooldown);
    }

    public SpitterStep Step(Vector2 currentPosition, Vector2 targetPosition, float deltaTime,
        float movementMultiplier = 1f)
    {
        float dt = Mathf.Max(0f, deltaTime);
        bool shouldFire = false;

        if (State == SpitterState.Warning)
        {
            timer -= dt;
            if (timer <= 0.0001f)
            {
                shouldFire = true;
                State = SpitterState.Cooldown;
                timer = shotCooldown;
            }
            return new SpitterStep(currentPosition, LockedDirection, LockedTarget, State, shouldFire);
        }

        currentPosition = CalculatePosition(currentPosition, targetPosition,
            movementSpeed * Mathf.Clamp01(movementMultiplier), minimumRange, maximumRange, dt);
        timer -= dt;

        if (State == SpitterState.Cooldown)
        {
            if (timer <= 0.0001f)
                State = SpitterState.Positioning;
            return new SpitterStep(currentPosition, LockedDirection, LockedTarget, State, false);
        }

        float distance = Vector2.Distance(currentPosition, targetPosition);
        if (timer <= 0.0001f && distance >= minimumRange && distance <= maximumRange)
        {
            Vector2 aim = targetPosition - currentPosition;
            LockedDirection = aim.sqrMagnitude > 0.0001f ? aim.normalized : Vector2.right;
            LockedTarget = targetPosition;
            State = SpitterState.Warning;
            timer = warningDuration;
        }

        return new SpitterStep(currentPosition, LockedDirection, LockedTarget, State, false);
    }

    public static Vector2 CalculatePosition(
        Vector2 currentPosition,
        Vector2 targetPosition,
        float speed,
        float minimumRange,
        float maximumRange,
        float deltaTime)
    {
        Vector2 offset = targetPosition - currentPosition;
        float distance = offset.magnitude;
        if (distance <= 0.0001f)
            return currentPosition - Vector2.right * speed * deltaTime;
        if (distance < minimumRange)
            return currentPosition - offset.normalized * speed * deltaTime;
        if (distance > maximumRange)
            return Vector2.MoveTowards(currentPosition, targetPosition, speed * deltaTime);
        return currentPosition;
    }
}

[DisallowMultipleComponent]
[RequireComponent(typeof(Mob))]
[RequireComponent(typeof(Rigidbody2D))]
public class SpitterController : MonoBehaviour
{
    [Header("Positioning")]
    [Min(0f)] public float movementSpeed = 2.2f;
    [Min(0f)] public float minimumRange = 4.5f;
    [Min(0f)] public float preferredRange = 6f;
    [Min(0f)] public float maximumRange = 7.5f;

    [Header("Attack")]
    [Min(0.05f)] public float warningDuration = 0.85f;
    [Min(0.05f)] public float shotCooldown = 2.4f;
    [Min(0f)] public float initialCooldown = 1.2f;
    [Min(0f)] public float projectileSpeed = 6f;
    [Min(0f)] public float projectileRange = 15f;
    [Min(0f)] public float projectileDamage = 0.6f;
    public GameObject projectilePrefab;

    private SpitterStateMachine stateMachine;
    private LineRenderer aimLine;
    private LineRenderer targetRing;
    private Material telegraphMaterial;
    private SpriteRenderer sourceRenderer;
    private AudioSource damageAudio;

    public SpitterState State => stateMachine != null ? stateMachine.State : SpitterState.Positioning;
    public bool AllowsCameraTeleport => State != SpitterState.Warning;

    public void SetPolymorphed(bool polymorphed)
    {
        if (aimLine) aimLine.enabled = false;
        if (targetRing) targetRing.enabled = false;
        if (!polymorphed)
            stateMachine = null;
    }

    public void SetSwitched(bool switched)
    {
        if (aimLine) aimLine.enabled = false;
        if (targetRing) targetRing.enabled = false;
        if (!switched)
            stateMachine = null;
    }

    private void Awake()
    {
        SpitterCalibration values = Calibration.Current.spitter;
        movementSpeed = values.movementSpeed;
        minimumRange = values.minimumRange;
        preferredRange = values.preferredRange;
        maximumRange = values.maximumRange;
        warningDuration = values.warningDuration;
        shotCooldown = values.shotCooldown;
        initialCooldown = values.initialCooldown;
        projectileSpeed = values.projectileSpeed;
        projectileRange = values.projectileRange;
        projectileDamage = values.projectileDamage;
        sourceRenderer = GetComponent<SpriteRenderer>();
        damageAudio = GetComponentInChildren<AudioSource>();
        CreateTelegraph();
    }

    public void Move(Rigidbody2D body, Transform target, SpriteRenderer renderer, float deltaTime,
        float movementMultiplier = 1f)
    {
        EnsureInitialized();
        SpitterStep step = stateMachine.Step(body.position, target.position, deltaTime,
            movementMultiplier);
        body.MovePosition(step.position);
        renderer.flipX = step.state == SpitterState.Warning
            ? step.lockedDirection.x < 0f
            : step.position.x > target.position.x;

        bool warning = step.state == SpitterState.Warning;
        aimLine.enabled = warning;
        targetRing.enabled = warning;
        if (warning)
            UpdateTelegraph(step.position, step.lockedDirection, step.lockedTarget);

        if (step.shouldFire)
            Fire(target, step.lockedDirection);
    }

    private void EnsureInitialized()
    {
        if (stateMachine != null)
            return;

        stateMachine = new SpitterStateMachine(
            movementSpeed,
            minimumRange,
            preferredRange,
            maximumRange,
            warningDuration,
            shotCooldown,
            initialCooldown);
    }

    private void Fire(Transform target, Vector2 direction)
    {
        if (!projectilePrefab)
            return;

        Vector3 spawnPosition = transform.position + (Vector3)(direction * 0.65f);
        GameObject shot = Instantiate(projectilePrefab, spawnPosition, Quaternion.identity, transform.parent);
        shot.GetComponent<SpitterProjectile>().Setup(
            target,
            direction,
            projectileSpeed,
            projectileRange,
            projectileDamage,
            damageAudio,
            GetComponentInChildren<Health>());
    }

    private void UpdateTelegraph(Vector2 start, Vector2 direction, Vector2 lockedTarget)
    {
        Vector3 end = start + direction * projectileRange;
        aimLine.SetPosition(0, start);
        aimLine.SetPosition(1, end);

        const int segments = 24;
        float radius = 0.34f + Mathf.Sin(Time.time * 14f) * 0.06f;
        for (int i = 0; i <= segments; i++)
        {
            float angle = i * Mathf.PI * 2f / segments;
            targetRing.SetPosition(i, (Vector3)lockedTarget + new Vector3(Mathf.Cos(angle), Mathf.Sin(angle)) * radius);
        }
    }

    private void CreateTelegraph()
    {
        telegraphMaterial = new Material(Shader.Find("Sprites/Default"));
        aimLine = CreateLine("Spit Warning", 2);
        aimLine.startWidth = 0.14f;
        aimLine.endWidth = 0.06f;
        aimLine.startColor = new Color(1f, 0.22f, 0.82f, 0.95f);
        aimLine.endColor = new Color(0.55f, 0.9f, 1f, 0.55f);

        targetRing = CreateLine("Spit Landing Marker", 25);
        targetRing.startWidth = targetRing.endWidth = 0.1f;
        targetRing.startColor = targetRing.endColor = new Color(1f, 0.3f, 0.86f, 1f);
    }

    private LineRenderer CreateLine(string objectName, int positionCount)
    {
        GameObject lineObject = new GameObject(objectName);
        lineObject.transform.SetParent(transform, false);
        LineRenderer line = lineObject.AddComponent<LineRenderer>();
        line.useWorldSpace = true;
        line.positionCount = positionCount;
        line.material = telegraphMaterial;
        line.numCapVertices = 3;
        line.numCornerVertices = 2;
        ChargerController.MatchMobSorting(line, sourceRenderer, 1);
        line.enabled = false;
        return line;
    }

    private void OnDestroy()
    {
        if (telegraphMaterial)
            Destroy(telegraphMaterial);
    }
}
