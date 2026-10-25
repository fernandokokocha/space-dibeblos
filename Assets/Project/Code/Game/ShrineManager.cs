using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class ShrineManager : MonoBehaviour
{
    private Transform player;
    private Transform mobsContainer;
    private Transform gemsXPContainer;
    private Timer timer;
    private Camera worldCamera;
    private Canvas canvas;
    private XP xp;
    private ShrineTypeDeck typeDeck;
    private int spawnedThrough = -1;
    private GameObject activeShrine;
    private ShrineGuard activeGuard;
    private ShrineType activeType;
    private TextMeshProUGUI banner;
    private TextMeshProUGUI reward;
    private TextMeshProUGUI arrow;
    private TextMeshProUGUI effects;
    private AudioSource audioSource;
    private Coroutine bannerRoutine;
    private Coroutine rewardRoutine;

    public void Initialize(Transform player, Transform mobsContainer, Transform gemsXPContainer, Timer timer, Canvas canvas)
    {
        this.player = player;
        this.mobsContainer = mobsContainer;
        this.gemsXPContainer = gemsXPContainer;
        this.timer = timer;
        this.canvas = canvas;
        worldCamera = canvas && canvas.worldCamera ? canvas.worldCamera : Camera.main;
        xp = player ? player.GetComponent<XP>() : null;
        typeDeck = new ShrineTypeDeck();
        ShrineEffectRuntime.Reset();
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.spatialBlend = 0f;
        CreateHud();
    }

    private void Update()
    {
        float elapsed = timer ? timer.PrecisePlayTime : Time.timeSinceLevelLoad;
        int due = ShrineSchedule.SpawnIndexAt(elapsed);
        while (spawnedThrough < due && spawnedThrough + 1 < ShrineSettings.SpawnCount)
        {
            spawnedThrough++;
            SpawnShrine(typeDeck.Draw(Random.Range(0, int.MaxValue)));
        }

        UpdateArrow();
        UpdateEffects();
    }

    private void OnDestroy()
    {
        ShrineEffectRuntime.Reset();
    }

    private void SpawnShrine(ShrineType type)
    {
        if (activeShrine)
            Destroy(activeShrine);

        activeType = type;
        Vector3 position = ShrineSpawnPosition(player.position, worldCamera, Random.insideUnitCircle.normalized);
        activeShrine = new GameObject($"Shrine of {DisplayName(type)}");
        activeShrine.transform.SetParent(mobsContainer, true);
        activeShrine.transform.position = position;

        ShrineModel model = activeShrine.AddComponent<ShrineModel>();
        model.Build(type);
        activeGuard = CreateGuard(activeShrine.transform, type);
        activeGuard.OnDefeated += ClaimActiveShrine;

        RunTelemetryRecorder.Active?.RecordShrineSpawned(type);
        ShowBanner($"A Shrine of {DisplayName(type)} has appeared!");
        PlayChime(false);
    }

    private ShrineGuard CreateGuard(Transform shrine, ShrineType type)
    {
        GameObject guardObject = new GameObject("Shrine Guard");
        guardObject.tag = "Mob";
        guardObject.layer = LayerMask.NameToLayer("Mobs");
        guardObject.transform.SetParent(shrine, false);
        guardObject.transform.localPosition = new Vector3(1.35f, 0f, 0f);

        Rigidbody2D body = guardObject.AddComponent<Rigidbody2D>();
        body.bodyType = RigidbodyType2D.Kinematic;
        body.constraints = RigidbodyConstraints2D.FreezeAll;

        SpriteRenderer renderer = guardObject.AddComponent<SpriteRenderer>();
        renderer.sprite = ShrineArt.WhiteSprite;
        renderer.color = new Color(0.34f, 0.12f, 0.48f);
        renderer.sortingLayerName = "Mob";
        renderer.sortingOrder = 2;
        guardObject.transform.localScale = new Vector3(0.72f, 1.05f, 1f);

        GameObject healthObject = new GameObject("Health");
        healthObject.transform.SetParent(guardObject.transform, false);
        Health health = healthObject.AddComponent<Health>();
        health.deathDelay = 0f;
        health.SetMaxHP(ShrineSettings.GuardHP);

        GameObject hitbox = new GameObject("MobsToPlayerCollider");
        hitbox.tag = "MobsToPlayer";
        hitbox.layer = LayerMask.NameToLayer("MobsToPlayerCollider");
        hitbox.transform.SetParent(guardObject.transform, false);
        BoxCollider2D collider = hitbox.AddComponent<BoxCollider2D>();
        collider.size = new Vector2(1f, 1f);

        ShrineGuard guard = guardObject.AddComponent<ShrineGuard>();
        guard.Setup(player, health, type);
        return guard;
    }

    private void ClaimActiveShrine()
    {
        if (!activeShrine || !activeGuard)
            return;

        RunTelemetryRecorder.Active?.RecordShrineClaimed(activeType);
        ApplyEffect(activeType);
        activeShrine.GetComponent<ShrineModel>().Spend();
        ShowReward(DisplayName(activeType).ToUpperInvariant() + "!");
        PlayChime(true);
        StartCoroutine(RewardBurst(activeShrine.transform.position, player.position));
        StartCoroutine(FadeSpentShrine(activeShrine));
        activeGuard = null;
    }

    private void ApplyEffect(ShrineType type)
    {
        switch (type)
        {
            case ShrineType.Magnet:
                ShrineEffects.Magnetize(gemsXPContainer
                    ? gemsXPContainer.GetComponentsInChildren<GemXP>(true)
                    : FindObjectsOfType<GemXP>(), player);
                break;
            case ShrineType.FreeLevel:
                if (xp) xp.GrantFreeLevelUp();
                break;
            case ShrineType.Frenzy:
                ShrineEffectRuntime.StartFrenzy();
                break;
            case ShrineType.Freeze:
                ShrineEffectRuntime.StartFreeze();
                break;
            case ShrineType.Bomb:
                ShrineEffects.Detonate(VisibleMobHealth());
                break;
        }
    }

    private IEnumerable<Health> VisibleMobHealth()
    {
        var result = new List<Health>();
        foreach (Mob mob in FindObjectsOfType<Mob>())
        {
            if (!mob || !mob.myHealth) continue;
            if (IsOnScreen(mob.transform.position)) result.Add(mob.myHealth);
        }
        return result;
    }

    private bool IsOnScreen(Vector3 position)
    {
        Vector3 viewport = worldCamera.WorldToViewportPoint(position);
        return viewport.z > 0f && viewport.x >= 0f && viewport.x <= 1f && viewport.y >= 0f && viewport.y <= 1f;
    }

    public static Vector3 ShrineSpawnPosition(Vector3 playerPosition, Camera camera, Vector2 direction)
    {
        if (!camera) return playerPosition + (Vector3)(direction.normalized * 20f);
        if (direction.sqrMagnitude < 0.001f) direction = Vector2.right;

        float depth = Mathf.Abs(playerPosition.z - camera.transform.position.z);
        Vector3 bottom = camera.ViewportToWorldPoint(new Vector3(0.5f, 0f, depth));
        Vector3 top = camera.ViewportToWorldPoint(new Vector3(0.5f, 1f, depth));
        float screenHeight = Vector3.Distance(bottom, top);
        return playerPosition + (Vector3)(direction.normalized * screenHeight * ShrineSettings.SpawnDistanceScreens);
    }

    private void CreateHud()
    {
        if (!canvas) return;
        banner = CreateText("Shrine Banner", new Vector2(0f, -72f), new Vector2(780f, 80f), 34f, TextAlignmentOptions.Center);
        reward = CreateText("Shrine Reward", Vector2.zero, new Vector2(700f, 120f), 48f, TextAlignmentOptions.Center);
        arrow = CreateText("Shrine Arrow", Vector2.zero, new Vector2(130f, 80f), 34f, TextAlignmentOptions.Center);
        effects = CreateText("Shrine Effects", new Vector2(-22f, -22f), new Vector2(300f, 110f), 25f, TextAlignmentOptions.TopRight);
        banner.gameObject.SetActive(false);
        reward.gameObject.SetActive(false);
        arrow.gameObject.SetActive(false);
        effects.gameObject.SetActive(false);
    }

    private TextMeshProUGUI CreateText(string name, Vector2 position, Vector2 size, float fontSize, TextAlignmentOptions alignment)
    {
        GameObject textObject = new GameObject(name, typeof(RectTransform));
        textObject.transform.SetParent(canvas.transform, false);
        RectTransform rect = textObject.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = name == "Shrine Effects" ? Vector2.one : new Vector2(0.5f, name == "Shrine Banner" ? 1f : 0.5f);
        rect.pivot = name == "Shrine Effects" ? Vector2.one : new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        TextMeshProUGUI text = textObject.AddComponent<TextMeshProUGUI>();
        text.fontSize = fontSize;
        text.fontStyle = FontStyles.Bold;
        text.alignment = alignment;
        text.enableWordWrapping = false;
        text.outlineWidth = 0.22f;
        text.color = new Color(1f, 0.93f, 0.45f);
        return text;
    }

    private void ShowBanner(string message)
    {
        if (!banner) return;
        if (bannerRoutine != null) StopCoroutine(bannerRoutine);
        bannerRoutine = StartCoroutine(ShowTemporarily(banner, message, ShrineSettings.BannerDuration));
    }

    private void ShowReward(string message)
    {
        if (!reward) return;
        if (rewardRoutine != null) StopCoroutine(rewardRoutine);
        rewardRoutine = StartCoroutine(ShowTemporarily(reward, message, ShrineSettings.RewardTextDuration));
    }

    private static IEnumerator ShowTemporarily(TMP_Text label, string message, float duration)
    {
        label.text = message;
        label.gameObject.SetActive(true);
        yield return new WaitForSeconds(duration);
        if (label) label.gameObject.SetActive(false);
    }

    private void UpdateArrow()
    {
        if (!arrow || !activeGuard || !activeShrine || !worldCamera)
        {
            if (arrow) arrow.gameObject.SetActive(false);
            return;
        }

        Vector3 viewport = worldCamera.WorldToViewportPoint(activeShrine.transform.position);
        bool onScreen = viewport.z > 0f && viewport.x > 0.06f && viewport.x < 0.94f && viewport.y > 0.09f && viewport.y < 0.91f;
        arrow.gameObject.SetActive(!onScreen);
        if (onScreen) return;

        Vector2 fromCenter = new Vector2(viewport.x - 0.5f, viewport.y - 0.5f);
        if (viewport.z < 0f) fromCenter = -fromCenter;
        Vector2 edge = new Vector2(Mathf.Clamp(viewport.x, 0.07f, 0.93f), Mathf.Clamp(viewport.y, 0.1f, 0.9f));
        RectTransform rect = arrow.rectTransform;
        rect.anchorMin = rect.anchorMax = edge;
        rect.anchoredPosition = Vector2.zero;
        rect.localEulerAngles = new Vector3(0f, 0f, Vector2.SignedAngle(Vector2.up, fromCenter));
        arrow.text = "▲\n" + IconLetter(activeType);
        arrow.color = ShrineArt.ColorFor(activeType);
    }

    private void UpdateEffects()
    {
        if (!effects) return;
        string text = "";
        if (ShrineEffectRuntime.FrenzyActive)
            text += $"☕ FRENZY  {Mathf.CeilToInt(ShrineEffectRuntime.FrenzySecondsLeft)}s";
        if (ShrineEffectRuntime.IsFrozen)
        {
            if (text.Length > 0) text += "\n";
            text += $"❄ FREEZE  {Mathf.CeilToInt(ShrineEffectRuntime.FreezeSecondsLeft)}s";
        }
        effects.text = text;
        effects.gameObject.SetActive(text.Length > 0);
    }

    private IEnumerator RewardBurst(Vector3 start, Vector3 end)
    {
        GameObject burst = ShrineArt.CreatePart("Reward Burst", start, new Vector2(0.45f, 0.45f), Color.white, null, 8);
        float elapsed = 0f;
        const float duration = 0.45f;
        while (elapsed < duration && burst)
        {
            elapsed += Time.deltaTime;
            burst.transform.position = Vector3.Lerp(start, end, elapsed / duration);
            burst.transform.localScale = Vector3.one * (0.45f + elapsed * 1.8f);
            yield return null;
        }
        if (burst) Destroy(burst);
    }

    private IEnumerator FadeSpentShrine(GameObject shrine)
    {
        yield return new WaitForSeconds(ShrineSettings.SpentFadeDelay);
        if (!shrine) yield break;
        SpriteRenderer[] renderers = shrine.GetComponentsInChildren<SpriteRenderer>();
        float elapsed = 0f;
        while (elapsed < ShrineSettings.SpentFadeDuration && shrine)
        {
            elapsed += Time.deltaTime;
            float alpha = 1f - elapsed / ShrineSettings.SpentFadeDuration;
            foreach (SpriteRenderer renderer in renderers)
            {
                if (!renderer) continue;
                Color color = renderer.color;
                color.a = alpha;
                renderer.color = color;
            }
            yield return null;
        }
        if (shrine)
        {
            if (activeShrine == shrine) activeShrine = null;
            Destroy(shrine);
        }
    }

    private void PlayChime(bool claimed)
    {
        AudioClip clip = ShrineArt.CreateChime(claimed);
        audioSource.pitch = 1f;
        audioSource.PlayOneShot(clip, 0.45f);
        Destroy(clip, clip.length + 0.1f);
    }

    public static string DisplayName(ShrineType type) => type == ShrineType.FreeLevel ? "Free Level-Up" : type.ToString();
    private static string IconLetter(ShrineType type) => type == ShrineType.FreeLevel ? "LV" : type.ToString().Substring(0, 1).ToUpperInvariant();
}

public sealed class ShrineGuard : MonoBehaviour
{
    public event System.Action OnDefeated;

    private Transform player;
    private Health health;
    private ShrineType type;
    private float cooldown;
    private SpriteRenderer healthFill;
    private float warningLeft;
    private Vector2 lockedDirection;
    private LineRenderer aimLine;

    public void Setup(Transform player, Health health, ShrineType type)
    {
        this.player = player;
        this.health = health;
        this.type = type;
        cooldown = ShrineSettings.GuardInitialDelay;
        health.OnDeath += Defeated;
        health.OnHPChanged += UpdateHealth;
        CreateHealthBar();
        CreateAimLine();
        UpdateHealth(health.currentHP);
    }

    private void Update()
    {
        if (!player || !health || ShrineEffectRuntime.IsFrozen)
        {
            if (aimLine) aimLine.enabled = false;
            return;
        }

        if (warningLeft > 0f)
        {
            warningLeft -= Time.deltaTime;
            aimLine.enabled = true;
            aimLine.SetPosition(0, transform.position);
            aimLine.SetPosition(1, transform.position + (Vector3)(lockedDirection * ShrineSettings.GuardProjectileRange));
            if (warningLeft <= 0f)
            {
                aimLine.enabled = false;
                Fire();
                cooldown = ShrineSettings.GuardFireInterval;
            }
            return;
        }

        cooldown -= Time.deltaTime;
        Vector2 offset = player.position - transform.position;
        if (cooldown <= 0f && offset.magnitude <= ShrineSettings.GuardRange)
        {
            lockedDirection = offset.sqrMagnitude > 0.001f ? offset.normalized : Vector2.left;
            warningLeft = ShrineSettings.GuardWarningDuration;
        }
    }

    private void Fire()
    {
        GameObject projectile = new GameObject("Shrine Guard Spit");
        projectile.transform.position = transform.position + (Vector3)(lockedDirection * 0.65f);
        projectile.transform.localScale = Vector3.one * 0.28f;
        SpriteRenderer renderer = projectile.AddComponent<SpriteRenderer>();
        renderer.sprite = ShrineArt.WhiteSprite;
        renderer.color = ShrineArt.ColorFor(type);
        renderer.sortingLayerName = "Bullet";
        Rigidbody2D body = projectile.AddComponent<Rigidbody2D>();
        body.gravityScale = 0f;
        CircleCollider2D collider = projectile.AddComponent<CircleCollider2D>();
        collider.isTrigger = true;
        projectile.AddComponent<SpitterProjectile>().Setup(player, lockedDirection,
            ShrineSettings.GuardProjectileSpeed, ShrineSettings.GuardProjectileRange,
            ShrineSettings.GuardDamage, null, health);
    }

    private void CreateHealthBar()
    {
        ShrineArt.CreatePart("Guard HP Back", transform.position, new Vector2(1.25f, 0.13f), new Color(0.12f, 0.08f, 0.13f), transform, 5)
            .transform.localPosition = new Vector3(0f, 0.8f, 0f);
        GameObject fill = ShrineArt.CreatePart("Guard HP", transform.position, new Vector2(1.2f, 0.09f), new Color(0.25f, 1f, 0.38f), transform, 6);
        fill.transform.localPosition = new Vector3(0f, 0.8f, 0f);
        healthFill = fill.GetComponent<SpriteRenderer>();
    }

    private void CreateAimLine()
    {
        aimLine = gameObject.AddComponent<LineRenderer>();
        aimLine.positionCount = 2;
        aimLine.startWidth = 0.13f;
        aimLine.endWidth = 0.05f;
        aimLine.sharedMaterial = new Material(Shader.Find("Sprites/Default"));
        aimLine.startColor = ShrineArt.ColorFor(type);
        aimLine.endColor = new Color(1f, 0.25f, 0.85f, 0.35f);
        aimLine.sortingLayerName = "Bullet";
        aimLine.enabled = false;
    }

    private void UpdateHealth(float current)
    {
        if (!healthFill || !health) return;
        float fraction = Mathf.Clamp01(current / health.maxHP);
        healthFill.transform.localScale = new Vector3(1.2f * fraction, 0.09f, 1f);
        healthFill.transform.localPosition = new Vector3(-0.6f + 0.6f * fraction, 0.8f, 0f);
    }

    private void Defeated()
    {
        OnDefeated?.Invoke();
    }

    private void OnDestroy()
    {
        if (health)
        {
            health.OnDeath -= Defeated;
            health.OnHPChanged -= UpdateHealth;
        }
        if (aimLine && aimLine.sharedMaterial) Destroy(aimLine.sharedMaterial);
    }
}

public sealed class ShrineModel : MonoBehaviour
{
    private readonly List<SpriteRenderer> renderers = new List<SpriteRenderer>();
    private TextMeshPro label;
    private ShrineType type;

    public void Build(ShrineType type)
    {
        this.type = type;
        Color color = ShrineArt.ColorFor(type);
        switch (type)
        {
            case ShrineType.Magnet: BuildVendingMachine(color); break;
            case ShrineType.FreeLevel: BuildToilet(color); break;
            case ShrineType.Frenzy: BuildCoffeeMachine(color); break;
            case ShrineType.Freeze: BuildDibeblosStatue(color); break;
            case ShrineType.Bomb: BuildMicrowave(color); break;
        }
        StartCoroutine(Pulse());
    }

    public void Spend()
    {
        StopAllCoroutines();
        foreach (SpriteRenderer renderer in renderers)
            renderer.color = Color.Lerp(renderer.color, new Color(0.18f, 0.18f, 0.22f), 0.72f);
        transform.localEulerAngles = new Vector3(0f, 0f, -7f);
        if (label)
        {
            label.text = type == ShrineType.FreeLevel ? "FLUSHED" : "OUT OF ORDER";
            label.color = new Color(1f, 0.35f, 0.35f);
        }
    }

    private void BuildVendingMachine(Color color)
    {
        Part("Machine", Vector2.zero, new Vector2(1.3f, 1.8f), color);
        Part("Window", new Vector2(0f, 0.28f), new Vector2(0.82f, 0.72f), new Color(0.08f, 0.16f, 0.24f));
        Part("Magnet Left", new Vector2(-0.2f, 0.28f), new Vector2(0.17f, 0.5f), Color.red);
        Part("Magnet Right", new Vector2(0.2f, 0.28f), new Vector2(0.17f, 0.5f), Color.red);
        Part("Snack Slot", new Vector2(0f, -0.56f), new Vector2(0.6f, 0.16f), Color.black);
        Label("GEM-O-MATIC", new Vector2(0f, 0.73f), 2.4f);
    }

    private void BuildToilet(Color color)
    {
        Part("Tank", new Vector2(0f, 0.42f), new Vector2(1.05f, 0.72f), color);
        Part("Seat", new Vector2(0f, -0.12f), new Vector2(1.2f, 0.36f), Color.white);
        Part("Bowl", new Vector2(0f, -0.52f), new Vector2(0.75f, 0.7f), color);
        Part("Handle", new Vector2(0.65f, 0.45f), new Vector2(0.2f, 0.12f), new Color(1f, 0.72f, 0.15f));
        Label("ROYAL FLUSH", new Vector2(0f, 0.49f), 2.6f);
    }

    private void BuildCoffeeMachine(Color color)
    {
        Part("Coffee Machine", new Vector2(0f, 0.15f), new Vector2(1.3f, 1.45f), color);
        Part("Coffee Void", new Vector2(0f, 0.13f), new Vector2(0.72f, 0.62f), new Color(0.1f, 0.07f, 0.08f));
        Part("Cup", new Vector2(0f, -0.14f), new Vector2(0.42f, 0.32f), Color.white);
        Part("Turbo Button", new Vector2(0.4f, 0.59f), new Vector2(0.18f, 0.18f), Color.red);
        Label("BEAN OVERDRIVE", new Vector2(0f, 0.86f), 2.2f);
    }

    private void BuildDibeblosStatue(Color color)
    {
        Part("Pedestal", new Vector2(0f, -0.66f), new Vector2(1.25f, 0.35f), new Color(0.36f, 0.48f, 0.6f));
        Part("Dibeblos Body", new Vector2(0f, -0.05f), new Vector2(0.68f, 0.95f), color);
        Part("Dibeblos Head", new Vector2(0f, 0.55f), new Vector2(0.88f, 0.7f), color);
        Part("Eye Left", new Vector2(-0.2f, 0.59f), new Vector2(0.13f, 0.13f), Color.white);
        Part("Eye Right", new Vector2(0.2f, 0.59f), new Vector2(0.13f, 0.13f), Color.white);
        Label("Brrrbeblos", new Vector2(0f, -0.66f), 2.5f);
    }

    private void BuildMicrowave(Color color)
    {
        Part("Microwave", Vector2.zero, new Vector2(1.65f, 1.1f), color);
        Part("Door", new Vector2(-0.25f, 0f), new Vector2(0.86f, 0.72f), new Color(0.12f, 0.13f, 0.18f));
        Part("Button 1", new Vector2(0.58f, 0.23f), new Vector2(0.18f, 0.18f), Color.red);
        Part("Button 2", new Vector2(0.58f, -0.08f), new Vector2(0.18f, 0.18f), new Color(1f, 0.75f, 0.1f));
        Label("DO NOT MICROWAVE", new Vector2(0f, 0.72f), 2.1f);
    }

    private void Part(string name, Vector2 localPosition, Vector2 scale, Color color)
    {
        GameObject part = ShrineArt.CreatePart(name, transform.position, scale, color, transform, 1);
        part.transform.localPosition = localPosition;
        renderers.Add(part.GetComponent<SpriteRenderer>());
    }

    private void Label(string text, Vector2 localPosition, float size)
    {
        GameObject labelObject = new GameObject("Shrine Label");
        labelObject.transform.SetParent(transform, false);
        labelObject.transform.localPosition = localPosition;
        label = labelObject.AddComponent<TextMeshPro>();
        label.text = text;
        label.fontSize = size;
        label.alignment = TextAlignmentOptions.Center;
        label.color = Color.white;
        label.sortingLayerID = SortingLayer.NameToID("Mob");
        label.sortingOrder = 4;
        RectTransform rect = label.rectTransform;
        rect.sizeDelta = new Vector2(2.2f, 0.35f);
    }

    private IEnumerator Pulse()
    {
        while (true)
        {
            float scale = 1f + Mathf.Sin(Time.time * 5f) * 0.035f;
            transform.localScale = Vector3.one * scale;
            yield return null;
        }
    }
}

public static class ShrineArt
{
    private static Sprite whiteSprite;
    public static Sprite WhiteSprite
    {
        get
        {
            if (!whiteSprite)
            {
                Texture2D texture = Texture2D.whiteTexture;
                whiteSprite = Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), new Vector2(0.5f, 0.5f), 1f);
                whiteSprite.name = "Shrine Pixel";
            }
            return whiteSprite;
        }
    }

    public static Color ColorFor(ShrineType type)
    {
        switch (type)
        {
            case ShrineType.Magnet: return new Color(1f, 0.25f, 0.52f);
            case ShrineType.FreeLevel: return new Color(1f, 0.78f, 0.18f);
            case ShrineType.Frenzy: return new Color(1f, 0.35f, 0.12f);
            case ShrineType.Freeze: return new Color(0.2f, 0.86f, 1f);
            default: return new Color(0.7f, 0.28f, 1f);
        }
    }

    public static GameObject CreatePart(string name, Vector3 position, Vector2 scale, Color color, Transform parent, int order)
    {
        GameObject part = new GameObject(name);
        if (parent) part.transform.SetParent(parent, false);
        part.transform.position = parent ? parent.position : position;
        part.transform.localScale = new Vector3(scale.x, scale.y, 1f);
        SpriteRenderer renderer = part.AddComponent<SpriteRenderer>();
        renderer.sprite = WhiteSprite;
        renderer.color = color;
        renderer.sortingLayerName = "Mob";
        renderer.sortingOrder = order;
        return part;
    }

    public static AudioClip CreateChime(bool claimed)
    {
        const int sampleRate = 22050;
        float duration = claimed ? 0.42f : 0.3f;
        int samples = Mathf.CeilToInt(sampleRate * duration);
        float[] data = new float[samples];
        float startFrequency = claimed ? 520f : 330f;
        float endFrequency = claimed ? 920f : 560f;
        for (int i = 0; i < samples; i++)
        {
            float t = i / (float)sampleRate;
            float progress = i / (float)samples;
            float frequency = Mathf.Lerp(startFrequency, endFrequency, progress);
            data[i] = Mathf.Sin(2f * Mathf.PI * frequency * t) * (1f - progress) * 0.3f;
        }
        AudioClip clip = AudioClip.Create(claimed ? "Shrine Claimed" : "Shrine Appeared", samples, 1, sampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }
}
