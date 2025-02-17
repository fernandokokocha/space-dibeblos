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
    public Button rerollButton;

    private GameManager gameManager;
    private Stats stats;
    private List<IPerk> perks;
    private PerkButton[] choices;

    void Awake()
    {
        canvas.worldCamera = Camera.main;
        canvas.enabled = false;

        choices = new PerkButton[]
        {
            transform.Find("Choice 1").GetComponent<PerkButton>(),
            transform.Find("Choice 2").GetComponent<PerkButton>(),
            transform.Find("Choice 3").GetComponent<PerkButton>()
        };
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1) || Input.GetKeyDown(KeyCode.Keypad1))
        {
            choices[0].Pick();
        }
        else if (Input.GetKeyDown(KeyCode.Alpha2) || Input.GetKeyDown(KeyCode.Keypad2))
        {
            choices[1].Pick();
        }
        else if (Input.GetKeyDown(KeyCode.Alpha3) || Input.GetKeyDown(KeyCode.Keypad3))
        {
            choices[2].Pick();
        }
    }
    public void PickDamage(Stats stats, IPerk perk)
    {
        stats.damage += stats.baseDamage * 0.05f * perk.GetRarityMultiplier();
    }
    public void PickAttackSpeed(Stats stats, IPerk perk)
    {
        stats.attackSpeed += stats.baseAttackSpeed * 0.04f * perk.GetRarityMultiplier();
        stats.cooldown = 1 / stats.attackSpeed;
    }
    public void PickProjectlies(Stats stats, IPerk perk)
    {
        int bonusProjectiles = perk.GetRarityMultiplier();
        stats.projectiles += bonusProjectiles;
    }
    public void PickRange(Stats stats, IPerk perk)
    {
        stats.range += stats.baseRange * 0.1f * perk.GetRarityMultiplier();
    }
    public void PickLifeSteal(Stats stats, IPerk perk)
    {
        stats.lifesteal += 0.05f * perk.GetRarityMultiplier();
    }
    public void PickCritChance(Stats stats, IPerk perk)
    {
        stats.critChance += 0.05f * perk.GetRarityMultiplier();
    }
    public void PickCritMultiplier(Stats stats, IPerk perk)
    {
        stats.critMultiplier += 0.25f * perk.GetRarityMultiplier();
    }
    public void PickDodge(Stats stats, IPerk perk)
    {
        stats.dodge += 0.03f * perk.GetRarityMultiplier();
    }
    public void PickProjectilesDamage(Stats stats, IPerk perk)
    {
        stats.projectileDamagePercent += 0.05f * perk.GetRarityMultiplier();
    }
    public void PickArmor(Stats stats, IPerk perk)
    {
        stats.armor += 2 * perk.GetRarityMultiplier();
        stats.damageReduction = Rules.ArmorToDamageReduction(stats.armor);
    }
    public void Show(Transform player, GameManager gameManager)
    {
        Assert.IsTrue(gameManager.paused, "LevelUp.Show: Expected game to be paused but it is not.");

        GetComponent<AudioSource>().Play();

        this.stats = player.GetComponent<Stats>();
        this.gameManager = gameManager;

        RollPerks();

        canvas.enabled = true;
    }
    public void RollPerks()
    {
        perks = new List<IPerk> {
            new NormalPerk("+X% attack speed", 4, 1.0f, Color.green, PickAttackSpeed),
            new NormalPerk("+X% damage", 5, 1.0f, Color.red, PickDamage),
            new NormalPerk("+X% attack range", 10, 1.0f, Color.magenta, PickRange),
            new NormalPerk("+X% life steal (effect)", 5, 1.0f, Color.white, PickLifeSteal),
            new NormalPerk("+X% crit chance (effect)", 5, 1.0f, Color.cyan, PickCritChance),
            new NormalPerk("+X% crit multiplier", 25, 1.0f, new Color32(174,138,255,255), PickCritMultiplier),
            new NormalPerk("+X% non-main projectiles damage", 5, 1.0f, new Color32(153,247,89,255), PickProjectilesDamage),
            new NormalPerk("+X armor", 2, 1.0f, new Color32(74,86,96,255), PickArmor),
        };

        IPerk projectilePerk = new ProjectilesPerk("+X projectile", 1, 1f, Color.yellow, PickProjectlies, stats);
        if (projectilePerk.ShouldShow(stats))
        {
            perks.Add(projectilePerk);
        }

        IPerk dodgePerk = new DodgePerk("+X% dodge", 3, 1f, new Color32(42, 119, 196, 255), PickDodge, stats);
        if (dodgePerk.ShouldShow(stats))
        {
            perks.Add(dodgePerk);
        }

        for (int j = 0; j < perks.Count; j++)
        {
            perks[j].picked = false;
        }

        for (int i = 0; i < 3; i++)
        {
            float sumOfWeights = 0.0f;
            for (int j = 0; j < perks.Count; j++)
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

            choices[i].Decorate(perks[foundIndex], stats, Clean);
        };

        rerollButton.transform.GetChild(0).GetComponent<TMP_Text>().text = $"Reroll ({stats.rerollsLeft}) left";
        rerollButton.gameObject.SetActive(stats.rerollsLeft > 0);
    }
    public void Clean()
    {
        canvas.enabled = false;
        gameManager.ResumeGame();
        Destroy(gameObject);
    }
    public void Reroll()
    {
        stats.rerollsLeft--;
        RollPerks();
    }
}
