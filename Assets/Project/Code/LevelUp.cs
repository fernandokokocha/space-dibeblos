using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;

public class LevelUp : MonoBehaviour
{
    public Transform player;
    public GameManager gameManager;

    private Canvas canvas;
    private Stats stats;

    void Start()
    {
        player.GetComponent<XP>().OnLevelUp += HandleLevelUp;
        stats = player.GetComponent<Stats>();
        canvas = GetComponent<Canvas>();
        canvas.enabled = false;
    }
    public void PickDamage()
    {
        canvas.enabled = false;
        stats.damage *= 1.2f;
        gameManager.ResumeGame();
    }

    public void PickAttackSpeed()
    {
        canvas.enabled = false;
        stats.cooldown *= 0.9f;
        gameManager.ResumeGame();
    }

    public void PickProjectlies()
    {
        canvas.enabled = false;
        stats.projectiles++;
        gameManager.ResumeGame();
    }

    private void HandleLevelUp()
    {
        gameManager.PauseGame();
        canvas.enabled = true;
    }
}
