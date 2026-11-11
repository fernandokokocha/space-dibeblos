using NUnit.Framework;
using UnityEngine;

public class CalibrationTests
{
    [TestCase(Loadout.Beam)]
    [TestCase(Loadout.Laser)]
    [TestCase(Loadout.DogLauncher)]
    [TestCase(Loadout.PlasmaGrenade)]
    [TestCase(Loadout.Binzooka)]
    public void EveryWeapon_FirstLevelOneHit_KillsABlob(string weapon)
    {
        CalibrationData data = Calibration.LoadRequired();
        float firstHitDamage = data.player.damage * WeaponLevels.DamageMultiplier(weapon, 1);

        Assert.That(firstHitDamage, Is.GreaterThanOrEqualTo(data.Mob("Blob").hp),
            $"{weapon}'s first hit deals {firstHitDamage} to a Blob with {data.Mob("Blob").hp} HP");
    }

    [Test]
    public void Calibration_LoadsEveryRequiredBalanceSection()
    {
        CalibrationData data = Calibration.LoadRequired();

        Assert.That(data.player, Is.Not.Null);
        Assert.That(data.heroes, Has.Length.EqualTo(6));
        Assert.That(data.hostageHeroes, Is.Not.Null);
        Assert.That(data.hostageHeroes.triggerRadius, Is.EqualTo(1.1f));
        Assert.That(data.hostageHeroes.bars, Is.EqualTo(5));
        Assert.That(data.Hero("Dibeblos").homeSchool, Is.EqualTo("Firepower"));
        Assert.That(data.Hero("Dibeblos").bannedSchool, Is.EqualTo("Precision"));
        Assert.That(data.Hero("Dibeblos").homeSchoolBonus, Is.EqualTo(.5f));
        Assert.That(data.Hero("Dibeblos").jokeLine, Is.EqualTo("Doesn't aim."));
        Assert.That(data.Hero("Dibeblos").heroPerkText,
            Is.EqualTo("Stand still to fire up to 2× faster"));
        Assert.That(data.Hero("Dibeblos").standingStillRampSeconds, Is.EqualTo(1.5f));
        Assert.That(data.Hero("Dibeblos").standingStillMaxAttackSpeedMultiplier, Is.EqualTo(1.5f));
        Assert.That(data.Hero("Dibeblos").standingStillMaxAttackSpeedMultiplierAtLevel5,
            Is.EqualTo(2f));
        Assert.That(PickHero.HeroKitText(data.Hero("Druid")),
            Does.Contain("<b>BANNED</b>  Firepower — Hates violence."));
        Assert.That(data.Hero("Druid").polymorphInterval, Is.EqualTo(6f));
        Assert.That(data.Hero("Druid").polymorphRadius, Is.EqualTo(2.5f));
        Assert.That(data.Hero("Druid").polymorphDuration, Is.EqualTo(3f));
        Assert.That(data.Hero("Druid").polymorphMaxDuration, Is.EqualTo(12f));
        Assert.That(data.Hero("Druid").polymorphVisualDuration, Is.EqualTo(.4f));
        Assert.That(data.mobs, Has.Length.EqualTo(7));
        Assert.That(data.weapons, Has.Length.EqualTo(5));
        Assert.That(data.phases, Has.Length.EqualTo(5));
        Assert.That(data.events, Has.Length.EqualTo(5));
        Assert.That(data.perks.weights, Has.Length.EqualTo(13));
        Assert.That(data.dash, Is.Not.Null);
        Assert.That(data.dash.distance, Is.EqualTo(3f));
        Assert.That(data.dash.duration, Is.EqualTo(.16f));
        Assert.That(data.dash.recharge, Is.EqualTo(4f));
        Assert.That(data.Hero("Virus").heroPerkText, Is.EqualTo("Dash on Space"));
        Assert.That(data.Hero("Developer").homeSchool, Is.EqualTo("Precision"));
        Assert.That(data.Hero("Developer").bannedSchool, Is.EqualTo("Greed"));
        Assert.That(data.Hero("Developer").jokeLine, Is.EqualTo("Contributes to OSS."));
        Assert.That(data.Hero("Developer").heroPerkText,
            Is.EqualTo("A rubber duck marks a mob: hits on it always crit"));
        Assert.That(data.Hero("Developer").hitboxScale, Is.EqualTo(1f));
        Assert.That(data.Hero("Developer").duckModelShotShare, Is.EqualTo(.15f));
        Assert.That(data.Hero("Developer").duckDamageBonus, Is.Zero);
        Assert.That(data.Hero("Developer").duckDamageBonusAtLevel5, Is.EqualTo(.4f));
        Assert.That(data.Hero("Developer").duckHopDuration, Is.EqualTo(.25f));
        Assert.That(data.Hero("Politician").homeSchool, Is.EqualTo("Greed"));
        Assert.That(data.Hero("Politician").bannedSchool, Is.EqualTo("Control"));
        Assert.That(data.Hero("Politician").jokeLine, Is.EqualTo("No self-control."));
        Assert.That(data.Hero("Politician").heroPerkText,
            Is.EqualTo("The first mob that touches you switches sides for a few seconds"));
        Assert.That(data.Hero("Politician").hitboxScale, Is.EqualTo(1f));
        Assert.That(data.Hero("Politician").switchChance, Is.EqualTo(1f));
        Assert.That(data.Hero("Politician").switchDuration, Is.EqualTo(5f));
        Assert.That(data.Hero("Politician").switchDurationAtLevel5, Is.EqualTo(8f));
        Assert.That(data.boss, Is.Not.Null);
        Assert.That(data.shrines, Is.Not.Null);
        Assert.That(data.shrines.typeWeights, Is.EqualTo(new[] { 1f, 1f, 1f, 1f, 1f, 1f }));
        Assert.That(data.shrines.bulkShieldBlocks, Is.EqualTo(1));
        Assert.That(data.perks.shieldPopMaxHpMultiplier, Is.EqualTo(1f));
        Assert.That(data.perks.shieldPopRadius, Is.EqualTo(3f));
        Assert.That(data.perks.shieldPopPush, Is.EqualTo(3f));
        Assert.That(data.chests, Is.Not.Null);
        Assert.That(data.chests.readyAfter, Is.EqualTo(360f));
        Assert.That(data.chests.readyGrowth, Is.EqualTo(.000171f));
        CollectionAssert.AreEqual(new[] { "Brute", "Charger" }, data.chests.droppedBy);
        Assert.That(data.currency, Is.Not.Null);
        Assert.That(data.currency.perRunCap, Is.EqualTo(2));
        Assert.That(data.currency.guaranteeAfter, Is.EqualTo(240f));
        Assert.That(data.currency.secondDropAfter, Is.EqualTo(300f));
        Assert.That(data.currency.bossDrops, Is.EqualTo(2));
        Assert.That(data.balanceTargets, Is.Not.Null);
        Assert.That(data.balanceTargets.levelAtTenMinutes, Has.Length.EqualTo(2));
    }

    [TestCase("Blob", 1f, 2f, 1f, .6f, 1, 0f)]
    [TestCase("Swarmer", .9f, 4.6f, .35f, .25f, 1, 0f)]
    [TestCase("Rogue", 3f, 4f, 1f, .8f, 1, .04f)]
    [TestCase("Leakwalker", 6f, 2.2f, .4f, .55f, 1, .08f)]
    [TestCase("Brute", 32f, 1.2f, 2.5f, 1f, 3, .2f)]
    [TestCase("Charger", 20f, 2.4f, 1.5f, 1f, 1, .6f)]
    [TestCase("Solbebid", 1200f, 1f, 2f, 0f, 1, 0f)]
    public void Mobs_MatchCalibratedValues(string name, float hp, float speed, float damage,
        float gemChance, int gems, float upgradeChance)
    {
        MobCalibration mob = Calibration.LoadRequired().Mob(name);
        Assert.That(mob.hp, Is.EqualTo(hp));
        Assert.That(mob.speed, Is.EqualTo(speed));
        Assert.That(mob.damage, Is.EqualTo(damage));
        Assert.That(mob.gemChance, Is.EqualTo(gemChance));
        Assert.That(mob.gemsPerDrop, Is.EqualTo(gems));
        Assert.That(mob.upgradeGemChance, Is.EqualTo(upgradeChance));
    }

    [TestCase(Loadout.Beam, 50f, 8f, 1f, false)]
    [TestCase(Loadout.DogLauncher, 10f, 6f, 1.5f, false)]
    [TestCase(Loadout.Laser, 50f, 14f, 1.3f, true)]
    [TestCase(Loadout.PlasmaGrenade, 16f, 8f, 1.1f, false)]
    [TestCase(Loadout.Binzooka, 7f, 10f, 1.8f, true)]
    public void Weapons_MatchCalibratedValues(string name, float speed, float range, float cooldown, bool piercing)
    {
        WeaponCalibration weapon = Calibration.LoadRequired().Weapon(name);
        Assert.That(weapon.speed, Is.EqualTo(speed));
        Assert.That(weapon.range, Is.EqualTo(range));
        Assert.That(weapon.cooldown, Is.EqualTo(cooldown));
        Assert.That(weapon.piercing, Is.EqualTo(piercing));
    }

    [Test]
    public void DogAreaReachModel_UsesCalibratedStartingValues()
    {
        WeaponCalibration dog = Calibration.LoadRequired().Weapon(Loadout.DogLauncher);

        Assert.That(dog.fetchTypicalMobs, Is.EqualTo(2));
        Assert.That(dog.fetchTypicalMobsWithArea, Is.EqualTo(3));
        Assert.That(dog.fetchAreaThreshold, Is.EqualTo(.5f));
    }

    [Test]
    public void WeaponCrowdTraits_UseFinalRebalanceValues()
    {
        CalibrationData data = Calibration.LoadRequired();
        WeaponCalibration laser = data.Weapon(Loadout.Laser);
        WeaponCalibration grenade = data.Weapon(Loadout.PlasmaGrenade);

        Assert.That(laser.piercingFactorAtLevel1, Is.EqualTo(.2f));
        Assert.That(laser.piercingFactorAtLevel5, Is.EqualTo(.45f));
        Assert.That(data.Weapon(Loadout.DogLauncher).secondaryHitDamageMultiplierAtLevel5,
            Is.EqualTo(1.4f));
        Assert.That(grenade.blastRadius, Is.EqualTo(.88f));
        Assert.That(grenade.cooldownAtLevel5, Is.EqualTo(.95f));
    }

    [Test]
    public void RunSchedule_MatchesPreMigrationValues()
    {
        CalibrationData data = Calibration.LoadRequired();

        Assert.That(data.phases[0].spawnInterval, Is.EqualTo(1.05f));
        Assert.That(data.phases[0].populationTarget, Is.EqualTo(14));
        Assert.That(data.phases[4].spawnInterval, Is.EqualTo(.65f));
        Assert.That(data.phases[4].populationTarget, Is.EqualTo(42));
        Assert.That(data.events[4].time, Is.EqualTo(600f));
        Assert.That(data.events[4].boss, Is.True);
    }

    [Test]
    public void PlayerXpPerksPassivesAndExtras_MatchPreMigrationValues()
    {
        CalibrationData data = Calibration.LoadRequired();
        Assert.That(data.player.hp, Is.EqualTo(3));
        Assert.That(data.player.movementSpeed, Is.EqualTo(6f));
        Assert.That(data.player.damage, Is.EqualTo(1f));
        Assert.That(data.xp.firstLevel, Is.EqualTo(2));
        Assert.That(data.xp.perLevel, Is.EqualTo(2));
        Assert.That(data.perks.attackSpeed, Is.EqualTo(.04f));
        Assert.That(data.perks.damage, Is.EqualTo(.04f));
        Assert.That(data.perks.movementSpeed, Is.EqualTo(.05f));
        Assert.That(data.player.pullRange, Is.EqualTo(6f));
        Assert.That(data.perks.rerollsPerPick, Is.EqualTo(1f));
        Assert.That(data.perks.gemPopDamagePerPick, Is.EqualTo(.08f));
        Assert.That(data.perks.gemPopRadius, Is.EqualTo(1.5f));
        Assert.That(data.perks.doubleGemPopMultiplier, Is.EqualTo(2f));
        Assert.That(data.perks.doubleGemChancePerPick, Is.EqualTo(.04f));
        Assert.That(data.perks.doubleGemVisualScale, Is.EqualTo(1.5f));
        Assert.That(data.perks.gemHealingMaxHpShare, Is.EqualTo(.33f));
        Assert.That(data.perks.freezeChance, Is.EqualTo(.03f));
        Assert.That(data.perks.freezeDuration, Is.EqualTo(1.5f));
        Assert.That(data.perks.frozenDamageMultiplier, Is.EqualTo(2f));
        Assert.That(data.perks.area, Is.EqualTo(.05f));
        Assert.That(data.perks.slowAuraRadius, Is.EqualTo(4.5f));
        Assert.That(data.perks.slowAuraPerPick, Is.EqualTo(.05f));
        Assert.That(data.perks.slowAuraVisualAlpha, Is.EqualTo(.16f));
        Assert.That(data.perks.shockwaveInterval, Is.EqualTo(6f));
        Assert.That(data.perks.shockwaveRadius, Is.EqualTo(4f));
        Assert.That(data.perks.shockwavePush, Is.EqualTo(3f));
        Assert.That(data.perks.shockwaveVisualDuration, Is.EqualTo(.18f));
        Assert.That(data.perks.shockwavePushDuration, Is.EqualTo(.08f));
        Assert.That(data.perks.shockwaveDamagePerMob, Is.EqualTo(.02f));
        Assert.That(data.perks.shockwaveDamageMobCap, Is.EqualTo(10));
        Assert.That(data.perks.closeCallMovementSpeedBaseMultiplier, Is.EqualTo(.5f));
        Assert.That(data.perks.closeCallMovementSpeedMultiplierPerPick, Is.EqualTo(.25f));
        Assert.That(data.perks.closeCallVisualDuration, Is.EqualTo(.2f));
        Assert.That(data.perks.closeCallZapStartWidth, Is.EqualTo(.16f));
        Assert.That(data.perks.closeCallZapEndWidth, Is.EqualTo(.05f));
        Assert.That(data.perks.critChance, Is.EqualTo(.04f));
        Assert.That(data.perks.critMultiplier, Is.EqualTo(.6f));
        Assert.That(data.perks.critPopDamageFraction, Is.EqualTo(.02f));
        Assert.That(data.perks.critHealMaxHpSharePerLevel, Is.EqualTo(.005f));
        Assert.That(data.perks.critHealPopupInterval, Is.EqualTo(1f));
        Assert.That(data.perks.critHealPopupMinimum, Is.EqualTo(.1f));
        Assert.That(data.perks.bulkBurnRadius, Is.EqualTo(2.5f));
        Assert.That(data.perks.bulkBurnMaxHpMultiplier, Is.EqualTo(1f));
        Assert.That(data.perks.bulkBurnDuration, Is.EqualTo(2f));
        Assert.That(data.perks.bigShotInterval, Is.EqualTo(5));
        Assert.That(data.perks.bigShotDamageBonus, Is.EqualTo(.4f));
        Assert.That(data.perks.knockback, Is.EqualTo(.15f));
        Assert.That(data.perks.maxKnockback, Is.EqualTo(3f));
        Assert.That(data.perks.maxCritChance, Is.EqualTo(.9f));
        Assert.That(data.perks.maxFreezeChance, Is.EqualTo(.9f));
        Assert.That(data.perks.maxSlowAura, Is.EqualTo(.9f));
        Assert.That(data.perks.maxDoubleGemChance, Is.EqualTo(1f));
        Assert.That(data.perks.maxMovementSpeedBonus, Is.EqualTo(1.5f));
        Assert.That(data.perks.maxRange, Is.EqualTo(12f));
        Assert.That(data.perks.bigShotVisualScale, Is.EqualTo(1.6f));
        Assert.That(data.rarity.rareAbove, Is.EqualTo(80f));
        Assert.That(data.rarity.epicAbove, Is.EqualTo(95f));
        Assert.That(data.passives.featherMaxHitMaxHpFraction, Is.EqualTo(1f / 3f).Within(.0001f));
        Assert.That(data.levels.featherMaxHitMaxHpFractionAtLevel5, Is.EqualTo(.2f));
        Assert.That(data.passives.featherDashDistanceMultiplier, Is.EqualTo(2f));
        Assert.That(data.passives.vampireFangsLifestealAtLevel1, Is.EqualTo(.02f));
        Assert.That(data.passives.vampireFangsLifestealAtLevel5, Is.EqualTo(.05f));
        Assert.That(data.passives.petRockOrbitRadius, Is.EqualTo(2.4f));
        Assert.That(data.passives.petRockLapDuration, Is.EqualTo(2f));
        Assert.That(data.passives.petRockHitCooldown, Is.EqualTo(.5f));
        Assert.That(data.passives.petRockDamageMultiplier, Is.EqualTo(.75f));
        Assert.That(data.passives.petRockKnockback, Is.EqualTo(2f));
        CollectionAssert.AreEqual(new[] { 1f, 3f, 6f }, data.passives.petRockMobsInRing);
        Assert.That(data.passives.greedyWigXp, Is.EqualTo(1.5f));
        Assert.That(data.passives.hotGemLifetimeAtLevel1, Is.EqualTo(4f));
        Assert.That(data.passives.hotGemLifetimeAtLevel5, Is.EqualTo(8f));
        Assert.That(data.passives.magicMirrorDamageMultiplierAtLevel1, Is.EqualTo(.5f));
        Assert.That(data.passives.magicMirrorDamageMultiplierAtLevel5, Is.EqualTo(1f));
        Assert.That(data.passives.plotArmorSavesAtLevel1, Is.EqualTo(1));
        Assert.That(data.passives.plotArmorSavesAtLevel3, Is.EqualTo(2));
        Assert.That(data.passives.plotArmorSavesAtLevel5, Is.EqualTo(3));
        Assert.That(data.passives.hotGemBlinkDuration, Is.EqualTo(1f));
        Assert.That(data.boss.projectiles, Is.EqualTo(16));
        Assert.That(data.boss.cooldown, Is.EqualTo(4.5f));
        Assert.That(data.boss.victoryLap, Is.EqualTo(10f));
        CollectionAssert.AreEqual(new[] { 90f, 180f, 300f, 450f }, data.shrines.spawnTimes);
        CollectionAssert.AreEqual(new[] { "Blob", "Charger", "Brute", "Brute" },
            System.Array.ConvertAll(data.shrines.guardHp, value => value.mob));
        CollectionAssert.AreEqual(new[] { 1f, 1f, 1f, 2f },
            System.Array.ConvertAll(data.shrines.guardHp, value => value.times));
        Assert.That(data.chests.readyAfter, Is.EqualTo(360f));
        CollectionAssert.AreEqual(new[] { 24f, 32f }, data.balanceTargets.levelAtTenMinutes);
        CollectionAssert.AreEqual(new[] { 20f, 30f }, data.balanceTargets.secondsBetweenLevels);
    }
}
