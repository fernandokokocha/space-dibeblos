using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class MainMenuView : MonoBehaviour
{
    private const float SoundButtonWidth = 120f;

    private GameObject settings;
    private TMP_Text soundStatus;

    private void BuildSettings()
    {
        settings = UiBlocks.Overlay(transform, "Settings");
        RectTransform window = UiBlocks.Window(settings.transform, "Settings window");
        MenuWindowFrame.Apply(window, MenuWindowFrame.SettingsSize);
        UiBlocks.Header(window, "Settings", Close);
        RectTransform body = UiBlocks.Body(window);

        RectTransform sound = UiBlocks.Row(body, "Sound");
        Button toggle = UiBlocks.Button(sound, "", UiPalette.Paper, SoundButtonWidth);
        soundStatus = toggle.GetComponentInChildren<TMP_Text>();
        toggle.onClick.AddListener(ToggleSound);
        UpdateSoundStatus();

        settings.SetActive(false);
    }

    public static MainMenuView CreateSettingsOverlay(Transform parent)
    {
        GameObject root = UiBlocks.Overlay(parent, "Menu settings overlay");
        MainMenuView view = root.AddComponent<MainMenuView>();
        view.BuildSettings();
        return view;
    }

    public bool IsOpen => settings.activeSelf;

    public void ToggleSettings()
    {
        if (IsOpen) Close();
        else Open();
    }

    public void Open()
    {
        settings.SetActive(true);
        transform.SetAsLastSibling();
        UpdateSoundStatus();
    }

    public void Close() => settings.SetActive(false);

    private void ToggleSound()
    {
        AudioListener.volume = AudioListener.volume > 0f ? 0f : 1f;
        UpdateSoundStatus();
    }

    private void UpdateSoundStatus()
    {
        soundStatus.text = AudioListener.volume > 0f ? "On" : "Off";
    }
}

public static class MenuWindowFrame
{
    public static readonly Vector2 SettingsSize = new Vector2(420f, 280f);
    public static readonly Vector2 HistorySize = new Vector2(620f, 460f);
    public static readonly Vector2 SummarySize = new Vector2(620f, 460f);
    public static readonly Vector2 CatalogSize = new Vector2(620f, 460f);
    public static readonly Vector2 WhatsNewSize = new Vector2(620f, 460f);
    public static readonly Vector2 Center = Vector2.zero;

    public static void Apply(RectTransform rect, Vector2 size)
    {
        rect.anchorMin = rect.anchorMax = rect.pivot = Vector2.one * .5f;
        rect.anchoredPosition = Center;
        rect.sizeDelta = size;
    }
}
