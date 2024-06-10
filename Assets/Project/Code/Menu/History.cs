using System.Collections;
using System.Collections.Generic;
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
    public void Show()
    {
        if (games.runs.ToArray().Length > 0)
        {
            for (int i = 0; i < games.runs.ToArray().Length; i++)
            {
                int index = games.runs.ToArray().Length - 1 - i;
                Run run = games.runs[index];
                GameObject row = Instantiate(row1.gameObject, Vector3.zero, Quaternion.identity, content.transform);
                row.GetComponent<Image>().color = run.success ? win : lose;
                row.transform.GetChild(0).GetComponent<TMP_Text>().text = $"#{index + 1} | {run.ended} | {run.klass} lvl {run.level} | {run.PlayTime()}";
            }

            Destroy(row1.gameObject);
        }
    }
}
