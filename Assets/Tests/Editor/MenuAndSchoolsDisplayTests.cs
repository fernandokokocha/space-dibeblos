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
    public void MainMenuBuildsAllFiveEntriesInMockupOrderWithOriginalButtonStyle()
    {
        Canvas canvas = CreateCanvas();
        Transform backdrop = Rect("Backdrop", canvas.transform);
        Button play = OriginalButton("Button Play", "Play", backdrop);
        Button history = OriginalButton("Button History", "History", backdrop);
        Button quit = OriginalButton("Button Quit", "Quit", backdrop);
        Color originalColor = history.GetComponent<Image>().color;
        Vector3 originalScale = history.transform.localScale;
        Rect("SD logo", backdrop).gameObject.AddComponent<RawImage>();
        Rect("DS image", backdrop).gameObject.AddComponent<RawImage>();
        Rect("Version", backdrop).gameObject.AddComponent<TextMeshProUGUI>().text =
            "v 0.8 (2026-10-23)";

        Assert.DoesNotThrow(() => MenuLayout.Apply(canvas.transform, () => { }));

        CollectionAssert.AreEqual(MenuLayout.Entries, MenuLayout.VisibleEntries(canvas.transform));
        foreach (Button button in backdrop.GetComponentsInChildren<Button>())
        {
            Assert.That(button.GetComponent<Image>().color, Is.EqualTo(originalColor));
            Assert.That(button.transform.localScale, Is.EqualTo(originalScale));
            Assert.That(button.interactable, Is.True, button.name);
        }
        Assert.That(play.GetComponent<RectTransform>().anchoredPosition.x,
            Is.EqualTo(history.GetComponent<RectTransform>().anchoredPosition.x));
        Assert.That(quit.GetComponent<RectTransform>().anchoredPosition.x,
            Is.EqualTo(history.GetComponent<RectTransform>().anchoredPosition.x));
    }

    [Test]
    public void MenuEyesUseApprovedArtAndSitBehindTheMenuPanel()
    {
        Canvas canvas = CreateCanvas();
        MenuEyes eyes = MenuEyes.Create(canvas.transform);

        Image image = eyes.GetComponent<Image>();
        Assert.That(image.sprite, Is.Not.Null);
        Assert.That(image.raycastTarget, Is.False);
        Assert.That(eyes.transform.GetSiblingIndex(), Is.Zero);
        RectTransform rect = (RectTransform)eyes.transform;
        Assert.That(rect.anchorMin, Is.EqualTo(new Vector2(.43f, .12f)));
        Assert.That(typeof(MenuEyes).GetMethod("Update",
            System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic),
            Is.Null, "The lurking eyes must remain still.");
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

        Button row = history.transform.Find("Run history screen/History window/Viewport/Runs")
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

    private Canvas CreateCanvas()
    {
        GameObject root = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas));
        objects.Add(root);
        RectTransform rect = root.GetComponent<RectTransform>();
        rect.sizeDelta = new Vector2(800f, 600f);
        return root.GetComponent<Canvas>();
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
        Assert.That(rect.anchoredPosition.x - size.x * .5f, Is.GreaterThanOrEqualTo(-60f),
            "The dialog must stay to the right of the 340 px menu strip.");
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
