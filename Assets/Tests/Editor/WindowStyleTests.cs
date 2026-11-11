using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class WindowStyleTests
{
    private const string Code = "Assets/Project/Code/";

    private static readonly string[] OnTheBlocks =
    {
        "Menu/MainMenuView.cs",
        "Menu/History.cs",
        "RunSummaryView.cs",
        "Menu/CatalogView.cs",
        "StatsView.cs",
        "Menu/PickHero.cs",
        "Game/ChestRewards.cs",
        "Game/LevelUp.cs",
        "Game/ShrineBanner.cs",
        "Menu/WhatsNew.cs",
    };

    private static readonly Regex OwnStyle = new Regex(
        @"new\s+Color(32)?\s*\(|\bColor\.[a-z]|\bTMP_FontAsset\b|\.font\s*=|" +
        @"\.fontSize\s*=|\.fontStyle\s*=|\bFontStyles\.");

    [TestCaseSource(nameof(OnTheBlocks))]
    public void WindowOnTheBlocksDefinesNoColoursOrFontsOfItsOwn(string window)
    {
        string[] offending = File.ReadAllLines(Code + window)
            .Select((line, index) => $"{index + 1}: {line.Trim()}")
            .Where(line => OwnStyle.IsMatch(line))
            .ToArray();

        Assert.That(offending, Is.Empty,
            $"{window} must take its colours and fonts from UiBlocks and UiPalette only.");
    }

    [Test]
    public void EveryListedWindowExists()
    {
        foreach (string window in OnTheBlocks)
            Assert.That(File.Exists(Code + window), Is.True, window);
    }

    [Test]
    public void SettingsUsesTheBlocksFontAndPalette()
    {
        GameObject canvas = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas));
        try
        {
            ((RectTransform)canvas.transform).sizeDelta = new Vector2(800f, 600f);
            MainMenuView.CreateSettingsOverlay(canvas.transform).ToggleSettings();
            Color[] palette =
            {
                UiPalette.Paper, UiPalette.Ink, UiPalette.Yellow, UiPalette.Pink, Color.clear
            };

            TMP_Text[] texts = canvas.GetComponentsInChildren<TMP_Text>(true);
            Assert.That(texts, Is.Not.Empty);
            foreach (TMP_Text text in texts)
            {
                Assert.That(text.font, Is.EqualTo(UiBlocks.Font), text.text);
                Assert.That(text.color, Is.EqualTo(UiPalette.Ink), text.text);
            }
            foreach (Image image in canvas.GetComponentsInChildren<Image>(true)
                         .Where(image => image.name != "Shine"))
                Assert.That(palette, Does.Contain(image.color), image.name);
        }
        finally
        {
            Object.DestroyImmediate(canvas);
        }
    }
}
