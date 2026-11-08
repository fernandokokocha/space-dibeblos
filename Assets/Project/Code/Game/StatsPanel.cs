using System;
using UnityEngine;

public class StatsPanel : MonoBehaviour
{
    public Canvas canvas;
    private StatsView view;

    private void Awake()
    {
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        canvas.gameObject.SetActive(false);
    }

    public void Show(Stats stats, XP xp, Health health, GameSetup gameSetup, Action onClose = null)
    {
        if (!view)
        {
            foreach (Transform child in canvas.transform)
                child.gameObject.SetActive(false);
            view = StatsView.Create(canvas.transform, onClose);
        }
        CurrentSchools currentSchools = stats.GetComponent<CurrentSchools>();
        view.Render(StatsViewData.ForRun(stats, xp ? xp.level : 1, health, gameSetup,
            currentSchools ? currentSchools.Schools : null));
        canvas.gameObject.SetActive(true);
    }

    public void Hide()
    {
        canvas.gameObject.SetActive(false);
        Destroy(gameObject);
    }
}
