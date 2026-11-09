using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public class RunDirectorTests
{
    [Test]
    public void VictoryLap_EndsOnlyAfterItsFullDuration()
    {
        var lap = new VictoryLap(602.5f, 10f);

        Assert.That(lap.Remaining(602.5f), Is.EqualTo(10f));
        Assert.That(lap.IsComplete(612.49f), Is.False);
        Assert.That(lap.Remaining(612.49f), Is.EqualTo(.01f).Within(.001f));
        Assert.That(lap.IsComplete(612.5f), Is.True);
        Assert.That(lap.Remaining(999f), Is.Zero);
    }

    [Test]
    public void ClearOtherMobs_RemovesEveryoneExceptTheDeadBoss()
    {
        GameObject bossObject = CreateBareMob("Boss");
        GameObject blobObject = CreateBareMob("Blob");
        GameObject bruteObject = CreateBareMob("Brute");
        try
        {
            Mob boss = bossObject.GetComponent<Mob>();
            Mob blob = blobObject.GetComponent<Mob>();
            Mob brute = bruteObject.GetComponent<Mob>();
            var living = new System.Collections.Generic.HashSet<Mob> { boss, blob, brute };
            var removed = new System.Collections.Generic.List<Mob>();

            int count = RunDirector.ClearOtherMobs(living, boss, removed.Add);

            Assert.That(count, Is.EqualTo(2));
            CollectionAssert.AreEquivalent(new[] { blob, brute }, removed);
        }
        finally
        {
            Object.DestroyImmediate(bossObject);
            Object.DestroyImmediate(blobObject);
            Object.DestroyImmediate(bruteObject);
        }
    }

    private static GameObject CreateBareMob(string name)
    {
        GameObject mobObject = new GameObject(name, typeof(SpriteRenderer), typeof(Rigidbody2D));
        new GameObject("Health", typeof(Health)).transform.SetParent(mobObject.transform);
        mobObject.AddComponent<Mob>();
        return mobObject;
    }

    [TestCase(589f, 1f)]
    [TestCase(590f, 1f)]
    [TestCase(592.5f, 0.5f)]
    [TestCase(595f, 0f)]
    [TestCase(600f, 0f)]
    public void MainMusicVolume_FadesToSilenceBeforeBoss(float elapsed, float expected)
    {
        Assert.That(RunDirector.MainMusicVolume(elapsed, 590f, 595f),
            Is.EqualTo(expected).Within(0.001f));
    }

    [Test]
    public void Solbebid_AttacksDealTwoDamage()
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(
            "Assets/Project/Prefabs/MobBoss.prefab");
        EnemyDefinition definition = AssetDatabase.LoadAssetAtPath<EnemyDefinition>(
            "Assets/Project/ScriptableObjects/Enemies/Boss.asset");

        Assert.That(prefab.GetComponentInChildren<WeaponBoss>().damage, Is.EqualTo(2f));
        Assert.That(definition.contactDamage, Is.EqualTo(2f));
        Assert.That(definition.displayName, Is.EqualTo("Solbebid"));
    }

    [Test]
    public void CurrencyDropDecision_BlobNeverDropsEvenAfterGuaranteeTime()
    {
        CalibrationData data = Calibration.LoadRequired();

        Assert.That(CurrencyDrops.ShouldDrop(data.Mob("Blob"), 0f, 0, 300f, data.currency), Is.False);
    }

    [Test]
    public void CurrencyDropDecision_StopsAtThePerRunCap()
    {
        CalibrationData data = Calibration.LoadRequired();

        Assert.That(CurrencyDrops.ShouldDrop(data.Mob("Charger"), 0f,
            data.currency.perRunCap, 600f, data.currency), Is.False);
    }

    [Test]
    public void CurrencyDropDecision_FirstCanDropBeforeSecondDropTime()
    {
        CalibrationData data = Calibration.LoadRequired();

        Assert.That(CurrencyDrops.ShouldDrop(data.Mob("Charger"), 0f, 0,
            data.currency.secondDropAfter - .1f, data.currency), Is.True);
    }

    [Test]
    public void CurrencyDropDecision_SecondCannotDropBeforeItsTime()
    {
        CalibrationData data = Calibration.LoadRequired();

        Assert.That(CurrencyDrops.ShouldDrop(data.Mob("Charger"), 0f, 1,
            data.currency.secondDropAfter - .1f, data.currency), Is.False);
        Assert.That(CurrencyDrops.ShouldDrop(data.Mob("Charger"), 0f, 1,
            data.currency.secondDropAfter, data.currency), Is.True);
    }

    [Test]
    public void CurrencyDropDecision_GuaranteesNextEligibleKillAfterFourMinutes()
    {
        CalibrationData data = Calibration.LoadRequired();

        Assert.That(CurrencyDrops.ShouldDrop(data.Mob("Rogue"), .99f, 0, 239.9f, data.currency), Is.False);
        Assert.That(CurrencyDrops.ShouldDrop(data.Mob("Rogue"), .99f, 0, 240f, data.currency), Is.True);
        Assert.That(CurrencyDrops.ShouldDrop(data.Mob("Rogue"), .99f, 1, 240f, data.currency), Is.False);
    }

    [Test]
    public void CurrencyDropDecision_BossDropsIgnoreTheRegularCap()
    {
        CalibrationData data = Calibration.LoadRequired();

        Assert.That(CurrencyDrops.BossDropCount(data.currency.perRunCap, data.currency), Is.EqualTo(2));
    }

    [Test]
    public void PhaseAt_UsesAuthoredTimeWindows()
    {
        RunDirector.Phase[] phases =
        {
            new RunDirector.Phase { startTime = 0f, endTime = 120f },
            new RunDirector.Phase { startTime = 120f, endTime = 240f },
            new RunDirector.Phase { startTime = 240f, endTime = 600f }
        };

        Assert.That(RunDirector.PhaseAt(phases, 0f), Is.EqualTo(0));
        Assert.That(RunDirector.PhaseAt(phases, 119.99f), Is.EqualTo(0));
        Assert.That(RunDirector.PhaseAt(phases, 120f), Is.EqualTo(1));
        Assert.That(RunDirector.PhaseAt(phases, 599f), Is.EqualTo(2));
        Assert.That(RunDirector.PhaseAt(phases, 600f), Is.EqualTo(-1));
    }

    [Test]
    public void PhaseAt_ContinuesFinalPhaseDuringBossFight()
    {
        RunDirector.Phase[] phases =
        {
            new RunDirector.Phase { startTime = 0f, endTime = 600f, continuesAfterEnd = true }
        };

        Assert.That(RunDirector.PhaseAt(phases, 600f), Is.EqualTo(0));
        Assert.That(RunDirector.PhaseAt(phases, 3600f), Is.EqualTo(0));
    }

    [Test]
    public void EnemyProjectiles_UseDistinctOrangeDangerColor()
    {
        Color dangerOrange = new Color(1f, 0.25f, 0f, 1f);
        string[] projectilePaths =
        {
            "Assets/Project/Prefabs/Bullet Boss.prefab",
            "Assets/Project/Prefabs/Spitter Projectile.prefab"
        };

        foreach (string path in projectilePaths)
        {
            GameObject projectile = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            Assert.That(projectile.GetComponent<SpriteRenderer>().color,
                Is.EqualTo(dangerOrange), path);
        }
    }

    [Test]
    public void EveryEnemyProjectile_GetsTheSameDarkOutlineAndBrightCore()
    {
        GameObject player = new GameObject("Player");
        player.tag = "Player";
        GameObject[] projectiles =
        {
            Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(
                "Assets/Project/Prefabs/Bullet Boss.prefab")),
            Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(
                "Assets/Project/Prefabs/Spitter Projectile.prefab")),
            ShrineGuardProjectile.Create(Vector3.zero, Vector2.right,
                ShrineType.Control, null, null)
        };

        try
        {
            projectiles[0].GetComponent<BulletBoss>().Setup(1f, 1f, 1f, null);
            projectiles[1].GetComponent<SpitterProjectile>().Setup(
                null, Vector2.right, 1f, 1f, 1f, null);

            foreach (GameObject projectile in projectiles)
            {
                SpriteRenderer outline = projectile.transform
                    .Find(EnemyProjectileVisuals.OutlineName).GetComponent<SpriteRenderer>();
                SpriteRenderer core = projectile.transform
                    .Find(EnemyProjectileVisuals.CoreName).GetComponent<SpriteRenderer>();

                Assert.That(outline.color, Is.EqualTo(EnemyProjectileVisuals.OutlineColor),
                    projectile.name);
                Assert.That(core.color, Is.EqualTo(EnemyProjectileVisuals.CoreColor),
                    projectile.name);
                Assert.That(outline.transform.localScale.x, Is.GreaterThan(1f), projectile.name);
                Assert.That(core.transform.localScale.x, Is.LessThan(1f), projectile.name);
            }
        }
        finally
        {
            foreach (GameObject projectile in projectiles)
                Object.DestroyImmediate(projectile);
            Object.DestroyImmediate(player);
        }
    }

    [Test]
    public void WeightedPick_UsesTheWholeAuthoredWeightTable()
    {
        int[] weights = { 2, 3, 5 };

        Assert.That(RunDirector.WeightedIndex(weights, 0), Is.EqualTo(0));
        Assert.That(RunDirector.WeightedIndex(weights, 1), Is.EqualTo(0));
        Assert.That(RunDirector.WeightedIndex(weights, 2), Is.EqualTo(1));
        Assert.That(RunDirector.WeightedIndex(weights, 4), Is.EqualTo(1));
        Assert.That(RunDirector.WeightedIndex(weights, 5), Is.EqualTo(2));
        Assert.That(RunDirector.WeightedIndex(weights, 9), Is.EqualTo(2));
    }

    [Test]
    public void SpawnCount_FillsVacanciesWithoutBreakingGroupOrPopulationTarget()
    {
        Assert.That(RunDirector.SpawnCount(10, 14, 5), Is.EqualTo(4));
        Assert.That(RunDirector.SpawnCount(4, 14, 5), Is.EqualTo(5));
        Assert.That(RunDirector.SpawnCount(14, 14, 5), Is.Zero);
    }

    [Test]
    public void HeroSongs_PicksTheChosenHerosPair()
    {
        AudioClip druidA = AudioClip.Create("druid a", 1, 1, 44100, false);
        AudioClip druidB = AudioClip.Create("druid b", 1, 1, 44100, false);
        AudioClip welder = AudioClip.Create("welder", 1, 1, 44100, false);
        RunDirector.HeroMusic[] music =
        {
            new RunDirector.HeroMusic { hero = "Welder", songs = new[] { welder } },
            new RunDirector.HeroMusic { hero = "Druid", songs = new[] { druidA, druidB } },
        };

        Assert.That(RunDirector.HeroSongs(music, "Druid"), Is.EqualTo(new[] { druidA, druidB }));
    }

    [Test]
    public void HeroSongs_HeroWithoutSongsKeepsTheSharedRunMusic()
    {
        RunDirector.HeroMusic[] music =
        {
            new RunDirector.HeroMusic { hero = "Welder", songs = new[] { AudioClip.Create("welder", 1, 1, 44100, false) } },
        };

        Assert.That(RunDirector.HeroSongs(music, "Virus"), Is.Empty);
    }

    [Test]
    public void GameScene_EveryHeroHasOwnStreamedSongs()
    {
        EditorSceneManager.OpenScene("Assets/Project/Scenes/Game.unity");
        RunDirector.HeroMusic[] music = Object.FindObjectOfType<RunDirector>().heroMusic;

        foreach (string hero in new[] { "Dibeblos", "Druid", "Welder", "Virus", "Developer", "Politician" })
        {
            AudioClip[] songs = RunDirector.HeroSongs(music, hero);
            Assert.That(songs, Is.Not.Empty.And.All.Not.Null, hero);
            foreach (AudioClip song in songs)
                Assert.That(song.loadType, Is.EqualTo(AudioClipLoadType.Streaming), song.name);
        }
    }

    [TestCase(false, false, 100f, true)]
    [TestCase(true, false, 100f, false)]
    [TestCase(false, false, 600f, false)]
    [TestCase(false, true, 100f, false)]
    public void ShouldStartNextSong_OnlyWhenTheLastOneEndedBeforeTheBossAndTheRunIsNotLost(
        bool playing, bool runLost, float elapsed, bool expected)
    {
        Assert.That(RunDirector.ShouldStartNextSong(2, playing, elapsed, 595f, runLost), Is.EqualTo(expected));
    }

    [Test]
    public void NextSong_PlaysThePairInTurnAndStartsOver()
    {
        Assert.That(RunDirector.NextSong(0, 2), Is.EqualTo(1));
        Assert.That(RunDirector.NextSong(1, 2), Is.EqualTo(0));
    }

    [Test]
    public void Shuffled_ReordersByTheRollsAndLeavesTheHerosListAlone()
    {
        string[] songs = { "a", "b", "c", "d" };

        Assert.That(RunDirector.Shuffled(songs, n => 0), Is.EqualTo(new[] { "b", "c", "d", "a" }));
        Assert.That(RunDirector.Shuffled(songs, n => n - 1), Is.EqualTo(new[] { "a", "b", "c", "d" }));
        Assert.That(songs, Is.EqualTo(new[] { "a", "b", "c", "d" }));
    }

    [Test]
    public void Shuffled_KeepsEverySongOnce()
    {
        string[] songs = { "a", "b", "c", "d" };

        Assert.That(RunDirector.Shuffled(songs, n => UnityEngine.Random.Range(0, n)), Is.EquivalentTo(songs));
    }

}
