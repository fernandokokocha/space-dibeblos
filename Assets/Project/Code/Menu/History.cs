using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class History : MonoBehaviour
{
    public GameHistory games;
    public GameObject row1;
    public GameObject content;

    private GameObject listPanel;
    private RunSummaryView summary;
    private Action onBack;

    public void Show() => Show(null);

    public void Show(Action back)
    {
        onBack = back;
        Canvas canvas = GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.overrideSorting = true;
        DrawOrder.Put(canvas, DrawOrder.Panels);
        foreach (Transform child in transform)
            child.gameObject.SetActive(false);
        BuildList();
    }

    private void BuildList()
    {
        listPanel = UiBlocks.Overlay(transform, "Run history screen");
        RectTransform window = UiBlocks.Window(listPanel.transform, "History window");
        MenuWindowFrame.Apply(window, MenuWindowFrame.HistorySize);
        UiBlocks.Header(window, "History", CloseHistory);
        RectTransform runs = UiBlocks.List(UiBlocks.Body(window), "Runs");

        if (games.runs.Count == 0)
            UiBlocks.Label(runs, "No runs yet · the mobs are getting bored", UiBlocks.TextSize,
                TextAlignmentOptions.Center);
        for (int i = games.runs.Count - 1; i >= 0; i--)
            AddRun(runs, games.runs[i], i + 1);
    }

    private void AddRun(Transform parent, Run run, int runNumber)
    {
        Button button = UiBlocks.Button(parent, RunSummaryView.HistoryLabel(runNumber, run),
            run.success ? UiPalette.Win : UiPalette.Lose);
        button.GetComponentInChildren<TMP_Text>().alignment = TextAlignmentOptions.Left;
        button.onClick.AddListener(() => ShowSummary(run, runNumber));
    }

    private void ShowSummary(Run run, int runNumber)
    {
        listPanel.SetActive(false);
        summary = RunSummaryView.Show(run, BackToList, "< HISTORY", transform, runNumber);
        Canvas summaryCanvas = summary.GetComponent<Canvas>();
        DrawOrder.Put(summaryCanvas, DrawOrder.Panels, 10);
        summary.transform.SetAsLastSibling();
    }

    private void BackToList()
    {
        if (summary)
        {
            if (Application.isPlaying) Destroy(summary.gameObject);
            else DestroyImmediate(summary.gameObject);
        }
        listPanel.SetActive(true);
    }

    private void CloseHistory()
    {
        if (onBack != null) onBack();
        else Destroy(gameObject);
    }
}
