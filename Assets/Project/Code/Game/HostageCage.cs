using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public sealed class HostageCage : MonoBehaviour
{
    private readonly List<LineRenderer> bars = new List<LineRenderer>();
    private Transform player;
    private Transform captive;
    private Transform ui;
    private string hero;
    private bool opened;

    public static HostageCage Spawn(Transform parent, Vector3 position, Transform player,
        GameObject appearancePrefab, string hero, Transform ui)
    {
        if (string.IsNullOrWhiteSpace(hero) || !appearancePrefab) return null;
        GameObject root = new GameObject(hero + " hostage cage");
        root.transform.SetParent(parent, false);
        root.transform.position = position;
        HostageCage cage = root.AddComponent<HostageCage>();
        cage.Initialize(player, appearancePrefab, hero, ui);
        return cage;
    }

    public static bool ShouldDrop(string freedHero) => !string.IsNullOrWhiteSpace(freedHero);

    private void Initialize(Transform target, GameObject appearancePrefab, string captiveHero, Transform canvas)
    {
        player = target;
        ui = canvas;
        hero = captiveHero;
        HostageHeroCalibration values = Calibration.Current.hostageHeroes;

        Rigidbody2D body = gameObject.AddComponent<Rigidbody2D>();
        body.bodyType = RigidbodyType2D.Kinematic;
        CircleCollider2D trigger = gameObject.AddComponent<CircleCollider2D>();
        trigger.isTrigger = true;
        trigger.radius = values.triggerRadius;

        GameObject heroObject = Instantiate(appearancePrefab, transform);
        heroObject.name = captiveHero;
        heroObject.tag = "Untagged";
        heroObject.transform.localPosition = Vector3.zero;
        heroObject.transform.localScale = Vector3.one * values.heroScale;
        captive = heroObject.transform;
        DrawCage(values);
    }

    private void DrawCage(HostageHeroCalibration values)
    {
        Color metal = new Color32(126, 150, 176, 255);
        float left = -values.cageWidth * .5f;
        float right = values.cageWidth * .5f;
        float bottom = -values.cageHeight * .5f;
        float top = values.cageHeight * .5f;
        AddBar(new Vector2(left, bottom), new Vector2(right, bottom), values.barWidth, metal);
        AddBar(new Vector2(left, top), new Vector2(right, top), values.barWidth, metal);
        int count = Mathf.Max(2, values.bars);
        for (int i = 0; i < count; i++)
        {
            float x = Mathf.Lerp(left, right, i / (float)(count - 1));
            AddBar(new Vector2(x, bottom), new Vector2(x, top), values.barWidth, metal);
        }
    }

    private void AddBar(Vector2 from, Vector2 to, float width, Color color)
    {
        GameObject bar = new GameObject("Cage bar", typeof(LineRenderer));
        bar.transform.SetParent(transform, false);
        LineRenderer line = bar.GetComponent<LineRenderer>();
        line.useWorldSpace = false;
        line.positionCount = 2;
        line.SetPosition(0, from);
        line.SetPosition(1, to);
        line.startWidth = line.endWidth = width;
        line.startColor = line.endColor = color;
        line.material = new Material(Shader.Find("Sprites/Default"));
        DrawOrder.Put(line, DrawOrder.WorldObjects);
        bars.Add(line);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (opened || !player || other.transform.root != player.root) return;
        Open();
    }

    public void Open()
    {
        if (opened) return;
        opened = true;
        Collider2D trigger = GetComponent<Collider2D>();
        if (trigger) trigger.enabled = false;
        foreach (LineRenderer bar in bars)
            if (bar) Destroy(bar.gameObject);
        bars.Clear();
        ShowBanner();
        SoundEffectPlayer.PlayOneShot(gameObject.AddComponent<AudioSource>(), SoundEffect.HeroUnlock);
        if (captive) StartCoroutine(HopOut());
    }

    private IEnumerator HopOut()
    {
        HostageHeroCalibration values = Calibration.Current.hostageHeroes;
        Vector3 start = captive.position;
        Vector3 finish = start + new Vector3(values.cageWidth, 0f, 0f);
        float elapsed = 0f;
        while (elapsed < values.hopDuration)
        {
            elapsed += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsed / Mathf.Max(.01f, values.hopDuration));
            captive.position = Vector3.Lerp(start, finish, progress) +
                Vector3.up * (Mathf.Sin(progress * Mathf.PI) * values.hopHeight);
            yield return null;
        }
        captive.position = finish;
    }

    private void ShowBanner()
    {
        if (!ui) return;
        GameObject bannerObject = new GameObject("Freed hero banner", typeof(RectTransform),
            typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        bannerObject.transform.SetParent(ui, false);
        RectTransform rect = bannerObject.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(.5f, 1f);
        rect.anchoredPosition = new Vector2(0f, -150f);
        rect.sizeDelta = new Vector2(620f, 60f);
        TMP_Text banner = bannerObject.GetComponent<TMP_Text>();
        banner.text = $"The {hero} is free!";
        banner.alignment = TextAlignmentOptions.Center;
        banner.fontSize = 34f;
        banner.fontStyle = FontStyles.Bold;
        banner.color = new Color32(107, 232, 144, 255);
        banner.outlineWidth = .22f;
        banner.outlineColor = new Color32(20, 10, 42, 255);
        Destroy(bannerObject, Calibration.Current.hostageHeroes.bannerDuration);
    }
}
