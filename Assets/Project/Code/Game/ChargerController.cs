using UnityEngine;

public enum ChargerState
{
    Approach,
    Warning,
    Charge,
    Recovery
}

public sealed class ChargerStateMachine
{
    private readonly float approachSpeed;
    private readonly float triggerDistance;
    private readonly float approachCooldown;
    private readonly float warningDuration;
    private readonly float chargeSpeed;
    private readonly float chargeDistance;
    private readonly float recoveryDuration;

    private float stateElapsed;
    private float approachElapsed;
    private float chargeRemaining;

    public ChargerState State { get; private set; }
    public Vector2 LockedDirection { get; private set; } = Vector2.right;
    public Vector2 WarningEnd { get; private set; }

    public ChargerStateMachine(
        float approachSpeed,
        float triggerDistance,
        float approachCooldown,
        float warningDuration,
        float chargeSpeed,
        float chargeDistance,
        float recoveryDuration)
    {
        this.approachSpeed = Mathf.Max(0f, approachSpeed);
        this.triggerDistance = Mathf.Max(0f, triggerDistance);
        this.approachCooldown = Mathf.Max(0f, approachCooldown);
        this.warningDuration = Mathf.Max(0.01f, warningDuration);
        this.chargeSpeed = Mathf.Max(0f, chargeSpeed);
        this.chargeDistance = Mathf.Max(0f, chargeDistance);
        this.recoveryDuration = Mathf.Max(0.01f, recoveryDuration);
        State = ChargerState.Approach;
    }

    public Vector2 Step(Vector2 currentPosition, Vector2 targetPosition, float deltaTime,
        float movementMultiplier = 1f)
    {
        float dt = Mathf.Max(0f, deltaTime);

        switch (State)
        {
            case ChargerState.Approach:
                approachElapsed += dt;
                if (approachElapsed >= approachCooldown &&
                    Vector2.Distance(currentPosition, targetPosition) <= triggerDistance)
                {
                    BeginWarning(currentPosition, targetPosition);
                    return currentPosition;
                }
                return Vector2.MoveTowards(currentPosition, targetPosition,
                    approachSpeed * Mathf.Clamp01(movementMultiplier) * dt);

            case ChargerState.Warning:
                stateElapsed += dt;
                if (stateElapsed >= warningDuration)
                    EnterState(ChargerState.Charge);
                return currentPosition;

            case ChargerState.Charge:
                float distance = Mathf.Min(chargeRemaining,
                    chargeSpeed * Mathf.Clamp01(movementMultiplier) * dt);
                currentPosition += LockedDirection * distance;
                chargeRemaining -= distance;
                if (chargeRemaining <= 0.001f)
                    EnterState(ChargerState.Recovery);
                return currentPosition;

            default:
                stateElapsed += dt;
                if (stateElapsed >= recoveryDuration)
                {
                    approachElapsed = 0f;
                    EnterState(ChargerState.Approach);
                }
                return currentPosition;
        }
    }

    public static float DamageMultiplier(ChargerState state)
    {
        if (state == ChargerState.Charge)
            return 2.5f;
        if (state == ChargerState.Recovery)
            return 0f;
        return 1f;
    }

    private void BeginWarning(Vector2 currentPosition, Vector2 targetPosition)
    {
        Vector2 towardTarget = targetPosition - currentPosition;
        LockedDirection = towardTarget.sqrMagnitude > 0.0001f ? towardTarget.normalized : Vector2.right;
        WarningEnd = currentPosition + LockedDirection * chargeDistance;
        chargeRemaining = chargeDistance;
        EnterState(ChargerState.Warning);
    }

    private void EnterState(ChargerState state)
    {
        State = state;
        stateElapsed = 0f;
    }
}

[DisallowMultipleComponent]
[RequireComponent(typeof(Mob))]
[RequireComponent(typeof(Rigidbody2D))]
public class ChargerController : MonoBehaviour
{
    [Header("Approach")]
    [Min(0f)] public float approachSpeed = 2.4f;
    [Min(0f)] public float triggerDistance = 6.5f;
    [Min(0f)] public float approachCooldown = 1.4f;

    [Header("Charge")]
    [Min(0.01f)] public float warningDuration = 1.05f;
    [Min(0f)] public float chargeSpeed = 15f;
    [Min(0f)] public float chargeDistance = 9f;
    [Min(0.01f)] public float recoveryDuration = 1.2f;

    private ChargerStateMachine stateMachine;
    private MobVisualFeedback visualFeedback;
    private DealDamage contactDamage;
    private float baseDamage;
    private LineRenderer warningLane;
    private LineRenderer targetRing;
    private TrailRenderer chargeTrail;
    private Material telegraphMaterial;
    private SpriteRenderer sourceRenderer;
    private ChargerState previousState;

    public ChargerState State => stateMachine != null ? stateMachine.State : ChargerState.Approach;
    public bool AllowsCameraTeleport => State == ChargerState.Approach;

    public void SetPolymorphed(bool polymorphed)
    {
        if (warningLane) warningLane.enabled = false;
        if (targetRing) targetRing.enabled = false;
        if (chargeTrail) chargeTrail.enabled = false;
        if (!polymorphed)
        {
            stateMachine = null;
            if (contactDamage)
                contactDamage.damage = baseDamage;
        }
    }

    public void SetSwitched(bool switched)
    {
        if (warningLane) warningLane.enabled = false;
        if (targetRing) targetRing.enabled = false;
        if (chargeTrail) chargeTrail.enabled = false;
        stateMachine = null;
        previousState = ChargerState.Approach;
        visualFeedback?.SetChargerState(ChargerState.Approach);
        if (contactDamage)
            contactDamage.damage = baseDamage;
    }

    private void Awake()
    {
        ChargerCalibration values = Calibration.Current.charger;
        approachSpeed = values.approachSpeed;
        triggerDistance = values.triggerDistance;
        approachCooldown = values.approachCooldown;
        warningDuration = values.warningDuration;
        chargeSpeed = values.chargeSpeed;
        chargeDistance = values.chargeDistance;
        recoveryDuration = values.recoveryDuration;
        visualFeedback = GetComponent<MobVisualFeedback>();
        sourceRenderer = GetComponent<SpriteRenderer>();
        CreateTelegraph();
    }

    public void Move(Rigidbody2D body, Transform target, SpriteRenderer renderer, float deltaTime,
        float movementMultiplier = 1f)
    {
        EnsureInitialized();
        Vector2 nextPosition = stateMachine.Step(body.position, target.position, deltaTime,
            movementMultiplier);
        body.MovePosition(nextPosition);

        bool facingLeft = State == ChargerState.Warning || State == ChargerState.Charge
            ? stateMachine.LockedDirection.x < 0f
            : nextPosition.x > target.position.x;
        renderer.flipX = facingLeft;

        if (State != previousState)
            HandleStateChanged();
    }

    private void EnsureInitialized()
    {
        if (stateMachine != null)
            return;

        stateMachine = new ChargerStateMachine(
            approachSpeed,
            triggerDistance,
            approachCooldown,
            warningDuration,
            chargeSpeed,
            chargeDistance,
            recoveryDuration);
        previousState = stateMachine.State;

        contactDamage = GetComponentInChildren<DealDamage>();
        if (contactDamage)
            baseDamage = contactDamage.damage;
        visualFeedback?.SetChargerState(previousState);
    }

    private void HandleStateChanged()
    {
        previousState = State;
        visualFeedback?.SetChargerState(State);

        if (contactDamage)
            contactDamage.damage = baseDamage * ChargerStateMachine.DamageMultiplier(State);

        bool warning = State == ChargerState.Warning;
        warningLane.enabled = warning;
        targetRing.enabled = warning;

        bool charging = State == ChargerState.Charge;
        chargeTrail.enabled = charging;
        if (charging)
            chargeTrail.Clear();
    }

    private void Update()
    {
        if (stateMachine == null || State != ChargerState.Warning)
            return;

        Vector3 start = transform.position;
        Vector3 end = stateMachine.WarningEnd;
        start.z = end.z = transform.position.z;
        warningLane.SetPosition(0, start);
        warningLane.SetPosition(1, end);

        const int segments = 24;
        float pulseRadius = 0.48f + Mathf.Sin(Time.time * 12f) * 0.08f;
        for (int i = 0; i <= segments; i++)
        {
            float angle = i * Mathf.PI * 2f / segments;
            targetRing.SetPosition(i, end + new Vector3(Mathf.Cos(angle), Mathf.Sin(angle)) * pulseRadius);
        }
    }

    private void CreateTelegraph()
    {
        Shader shader = Shader.Find("Sprites/Default");
        telegraphMaterial = new Material(shader);

        warningLane = CreateLine("Locked Charge Lane", 2);
        warningLane.startWidth = 0.42f;
        warningLane.endWidth = 0.24f;
        warningLane.startColor = new Color(0.2f, 0.95f, 1f, 0.82f);
        warningLane.endColor = new Color(0.7f, 0.45f, 1f, 0.52f);

        targetRing = CreateLine("Charge Target", 25);
        targetRing.loop = false;
        targetRing.startWidth = targetRing.endWidth = 0.12f;
        targetRing.startColor = targetRing.endColor = new Color(0.3f, 1f, 1f, 1f);

        chargeTrail = gameObject.AddComponent<TrailRenderer>();
        chargeTrail.material = telegraphMaterial;
        chargeTrail.time = 0.28f;
        chargeTrail.minVertexDistance = 0.08f;
        chargeTrail.widthCurve = AnimationCurve.Linear(0f, 1.1f, 1f, 0f);
        chargeTrail.colorGradient = CreateTrailGradient();
        MatchMobSorting(chargeTrail, sourceRenderer, 0);
        chargeTrail.enabled = false;
    }

    private LineRenderer CreateLine(string objectName, int positionCount)
    {
        GameObject lineObject = new GameObject(objectName);
        lineObject.transform.SetParent(transform, false);
        LineRenderer line = lineObject.AddComponent<LineRenderer>();
        line.useWorldSpace = true;
        line.positionCount = positionCount;
        line.material = telegraphMaterial;
        line.textureMode = LineTextureMode.Tile;
        line.numCapVertices = 3;
        line.numCornerVertices = 2;
        MatchMobSorting(line, sourceRenderer, 1);
        line.enabled = false;
        return line;
    }

    public static void MatchMobSorting(Renderer effect, SpriteRenderer mobRenderer, int orderOffset)
    {
        effect.sortingLayerID = mobRenderer.sortingLayerID;
        effect.sortingOrder = mobRenderer.sortingOrder + orderOffset;
    }

    private static Gradient CreateTrailGradient()
    {
        Gradient gradient = new Gradient();
        gradient.SetKeys(
            new[]
            {
                new GradientColorKey(new Color(0.25f, 1f, 1f), 0f),
                new GradientColorKey(new Color(0.35f, 0.55f, 1f), 0.55f),
                new GradientColorKey(new Color(0.5f, 0.15f, 0.85f), 1f)
            },
            new[]
            {
                new GradientAlphaKey(0.9f, 0f),
                new GradientAlphaKey(0f, 1f)
            });
        return gradient;
    }

    private void OnDestroy()
    {
        if (telegraphMaterial)
            Destroy(telegraphMaterial);
    }
}
