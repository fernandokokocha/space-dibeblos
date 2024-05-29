using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using TMPro;
using UnityEngine.UI;

class Perk
{
    public string name;
    public float weight;
    public Color color;
    public Action callback;
    public bool picked = false;

    public Perk(string name, float weight, Color color, Action callback)
    {
        this.name = name;
        this.weight = weight;
        this.color = color;
        this.callback = callback;
    }
}

public class LevelUp : MonoBehaviour
{
    public Transform player;
    public GameManager gameManager;

    private Canvas canvas;
    private Stats stats;
    private Perk[] perks;
    private Transform[] choices;

    void Start()
    {
        perks = new Perk[] {
            new Perk("+10% attack speed", 1.0f, Color.green, PickAttackSpeed),
            new Perk("+10% damage", 1.0f, Color.red, PickDamage),
            new Perk("+1 projectile", 0.5f, Color.yellow, PickProjectlies),
            new Perk("+10% attack range", 1.0f, Color.magenta, PickRange),
            new Perk("+10% life steal", 1.0f, Color.white, PickLifeSteal),
            new Perk("+10% movement speed", 1.0f, Color.cyan, PickMovementSpeed),
        };
        choices = new Transform[]
        {
            transform.Find("Choice 1"),
            transform.Find("Choice 2"),
            transform.Find("Choice 3"),
        };

        player.GetComponent<XP>().OnLevelUp += HandleLevelUp;
        stats = player.GetComponent<Stats>();
        canvas = GetComponent<Canvas>();
        canvas.enabled = false;
    }
    public void PickDamage()
    {
        canvas.enabled = false;
        stats.damage += stats.baseDamage * 0.1f;
        gameManager.ResumeGame();
    }

    public void PickAttackSpeed()
    {
        canvas.enabled = false;
        stats.attackSpeed += stats.baseAttackSpeed * 0.1f;
        stats.cooldown = 1 / stats.attackSpeed;
        gameManager.ResumeGame();
    }

    public void PickProjectlies()
    {
        canvas.enabled = false;
        stats.projectiles++;
        gameManager.ResumeGame();
    }

    public void PickRange()
    {
        canvas.enabled = false;
        stats.range += stats.baseRange * 0.1f;
        gameManager.ResumeGame();
    }
    public void PickLifeSteal()
    {
        canvas.enabled = false;
        stats.lifesteal += 0.1f;
        gameManager.ResumeGame();
    }
    public void PickMovementSpeed()
    {
        canvas.enabled = false;
        stats.movementSpeed += stats.baseMovementSpeed * 0.1f;
        gameManager.ResumeGame();
    }

    private void HandleLevelUp()
    {
        gameManager.PauseGame();
        GetComponent<AudioSource>().Play();

        for (int j = 0; j < perks.Length; j++)
        {
            perks[j].picked = false;
        }

        for (int i = 0; i < 3; i++)
        {
            float sumOfWeights = 0.0f;
            for (int j = 0; j < perks.Length; j++)
            {
                if (perks[j].picked) continue;
                sumOfWeights += perks[j].weight;
            }
            float rand = UnityEngine.Random.Range(0.0f, sumOfWeights);
            float acc = 0.0f;
            int foundIndex = -1;
            int testIndex = 0;
            while (foundIndex == -1)
            {
                if (perks[testIndex].picked)
                {
                    testIndex++;
                    continue;
                }

                acc += perks[testIndex].weight;
                if (acc > rand)
                {
                    foundIndex = testIndex;
                }
                testIndex++;
            }

            perks[foundIndex].picked = true;

            choices[i].Find("Text (TMP)").GetComponent<TMP_Text>().text = perks[foundIndex].name;
            choices[i].GetComponent<Image>().color = perks[foundIndex].color;
            choices[i].GetComponent<Button>().onClick.RemoveAllListeners();
            choices[i].GetComponent<Button>().onClick.AddListener(delegate { perks[foundIndex].callback(); });
        };

        canvas.enabled = true;
    }


}
