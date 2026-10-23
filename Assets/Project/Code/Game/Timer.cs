using System.Collections;
using UnityEngine;
using System;
using TMPro;

public class Timer : MonoBehaviour
{
    public int playTime = 0;
    private TMP_Text text;
    private float currentSecondStartedAt;

    public float PrecisePlayTime => playTime + Mathf.Clamp01(Time.time - currentSecondStartedAt);

    void Start()
    {
        currentSecondStartedAt = Time.time;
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
            currentSecondStartedAt = Time.time;

            ts = TimeSpan.FromSeconds(playTime);
            text.text = $"{ts.Minutes}:{ts.Seconds:00}";
        }
    }
}
