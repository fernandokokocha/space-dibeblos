using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class MenuButtonClickTests
{
    private readonly List<Object> created = new List<Object>();

    [TearDown]
    public void TearDown()
    {
        foreach (Object item in created)
            if (item) Object.DestroyImmediate(item);
        created.Clear();
        AudioListener.volume = 1f;
    }

    [Test]
    public void EveryExistingAndLaterMenuButtonGetsTheSameMenuClick()
    {
        GameObject host = Make("Menu manager");
        Button menuButton = MakeButton("Play");
        Button windowButton = MakeButton("Settings close");
        windowButton.gameObject.SetActive(false);
        MenuButtonClicks clicks = MenuButtonClicks.Attach(host, host.AddComponent<AudioSource>());
        var pressed = new List<Button>();
        var effects = new List<SoundEffect>();
        clicks.ClickPlayed += (button, effect) =>
        {
            pressed.Add(button);
            effects.Add(effect);
        };

        Assert.That(clicks.IsWired(menuButton), Is.True);
        Assert.That(clicks.IsWired(windowButton), Is.True, "inactive window button");
        menuButton.onClick.Invoke();
        windowButton.onClick.Invoke();

        Button laterButton = MakeButton("Catalog next page");
        clicks.Refresh();
        Assert.That(clicks.IsWired(laterButton), Is.True, "button created after the menu started");
        laterButton.onClick.Invoke();

        CollectionAssert.AreEqual(new[] { menuButton, windowButton, laterButton }, pressed);
        CollectionAssert.AreEqual(new[]
        {
            SoundEffect.MenuClick, SoundEffect.MenuClick, SoundEffect.MenuClick
        }, effects);
    }

    [Test]
    public void SoundToggleChangesVolumeBeforeTheSharedClickListenerRuns()
    {
        GameObject host = Make("Menu manager");
        Button toggle = MakeButton("Sound");
        toggle.onClick.AddListener(() => AudioListener.volume =
            AudioListener.volume > 0f ? 0f : 1f);
        MenuButtonClicks clicks = MenuButtonClicks.Attach(host, host.AddComponent<AudioSource>());
        var volumesWhenClickPlays = new List<float>();
        clicks.ClickPlayed += (_, __) => volumesWhenClickPlays.Add(AudioListener.volume);

        AudioListener.volume = 1f;
        toggle.onClick.Invoke();
        toggle.onClick.Invoke();

        CollectionAssert.AreEqual(new[] { 0f, 1f }, volumesWhenClickPlays,
            "turning off may be silent; turning on must click after sound is enabled");
    }

    [Test]
    public void AllButtonsInTheMenuWindowsAndHeroWizardAreWired()
    {
        GameObject host = Make("Menu manager");
        AudioSource audio = host.AddComponent<AudioSource>();
        GameObject canvas = new GameObject("Menu canvas", typeof(RectTransform), typeof(Canvas));
        created.Add(canvas);
        MainMenuView.CreateSettingsOverlay(canvas.transform);
        GameSetup catalogSetup = ScriptableObject.CreateInstance<GameSetup>();
        created.Add(catalogSetup);
        CatalogView catalog = CatalogView.Create(canvas.transform, catalogSetup);
        catalog.Open();

        GameObject historyRoot = new GameObject("History", typeof(RectTransform), typeof(Canvas));
        created.Add(historyRoot);
        GameHistory games = ScriptableObject.CreateInstance<GameHistory>();
        created.Add(games);
        games.runs.Add(new Run(new System.DateTime(2026, 11, 11, 12, 0, 0), "Dibeblos",
            5, 120, 2, false));
        History history = historyRoot.AddComponent<History>();
        history.games = games;
        history.Show(() => { });

        GameObject pickerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(
            "Assets/Project/Prefabs/UI/Canvas Pick Hero.prefab");
        GameObject picker = Object.Instantiate(pickerPrefab);
        created.Add(picker);
        picker.GetComponent<PickHero>().Setup(audio);

        GameObject menuColumn = Make("Menu column");
        foreach (string entry in MenuLayout.Entries) MakeButton(entry).transform.SetParent(menuColumn.transform);

        MenuButtonClicks clicks = MenuButtonClicks.Attach(host, audio);
        AssertAllWired(clicks, menuColumn, canvas, historyRoot, picker);

        Button historyRow = historyRoot.transform
            .Find("Run history screen/History window/Body/Runs/Viewport/Rows")
            .GetComponentInChildren<Button>();
        historyRow.onClick.Invoke();
        clicks.Refresh();
        AssertAllWired(clicks, historyRoot);
    }

    private GameObject Make(string name)
    {
        GameObject item = new GameObject(name);
        created.Add(item);
        return item;
    }

    private Button MakeButton(string name)
    {
        GameObject item = Make(name);
        return item.AddComponent<Button>();
    }

    private static void AssertAllWired(MenuButtonClicks clicks, params GameObject[] roots)
    {
        foreach (GameObject root in roots)
            foreach (Button button in root.GetComponentsInChildren<Button>(true))
                Assert.That(clicks.IsWired(button), Is.True, button.name);
    }
}
