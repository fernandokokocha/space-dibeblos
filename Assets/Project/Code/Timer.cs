using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using TMPro;

public class Timer : MonoBehaviour
{
    private int playTime = 0;
    private TMP_Text text;

    void Start()
    {
        StartCoroutine(RecordTimeRoutine());
        text = GetComponent<TMP_Text>();
    }

    public IEnumerator RecordTimeRoutine()
    {
        TimeSpan ts;
        while (true)
        {
            yield return new WaitForSeconds(1);
            playTime += 1;

            ts = TimeSpan.FromSeconds(playTime);
            text.text = $"{ts.Minutes}:{ts.Seconds:00}";
        }
    }
}
