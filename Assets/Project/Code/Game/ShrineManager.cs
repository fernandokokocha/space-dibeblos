using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class ShrineManager : MonoBehaviour
{
    public event System.Action<SoundEffect> RewardSoundPlayed;

    private Transform player;
    private Transform mobsContainer;
    private Transform gemsXPContainer;
    private Timer timer;
    private Camera worldCamera;
    private Canvas canvas;
    private XP xp;
    private ShrineTypeRoller typeRoller;
    private HeroCalibration hero;
    private int spawnedThrough = -1;
    private GameObject activeShrine;
    private ShrineGuard activeGuard;
    private ShrineType activeType;
    private float activeGuardHp;
    private TextMeshProUGUI banner;
    private ShrineBanner reward;
    private TextMeshProUGUI arrow;
    private ShrineBanner frenzyTimer;
    private ShrineBanner freezeTimer;
    private AudioSource audioSource;
    private Coroutine bannerRoutine;
    private Coroutine rewardRoutine;
    private GameObject[] guardPrefabs;

    public void Initialize(Transform player, Transform mobsContainer, Transform gemsXPContainer, Timer timer,
        Canvas canvas, GameObject[] guardPrefabs, HeroCalibration hero)
    {
        this.player = player;
        this.mobsContainer = mobsContainer;
        this.gemsXPContainer = gemsXPContainer;
        this.timer = timer;
        this.canvas = canvas;
        this.guardPrefabs = guardPrefabs ?? new GameObject[0];
        worldCamera = canvas && canvas.worldCamera ? canvas.worldCamera : Camera.main;
        xp = player ? player.GetComponent<XP>() : null;
        this.hero = hero;
        typeRoller = new ShrineTypeRoller(ShrineSettings.TypeWeights);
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
            SpawnShrine(typeRoller.Roll(Random.value), spawnedThrough);
        }

        UpdateArrow();
        UpdateEffects();
    }

    private void OnDestroy()
    {
        ShrineEffectRuntime.Reset();
    }

    private void SpawnShrine(ShrineType type, int spawnIndex)
    {
        if (activeShrine)
            Destroy(activeShrine);

        activeType = type;
        activeGuardHp = 0f;
        Vector3 position = ShrineSpawnPosition(player.position, worldCamera, Random.insideUnitCircle.normalized);
        activeShrine = new GameObject(ShrineSettings.DisplayName(type));
        activeShrine.transform.SetParent(mobsContainer, true);
        activeShrine.transform.position = position;

        ShrineModel model = activeShrine.AddComponent<ShrineModel>();
        model.Build(type);
        activeGuard = CreateGuard(activeShrine.transform, type, spawnIndex);
        if (activeGuard)
            activeGuard.OnDefeated += ClaimActiveShrine;

        RunTelemetryRecorder.Active?.RecordShrineSpawned(type, activeGuardHp);
        ShowBanner($"A {ShrineSettings.DisplayName(type)} has appeared!");
        SoundEffectPlayer.PlayOneShot(audioSource, SoundEffect.ShrineAppears);
    }

    private ShrineGuard CreateGuard(Transform shrine, ShrineType type, int spawnIndex)
    {
        if (guardPrefabs.Length == 0)
        {
            Debug.LogError("Shrine guard needs at least one regular mob prefab.", this);
            return null;
        }

        ShrineGuardCalibration guardValues = ShrineSettings.Guard(spawnIndex);
        GameObject prefab = System.Array.Find(guardPrefabs, candidate =>
        {
            Mob candidateMob = candidate ? candidate.GetComponent<Mob>() : null;
            return candidateMob && candidateMob.definition &&
                candidateMob.definition.displayName == guardValues.mob;
        });
        if (!prefab)
        {
            Debug.LogError($"Shrine guard needs the {guardValues.mob} mob prefab.", this);
            return null;
        }
        GameObject guardObject = Instantiate(prefab, shrine.position, Quaternion.identity, shrine);
        guardObject.name = "Shrine Guard " + guardObject.name.Replace("(Clone)", "");
        guardObject.transform.SetParent(shrine, false);
        guardObject.transform.localPosition = new Vector3(2.15f, -0.15f, 0f);

        Mob mob = guardObject.GetComponent<Mob>();
        if (!mob)
        {
            Destroy(guardObject);
            Debug.LogError("Shrine guard prefab must be a normal mob.", this);
            return null;
        }
        mob.player = player;
        mob.gemsXPContainer = gemsXPContainer;
        mob.pGemXP = 0f;
        mob.pGemUpgrade = 0f;
        mob.isShrineGuard = true;
        mob.enabled = false;

        Rigidbody2D body = guardObject.GetComponent<Rigidbody2D>();
        if (!body) body = guardObject.AddComponent<Rigidbody2D>();
        body.bodyType = RigidbodyType2D.Kinematic;
        body.constraints = RigidbodyConstraints2D.FreezeAll;

        foreach (ChargerController charger in guardObject.GetComponents<ChargerController>()) charger.enabled = false;
        foreach (SpitterController spitter in guardObject.GetComponents<SpitterController>()) spitter.enabled = false;
        foreach (WeaponBoss weapon in guardObject.GetComponentsInChildren<WeaponBoss>()) weapon.enabled = false;
        foreach (DealDamage contact in guardObject.GetComponentsInChildren<DealDamage>()) contact.enabled = true;

        Health health = mob.myHealth ? mob.myHealth : guardObject.GetComponentInChildren<Health>();
        if (!health)
        {
            Destroy(guardObject);
            Debug.LogError("Shrine guard prefab needs Health.", this);
            return null;
        }
        health.deathDelay = 0f;
        activeGuardHp = ShrineSettings.GuardHP(spawnIndex);
        health.SetMaxHP(activeGuardHp);

        ShrineGuard guard = guardObject.AddComponent<ShrineGuard>();
        guard.Setup(player, health, type);
        return guard;
    }

    private void ClaimActiveShrine()
    {
        if (!activeShrine || !activeGuard)
            return;

        bool bannedSchool = hero != null && ShrineSettings.School(activeType) == hero.BannedSchool;
        RunTelemetryRecorder.Active?.RecordShrineClaimed(activeType, bannedSchool);
        ApplyEffect(activeType);
        activeShrine.GetComponent<ShrineModel>().Spend();
        ShowReward(activeType);
        StartCoroutine(RewardBurst(activeType, activeShrine.transform.position, player));
        StartCoroutine(FadeSpentShrine(activeShrine));
        activeGuard = null;
        if (xp) xp.GrantShrineLevelUp(activeType);
    }

    private void ApplyEffect(ShrineType type)
    {
        switch (type)
        {
            case ShrineType.Greed:
                ShrineEffects.Magnetize(gemsXPContainer
                    ? gemsXPContainer.GetComponentsInChildren<GemXP>(true)
                    : FindObjectsOfType<GemXP>(), player);
                break;
            case ShrineType.Firepower:
                ShrineEffectRuntime.StartFrenzy();
                break;
            case ShrineType.Control:
                ShrineEffectRuntime.StartFreeze();
                break;
            case ShrineType.Precision:
                ShrineEffects.Detonate(VisibleMobHealth());
                break;
            case ShrineType.Bulk:
                ShrineEffects.GrantBulk(player.GetComponentInChildren<Health>());
                break;
            case ShrineType.Swift:
                PlayerMovement movement = player.GetComponent<PlayerMovement>();
                if (movement) movement.GrantSwiftShrineDash();
                break;
        }

        SoundEffect? rewardSound = ShrineSettings.RewardSound(type);
        if (rewardSound.HasValue)
        {
            SoundEffectPlayer.PlayOneShot(audioSource, rewardSound.Value);
            RewardSoundPlayed?.Invoke(rewardSound.Value);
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
        Transform corner = CreateCorner();
        reward = CreateCornerBanner(corner, "Shrine Reward", 300f);
        frenzyTimer = CreateCornerBanner(corner, "Frenzy Timer", 180f);
        freezeTimer = CreateCornerBanner(corner, "Freeze Timer", 180f);
        arrow = CreateText("Shrine Arrow", Vector2.zero, new Vector2(130f, 80f), 34f, TextAlignmentOptions.Center);
        banner.gameObject.SetActive(false);
        reward.Hide();
        arrow.gameObject.SetActive(false);
        frenzyTimer.Hide();
        freezeTimer.Hide();
    }

    private Transform CreateCorner()
    {
        GameObject corner = new GameObject("Shrine Corner", typeof(RectTransform));
        corner.layer = 5;
        corner.transform.SetParent(canvas.transform, false);
        RectTransform rect = (RectTransform)corner.transform;
        rect.anchorMin = rect.anchorMax = rect.pivot = Vector2.one;
        rect.anchoredPosition = new Vector2(-22f, -22f);
        rect.sizeDelta = new Vector2(300f, 200f);
        VerticalLayoutGroup stack = corner.AddComponent<VerticalLayoutGroup>();
        stack.childAlignment = TextAnchor.UpperRight;
        stack.spacing = UiBlocks.Gap;
        stack.childControlWidth = stack.childControlHeight = true;
        stack.childForceExpandWidth = stack.childForceExpandHeight = false;
        return corner.transform;
    }

    private static ShrineBanner CreateCornerBanner(Transform corner, string name, float width)
    {
        ShrineBanner banner = ShrineBanner.Create(corner, name);
        banner.SetWidth(width);
        return banner;
    }

    private TextMeshProUGUI CreateText(string name, Vector2 position, Vector2 size, float fontSize, TextAlignmentOptions alignment)
    {
        GameObject textObject = new GameObject(name, typeof(RectTransform));
        textObject.transform.SetParent(canvas.transform, false);
        RectTransform rect = textObject.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, name == "Shrine Banner" ? 1f : 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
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

    private void ShowReward(ShrineType type)
    {
        if (!reward) return;
        if (rewardRoutine != null) StopCoroutine(rewardRoutine);
        rewardRoutine = StartCoroutine(ShowRewardTemporarily(type));
    }

    private IEnumerator ShowRewardTemporarily(ShrineType type)
    {
        reward.Show(type);
        yield return new WaitForSeconds(ShrineSettings.RewardTextDuration);
        if (reward) reward.Hide();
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
        if (!frenzyTimer || !freezeTimer) return;
        if (ShrineEffectRuntime.FrenzyActive)
            frenzyTimer.Show(ShrineType.Firepower,
                $"{Mathf.CeilToInt(ShrineEffectRuntime.FrenzySecondsLeft)}s");
        else
            frenzyTimer.Hide();

        if (ShrineEffectRuntime.IsFrozen)
            freezeTimer.Show(ShrineType.Control,
                $"{Mathf.CeilToInt(ShrineEffectRuntime.FreezeSecondsLeft)}s");
        else
            freezeTimer.Hide();
    }

    private IEnumerator RewardBurst(ShrineType type, Vector3 start, Transform target)
    {
        GameObject burst = new GameObject("Reward Burst");
        burst.transform.position = start;
        SpriteRenderer renderer = burst.AddComponent<SpriteRenderer>();
        renderer.sprite = Resources.Load<Sprite>("Shrines/" + type);
        DrawOrder.Put(renderer, DrawOrder.WorldObjects, 8);
        float elapsed = 0f;
        const float duration = 0.45f;
        while (elapsed < duration && burst && target)
        {
            elapsed += Time.deltaTime;
            float progress = elapsed / duration;
            burst.transform.position = Vector3.Lerp(start, target.position, progress);
            burst.transform.localScale = Vector3.one * Mathf.Lerp(0.22f, 0.1f, progress);
            burst.transform.localEulerAngles = new Vector3(0f, 0f, progress * 360f);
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

    private static string IconLetter(ShrineType type) => type.ToString().Substring(0, 1).ToUpperInvariant();
}

public sealed class ShrineGuard : MonoBehaviour
{
    public event System.Action OnDefeated;

    private Transform player;
    private Health health;
    private ShrineType type;
    private float cooldown;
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
        CreateAimLine();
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
        ShrineGuardProjectile.Create(
            transform.position + (Vector3)(lockedDirection * 0.65f), lockedDirection,
            type, player, health);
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
        DrawOrder.Put(aimLine, DrawOrder.Effects);
        aimLine.enabled = false;
    }

    private void Defeated()
    {
        OnDefeated?.Invoke();
    }

    private void OnDestroy()
    {
        if (health)
            health.OnDeath -= Defeated;
        if (aimLine && aimLine.sharedMaterial) Destroy(aimLine.sharedMaterial);
    }
}

public static class ShrineGuardProjectile
{
    public static GameObject Create(Vector3 position, Vector2 direction, ShrineType type,
        Transform player, Health source)
    {
        GameObject projectile = new GameObject("Shrine Guard Spit");
        projectile.transform.position = position;
        projectile.transform.localScale = Vector3.one * ShrineSettings.GuardProjectileSize;

        SpriteRenderer renderer = projectile.AddComponent<SpriteRenderer>();
        renderer.sprite = ShrineArt.CircleSprite;
        renderer.color = ShrineArt.ColorFor(type);
        DrawOrder.Put(renderer, DrawOrder.Projectiles);

        Rigidbody2D body = projectile.AddComponent<Rigidbody2D>();
        body.gravityScale = 0f;
        CircleCollider2D collider = projectile.AddComponent<CircleCollider2D>();
        collider.radius = 0.5f;
        collider.isTrigger = true;
        projectile.AddComponent<SpitterProjectile>().Setup(player, direction,
            ShrineSettings.GuardProjectileSpeed, ShrineSettings.GuardProjectileRange,
            ShrineSettings.GuardDamage, null, source);
        return projectile;
    }
}

public sealed class ShrineModel : MonoBehaviour
{
    private SpriteRenderer renderer;
    private Transform art;

    public void Build(ShrineType type)
    {
        GameObject artObject = new GameObject(type + " Shrine Art");
        artObject.transform.SetParent(transform, false);
        art = artObject.transform;
        art.localPosition = new Vector3(-0.35f, 0.28f, 0f);
        art.localScale = Vector3.one * 0.68f;
        renderer = artObject.AddComponent<SpriteRenderer>();
        renderer.sprite = Resources.Load<Sprite>("Shrines/" + type);
        DrawOrder.Put(renderer, DrawOrder.WorldObjects);
        if (!renderer.sprite)
            Debug.LogError("Missing shrine sprite for " + type + ".", this);
        StartCoroutine(Pulse());
    }

    public void Spend()
    {
        StopAllCoroutines();
        if (renderer)
            renderer.color = new Color(0.25f, 0.25f, 0.29f, 0.78f);
        if (art)
            art.localEulerAngles = new Vector3(0f, 0f, -7f);
    }

    private IEnumerator Pulse()
    {
        while (true)
        {
            float scale = 0.68f * (1f + Mathf.Sin(Time.time * 5f) * 0.035f);
            if (art) art.localScale = Vector3.one * scale;
            yield return null;
        }
    }
}

public static class ShrineArt
{
    private static Sprite whiteSprite;
    private static Sprite circleSprite;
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

    public static Sprite CircleSprite
    {
        get
        {
            if (circleSprite) return circleSprite;
            const int size = 32;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            texture.name = "Shrine Projectile Circle";
            texture.filterMode = FilterMode.Bilinear;
            Vector2 center = Vector2.one * (size - 1) * 0.5f;
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float distance = Vector2.Distance(new Vector2(x, y), center) / (size * 0.5f);
                float alpha = Mathf.Clamp01((1f - distance) * 8f);
                float brightness = Mathf.Lerp(1f, 0.55f, Mathf.Clamp01(distance));
                texture.SetPixel(x, y, new Color(brightness, brightness, brightness, alpha));
            }
            texture.Apply();
            circleSprite = Sprite.Create(texture, new Rect(0f, 0f, size, size), Vector2.one * 0.5f, size);
            circleSprite.name = "Shrine Projectile Circle";
            return circleSprite;
        }
    }

    public static Color ColorFor(ShrineType type)
    {
        switch (type)
        {
            case ShrineType.Greed: return new Color(1f, 0.25f, 0.52f);
            case ShrineType.Firepower: return new Color(1f, 0.35f, 0.12f);
            case ShrineType.Control: return new Color(0.2f, 0.86f, 1f);
            case ShrineType.Bulk: return PerkSchoolVisuals.SchoolColor(PerkSchool.Bulk);
            case ShrineType.Swift: return new Color(0.65f, 1f, 0.1f);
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
        DrawOrder.Put(renderer, DrawOrder.WorldObjects, order);
        return part;
    }
}
