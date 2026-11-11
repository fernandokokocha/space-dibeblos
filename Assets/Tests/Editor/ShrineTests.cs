using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class ShrineTests
{
    [SetUp]
    public void ResetRuntimeEffects()
    {
        ShrineEffectRuntime.Reset();
    }

    [TearDown]
    public void CleanUpRuntimeEffects()
    {
        ShrineEffectRuntime.Reset();
    }

    [Test]
    public void Schedule_UsesTheFourConfiguredSpawnTimes()
    {
        Assert.That(ShrineSchedule.SpawnIndexAt(89.99f), Is.EqualTo(-1));
        Assert.That(ShrineSchedule.SpawnIndexAt(90f), Is.EqualTo(0));
        Assert.That(ShrineSchedule.SpawnIndexAt(179.99f), Is.EqualTo(0));
        Assert.That(ShrineSchedule.SpawnIndexAt(180f), Is.EqualTo(1));
        Assert.That(ShrineSchedule.SpawnIndexAt(300f), Is.EqualTo(2));
        Assert.That(ShrineSchedule.SpawnIndexAt(450f), Is.EqualTo(3));
        Assert.That(ShrineSchedule.SpawnIndexAt(900f), Is.EqualTo(3));
    }

    [Test]
    public void TypeRoller_OverManyRollsIncludesEverySchoolAndRepeats()
    {
        var roller = new ShrineTypeRoller(ShrineSettings.TypeWeights);
        var seen = new HashSet<ShrineType>();
        var random = new System.Random(7);
        bool repeated = false;
        ShrineType? previous = null;

        for (int i = 0; i < 1000; i++)
        {
            ShrineType type = roller.Roll(random.NextDouble());
            seen.Add(type);
            repeated |= previous == type;
            previous = type;
        }

        Assert.That(seen, Has.Count.EqualTo(6));
        Assert.That(repeated, Is.True);
    }

    [Test]
    public void TypeRoller_CanRollTheHeroBannedSchool()
    {
        var roller = new ShrineTypeRoller(ShrineSettings.TypeWeights);
        PerkSchool banned = Calibration.Current.Hero("Druid").BannedSchool;

        Assert.That(ShrineSettings.School(roller.Roll(0d)), Is.EqualTo(banned));
    }

    [TestCase(ShrineType.Firepower, "FRENZY")]
    [TestCase(ShrineType.Precision, "BOMB")]
    [TestCase(ShrineType.Control, "FREEZE")]
    [TestCase(ShrineType.Greed, "MAGNET")]
    [TestCase(ShrineType.Bulk, "SHIELD")]
    [TestCase(ShrineType.Swift, "DASH")]
    public void EveryShrineMapsToWhatItsBannerGives(ShrineType type, string expected)
    {
        Assert.That(ShrineSettings.BannerName(type), Is.EqualTo(expected));
    }

    [Test]
    public void ClaimingPrecisionShrineUsesTheBombSound()
    {
        var objects = new List<GameObject>();
        try
        {
            var managerObject = new GameObject("Shrine manager");
            var player = new GameObject("Player");
            var mobs = new GameObject("Mobs");
            var gems = new GameObject("Gems");
            objects.Add(managerObject);
            objects.Add(player);
            objects.Add(mobs);
            objects.Add(gems);

            ShrineManager manager = managerObject.AddComponent<ShrineManager>();
            manager.Initialize(player.transform, mobs.transform, gems.transform, null, null,
                new GameObject[0], null);
            var played = new List<SoundEffect>();
            manager.RewardSoundPlayed += played.Add;
            MethodInfo applyEffect = typeof(ShrineManager).GetMethod("ApplyEffect",
                BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.That(applyEffect, Is.Not.Null);

            applyEffect.Invoke(manager, new object[] { ShrineType.Precision });

            CollectionAssert.AreEqual(new[] { SoundEffect.ShrineBomb }, played);
        }
        finally
        {
            DestroyAll(objects);
        }
    }

    [Test]
    public void EveryShrineBannerAndLongestTimerFitWithoutOverflowOrTruncation()
    {
        GameObject canvas = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas));
        try
        {
            ((RectTransform)canvas.transform).sizeDelta = new Vector2(800f, 600f);
            foreach (ShrineType type in System.Enum.GetValues(typeof(ShrineType)))
            {
                ShrineBanner banner = ShrineBanner.Create(canvas.transform, type + " banner");
                banner.SetFrame(new Vector2(.5f, .5f), new Vector2(.5f, .5f),
                    Vector2.zero, 300f);
                banner.Show(type);
                Assert.That(banner.GetComponentInChildren<Image>().color,
                    Is.EqualTo(ShrineArt.ColorFor(type)));
                AssertBannerFits(banner);

                banner.SetFrame(new Vector2(.5f, .5f), new Vector2(.5f, .5f),
                    Vector2.zero, 180f);
                banner.Show(type, "100s");
                AssertBannerFits(banner);
                Object.DestroyImmediate(banner.gameObject);
            }
        }
        finally
        {
            Object.DestroyImmediate(canvas);
        }
    }

    private static void AssertBannerFits(ShrineBanner banner)
    {
        LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)banner.transform);
        Canvas.ForceUpdateCanvases();
        TMP_Text text = banner.Label;
        text.ForceMeshUpdate(true, true);
        string context = $"{text.text}; rect {text.rectTransform.rect.size}";
        Assert.That(text.overflowMode, Is.EqualTo(TextOverflowModes.Overflow), context);
        Assert.That(text.isTextOverflowing, Is.False, context);
        Assert.That(text.isTextTruncated, Is.False, context);
    }

    [Test]
    public void Magnet_MarksEveryGemToFlyToPlayer()
    {
        var player = new GameObject("Player");
        var first = new GameObject("Gem 1").AddComponent<GemXP>();
        var second = new GameObject("Gem 2").AddComponent<GemXP>();
        try
        {
            int affected = ShrineEffects.Magnetize(new[] { first, second }, player.transform);

            Assert.That(affected, Is.EqualTo(2));
            Assert.That(first.IsMagnetized, Is.True);
            Assert.That(second.IsMagnetized, Is.True);
        }
        finally
        {
            Object.DestroyImmediate(first.gameObject);
            Object.DestroyImmediate(second.gameObject);
            Object.DestroyImmediate(player);
        }
    }

    [Test]
    public void GuardHp_ComesFromConfiguredMobHpAndMultiplier()
    {
        Assert.That(ShrineSettings.GuardHP(0), Is.EqualTo(Calibration.Current.Mob("Blob").hp));
        Assert.That(ShrineSettings.GuardHP(1), Is.EqualTo(Calibration.Current.Mob("Charger").hp * .5f));
        Assert.That(ShrineSettings.GuardHP(2), Is.EqualTo(Calibration.Current.Mob("Brute").hp));
        Assert.That(ShrineSettings.GuardHP(3), Is.EqualTo(Calibration.Current.Mob("Brute").hp * 2f));
    }

    [Test]
    public void GuardHp_NeverFallsAndSecondGuardIsWeakerThanACharger()
    {
        for (int i = 1; i < ShrineSettings.SpawnCount; i++)
            Assert.That(ShrineSettings.GuardHP(i), Is.GreaterThanOrEqualTo(ShrineSettings.GuardHP(i - 1)));

        Assert.That(ShrineSettings.GuardHP(1), Is.LessThan(Calibration.Current.Mob("Charger").hp));
    }

    [Test]
    public void GuardContact_HurtsPlayerOnNormalCooldown_AndFreezeStopsIt()
    {
        var objects = new List<GameObject>();
        try
        {
            ShrineGuard guard = CreateGuard(objects, out Mob guardMob);
            DealDamage contact = guard.GetComponentInChildren<DealDamage>();
            GameObject player = CreatePlayer(objects, 10f);

            Assert.That(contact.enabled, Is.True);
            ShrineEffectRuntime.StartFreeze();
            Assert.That(contact.TryDamagePlayer(player, 1f), Is.False);
            Assert.That(player.GetComponentInChildren<Health>().currentHP, Is.EqualTo(10f));

            ShrineEffectRuntime.Reset();
            Assert.That(contact.TryDamagePlayer(player, 1f), Is.True);
            Assert.That(player.GetComponentInChildren<Health>().currentHP,
                Is.EqualTo(10f - contact.damage));
            Assert.That(contact.TryDamagePlayer(player, 1f), Is.False);
            Assert.That(player.GetComponentInChildren<Health>().currentHP,
                Is.EqualTo(10f - contact.damage));
            Assert.That(guardMob.isShrineGuard, Is.True);
        }
        finally
        {
            DestroyAll(objects);
        }
    }

    [Test]
    public void GuardAndSwitchedMob_TradeTheirNormalTouchDamage()
    {
        var objects = new List<GameObject>();
        try
        {
            ShrineGuard guard = CreateGuard(objects, out Mob guardMob);
            Mob switched = CreateMob(objects, "Switched mob", 10f, 2f);
            switched.SetSwitchedStateForTests(true, float.MaxValue);
            Health guardHealth = guard.GetComponentInChildren<Health>();
            guardHealth.SetMaxHP(10f);
            float guardHp = guardHealth.currentHP;
            float switchedHp = switched.myHealth.currentHP;
            float guardDamage = guard.GetComponentInChildren<DealDamage>().damage;

            Assert.That(switched.GetComponentInChildren<DealDamage>().TryDamageMob(guardMob),
                Is.True);
            Assert.That(guardHealth.currentHP, Is.EqualTo(guardHp - 2f));
            Assert.That(switched.myHealth.currentHP, Is.EqualTo(switchedHp - guardDamage));
        }
        finally
        {
            DestroyAll(objects);
        }
    }

    [Test]
    public void GuardBodyAndEveryPushPath_KeepItFixed()
    {
        var objects = new List<GameObject>();
        try
        {
            ShrineGuard guard = CreateGuard(objects, out Mob guardMob);
            Rigidbody2D body = guard.GetComponent<Rigidbody2D>();
            var statsObject = new GameObject("Stats");
            objects.Add(statsObject);
            Stats stats = statsObject.AddComponent<Stats>();
            stats.knockback = 1f;

            Assert.That(body.bodyType, Is.EqualTo(RigidbodyType2D.Kinematic));
            Assert.That(body.constraints, Is.EqualTo(RigidbodyConstraints2D.FreezeAll));
            Assert.That(BigShot.ApplyKnockback(stats, guard.transform, Vector2.zero, false),
                Is.False);
            Assert.That(ControlEffects.BeginPushSlide(guardMob, Vector2.zero,
                Calibration.Current.perks.shockwavePush), Is.False);
            Assert.That(ShieldPopEffects.ShouldPush(guardMob), Is.False);
            Assert.That(guardMob.IsPushSliding, Is.False);
        }
        finally
        {
            DestroyAll(objects);
        }
    }

    [Test]
    public void GuardProjectile_HitboxScalesWithItsConfiguredSize()
    {
        GameObject projectile = ShrineGuardProjectile.Create(Vector3.zero, Vector2.right,
            ShrineType.Firepower, null, null);
        try
        {
            SpriteRenderer sprite = projectile.GetComponent<SpriteRenderer>();
            CircleCollider2D hitbox = projectile.GetComponent<CircleCollider2D>();
            float expectedDiameter = ShrineSettings.GuardProjectileSize;

            Assert.That(sprite.bounds.size.x, Is.EqualTo(expectedDiameter).Within(.001f));
            Assert.That(hitbox.bounds.size.x, Is.EqualTo(sprite.bounds.size.x).Within(.001f));
            Assert.That(hitbox.bounds.size.y, Is.EqualTo(sprite.bounds.size.y).Within(.001f));
        }
        finally
        {
            Object.DestroyImmediate(projectile);
        }
    }

    private static ShrineGuard CreateGuard(List<GameObject> objects, out Mob guardMob)
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(
            "Assets/Project/Prefabs/Mob1.prefab");
        Assert.That(prefab, Is.Not.Null);

        var managerObject = new GameObject("Shrine manager");
        var player = new GameObject("Player target");
        var mobs = new GameObject("Mobs");
        var gems = new GameObject("Gems");
        var shrine = new GameObject("Shrine");
        objects.Add(managerObject);
        objects.Add(player);
        objects.Add(mobs);
        objects.Add(gems);
        objects.Add(shrine);

        ShrineManager manager = managerObject.AddComponent<ShrineManager>();
        manager.Initialize(player.transform, mobs.transform, gems.transform, null, null,
            new[] { prefab }, null);
        MethodInfo createGuard = typeof(ShrineManager).GetMethod("CreateGuard",
            BindingFlags.Instance | BindingFlags.NonPublic);
        Assert.That(createGuard, Is.Not.Null);
        ShrineGuard guard = (ShrineGuard)createGuard.Invoke(manager,
            new object[] { shrine.transform, ShrineType.Control, 0 });
        Assert.That(guard, Is.Not.Null);
        guardMob = guard.GetComponent<Mob>();
        Assert.That(guardMob, Is.Not.Null);
        return guard;
    }

    private static GameObject CreatePlayer(List<GameObject> objects, float hp)
    {
        var player = new GameObject("Player");
        var healthObject = new GameObject("Health");
        healthObject.transform.SetParent(player.transform, false);
        healthObject.AddComponent<Health>().SetMaxHP(hp);
        objects.Add(player);
        return player;
    }

    private static Mob CreateMob(List<GameObject> objects, string name, float hp, float damage)
    {
        var root = new GameObject(name);
        root.AddComponent<SpriteRenderer>();
        root.AddComponent<Rigidbody2D>();
        var contactObject = new GameObject("Health and contact");
        contactObject.transform.SetParent(root.transform, false);
        Health health = contactObject.AddComponent<Health>();
        health.SetMaxHP(hp);
        DealDamage contact = contactObject.AddComponent<DealDamage>();
        contact.damage = damage;
        contact.damageCooldown = 1f;
        Mob mob = root.AddComponent<Mob>();
        mob.myHealth = health;
        objects.Add(root);
        return mob;
    }

    private static void DestroyAll(List<GameObject> objects)
    {
        for (int i = objects.Count - 1; i >= 0; i--)
            if (objects[i]) Object.DestroyImmediate(objects[i]);
    }

    [Test]
    public void ShrineLevelUpSubtitle_SaysThePerkIsFreeAndDoesNotLockTheSchool()
    {
        Assert.That(ShrineSettings.LevelUpSubtitle(ShrineType.Swift),
            Is.EqualTo("Free Swift perk. Doesn't lock the school."));
    }

    [Test]
    public void ShrineLevelUpSubtitle_ContainsNoHeroJoke_ForEveryHeroAndShrineType()
    {
        foreach (ShrineType shrineType in System.Enum.GetValues(typeof(ShrineType)))
        {
            string subtitle = ShrineSettings.LevelUpSubtitle(shrineType);
            foreach (HeroCalibration hero in Calibration.Current.heroes)
                Assert.That(subtitle, Does.Not.Contain(hero.jokeLine),
                    $"{shrineType} shrine subtitle included {hero.name}'s joke line.");
        }
    }

    [Test]
    public void ShrineLevelUp_SoundsDifferentFromARegularOne()
    {
        Assert.That(LevelUp.ChoiceSound(true), Is.EqualTo(SoundEffect.ShrineLevelUp));
        Assert.That(LevelUp.ChoiceSound(false), Is.EqualTo(SoundEffect.LevelUp));
    }

    [Test]
    public void ShrineLevelUp_IsHeadedWithTheShrineInsteadOfLevelUp()
    {
        Assert.That(LevelUpPresentation.Title(5, ShrineType.Control, LevelUpScreen.Normal),
            Is.EqualTo("Control Shrine"));
        Assert.That(LevelUpPresentation.Title(5, null, LevelUpScreen.Normal), Is.EqualTo("Level 5"));
    }

    [Test]
    public void ShrineLevelUp_OffersNormalSchoolPerksAtCommonRarity()
    {
        var player = new GameObject("Druid");
        try
        {
            Stats stats = player.AddComponent<Stats>();
            stats.klass = "Druid";
            var list = new PerkList(stats);

            List<IPerk> offer = list.RollShrinePerks(PerkSchool.Firepower, new System.Random(7));

            Assert.That(offer, Has.Count.EqualTo(3));
            Assert.That(offer.TrueForAll(perk => perk.school == PerkSchool.Firepower), Is.True);
            Assert.That(offer.TrueForAll(perk => !perk.isSpecial), Is.True);
            Assert.That(offer.TrueForAll(perk => perk.rarity == Rarity.Common), Is.True);
        }
        finally
        {
            Object.DestroyImmediate(player);
        }
    }

    [Test]
    public void BannedSchoolShrine_OffersAndAppliesForbiddenPerksWithoutCommittingSchool()
    {
        HeroCalibration hero = Calibration.Current.Hero("Druid");
        var player = new GameObject(hero.name);
        try
        {
            Stats stats = player.AddComponent<Stats>();
            stats.klass = hero.name;
            stats.damage = 10f;
            var list = new PerkList(stats, hero);
            var commitments = new SchoolCommitments(hero.HomeSchool);
            List<IPerk> offer = list.RollShrinePerks(hero.BannedSchool, new System.Random(7));
            float damageBefore = stats.damage;

            Assert.That(offer, Has.Count.EqualTo(3));
            Assert.That(offer.TrueForAll(perk => perk.school == hero.BannedSchool), Is.True);
            IPerk damagePerk = offer.Find(perk => perk is DamagePerk);
            damagePerk.callback(stats, damagePerk);
            commitments.RecordPick(damagePerk.school, true);

            Assert.That(stats.damage, Is.Not.EqualTo(damageBefore));
            CollectionAssert.AreEqual(new[] { hero.HomeSchool }, commitments.Schools);
            Assert.That(ShrineSettings.LevelUpSubtitle(ShrineType.Firepower),
                Is.EqualTo("Free Firepower perk. Doesn't lock the school."));
        }
        finally
        {
            Object.DestroyImmediate(player);
        }
    }

    [Test]
    public void HomeSchoolShrine_AppliesTheHomeBonus()
    {
        HeroCalibration hero = Calibration.Current.Hero("Druid");
        var player = new GameObject(hero.name);
        try
        {
            Stats stats = player.AddComponent<Stats>();
            stats.klass = hero.name;
            var list = new PerkList(stats, hero);
            IPerk perk = list.RollShrinePerks(hero.HomeSchool, new System.Random(7))[0];

            Assert.That(perk.strengthMultiplier, Is.EqualTo(1f + hero.homeSchoolBonus));
        }
        finally
        {
            Object.DestroyImmediate(player);
        }
    }

    [Test]
    public void Frenzy_DoublesAttackSpeedForConfiguredDuration()
    {
        Assert.That(ShrineEffects.AttackCooldown(0.8f, true), Is.EqualTo(0.4f));
        Assert.That(ShrineEffects.AttackCooldown(0.8f, false), Is.EqualTo(0.8f));
        Assert.That(ShrineSettings.FrenzyDuration, Is.EqualTo(10f));
    }

    [Test]
    public void Freeze_StopsMobsUntilConfiguredEndTime()
    {
        Assert.That(ShrineEffects.IsFrozen(14.99f, 15f), Is.True);
        Assert.That(ShrineEffects.IsFrozen(15f, 15f), Is.False);
        Assert.That(ShrineSettings.FreezeDuration, Is.EqualTo(5f));
    }

    [Test]
    public void Swift_GrantsOneDashThenNoneToAHeroWithoutADash()
    {
        var player = new GameObject("Dibeblos");
        try
        {
            Stats stats = player.AddComponent<Stats>();
            var dash = new DashAbility(stats);
            dash.GrantShrineCharges(ShrineSettings.SwiftDashCharges);

            Assert.That(dash.TryStart(Vector2.right, 10f), Is.True);
            Assert.That(dash.LastDashUsedShrineCharge, Is.True);
            Assert.That(dash.Advance(Calibration.Current.dash.duration, out Vector3 movement), Is.True);
            Assert.That(movement.x, Is.EqualTo(Calibration.Current.dash.distance).Within(.001f));
            Assert.That(dash.TryStart(Vector2.right, 11f), Is.False);
        }
        finally
        {
            Object.DestroyImmediate(player);
        }
    }

    [Test]
    public void Swift_GivesVirusAnExtraDashUsedBeforeItsRechargingDash()
    {
        var player = new GameObject("Virus");
        try
        {
            Stats stats = player.AddComponent<Stats>();
            stats.dashUnlocked = true;
            stats.dashDistance = Calibration.Current.dash.distance;
            stats.dashRecharge = Calibration.Current.dash.recharge;
            var dash = new DashAbility(stats);
            dash.GrantShrineCharges(ShrineSettings.SwiftDashCharges);

            Assert.That(dash.TryStart(Vector2.right, 10f), Is.True);
            Assert.That(dash.LastDashUsedShrineCharge, Is.True);
            dash.Advance(Calibration.Current.dash.duration, out _);

            float secondDashAt = 10f + Calibration.Current.dash.duration;
            Assert.That(dash.TryStart(Vector2.right, secondDashAt), Is.True);
            Assert.That(dash.LastDashUsedShrineCharge, Is.False);
            dash.Advance(Calibration.Current.dash.duration, out _);
            Assert.That(dash.TryStart(Vector2.right,
                secondDashAt + Calibration.Current.dash.recharge - .01f), Is.False);
            Assert.That(dash.TryStart(Vector2.right,
                secondDashAt + Calibration.Current.dash.recharge), Is.True);
        }
        finally
        {
            Object.DestroyImmediate(player);
        }
    }

    [Test]
    public void Bulk_FullyHealsAndGrantsOneShieldBlock()
    {
        var player = new GameObject("Player");
        Stats stats = player.AddComponent<Stats>();
        Health health = player.AddComponent<Health>();
        health.stats = stats;
        health.playerInvulnerabilityDuration = 0f;
        health.SetMaxHP(3f);
        try
        {
            health.DealDamage(-2f);

            ShrineEffects.GrantBulk(health);

            Assert.That(health.currentHP, Is.EqualTo(3f));
            Assert.That(health.DealDamage(-1f), Is.False);
            Assert.That(health.currentHP, Is.EqualTo(3f));
            Assert.That(health.DealDamage(-1f), Is.True);
            Assert.That(health.currentHP, Is.EqualTo(2f));
        }
        finally
        {
            Object.DestroyImmediate(player);
        }
    }

    [Test]
    public void Bulk_AddsOneBlockOnTopOfChargedWelderShield()
    {
        var player = new GameObject("Welder");
        Stats stats = player.AddComponent<Stats>();
        Health health = player.AddComponent<Health>();
        health.stats = stats;
        health.playerInvulnerabilityDuration = 0f;
        health.SetMaxHP(3f);
        PlayerShield shield = player.AddComponent<PlayerShield>();
        shield.Initialize(health, 8f, false);
        try
        {
            ShrineEffects.GrantBulk(health);

            Assert.That(health.DealDamage(-1f), Is.False);
            Assert.That(shield.IsCharged, Is.True,
                "the shrine's disposable block should be spent before the Welder's charge");
            Assert.That(health.DealDamage(-1f), Is.False);
            Assert.That(shield.IsCharged, Is.False);
            Assert.That(health.DealDamage(-1f), Is.True);
            Assert.That(health.currentHP, Is.EqualTo(2f));
        }
        finally
        {
            Object.DestroyImmediate(player);
        }
    }

    [Test]
    public void Bulk_OneOffShieldIsCenteredOnTheHero()
    {
        var player = new GameObject("Hero");
        player.transform.position = new Vector3(4f, -2f, 0f);
        Stats stats = player.AddComponent<Stats>();
        var healthObject = new GameObject("Health");
        healthObject.transform.SetParent(player.transform, false);
        healthObject.transform.localPosition = new Vector3(0f, 1.25f, 0f);
        Health health = healthObject.AddComponent<Health>();
        health.stats = stats;
        health.SetMaxHP(3f);
        try
        {
            ShrineEffects.GrantBulk(health);

            PlayerShield shield = player.GetComponentInChildren<PlayerShield>();
            Assert.That(shield, Is.Not.Null);
            Assert.That(shield.transform.position, Is.EqualTo(player.transform.position));
        }
        finally
        {
            Object.DestroyImmediate(player);
        }
    }

    [Test]
    public void GuardProjectileSprite_IsRoundAndTransparentAtItsCorners()
    {
        Texture2D texture = ShrineArt.CircleSprite.texture;

        Assert.That(texture.GetPixel(texture.width / 2, texture.height / 2).a, Is.GreaterThan(0.95f));
        Assert.That(texture.GetPixel(0, 0).a, Is.LessThan(0.05f));
    }

    [Test]
    public void EveryShrineType_HasAnImportedSprite()
    {
        foreach (ShrineType type in System.Enum.GetValues(typeof(ShrineType)))
            Assert.That(Resources.Load<Sprite>("Shrines/" + type), Is.Not.Null, type.ToString());
    }

    [Test]
    public void Bomb_KillsVisibleMobsAndReportsItsOwnDamageSource()
    {
        var recorder = RunTelemetryRecorder.Begin(() => 200f, null);
        var mob = new GameObject("Visible Mob");
        var healthObject = new GameObject("Health");
        healthObject.transform.SetParent(mob.transform);
        Health health = healthObject.AddComponent<Health>();
        health.SetMaxHP(3f);
        try
        {
            float damage = ShrineEffects.Detonate(new[] { health });
            RunTelemetry telemetry = recorder.Finish();

            Assert.That(damage, Is.EqualTo(3f));
            Assert.That(health.currentHP, Is.Zero);
            Assert.That(telemetry.damageDealt.Exists(entry =>
                entry.source == ShrineSettings.BombDamageSource && entry.value == 3f), Is.True);
        }
        finally
        {
            Object.DestroyImmediate(mob);
        }
    }

    [Test]
    public void Telemetry_CountsShrinesSpawnedAndClaimedByType()
    {
        var recorder = new RunTelemetryRecorder(() => 180f);
        recorder.RecordShrineSpawned(ShrineType.Control, 20f);
        recorder.RecordShrineSpawned(ShrineType.Precision, 14f);
        recorder.RecordShrineClaimed(ShrineType.Control, true);

        RunTelemetry telemetry = recorder.Finish();

        Assert.That(telemetry.shrinesSpawned.Exists(entry => entry.source == "Control" && entry.count == 1), Is.True);
        Assert.That(telemetry.shrinesSpawned.Exists(entry => entry.source == "Precision" && entry.count == 1), Is.True);
        Assert.That(telemetry.shrinesClaimed.Exists(entry => entry.source == "Control" && entry.count == 1), Is.True);
        Assert.That(telemetry.shrines[0].guardHp, Is.EqualTo(20f));
        Assert.That(telemetry.shrines[0].bannedSchool, Is.True);
    }
}
