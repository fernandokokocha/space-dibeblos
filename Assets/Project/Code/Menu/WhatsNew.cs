using TMPro;
using UnityEngine;
using UnityEngine.UI;

public static class WhatsNew
{
    public const string SeenVersionKey = "space-dibeblos.whats-new-seen";

    public static readonly (string title, string text, bool areaIcon)[] Entries =
    {
        ("Schools", "Perks come in six schools. You start in your hero's school and can hold three. " +
            "Every 5th level, a special perk from one of them.", false),
        ("Shrines", "Shrines pop up mid-run, each with a grumpy guard. Beat the guard: " +
            "a free perk and a short boost.", false),
        ("Area", "A new stat. Blasts, pops and auras grow with it. Anything that does shows this icon:", true),
        ("Solbebid", "The boss learned four new tricks. One of them is hiccups.", false),
        ("Hostages", "Solbebid is holding two heroes. Beat him to set them free.", false),
        ("Levels", "Spend currency on levels for your hero and your weapon.", false)
    };

    public static bool ShouldShow(string version) =>
        PlayerPrefs.GetString(SeenVersionKey, string.Empty) != version;

    public static void MarkSeen(string version)
    {
        PlayerPrefs.SetString(SeenVersionKey, version);
        PlayerPrefs.Save();
    }
}

public sealed class WhatsNewView : MonoBehaviour
{
    private GameObject screen;

    public static WhatsNewView Create(Transform parent)
    {
        WhatsNewView view = UiBlocks.Overlay(parent, "What's new overlay").AddComponent<WhatsNewView>();
        view.Build();
        return view;
    }

    public bool IsOpen => screen.activeSelf;

    public void Open()
    {
        screen.SetActive(true);
        transform.SetAsLastSibling();
    }

    public void Close() => screen.SetActive(false);

    private void Build()
    {
        screen = UiBlocks.Overlay(transform, "What's new screen");
        RectTransform window = UiBlocks.Window(screen.transform, "What's new panel");
        MenuWindowFrame.Apply(window, MenuWindowFrame.WhatsNewSize);
        UiBlocks.Header(window, "What's new", Close);
        RectTransform body = UiBlocks.Body(window);
        Transform list = UiBlocks.List(body, "Entries");
        Transform entries = UiBlocks.Column(list, "Entry column", UiBlocks.Gap);
        foreach ((string title, string text, bool areaIcon) in WhatsNew.Entries)
        {
            RectTransform entry = UiBlocks.Column(entries, title);
            UiBlocks.Title(entry, title);
            TMP_Text line = UiBlocks.Row(entry, text).GetComponentInChildren<TMP_Text>();
            if (areaIcon) AreaIconText.Apply(line, true);
        }
        Button done = UiBlocks.Button(body, "Off we go", UiPalette.Yellow);
        done.onClick.AddListener(Close);
        screen.SetActive(false);
    }
}
