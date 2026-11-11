using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class StatsView : MonoBehaviour
{
    public static readonly Vector2 Size = new Vector2(620f, 540f);

    private RectTransform content;
    private Action close;

    public static StatsView Create(Transform parent, Action onClose = null)
    {
        StatsView view = UiBlocks.Overlay(parent, "Shared stats view", true).AddComponent<StatsView>();
        view.close = onClose;
        view.Build();
        return view;
    }

    public void Render(StatsViewData data)
    {
        for (int i = content.childCount - 1; i >= 0; i--)
        {
            GameObject child = content.GetChild(i).gameObject;
            if (Application.isPlaying) Destroy(child);
            else DestroyImmediate(child);
        }

        foreach (StatsViewSection section in data.Sections)
        {
            RectTransform rows = UiBlocks.Section(content, section.Heading);
            foreach (StatsViewRow row in section.Rows)
                AddRow(rows, row);
        }
        Canvas.ForceUpdateCanvases();
    }

    private void Build()
    {
        RectTransform window = UiBlocks.Window(transform, "Stats window");
        window.anchorMin = window.anchorMax = window.pivot = Vector2.one * .5f;
        window.sizeDelta = Size;
        UiBlocks.Header(window, "Run stats", Close);
        content = UiBlocks.List(UiBlocks.Body(window), "Sections");
    }

    private static void AddRow(Transform section, StatsViewRow row)
    {
        TMP_Text value = UiBlocks.Row(section, row.Label, row.Value);
        if (row.Detail == null)
        {
            AreaIconText.Apply(value, row.ShowsAreaIcon);
            value.GetComponent<LayoutElement>().minWidth = value.preferredWidth;
            return;
        }
        TMP_Text detail = UiBlocks.Row(section, row.Detail).GetComponentInChildren<TMP_Text>();
        AreaIconText.Apply(detail, row.ShowsAreaIcon);
    }

    private void Close()
    {
        if (close != null) close();
        else gameObject.SetActive(false);
    }
}
