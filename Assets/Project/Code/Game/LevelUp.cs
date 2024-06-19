using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using TMPro;
using UnityEngine.UI;
using UnityEngine.Assertions;

public class LevelUp : MonoBehaviour
{
    public Canvas canvas;

    private GameManager gameManager;
    private Stats stats;
    private Health playerHealth;
    private IPerk[] perks;
    private Transform[] choices;

    void Awake()
    {
        canvas.worldCamera = Camera.main;
        canvas.enabled = false;

        choices = new Transform[]
        {
            transform.Find("Choice 1"),
            transform.Find("Choice 2"),
            transform.Find("Choice 3"),
        };
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1) || Input.GetKeyDown(KeyCode.Keypad1))
        {
            choices[0].GetComponent<Button>().onClick?.Invoke();
        }
        else if (Input.GetKeyDown(KeyCode.Alpha2) || Input.GetKeyDown(KeyCode.Keypad2))
        {
            choices[1].GetComponent<Button>().onClick?.Invoke();
        }
        else if (Input.GetKeyDown(KeyCode.Alpha3) || Input.GetKeyDown(KeyCode.Keypad3))
        {
            choices[2].GetComponent<Button>().onClick?.Invoke();
        }
    }
    public void PickDamage(Stats stats, IPerk perk)
    {
        canvas.enabled = false;
        stats.damage += stats.baseDamage * 0.03f * perk.GetRarityMultiplier();
        gameManager.ResumeGame();
        Destroy(gameObject);
    }

    public void PickAttackSpeed(Stats stats, IPerk perk)
    {
        canvas.enabled = false;
        stats.attackSpeed += stats.baseAttackSpeed * 0.03f * perk.GetRarityMultiplier();
        stats.cooldown = 1 / stats.attackSpeed;
        gameManager.ResumeGame();
        Destroy(gameObject);
    }

    public void PickProjectlies(Stats stats, IPerk perk)
    {
        canvas.enabled = false;
        int bonusProjectiles = perk.GetRarityMultiplier();
        stats.projectiles += bonusProjectiles;

        gameManager.ResumeGame();
        Destroy(gameObject);
    }

    public void PickRange(Stats stats, IPerk perk)
    {
        canvas.enabled = false;
        stats.range += stats.baseRange * 0.1f * perk.GetRarityMultiplier();
        gameManager.ResumeGame();
        Destroy(gameObject);
    }
    public void PickLifeSteal(Stats stats, IPerk perk)
    {
        canvas.enabled = false;
        stats.lifesteal += 0.01f * perk.GetRarityMultiplier();
        gameManager.ResumeGame();
        Destroy(gameObject);
    }
    public void PickCritChance(Stats stats, IPerk perk)
    {
        canvas.enabled = false;
        stats.critChance += 0.01f * perk.GetRarityMultiplier();
        gameManager.ResumeGame();
        Destroy(gameObject);
    }
    public void PickCritMultiplier(Stats stats, IPerk perk)
    {
        canvas.enabled = false;
        stats.critMultiplier += 0.1f * perk.GetRarityMultiplier();
        gameManager.ResumeGame();
        Destroy(gameObject);
    }
    public void PickDodge(Stats stats, IPerk perk)
    {
        canvas.enabled = false;
        stats.dodge += 0.01f * perk.GetRarityMultiplier();
        gameManager.ResumeGame();
        Destroy(gameObject);
    }
    public void PickProjectilesDamage(Stats stats, IPerk perk)
    {
        canvas.enabled = false;
        stats.projectileDamagePercent += 0.05f * perk.GetRarityMultiplier();
        gameManager.ResumeGame();
        Destroy(gameObject);
    }
    public void Show(Transform player, GameManager gameManager)
    {
        Assert.IsTrue(gameManager.paused, "LevelUp.Show: Expected game to be paused but it is not.");

        GetComponent<AudioSource>().Play();

        this.stats = player.GetComponent<Stats>();
        this.playerHealth = player.GetComponent<Health>();
        this.gameManager = gameManager;

        // disgusting, has to be done better.
        IPerk pp = new ProjectilesPerk("+X projectile", 1, 1f, Color.yellow, PickProjectlies, stats);
        if (pp.ShouldShow(stats))
        {
            perks = new IPerk[] {
                new NormalPerk("+X% attack speed", 3, 1.0f, Color.green, PickAttackSpeed),
                new NormalPerk("+X% damage", 3, 1.0f, Color.red, PickDamage),
                new NormalPerk("+X% attack range", 10, 1.0f, Color.magenta, PickRange),
                new NormalPerk("+X% life steal (effect)", 1, 1.0f, Color.white, PickLifeSteal),
                new NormalPerk("+X% crit chance (effect)", 1, 1.0f, Color.cyan, PickCritChance),
                new NormalPerk("+X% dodge", 1, 1.0f, new Color32(42,119,196, 255), PickDodge),
                new NormalPerk("+X% crit multiplier", 10, 1.0f, new Color32(174,138,255,255), PickCritMultiplier),
                new NormalPerk("+X% non-main projectiles damage", 5, 1.0f, new Color32(153,247,89,255), PickProjectilesDamage),
                pp
            };
        }
        else
        {
            perks = new IPerk[] {
                new NormalPerk("+X% attack speed", 3, 1.0f, Color.green, PickAttackSpeed),
                new NormalPerk("+X% damage", 3, 1.0f, Color.red, PickDamage),
                new NormalPerk("+X% attack range", 10, 1.0f, Color.magenta, PickRange),
                new NormalPerk("+X% life steal (effect)", 1, 1.0f, Color.white, PickLifeSteal),
                new NormalPerk("+X% crit chance (effect)", 1, 1.0f, Color.cyan, PickCritChance),
                new NormalPerk("+X% dodge", 1, 1.0f, new Color32(42,119,196, 255), PickDodge),
                new NormalPerk("+X% crit multiplier", 10, 1.0f, new Color32(174,138,255,255), PickCritMultiplier),
                new NormalPerk("+X% non-main projectiles damage", 5, 1.0f, new Color32(153,247,89,255), PickProjectilesDamage),
            };
        }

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
                if (perks[testIndex].picked || perks[testIndex].weight == 0.0f)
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

            // random rarity
            perks[foundIndex].RollRarity(stats.luck);

            choices[i].Find("Desc").GetComponent<TMP_Text>().text = perks[foundIndex].GetNameWithRarity();
            choices[i].GetComponent<Image>().color = perks[foundIndex].color;
            choices[i].GetComponent<Button>().onClick.RemoveAllListeners();
            choices[i].GetComponent<Button>().onClick.AddListener(delegate { perks[foundIndex].callback(stats, perks[foundIndex]); });

            switch (perks[foundIndex].rarity)
            {
                case Rarity.Common:
                    choices[i].Find("Rarity").GetComponent<TMP_Text>().text = $"<size=16>Common</size>";
                    break;
                case Rarity.Rare:
                    choices[i].Find("Rarity").GetComponent<TMP_Text>().text = $"<size=18>Rare</size>";
                    break;
                case Rarity.Epic:
                    choices[i].Find("Rarity").GetComponent<TMP_Text>().text = $"<size=20>Epic</size>";
                    break;
            }
        };

        canvas.enabled = true;
    }


}
