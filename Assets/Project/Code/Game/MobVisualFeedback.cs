using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(SpriteRenderer))]
public class MobVisualFeedback : MonoBehaviour
{
    public struct VisualPose
    {
        public Vector3 localPosition;
        public Vector3 localScale;
        public float rotationDegrees;
        public float alpha;

        public VisualPose(Vector3 position, Vector3 scale, float rotation, float poseAlpha)
        {
            localPosition = position;
            localScale = scale;
            rotationDegrees = rotation;
            alpha = poseAlpha;
        }
    }

    [Header("Movement")]
    [Min(0f)] public float bobAmount = 0.06f;
    [Min(0f)] public float squashAmount = 0.05f;
    [Min(0.1f)] public float movementFrequency = 7f;
    public Sprite[] walkFrames;
    [Min(0.1f)] public float walkFramesPerSecond = 6f;

    [Header("Feedback")]
    [Min(0.01f)] public float hitFlashDuration = 0.1f;
    [Min(0.01f)] public float deathDuration = 0.32f;
    public bool elite;

    [Header("Palette")]
    public Shader paletteShader;
    [Range(-180f, 180f)] public float hueShiftDegrees;
    [Range(0f, 2f)] public float paletteSaturation = 1f;

    private SpriteRenderer sourceRenderer;
    private SpriteRenderer visualRenderer;
    private SpriteRenderer eliteHalo;
    private SpriteRenderer switchedMarker;
    private Health health;
    private Color baseColor;
    private Color flashColor;
    private float phaseOffset;
    private float flashRemaining;
    private float deathElapsed;
    private float deathDirection;
    private float previousHP;
    private bool dying;
    private ChargerState chargerState = ChargerState.Approach;
    private Material paletteMaterial;
    private bool controlFrozen;
    private bool polymorphed;
    private bool switched;
    private Sprite normalSprite;
    private Material normalMaterial;
    private float polymorphScale = 1f;
    private Sprite[] overrideFrames;
    private Sprite[] deathFrames;
    private float overrideStartedAt;
    private float overrideFramesPerSecond = 8f;
    private float overrideEndsAt;
    private float deathFramesPerSecond = 4f;
    private bool overrideLoops;

    public void SetControlFrozen(bool frozen) => controlFrozen = frozen;

    public void SetTint(Color color)
    {
        baseColor = color;
        if (sourceRenderer) sourceRenderer.color = color;
        if (visualRenderer && !dying) visualRenderer.color = color;
    }

    public void PlayFrames(Sprite[] frames, float framesPerSecond, bool loop)
    {
        if (frames == null || frames.Length == 0)
            return;

        overrideFrames = frames;
        overrideFramesPerSecond = Mathf.Max(.1f, framesPerSecond);
        overrideStartedAt = Time.time;
        overrideLoops = loop;
        overrideEndsAt = loop
            ? float.PositiveInfinity
            : Time.time + frames.Length / overrideFramesPerSecond;
    }

    public void ClearFrames()
    {
        if (dying)
            return;
        overrideFrames = null;
        overrideLoops = false;
        overrideEndsAt = 0f;
    }

    public void SetDeathAnimation(Sprite[] frames, float framesPerSecond)
    {
        deathFrames = frames;
        deathFramesPerSecond = Mathf.Max(.1f, framesPerSecond);
    }

    public void SetSwitched(bool value)
    {
        switched = value;
        if (switched && !switchedMarker)
            CreateSwitchedMarker();
        if (switchedMarker)
            switchedMarker.enabled = switched;
    }

    public void SetPolymorphed(Sprite sheepSprite, bool sheep, float scale)
    {
        polymorphed = sheep;
        polymorphScale = sheep ? Mathf.Max(.01f, scale) : 1f;
        if (!visualRenderer)
            return;

        visualRenderer.sprite = sheep && sheepSprite ? sheepSprite : normalSprite;
        visualRenderer.sharedMaterial = sheep ? sourceRenderer.sharedMaterial : normalMaterial;
        visualRenderer.color = Color.white;
        visualRenderer.transform.localPosition = Vector3.zero;
        visualRenderer.transform.localScale = Vector3.one;
        visualRenderer.transform.localRotation = Quaternion.identity;
        if (eliteHalo)
            eliteHalo.enabled = !sheep;
    }

    public static VisualPose EvaluateMovement(float phase, float bob, float squash)
    {
        float wave = Mathf.Sin(phase);
        float bounce = Mathf.Abs(wave);
        return new VisualPose(
            new Vector3(0f, bounce * bob, 0f),
            new Vector3(1f + bounce * squash, 1f - bounce * squash, 1f),
            0f,
            1f);
    }

    public static int CalculateWalkFrameIndex(float time, int frameCount, float framesPerSecond)
    {
        if (frameCount <= 0)
            return 0;

        return Mathf.FloorToInt(Mathf.Max(0f, time) * Mathf.Max(0.1f, framesPerSecond)) % frameCount;
    }

    public static VisualPose EvaluateDeath(float progress, float direction)
    {
        float t = Mathf.Clamp01(progress);
        float eased = 1f - (1f - t) * (1f - t);
        float scale = Mathf.Lerp(1f, 0.1f, t);
        return new VisualPose(
            new Vector3(0f, 0.24f * eased, 0f),
            new Vector3(scale, scale, 1f),
            28f * t * Mathf.Sign(direction),
            1f - t);
    }

    public static void HideRenderers(Transform root)
    {
        if (!root)
            return;

        foreach (SpriteRenderer renderer in root.GetComponentsInChildren<SpriteRenderer>())
            renderer.enabled = false;
    }

    public void SetChargerState(ChargerState state)
    {
        chargerState = state;
    }

    private void Awake()
    {
        sourceRenderer = GetComponent<SpriteRenderer>();
        CreateVisualRenderer();

        health = GetComponentInChildren<Health>();
        if (health)
        {
            previousHP = health.currentHP;
            health.deathDelay = Mathf.Max(health.deathDelay, deathDuration);
            health.OnHPChanged += HandleHPChanged;
            health.OnDeath += HandleDeath;
        }

        phaseOffset = Mathf.Abs(GetInstanceID() % 1000) * 0.013f;
        deathDirection = (GetInstanceID() & 1) == 0 ? 1f : -1f;
    }

    private void CreateVisualRenderer()
    {
        GameObject visual = new GameObject("Mob Visual");
        visual.transform.SetParent(transform, false);
        visualRenderer = visual.AddComponent<SpriteRenderer>();
        CopyRenderer(sourceRenderer, visualRenderer);
        ApplyPaletteMaterial();
        normalSprite = visualRenderer.sprite;
        normalMaterial = visualRenderer.sharedMaterial;
        baseColor = sourceRenderer.color;
        flashColor = baseColor.grayscale > 0.8f ? new Color(1f, 0.25f, 0.35f, baseColor.a) : Color.white;
        sourceRenderer.enabled = false;

        if (!elite)
            return;

        GameObject halo = new GameObject("Elite Halo");
        halo.transform.SetParent(transform, false);
        eliteHalo = halo.AddComponent<SpriteRenderer>();
        CopyRenderer(sourceRenderer, eliteHalo);
        eliteHalo.color = new Color(0.15f, 0.85f, 1f, 0.28f);
        DrawOrder.Put(eliteHalo, DrawOrder.Mobs, visualRenderer.sortingOrder - 1);
    }

    private void CreateSwitchedMarker()
    {
        HeroCalibration values = Calibration.Current.Hero("Politician");
        GameObject marker = new GameObject("Switched Side Rosette");
        marker.transform.SetParent(transform, false);
        marker.transform.localPosition = Vector3.up * values.switchedMarkerOffsetY;
        marker.transform.localScale = Vector3.one * values.switchedMarkerScale;
        switchedMarker = marker.AddComponent<SpriteRenderer>();
        switchedMarker.sprite = Resources.Load<Sprite>("HeroPerks/PoliticianRosette");
        DrawOrder.Put(switchedMarker, DrawOrder.Mobs, visualRenderer.sortingOrder + 2);
    }

    private void ApplyPaletteMaterial()
    {
        if (Mathf.Approximately(hueShiftDegrees, 0f) && Mathf.Approximately(paletteSaturation, 1f))
            return;

        Shader shader = paletteShader ? paletteShader : Shader.Find("SpaceDibeblos/HueShiftSprite");
        if (!shader)
            return;

        paletteMaterial = new Material(shader);
        paletteMaterial.SetFloat("_HueShift", hueShiftDegrees);
        paletteMaterial.SetFloat("_Saturation", paletteSaturation);
        visualRenderer.sharedMaterial = paletteMaterial;
    }

    private static void CopyRenderer(SpriteRenderer source, SpriteRenderer destination)
    {
        destination.sprite = source.sprite;
        destination.sharedMaterial = source.sharedMaterial;
        destination.color = source.color;
        destination.flipX = source.flipX;
        destination.flipY = source.flipY;
        destination.drawMode = source.drawMode;
        destination.size = source.size;
        destination.maskInteraction = source.maskInteraction;
        destination.spriteSortPoint = source.spriteSortPoint;
        destination.sortingLayerID = source.sortingLayerID;
        destination.sortingOrder = source.sortingOrder;
    }

    private void HandleHPChanged(float currentHP)
    {
        if (!dying && currentHP < previousHP)
            flashRemaining = hitFlashDuration;
        previousHP = currentHP;
    }

    private void HandleDeath()
    {
        if (dying)
            return;

        dying = true;
        visualRenderer.color = flashColor;
        if (switchedMarker) switchedMarker.enabled = false;

        if (health)
            HideRenderers(health.transform);

        foreach (Collider2D mobCollider in GetComponentsInChildren<Collider2D>())
            mobCollider.enabled = false;

        Rigidbody2D body = GetComponent<Rigidbody2D>();
        if (body)
            body.simulated = false;

        foreach (MonoBehaviour behaviour in GetComponentsInChildren<MonoBehaviour>())
        {
            if (behaviour != this)
                behaviour.enabled = false;
        }
    }

    private void Update()
    {
        if (!visualRenderer)
            return;

        visualRenderer.flipX = sourceRenderer.flipX;

        if (dying)
        {
            deathElapsed += Time.deltaTime;
            UpdateDeathFrame();
            ApplyPose(EvaluateDeath(deathElapsed / deathDuration, deathDirection));
            return;
        }

        if (polymorphed)
        {
            VisualPose pose = EvaluateMovement(Time.time * 3.5f + phaseOffset,
                bobAmount * .45f * polymorphScale, squashAmount * .5f);
            pose.localScale = Vector3.Scale(pose.localScale,
                new Vector3(polymorphScale, polymorphScale, 1f));
            ApplyPose(pose);
            visualRenderer.color = Color.white;
            ApplySwitchedTint();
            return;
        }

        ApplyPose(EvaluateMovement(Time.time * movementFrequency + phaseOffset, bobAmount, squashAmount));
        UpdateVisualFrame();
        UpdateHitFlash();
        ApplyChargerState();
        if (controlFrozen)
            visualRenderer.color = Color.Lerp(visualRenderer.color,
                new Color(0.15f, 0.75f, 1f, baseColor.a), 0.78f);
        ApplySwitchedTint();
        UpdateEliteHalo();
    }

    private void ApplySwitchedTint()
    {
        if (!switched)
            return;
        HeroCalibration values = Calibration.Current.Hero("Politician");
        Color tint = new Color32((byte)values.switchedTintRed, (byte)values.switchedTintGreen,
            (byte)values.switchedTintBlue, 255);
        tint.a = baseColor.a;
        visualRenderer.color = Color.Lerp(visualRenderer.color, tint, values.switchedTintStrength);
    }

    private void ApplyChargerState()
    {
        if (chargerState == ChargerState.Warning)
        {
            float pulse = 0.35f + (Mathf.Sin(Time.time * 15f) + 1f) * 0.3f;
            visualRenderer.color = Color.Lerp(visualRenderer.color, new Color(1f, 0.92f, 0.25f, baseColor.a), pulse);
            return;
        }

        if (chargerState == ChargerState.Charge)
        {
            visualRenderer.color = Color.Lerp(visualRenderer.color, new Color(1f, 0.38f, 0.12f, baseColor.a), 0.35f);
            visualRenderer.transform.localRotation = Quaternion.Euler(0f, 0f, visualRenderer.flipX ? 9f : -9f);
            return;
        }

        if (chargerState == ChargerState.Recovery)
        {
            visualRenderer.color = Color.Lerp(baseColor, new Color(0.42f, 0.38f, 0.52f, baseColor.a), 0.65f);
            visualRenderer.transform.localScale = new Vector3(1.12f, 0.72f, 1f);
            visualRenderer.transform.localRotation = Quaternion.Euler(0f, 0f, visualRenderer.flipX ? -12f : 12f);
        }
    }

    private void UpdateVisualFrame()
    {
        if (overrideFrames != null && overrideFrames.Length > 0)
        {
            if (!overrideLoops && Time.time >= overrideEndsAt)
                ClearFrames();
            else
            {
                float elapsed = Mathf.Max(0f, Time.time - overrideStartedAt);
                int index = overrideLoops
                    ? CalculateWalkFrameIndex(elapsed, overrideFrames.Length, overrideFramesPerSecond)
                    : Mathf.Min(overrideFrames.Length - 1,
                        Mathf.FloorToInt(elapsed * overrideFramesPerSecond));
                SetFrame(overrideFrames[index]);
                return;
            }
        }

        if (walkFrames == null || walkFrames.Length == 0)
            return;

        Sprite frame = walkFrames[CalculateWalkFrameIndex(Time.time + phaseOffset, walkFrames.Length, walkFramesPerSecond)];
        SetFrame(frame);
    }

    private void UpdateDeathFrame()
    {
        if (deathFrames == null || deathFrames.Length == 0)
            return;
        int index = Mathf.Min(deathFrames.Length - 1,
            Mathf.FloorToInt(deathElapsed * deathFramesPerSecond));
        SetFrame(deathFrames[index]);
    }

    private void SetFrame(Sprite frame)
    {
        if (!frame)
            return;
        visualRenderer.sprite = frame;
        if (eliteHalo) eliteHalo.sprite = frame;
    }

    private void ApplyPose(VisualPose pose)
    {
        visualRenderer.transform.localPosition = pose.localPosition;
        visualRenderer.transform.localScale = pose.localScale;
        visualRenderer.transform.localRotation = Quaternion.Euler(0f, 0f, pose.rotationDegrees);
        Color color = visualRenderer.color;
        color.a = baseColor.a * pose.alpha;
        visualRenderer.color = color;

        if (eliteHalo)
        {
            eliteHalo.transform.localPosition = pose.localPosition;
            eliteHalo.transform.localScale = pose.localScale * 1.12f;
            eliteHalo.transform.localRotation = visualRenderer.transform.localRotation;
            Color haloColor = eliteHalo.color;
            haloColor.a = 0.28f * pose.alpha;
            eliteHalo.color = haloColor;
        }
    }

    private void UpdateHitFlash()
    {
        if (flashRemaining <= 0f)
        {
            visualRenderer.color = baseColor;
            return;
        }

        flashRemaining = Mathf.Max(0f, flashRemaining - Time.deltaTime);
        float strength = flashRemaining / hitFlashDuration;
        visualRenderer.color = Color.Lerp(baseColor, flashColor, strength);
    }

    private void UpdateEliteHalo()
    {
        if (!eliteHalo)
            return;

        float pulse = 1.12f + Mathf.Sin(Time.time * 5f + phaseOffset) * 0.06f;
        eliteHalo.transform.localScale = new Vector3(pulse, pulse, 1f);
        eliteHalo.flipX = visualRenderer.flipX;
    }

    private void OnDestroy()
    {
        if (paletteMaterial)
            Destroy(paletteMaterial);

        if (!health)
            return;

        health.OnHPChanged -= HandleHPChanged;
        health.OnDeath -= HandleDeath;
    }
}
