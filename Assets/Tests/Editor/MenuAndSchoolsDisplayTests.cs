using System.Collections.Generic;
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
    public void HistoryRowClickOpensItsRunSummaryAboveTheList()
    {
        GameObject root = new GameObject("History", typeof(RectTransform), typeof(Canvas),
            typeof(CanvasScaler), typeof(GraphicRaycaster));
        objects.Add(root);
        root.GetComponent<RectTransform>().sizeDelta = new Vector2(800f, 600f);
        GameHistory games = ScriptableObject.CreateInstance<GameHistory>();
        objects.Add(games);
        games.runs.Add(new Run(new System.DateTime(2026, 11, 8, 12, 30, 0), "Dibeblos",
            5, 120, 2, false));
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

    private static string[] ChipLabels(SchoolsDisplay display)
    {
        Transform chips = display.transform.Find("School chips");
        var result = new string[chips.childCount];
        for (int i = 0; i < chips.childCount; i++)
            result[i] = chips.GetChild(i).GetComponentInChildren<TMP_Text>().text;
        return result;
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
