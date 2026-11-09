using NUnit.Framework;
using UnityEditor;
using UnityEngine;

public class MovementTests
{
    [Test]
    public void DibeblosStandingStill_RampsToEachHeroLevelsValue()
    {
        HeroCalibration values = Calibration.Current.Hero("Dibeblos");
        for (int level = 1; level <= 5; level++)
        {
            var perk = new StandingStillAttackSpeed(true, values, level);
            perk.Advance(values.standingStillRampSeconds, false);
            Assert.That(perk.AttackSpeedMultiplier,
                Is.EqualTo(HeroLevels.PerkValue("Dibeblos", level)).Within(.001f));
            Assert.That(perk.AtFullSpeed, Is.True);
        }
    }

    [TestCase("Druid")]
    [TestCase("Welder")]
    [TestCase("Virus")]
    public void StandingStillAttackSpeed_DoesNotApplyToOtherHeroes(string hero)
    {
        var perk = new StandingStillAttackSpeed(false, Calibration.Current.Hero(hero));

        perk.Advance(30f, false);

        Assert.That(perk.AttackSpeedMultiplier, Is.EqualTo(1f));
        Assert.That(perk.AtFullSpeed, Is.False);
    }

    [Test]
    public void DibeblosStandingStill_DoesNotChangeDamageOrWanderAndDropsOnMovement()
    {
        var player = new GameObject("Stats");
        try
        {
            Stats stats = player.AddComponent<Stats>();
            float damage = stats.damage;
            float wander = stats.aimWander;
            HeroCalibration values = Calibration.Current.Hero("Dibeblos");
            var standingStill = new StandingStillAttackSpeed(true, values, 1);
            standingStill.Advance(values.standingStillRampSeconds, false);
            Assert.That(standingStill.AttackSpeedMultiplier,
                Is.EqualTo(values.standingStillMaxAttackSpeedMultiplier).Within(.001f));
            Assert.That(standingStill.AtFullSpeed, Is.True);
            Assert.That(stats.damage, Is.EqualTo(damage));
            Assert.That(stats.aimWander, Is.EqualTo(wander));

            standingStill.Advance(.01f, true);
            Assert.That(standingStill.AttackSpeedMultiplier, Is.EqualTo(1f));
            Assert.That(standingStill.AtFullSpeed, Is.False);
        }
        finally
        {
            Object.DestroyImmediate(player);
        }
    }

    [Test]
    public void PlayerMovement_DiagonalInputHasSameSpeedAsCardinalInput()
    {
        Vector3 cardinal = PlayerMovement.CalculateMovement(Vector2.right, 9f, 1f);
        Vector3 diagonal = PlayerMovement.CalculateMovement(Vector2.one, 9f, 1f);

        Assert.That(cardinal.magnitude, Is.EqualTo(9f).Within(0.001f));
        Assert.That(diagonal.magnitude, Is.EqualTo(cardinal.magnitude).Within(0.001f));
    }

    [TestCase(1f, 1f, PlayerMovementDirection.UpRight)]
    [TestCase(-1f, 1f, PlayerMovementDirection.UpLeft)]
    [TestCase(1f, -1f, PlayerMovementDirection.DownRight)]
    [TestCase(-1f, -1f, PlayerMovementDirection.DownLeft)]
    [TestCase(0f, 1f, PlayerMovementDirection.Up)]
    [TestCase(1f, 0f, PlayerMovementDirection.Right)]
    public void EightDirectionHero_ChoosesWalkFromMovementVector(float x, float y,
        PlayerMovementDirection expected)
    {
        Assert.That(PlayerMovement.DirectionFor(new Vector2(x, y), true), Is.EqualTo(expected));
    }

    [Test]
    public void FourDirectionHero_KeepsExistingHorizontalPriorityForDiagonalInput()
    {
        Assert.That(PlayerMovement.DirectionFor(new Vector2(-1f, 1f), false),
            Is.EqualTo(PlayerMovementDirection.Left));
    }

    [TestCase("Developer")]
    [TestCase("Politician")]
    public void NewHeroes_HaveEightDirectionAppearancesAndDiagonalControllers(string hero)
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(
            $"Assets/Project/Prefabs/Appearance {hero}.prefab");
        EightDirectionAppearance appearance = prefab.GetComponent<EightDirectionAppearance>();

        Assert.That(appearance, Is.Not.Null);
        if (appearance is AppearanceDeveloper developer)
        {
            Assert.That(developer.upRightController, Is.Not.Null);
            Assert.That(developer.downRightController, Is.Not.Null);
        }
        else if (appearance is AppearancePolitician politician)
        {
            Assert.That(politician.upRightController, Is.Not.Null);
            Assert.That(politician.downRightController, Is.Not.Null);
        }
    }

    [TestCase("Dibeblos")]
    [TestCase("Virus")]
    [TestCase("Welder")]
    public void ExistingHeroes_RemainFourDirectionAppearances(string hero)
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(
            $"Assets/Project/Prefabs/Appearance {hero}.prefab");

        Assert.That(prefab.GetComponent<EightDirectionAppearance>(), Is.Null);
    }

    [Test]
    public void Druid_UsesApprovedEightDirectionWalks()
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(
            "Assets/Project/Prefabs/Appearance Druid.prefab");
        AppearanceDeveloper druid = prefab.GetComponent<AppearanceDeveloper>();

        Assert.That(druid, Is.Not.Null);
        Assert.That(druid.upRightController, Is.Not.Null);
        Assert.That(druid.downRightController, Is.Not.Null);
    }

    [Test]
    public void DruidHealthBar_ClearsTheTallerCoatAndHead()
    {
        Assert.That(PlayerMovement.HealthBarOffset("Druid", 1.23f), Is.EqualTo(1.55f));
        Assert.That(PlayerMovement.HealthBarOffset("Dibeblos", 1.23f), Is.EqualTo(1.23f));
    }

    [Test]
    public void MobMovement_SpeedIsMeasuredInUnitsPerSecond()
    {
        Vector2 start = Vector2.zero;
        Vector2 target = Vector2.right * 10f;

        Vector2 afterOneSecond = Mob.CalculateNextPosition(start, target, 4f, 1f);
        Vector2 afterPhysicsTick = Mob.CalculateNextPosition(start, target, 4f, 0.02f);

        Assert.That(afterOneSecond.x, Is.EqualTo(4f).Within(0.001f));
        Assert.That(afterPhysicsTick.x, Is.EqualTo(0.08f).Within(0.001f));
    }

    [Test]
    public void FreshDruid_IsFasterThanChargerApproachWithoutStartingSpeedTrait()
    {
        GameSetup setup = ScriptableObject.CreateInstance<GameSetup>();
        GameObject player = new GameObject("Fresh Druid");

        try
        {
            setup.klass = "Druid";
            setup.Setup();
            Stats stats = player.AddComponent<Stats>();
            stats.Setup(setup);

            GameObject elitePrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Project/Prefabs/MobElite.prefab");
            Assert.That(elitePrefab, Is.Not.Null);
            float eliteSpeed = elitePrefab.GetComponent<Mob>().speed;

            Assert.That(stats.movementSpeed, Is.EqualTo(6f).Within(0.001f));
            Assert.That(eliteSpeed, Is.EqualTo(2.4f).Within(0.001f));
            Assert.That(stats.movementSpeed, Is.GreaterThan(eliteSpeed));
        }
        finally
        {
            Object.DestroyImmediate(player);
            Object.DestroyImmediate(setup);
        }
    }

    [Test]
    public void DirectMovementPlayerBody_DoesNotAcceptPhysicsPushes()
    {
        GameObject player = new GameObject("Player");
        Rigidbody2D body = player.AddComponent<Rigidbody2D>();
        body.velocity = new Vector2(3f, -2f);

        try
        {
            PlayerMovement.ConfigureBodyForDirectMovement(body);

            Assert.That(body.bodyType, Is.EqualTo(RigidbodyType2D.Kinematic));
            Assert.That(body.velocity, Is.EqualTo(Vector2.zero));
            Assert.That(body.angularVelocity, Is.EqualTo(0f));
        }
        finally
        {
            Object.DestroyImmediate(player);
        }
    }

    [Test]
    public void Dash_MovesSetDistanceAndWaitsForRecharge()
    {
        GameObject player = new GameObject("Player");
        try
        {
            Stats stats = player.AddComponent<Stats>();
            stats.dashUnlocked = true;
            stats.dashDistance = 3f;
            stats.dashRecharge = 4f;
            var dash = new DashAbility(stats);

            Assert.That(dash.TryStart(Vector2.right, 10f), Is.True);
            Vector3 first = Vector3.zero;
            Assert.That(dash.Advance(Calibration.Current.dash.duration * .5f, out Vector3 firstHalf), Is.True);
            first += firstHalf;
            Assert.That(first.magnitude, Is.GreaterThan(0f).And.LessThan(3f), "dash animates over several frames");
            Assert.That(dash.Advance(Calibration.Current.dash.duration * .5f, out Vector3 secondHalf), Is.True);
            first += secondHalf;
            Assert.That(first.x, Is.EqualTo(3f).Within(.001f));
            Assert.That(first.y, Is.EqualTo(0f).Within(.001f));
            Assert.That(dash.TryStart(Vector2.up, 13.99f), Is.False);
            Assert.That(dash.RechargeProgress(12f), Is.EqualTo(.5f).Within(.001f));
            Assert.That(dash.TryStart(Vector2.up, 14f), Is.True);
        }
        finally
        {
            Object.DestroyImmediate(player);
        }
    }

    [TestCase("Virus", true)]
    [TestCase("Dibeblos", false)]
    [TestCase("Druid", false)]
    [TestCase("Welder", false)]
    public void FreshHero_OnlyVirusStartsWithDash(string hero, bool expectedDash)
    {
        GameSetup setup = ScriptableObject.CreateInstance<GameSetup>();
        GameObject player = new GameObject("Fresh " + hero);
        try
        {
            setup.klass = hero;
            setup.Setup();
            Stats stats = player.AddComponent<Stats>();
            stats.Setup(setup);

            Assert.That(stats.dashUnlocked, Is.EqualTo(expectedDash));
            Assert.That(stats.dashDistance, Is.EqualTo(expectedDash ? Calibration.Current.dash.distance : 0f));
            Assert.That(stats.dashRecharge, Is.EqualTo(expectedDash ? Calibration.Current.dash.recharge : 0f));
            Assert.That(new DashAbility(stats).TryStart(Vector2.right, 0f), Is.EqualTo(expectedDash));
        }
        finally
        {
            Object.DestroyImmediate(player);
            Object.DestroyImmediate(setup);
        }
    }

    [Test]
    public void VirusHeroPicker_SaysDashOnSpace()
    {
        string text = PickHero.HeroKitText(Calibration.Current.Hero("Virus"));

        Assert.That(text, Does.Contain("<b>HERO PERK</b>  Dash on Space"));
    }

    [Test]
    public void SpecialistHealthBars_MatchRegularMobWorldScale()
    {
        float regularScale = HealthBarWorldScale("Assets/Project/Prefabs/Mob2.prefab");

        Assert.That(HealthBarWorldScale("Assets/Project/Prefabs/MobBrute.prefab"), Is.EqualTo(regularScale).Within(0.001f));
        Assert.That(HealthBarWorldScale("Assets/Project/Prefabs/MobElite.prefab"), Is.EqualTo(regularScale).Within(0.001f));
    }

    [Test]
    public void Mob2_UsesItsTwelveFrameAstronautWalkCycle()
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Project/Prefabs/Mob2.prefab");
        MobVisualFeedback feedback = prefab.GetComponent<MobVisualFeedback>();

        Assert.That(feedback.walkFrames, Has.Length.EqualTo(12));
        Assert.That(feedback.walkFramesPerSecond, Is.EqualTo(12f));
        Assert.That(feedback.walkFrames[0].name, Is.EqualTo("hero_walk_0001"));
        Assert.That(feedback.walkFrames[11].name, Is.EqualTo("hero_walk_0012"));
    }

    private static float HealthBarWorldScale(string prefabPath)
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
        Health health = prefab.GetComponentInChildren<Health>();
        Assert.That(prefab, Is.Not.Null, prefabPath);
        Assert.That(health, Is.Not.Null, prefabPath);
        return prefab.transform.localScale.x * health.transform.localScale.x;
    }
}
