using UnityEngine;

public class GemXP : MonoBehaviour
{
    private float speed = 15f;
    private Transform followObject;
    private SpriteRenderer spriteRenderer;
    private SpriteRenderer glowRenderer;
    private float hotSecondsRemaining;
    private bool isHot;
    private bool isDouble;

    public bool IsMagnetized => followObject;
    public bool IsHot => isHot;
    public bool IsDouble => isDouble;
    public float RemainingHotSeconds => hotSecondsRemaining;

    private void Start()
    {
        GameObject player = GameObject.FindWithTag("Player");
        Stats stats = player ? player.GetComponent<Stats>() : null;
        ConfigureHot(stats && stats.greedyWig, stats ? stats.hotGemLifetime : 0f);
    }

    public void ConfigureHot(bool hot, float lifetime = -1f)
    {
        isHot = hot;
        hotSecondsRemaining = hot
            ? (lifetime >= 0f ? lifetime : Calibration.Current.passives.hotGemLifetimeAtLevel1)
            : 0f;
        if (!hot) return;

        spriteRenderer = GetComponent<SpriteRenderer>();
        if (!spriteRenderer) return;

        PassiveCalibration values = Calibration.Current.passives;
        spriteRenderer.color = HotColor(values, 1f);

        GameObject glow = new GameObject("Greedy Wig glow");
        glow.transform.SetParent(transform, false);
        glow.transform.localScale = Vector3.one * values.hotGemGlowScale;
        glowRenderer = glow.AddComponent<SpriteRenderer>();
        glowRenderer.sprite = spriteRenderer.sprite;
        glowRenderer.sortingLayerID = spriteRenderer.sortingLayerID;
        glowRenderer.sortingOrder = spriteRenderer.sortingOrder - 1;
        glowRenderer.color = HotColor(values, values.hotGemGlowAlpha);
    }

    public void ConfigureDouble(bool worthDouble)
    {
        if (isDouble == worthDouble) return;
        isDouble = worthDouble;
        float scale = Calibration.Current.perks.doubleGemVisualScale;
        transform.localScale *= worthDouble ? scale : 1f / scale;
    }

    public void Magnetize(Transform player)
    {
        followObject = player;
    }

    private void Update()
    {
        if (followObject)
        {
            transform.position = Vector3.MoveTowards(transform.position, followObject.position,
                speed * Time.deltaTime);
            return;
        }

        if (TickHotLifetime(Time.deltaTime))
            CoolDown();
    }

    public bool TickHotLifetime(float elapsedSeconds)
    {
        if (!isHot || followObject) return false;

        hotSecondsRemaining -= Mathf.Max(0f, elapsedSeconds);
        UpdateBlink();
        return hotSecondsRemaining <= 0f;
    }

    public static float ExperienceValue(bool hot, bool worthDouble = false)
    {
        float value = hot ? Calibration.Current.passives.greedyWigXp : 1f;
        return worthDouble ? value * 2f : value;
    }

    private void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.gameObject.CompareTag("Pull gems"))
        {
            GameObject player = GameObject.FindWithTag("Player");
            if (player) Magnetize(player.transform);
        }

        if (collider.gameObject.CompareTag("Player"))
        {
            XP xp = collider.gameObject.GetComponent<XP>();
            Stats stats = collider.gameObject.GetComponent<Stats>();
            RunTelemetryRecorder.Active?.RecordXpGemPickedUp();
            GreedEffects.OnGemPickedUp(stats);
            GreedEffects.PopGem(stats, isDouble,
                GetComponent<SpriteRenderer>() ? GetComponent<SpriteRenderer>().color : Color.yellow);
            xp.Add(ExperienceValue(isHot, isDouble));
            transform.parent.GetComponent<GemPickupAudio>().Play();
            Destroy(gameObject);
        }
    }

    private void UpdateBlink()
    {
        PassiveCalibration values = Calibration.Current.passives;
        if (hotSecondsRemaining > values.hotGemBlinkDuration) return;
        bool visible = Mathf.FloorToInt(Mathf.Max(0f, hotSecondsRemaining) *
            values.hotGemBlinkHz * 2f) % 2 == 0;
        if (spriteRenderer) spriteRenderer.enabled = visible;
        if (glowRenderer) glowRenderer.enabled = visible;
    }

    private void CoolDown()
    {
        RunTelemetryRecorder.Active?.RecordHotGemVanished(ExperienceValue(true));
        CreateSteamPuff(transform.position, spriteRenderer ? spriteRenderer.sortingLayerID : 0,
            spriteRenderer ? spriteRenderer.sortingOrder : 0);
        Destroy(gameObject);
    }

    private static Color HotColor(PassiveCalibration values, float alpha)
    {
        return new Color32((byte)values.hotGemRed, (byte)values.hotGemGreen,
            (byte)values.hotGemBlue, (byte)(Mathf.Clamp01(alpha) * 255f));
    }

    private static void CreateSteamPuff(Vector3 position, int sortingLayerId, int sortingOrder)
    {
        PassiveCalibration values = Calibration.Current.passives;
        GameObject puff = new GameObject("Cooled gem steam");
        puff.transform.position = position;
        ParticleSystem particles = puff.AddComponent<ParticleSystem>();
        ParticleSystem.MainModule main = particles.main;
        main.duration = values.hotGemSteamDuration;
        main.loop = false;
        main.startLifetime = values.hotGemSteamDuration;
        main.startSpeed = values.hotGemSteamSpeed;
        main.startSize = values.hotGemSteamSize;
        main.startColor = (Color)new Color32((byte)values.hotGemSteamRed,
            (byte)values.hotGemSteamGreen, (byte)values.hotGemSteamBlue,
            (byte)values.hotGemSteamAlpha);
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        ParticleSystem.EmissionModule emission = particles.emission;
        emission.rateOverTime = 0f;
        emission.SetBursts(new[]
        {
            new ParticleSystem.Burst(0f, (short)values.hotGemSteamCount)
        });
        ParticleSystem.ShapeModule shape = particles.shape;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = values.hotGemSteamRadius;
        ParticleSystemRenderer renderer = particles.GetComponent<ParticleSystemRenderer>();
        renderer.sortingLayerID = sortingLayerId;
        renderer.sortingOrder = sortingOrder;
        particles.Play();
        Destroy(puff, values.hotGemSteamDuration);
    }
}
