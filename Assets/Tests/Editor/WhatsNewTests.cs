using System.Linq;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class WhatsNewTests
{
    private string savedSeenVersion;
    private bool hadSeenVersion;

    [SetUp]
    public void RememberSeenVersion()
    {
        hadSeenVersion = PlayerPrefs.HasKey(WhatsNew.SeenVersionKey);
        savedSeenVersion = PlayerPrefs.GetString(WhatsNew.SeenVersionKey, string.Empty);
        PlayerPrefs.DeleteKey(WhatsNew.SeenVersionKey);
    }

    [TearDown]
    public void RestoreSeenVersion()
    {
        if (hadSeenVersion) PlayerPrefs.SetString(WhatsNew.SeenVersionKey, savedSeenVersion);
        else PlayerPrefs.DeleteKey(WhatsNew.SeenVersionKey);
    }

    [Test]
    public void ShowsOncePerVersion()
    {
        Assert.That(WhatsNew.ShouldShow("0.9.0"), Is.True, "never seen");

        WhatsNew.MarkSeen("0.9.0");
        Assert.That(WhatsNew.ShouldShow("0.9.0"), Is.False, "seen this version");
        Assert.That(WhatsNew.ShouldShow("1.0.0"), Is.True, "a newer version");
    }

    [Test]
    public void MenuStartOpensItForAnUnseenVersionOnly()
    {
        AssertMenuStartOpens(true, "first start in this version");
        AssertMenuStartOpens(false, "second start in the same version");
    }

    private static void AssertMenuStartOpens(bool expected, string context)
    {
        GameObject canvas = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas));
        try
        {
            typeof(MenuManager).GetMethod("ShowWhatsNewOnce",
                    System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic)
                .Invoke(null, new object[] { canvas.transform, new MenuWindows() });

            Assert.That(canvas.GetComponentInChildren<WhatsNewView>().IsOpen, Is.EqualTo(expected), context);
            Assert.That(WhatsNew.ShouldShow(Application.version), Is.False, context);
        }
        finally
        {
            Object.DestroyImmediate(canvas);
        }
    }

    [Test]
    public void NeverMentionsItems()
    {
        string text = string.Join("\n", WhatsNew.Entries.Select(entry => entry.title + " " + entry.text));

        Assert.That(text, Does.Not.Contain("item").IgnoreCase);
        foreach (string item in Loadout.PassiveItems)
            Assert.That(text, Does.Not.Contain(item), item);
    }

    [Test]
    public void BothCloseAndTheButtonCloseIt()
    {
        GameObject canvas = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas));
        try
        {
            WhatsNewView view = WhatsNewView.Create(canvas.transform);
            Assert.That(view.IsOpen, Is.False);
            foreach (Button button in view.GetComponentsInChildren<Button>(true))
            {
                view.Open();
                button.onClick.Invoke();
                Assert.That(view.IsOpen, Is.False, button.name);
            }
        }
        finally
        {
            Object.DestroyImmediate(canvas);
        }
    }

    [Test]
    public void EveryEntryFitsWithoutOverflowOrTruncation()
    {
        GameObject canvas = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas));
        try
        {
            ((RectTransform)canvas.transform).sizeDelta = new Vector2(800f, 600f);
            WhatsNewView view = WhatsNewView.Create(canvas.transform);
            view.Open();
            LayoutRebuilder.ForceRebuildLayoutImmediate(view.GetComponentInChildren<ScrollRect>().content);
            Canvas.ForceUpdateCanvases();

            TMP_Text[] texts = view.GetComponentsInChildren<TMP_Text>();
            foreach ((string title, string text, bool areaIcon) in WhatsNew.Entries)
            {
                Assert.That(texts.Any(value => value.text == title), title);
                TMP_Text line = texts.Single(value => value.text.StartsWith(text));
                Transform icon = line.transform.Find("Area icon");
                Assert.That(icon && icon.gameObject.activeSelf, Is.EqualTo(areaIcon),
                    $"{title} should {(areaIcon ? "" : "not ")}show the area icon");
            }
            foreach (TMP_Text text in texts.Where(value => !string.IsNullOrWhiteSpace(value.text)))
            {
                text.ForceMeshUpdate(true, true);
                string context = $"{text.text}; rect {text.rectTransform.rect.size}";
                Assert.That(text.isTextOverflowing, Is.False, context);
                Assert.That(text.isTextTruncated, Is.False, context);
            }
        }
        finally
        {
            Object.DestroyImmediate(canvas);
        }
    }
}
