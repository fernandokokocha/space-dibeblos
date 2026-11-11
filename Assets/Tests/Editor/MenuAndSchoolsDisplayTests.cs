using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MenuAndSchoolsDisplayTests
{
    private readonly List<Object> objects = new List<Object>();

    [TearDown]
    public void TearDown()
    {
        foreach (Object value in objects)
            if (value) Object.DestroyImmediate(value);
        objects.Clear();
    }

    [Test]
    public void SchoolsDisplayListsExactlyCurrentSchoolsBeforeAndAfterANewSchoolPick()
    {
        Canvas canvas = CreateCanvas();
        var commitments = new SchoolCommitments(PerkSchool.Control);
        SchoolsDisplay display = SchoolsDisplay.Create(canvas.transform, commitments);

        CollectionAssert.AreEqual(new[] { PerkSchool.Control }, display.DisplayedSchools);
        CollectionAssert.AreEqual(new[] { "CONTROL" }, ChipLabels(display));

        commitments.RecordPick(PerkSchool.Greed, false);

        CollectionAssert.AreEqual(new[] { PerkSchool.Control, PerkSchool.Greed },
            display.DisplayedSchools);
        CollectionAssert.AreEqual(new[] { "CONTROL", "GREED" }, ChipLabels(display));
    }

    [Test]
    public void ShrinePickDoesNotAppearInCurrentSchools()
    {
        Canvas canvas = CreateCanvas();
        var commitments = new SchoolCommitments(PerkSchool.Swift);
        SchoolsDisplay display = SchoolsDisplay.Create(canvas.transform, commitments);

        commitments.RecordPick(PerkSchool.Firepower, true);

        CollectionAssert.AreEqual(new[] { PerkSchool.Swift }, display.DisplayedSchools);
        CollectionAssert.AreEqual(new[] { "SWIFT" }, ChipLabels(display));
    }

    [Test]
    public void SettingsLongestTextDoesNotOverflowOrTruncate()
    {
        Canvas canvas = CreateCanvas();
        MainMenuView view = MainMenuView.CreateSettingsOverlay(canvas.transform);
        view.transform.Find("Settings").gameObject.SetActive(true);

        AssertTextFits(view.transform, "settings");
    }

    [Test]
    public void MainMenuColumnContainsNonOverlappingContentAtEverySupportedAspectRatio()
    {
        Vector2[] viewports =
        {
            new Vector2(800f, 600f),
            new Vector2(1066.666f, 600f),
            new Vector2(1600f, 600f)
        };
        foreach (Vector2 viewport in viewports)
        {
            Canvas canvas = CreateCanvas(viewport);
            Transform column = BuildMenuFixture(canvas);
            Color originalColor = column.Find("Button History").GetComponent<Image>().color;

            Assert.DoesNotThrow(() => MenuLayout.Apply(canvas.transform, () => { }, () => { }));
            LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)column);
            Canvas.ForceUpdateCanvases();

            RectTransform columnRect = (RectTransform)column;
            Assert.That(columnRect.anchorMin, Is.EqualTo(new Vector2(0f, 0f)));
            Assert.That(columnRect.anchorMax, Is.EqualTo(new Vector2(0f, 1f)));
            Assert.That(columnRect.rect.width, Is.EqualTo(MenuLayout.ColumnWidth).Within(.01f));
            Assert.That(columnRect.rect.height, Is.EqualTo(viewport.y).Within(.01f));
            CollectionAssert.AreEqual(MenuLayout.Entries,
                MenuLayout.VisibleEntries(canvas.transform));
            AssertColumnContentsFitWithoutOverlap(columnRect);
            AssertTextFits(column, $"main menu {viewport.x}:{viewport.y}");
            TMP_Text version = column.Find("Version").GetComponent<TMP_Text>();
            Assert.That(version.preferredWidth, Is.LessThanOrEqualTo(version.rectTransform.rect.width),
                $"\"{version.text}\" ({version.preferredWidth:0}) must fit the version label ({version.rectTransform.rect.width:0}) on one line.");

            foreach (Button button in column.GetComponentsInChildren<Button>())
            {
                Assert.That(button.GetComponent<Image>().color, Is.EqualTo(originalColor));
                Assert.That(button.transform.localScale, Is.EqualTo(Vector3.one));
                Assert.That(button.GetComponent<RectTransform>().sizeDelta,
                    Is.EqualTo(MenuLayout.ButtonSize));
                Assert.That(button.interactable, Is.True, button.name);
            }
            RectTransform softwareLogo = (RectTransform)column.Find("DS image");
            Assert.That(softwareLogo.sizeDelta, Is.EqualTo(MenuLayout.SoftwareLogoSize));
            Assert.That(softwareLogo.sizeDelta.x,
                Is.LessThanOrEqualTo(MenuLayout.ButtonSize.x));
        }
    }

    [Test]
    public void MenuBackgroundCoversEveryAspectRatioWithoutStretching()
    {
        Vector2 artwork = new Vector2(19.2f, 10.8f);
        foreach (Vector2 viewport in new[]
        {
            new Vector2(13.333f, 10f),
            new Vector2(17.778f, 10f),
            new Vector2(23.333f, 10f)
        })
        {
            float scale = MenuBackgroundCover.ScaleFor(artwork, viewport);
            Vector2 rendered = artwork * scale;
            Assert.That(rendered.x, Is.GreaterThanOrEqualTo(viewport.x - .001f));
            Assert.That(rendered.y, Is.GreaterThanOrEqualTo(viewport.y - .001f));
            Assert.That(Mathf.Min(rendered.x - viewport.x, rendered.y - viewport.y),
                Is.EqualTo(0f).Within(.001f));
        }
    }

    [Test]
    public void SettingsAndHistoryLeaveMenuButtonsClickableAndUseTopRightCloseButtons()
    {
        Canvas canvas = CreateCanvas();
        MainMenuView settings = MainMenuView.CreateSettingsOverlay(canvas.transform);
        Transform settingsScreen = settings.transform.Find("Settings");
        Transform settingsWindow = settingsScreen.Find("Settings window");

        GameObject historyRoot = new GameObject("History", typeof(RectTransform), typeof(Canvas),
            typeof(CanvasScaler), typeof(GraphicRaycaster));
        objects.Add(historyRoot);
        historyRoot.GetComponent<RectTransform>().sizeDelta = new Vector2(800f, 600f);
        GameHistory games = ScriptableObject.CreateInstance<GameHistory>();
        objects.Add(games);
        History history = historyRoot.AddComponent<History>();
        history.games = games;
        history.Show();
        Transform historyScreen = history.transform.Find("Run history screen");
        Transform historyWindow = historyScreen.Find("History window");

        Assert.That(settingsScreen.GetComponent<Image>().color.a, Is.Zero);
        Assert.That(historyScreen.GetComponent<Image>().color.a, Is.Zero);
        Assert.That(settingsScreen.GetComponent<Image>().raycastTarget, Is.False);
        Assert.That(historyScreen.GetComponent<Image>().raycastTarget, Is.False);
        AssertWindowFrame((RectTransform)settingsWindow, MenuWindowFrame.SettingsSize);
        AssertWindowFrame((RectTransform)historyWindow, MenuWindowFrame.HistorySize);
        AssertTopRightClose(settingsWindow);
        AssertTopRightClose(historyWindow);
        Assert.That(settingsWindow.GetComponentsInChildren<TMP_Text>(true)
            .Any(text => text.text.Contains("BACK")), Is.False);
        Assert.That(settingsWindow.GetComponentsInChildren<TMP_Text>(true)
            .Any(text => text.text == "SPACE DIBEBLOS"), Is.False);
        Assert.That(historyWindow.GetComponentsInChildren<TMP_Text>(true)
            .Any(text => text.text == "SPACE DIBEBLOS"), Is.False);

        Assert.That(settingsScreen.gameObject.activeSelf, Is.False);
        settings.ToggleSettings();
        Assert.That(settingsScreen.gameObject.activeSelf, Is.True);
        settings.ToggleSettings();
        Assert.That(settingsScreen.gameObject.activeSelf, Is.False);
    }

    [Test]
    public void HistoryRowClickOpensItsRunSummaryAboveTheList()
    {
        GameObject root = new GameObject("History", typeof(RectTransform), typeof(Canvas),
            typeof(CanvasScaler), typeof(GraphicRaycaster));
        objects.Add(root);
        root.GetComponent<RectTransform>().sizeDelta = new Vector2(800f, 600f);
        GameHistory games = ScriptableObject.CreateInstance<GameHistory>();
        objects.Add(games);
        Run legacyRun = new Run(new System.DateTime(2026, 11, 8, 12, 30, 0), "Dibeblos",
            5, 120, 2, false);
        legacyRun.items = null;
        legacyRun.newUnlocks = null;
        legacyRun.telemetry = null;
        games.runs.Add(legacyRun);
        History history = root.AddComponent<History>();
        history.games = games;
        history.Show();

        Button row = history.transform.Find("Run history screen/History window/Body/Runs/Viewport/Rows")
            .GetComponentInChildren<Button>();
        row.onClick.Invoke();

        Transform summary = history.transform.Find("Canvas Run Summary");
        Assert.That(summary, Is.Not.Null);
        Assert.That(summary.GetComponent<Canvas>().sortingOrder, Is.GreaterThan(
            history.GetComponent<Canvas>().sortingOrder));
        RectTransform summaryRect = (RectTransform)summary;
        Assert.That(summaryRect.anchorMin, Is.EqualTo(Vector2.zero));
        Assert.That(summaryRect.anchorMax, Is.EqualTo(Vector2.one));
        Assert.That(summary.Find("Backdrop/Summary card"), Is.Not.Null);
        Assert.That(summary.Find("Backdrop").GetComponent<Image>().color.a, Is.Zero);
        Assert.That(summary.Find("Backdrop").GetComponent<Image>().raycastTarget, Is.False);
        Transform summaryCard = summary.Find("Backdrop/Summary card");
        AssertWindowFrame((RectTransform)summaryCard, MenuWindowFrame.SummarySize);
        AssertTopRightClose(summaryCard);
        Assert.That(summaryCard.GetComponentsInChildren<TMP_Text>(true)
            .Any(text => text.text.Contains("HISTORY")), Is.False);
        AssertTextFits(summaryCard, "history run summary");

        Button back = summary.GetComponentInChildren<Button>();
        back.onClick.Invoke();
        Assert.That(history.transform.Find("Run history screen").gameObject.activeSelf, Is.True);
    }

    [Test]
    public void EmptyHistoryLongestTextDoesNotOverflowOrTruncate()
    {
        GameObject root = new GameObject("History", typeof(RectTransform), typeof(Canvas),
            typeof(CanvasScaler), typeof(GraphicRaycaster));
        objects.Add(root);
        RectTransform rect = root.GetComponent<RectTransform>();
        rect.sizeDelta = new Vector2(800f, 600f);
        GameHistory games = ScriptableObject.CreateInstance<GameHistory>();
        objects.Add(games);
        History history = root.AddComponent<History>();
        history.games = games;

        history.Show();

        AssertTextFits(history.transform.Find("Run history screen"), "run history");
    }

    [Test]
    public void FullHistoryShowsNewestFirstScrollsAndLongestRealTextFits()
    {
        GameObject root = new GameObject("History", typeof(RectTransform), typeof(Canvas),
            typeof(CanvasScaler), typeof(GraphicRaycaster));
        objects.Add(root);
        root.GetComponent<RectTransform>().sizeDelta = new Vector2(800f, 600f);
        GameHistory games = ScriptableObject.CreateInstance<GameHistory>();
        objects.Add(games);
        for (int i = 1; i <= ProgressPersistence.MaxRunHistory; i++)
        {
            games.runs.Add(new Run(new System.DateTime(2026, 11, 8).AddMinutes(i),
                "Politician", new[] { Loadout.PlasmaGrenade, Loadout.GreedyWig,
                    Loadout.MagicMirror, Loadout.VampireFangs }, 42, 638, 12480, i % 2 == 0,
                i % 2 == 0 ? "Nobody" : "Blob"));
        }
        History history = root.AddComponent<History>();
        history.games = games;

        history.Show();

        Transform window = history.transform.Find("Run history screen/History window");
        Transform runs = window.Find("Body/Runs/Viewport/Rows");
        LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)runs);
        Canvas.ForceUpdateCanvases();
        TMP_Text newest = runs.GetChild(0).GetComponentInChildren<TMP_Text>();
        Assert.That(newest.text, Does.StartWith("08.11.2026 · 00:50"));
        Assert.That(runs.GetChild(runs.childCount - 1).GetComponentInChildren<TMP_Text>().text,
            Does.StartWith("08.11.2026 · 00:01"));
        ScrollRect scroll = window.GetComponentInChildren<ScrollRect>();
        Assert.That(scroll.vertical, Is.True);
        Assert.That(scroll.content.rect.height, Is.GreaterThan(scroll.viewport.rect.height));
        Button first = runs.GetChild(0).GetComponent<Button>();
        Button second = runs.GetChild(1).GetComponent<Button>();
        Assert.That(first.targetGraphic.color,
            Is.EqualTo((Color)new Color32(107, 232, 144, 255)));
        Assert.That(second.targetGraphic.color,
            Is.EqualTo((Color)new Color32(215, 141, 148, 255)));
        Assert.That(first.colors.highlightedColor, Is.Not.EqualTo(first.colors.normalColor));
        AssertTextFits(history.transform.Find("Run history screen"), "full run history");
    }

    private Canvas CreateCanvas() => CreateCanvas(new Vector2(800f, 600f));

    private Canvas CreateCanvas(Vector2 size)
    {
        GameObject root = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas));
        objects.Add(root);
        RectTransform rect = root.GetComponent<RectTransform>();
        rect.sizeDelta = size;
        return root.GetComponent<Canvas>();
    }

    private static Transform BuildMenuFixture(Canvas canvas)
    {
        Transform column = Rect("Backdrop", canvas.transform);
        column.gameObject.AddComponent<RawImage>().color = new Color(0f, 0f, 0f, .78f);
        OriginalButton("Button Play", "Play", column);
        OriginalButton("Button History", "History", column);
        OriginalButton("Button Quit", "Quit", column);
        Rect("SD logo", column).gameObject.AddComponent<RawImage>();
        Rect("DS image", column).gameObject.AddComponent<RawImage>();
        TextMeshProUGUI version = Rect("Version", column).gameObject.AddComponent<TextMeshProUGUI>();
        version.text = SceneVersionLabel();
        version.fontSize = 16f;
        version.fontStyle = FontStyles.Bold;
        version.enableAutoSizing = false;
        version.enableWordWrapping = false;
        version.overflowMode = TextOverflowModes.Overflow;
        return column;
    }

    private static string SceneVersionLabel() =>
        System.IO.File.ReadLines("Assets/Project/Scenes/Menu.unity")
            .Select(line => line.Trim())
            .Single(line => line.StartsWith("m_text: v "))
            .Substring("m_text: ".Length);

    private static void AssertColumnContentsFitWithoutOverlap(RectTransform column)
    {
        var bounds = new List<Bounds>();
        foreach (RectTransform child in column)
        {
            Bounds childBounds = RectTransformUtility.CalculateRelativeRectTransformBounds(
                column, child);
            Assert.That(childBounds.min.x, Is.GreaterThanOrEqualTo(column.rect.xMin - .01f),
                child.name);
            Assert.That(childBounds.max.x, Is.LessThanOrEqualTo(column.rect.xMax + .01f),
                child.name);
            Assert.That(childBounds.min.y, Is.GreaterThanOrEqualTo(column.rect.yMin - .01f),
                child.name);
            Assert.That(childBounds.max.y, Is.LessThanOrEqualTo(column.rect.yMax + .01f),
                child.name);
            if (child.name != "Flexible space") bounds.Add(childBounds);
        }
        bounds.Sort((left, right) => right.max.y.CompareTo(left.max.y));
        for (int i = 1; i < bounds.Count; i++)
            Assert.That(bounds[i].max.y, Is.LessThanOrEqualTo(bounds[i - 1].min.y + .01f));
    }

    private static RectTransform Rect(string name, Transform parent)
    {
        GameObject result = new GameObject(name, typeof(RectTransform));
        result.transform.SetParent(parent, false);
        return result.GetComponent<RectTransform>();
    }

    private static Button OriginalButton(string name, string label, Transform parent)
    {
        RectTransform rect = Rect(name, parent);
        rect.sizeDelta = new Vector2(112.977295f, 28.656616f);
        rect.localScale = new Vector3(2f, 2f, 1f);
        Image image = rect.gameObject.AddComponent<Image>();
        image.color = Color.white;
        Button button = rect.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        TMP_Text text = Rect("Text (TMP)", rect).gameObject.AddComponent<TextMeshProUGUI>();
        text.text = label;
        return button;
    }

    private static string[] ChipLabels(SchoolsDisplay display)
    {
        Transform chips = display.transform.Find("School chips");
        var result = new string[chips.childCount];
        for (int i = 0; i < chips.childCount; i++)
            result[i] = chips.GetChild(i).GetComponentInChildren<TMP_Text>().text;
        return result;
    }

    private static void AssertWindowFrame(RectTransform rect, Vector2 size)
    {
        Assert.That(rect.anchorMin, Is.EqualTo(Vector2.one * .5f));
        Assert.That(rect.anchorMax, Is.EqualTo(Vector2.one * .5f));
        Assert.That(rect.anchoredPosition, Is.EqualTo(MenuWindowFrame.Center));
        Assert.That(rect.sizeDelta, Is.EqualTo(size));
        Assert.That(rect.GetComponent<Outline>(), Is.Not.Null);
    }

    private static void AssertTopRightClose(Transform window)
    {
        Button close = window.GetComponentsInChildren<Button>(true)
            .Single(button => button.GetComponentInChildren<TMP_Text>(true).text == "×");
        RectTransform rect = close.GetComponent<RectTransform>();
        Assert.That(rect.anchorMin, Is.EqualTo(new Vector2(1f, .5f))
            .Or.EqualTo(new Vector2(1f, 1f)));
    }

    private static void AssertTextFits(Transform root, string screen)
    {
        LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)root);
        Canvas.ForceUpdateCanvases();
        foreach (TMP_Text text in root.GetComponentsInChildren<TMP_Text>(true))
        {
            if (string.IsNullOrWhiteSpace(text.text)) continue;
            text.ForceMeshUpdate(true, true);
            string context = $"{screen}: {text.transform.name} = {text.text}; " +
                $"rect {text.rectTransform.rect.size}, preferred {text.preferredWidth}x{text.preferredHeight}";
            Assert.That(text.enableAutoSizing, Is.False, context);
            Assert.That(text.overflowMode, Is.EqualTo(TextOverflowModes.Overflow), context);
            Assert.That(text.isTextOverflowing, Is.False, context);
            Assert.That(text.isTextTruncated, Is.False, context);
        }
    }
}
