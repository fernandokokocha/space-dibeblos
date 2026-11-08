using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class History : MonoBehaviour
{
    public GameHistory games;
    public GameObject row1;
    public GameObject content;

    private Color transparent = new Color32(0, 0, 0, 0);
    private Color win = new Color32(0, 255, 0, 50);
    private Color lose = new Color32(255, 0, 0, 50);
    private GameObject listPanel;
    private RunSummaryView summary;

    public void Show()
    {
        listPanel = transform.Find("Panel Class").gameObject;
        if (games.runs.Count > 0)
        {
            for (int i = 0; i < games.runs.Count; i++)
            {
                int index = games.runs.Count - 1 - i;
                Run run = games.runs[index];
                GameObject row = Instantiate(row1.gameObject, Vector3.zero, Quaternion.identity, content.transform);
                row.GetComponent<Image>().color = run.success ? win : lose;
                row.transform.GetChild(0).GetComponent<TMP_Text>().text = RunSummaryView.HistoryLabel(index + 1, run);
                Button button = row.AddComponent<Button>();
                button.targetGraphic = row.GetComponent<Image>();
                int runNumber = index + 1;
                button.onClick.AddListener(() => ShowSummary(run, runNumber));
            }

            Destroy(row1.gameObject);
        }
    }

    private void ShowSummary(Run run, int runNumber)
    {
        listPanel.SetActive(false);
        summary = RunSummaryView.Show(run, BackToList, "< HISTORY", transform, runNumber);
    }

    private void BackToList()
    {
        if (summary)
            Destroy(summary.gameObject);
        listPanel.SetActive(true);
    }
}
