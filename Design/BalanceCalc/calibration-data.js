{
  "player": { "hp": 3, "movementSpeed": 6.0, "damage": 1.0, "range": 8.0, "critMultiplier": 2.0, "pullRange": 6.0, "invulnerability": 0.45, "projectiles": 1, "maxProjectiles": 5 },
  "heroes": [
    { "name": "Dibeblos", "homeSchool": "Firepower", "bannedSchool": "Precision", "homeSchoolBonus": 0.5, "jokeLine": "Doesn't aim.", "heroPerkText": "Shoots faster while standing still", "hitboxScale": 1.0, "standingStillRampSeconds": 1.5, "standingStillMaxAttackSpeedMultiplier": 2.0, "standingStillModelFraction": 0.5, "fullSpeedGlowRed": 255, "fullSpeedGlowGreen": 210, "fullSpeedGlowBlue": 80, "fullSpeedGlowScale": 1.15, "fullSpeedGlowAlpha": 0.65 },
    { "name": "Druid", "homeSchool": "Control", "bannedSchool": "Firepower", "homeSchoolBonus": 0.5, "jokeLine": "Hates violence.", "heroPerkText": "Every 6 s, a random mob and mobs within 2.5 units become sheep for 4 s. Sheep take double damage.", "hitboxScale": 1.0, "polymorphInterval": 6.0, "polymorphRadius": 2.5, "polymorphDuration": 4.0, "polymorphVisualDuration": 0.4, "sheepWanderSpeed": 0.7 },
    { "name": "Welder", "homeSchool": "Toughness", "bannedSchool": "Swift", "homeSchoolBonus": 0.5, "jokeLine": "Doesn't do cardio.", "heroPerkText": "A shield blocks one hit, and comes back after 8 s without being hit", "hitboxScale": 1.0, "shieldRechargeSeconds": 8.0, "shieldVisualRadius": 1.25, "shieldVisualWidth": 0.08 },
    { "name": "Virus", "homeSchool": "Swift", "bannedSchool": "Toughness", "homeSchoolBonus": 0.5, "jokeLine": "Doesn't bulk.", "heroPerkText": "Dash on Space", "hitboxScale": 0.5 }
  ],
  "xp": { "firstLevel": 2, "perLevel": 1 },
  "rarity": { "rareAbove": 80, "epicAbove": 95, "rareMultiplier": 3, "epicMultiplier": 6 },
  "perks": { "attackSpeed": 0.04, "damage": 0.05, "leftoverDamageSharePerPick": 0.3, "leftoverDamageRange": 3, "leftoverDamageVisualDuration": 0.18, "leftoverDamageZapStartWidth": 0.14, "leftoverDamageZapEndWidth": 0.04, "range": 0.1, "critChance": 0.05, "critMultiplier": 0.25, "critPopDamageFraction": 0.5, "critPopRadius": 1.2, "critPopVisualDuration": 0.25, "critHealMaxHpSharePerLevel": 0.0075, "critHealPopupInterval": 1, "critHealPopupMinimum": 0.1, "armor": 2, "hpRegen": 1, "toughnessBurnRadius": 2.5, "toughnessBurnDamage": 1, "toughnessBurnDuration": 2, "toughnessSparkCount": 24, "toughnessSparkLifetime": 0.5, "toughnessSparkSpeed": 5, "toughnessSparkSize": 0.08, "projectiles": 1, "maxHp": 1, "dodge": 0.03, "maxDodge": 0.9, "movementSpeed": 0.05, "swiftCopyBaseDuration": 1.5, "swiftCopyDurationPerPick": 1, "swiftCopyAttractionRadius": 5, "swiftCopyOpacity": 0.4, "xpGain": 0.1, "pullRange": 1, "luck": 3, "gemHealingBaseThreshold": 20, "gemHealingThresholdReduction": 5, "gemHealingMinimumThreshold": 5, "gemHealingAmount": 1, "freezeChance": 0.05, "freezeDuration": 1.5, "slowAuraRadius": 3, "slowAuraPerPick": 0.1, "slowAuraVisualAlpha": 0.16, "shockwaveInterval": 6, "shockwaveRadius": 4, "shockwavePush": 3, "shockwaveVisualDuration": 0.65, "shockwavePushDuration": 0.18, "closeCallBaseMultiplier": 2, "closeCallMultiplierPerPick": 1, "closeCallVisualDuration": 0.2, "closeCallZapStartWidth": 0.16, "closeCallZapEndWidth": 0.05, "specialLevelInterval": 5, "weights": [1,1,1,1,1,1,1,1,1,1,1,1,1] },
  "dash": { "distance":3, "duration":0.16, "recharge":4, "indicatorOffsetX":0, "indicatorOffsetY":1.5, "indicatorWidth":1.28, "indicatorHeight":0.07, "indicatorDotSize":0.1, "indicatorDotGap":0.08 },
  "passives": { "armorPlateArmor": 25, "thorns": 0.5, "greedyWigXp": 2, "hotGemLifetime": 4, "hotGemBlinkDuration": 1, "hotGemBlinkHz": 5, "hotGemRed": 255, "hotGemGreen": 145, "hotGemBlue": 25, "hotGemGlowScale": 1.5, "hotGemGlowAlpha": 0.35, "hotGemSteamDuration": 0.45, "hotGemSteamSpeed": 0.8, "hotGemSteamSize": 0.18, "hotGemSteamRadius": 0.18, "hotGemSteamCount": 8, "hotGemSteamRed": 230, "hotGemSteamGreen": 230, "hotGemSteamBlue": 230, "hotGemSteamAlpha": 190, "glassCannonDamage": 2, "glassCannonIncomingDamage": 2 },
  "mobs": [
    { "name":"Blob", "hp":1, "speed":2, "damage":1, "contactCooldown":0.3, "gemChance":0.6, "gemsPerDrop":1, "upgradeGemChance":0, "upgradeReplacesGems":true },
    { "name":"Swarmer", "hp":0.75, "speed":4.6, "damage":0.35, "contactCooldown":0.8, "gemChance":0.25, "gemsPerDrop":1, "upgradeGemChance":0, "upgradeReplacesGems":true },
    { "name":"Rogue", "hp":2, "speed":4, "damage":1, "contactCooldown":0.2, "gemChance":0.8, "gemsPerDrop":1, "upgradeGemChance":0.04, "upgradeReplacesGems":false },
    { "name":"Leakwalker", "hp":4, "speed":2.2, "damage":0.4, "contactCooldown":0.9, "gemChance":0.55, "gemsPerDrop":1, "upgradeGemChance":0.08, "upgradeReplacesGems":false },
    { "name":"Brute", "hp":20, "speed":1.2, "damage":2, "contactCooldown":0.75, "gemChance":1, "gemsPerDrop":3, "upgradeGemChance":0.2, "upgradeReplacesGems":false },
    { "name":"Charger", "hp":14, "speed":2.4, "damage":1, "contactCooldown":0.2, "gemChance":1, "gemsPerDrop":1, "upgradeGemChance":0.6, "upgradeReplacesGems":false },
    { "name":"Solbebid", "hp":100, "speed":1, "damage":2, "contactCooldown":0.1, "gemChance":0, "gemsPerDrop":1, "upgradeGemChance":0, "upgradeReplacesGems":true }
  ],
  "weapons": [
    { "name":"Beam", "speed":50, "range":8, "cooldown":1, "piercing":false, "pierce":0, "piercingFactor":0.9 },
    { "name":"Dog Launcher", "speed":10, "range":6, "cooldown":1.5, "piercing":false, "pierce":0, "secondaryHitDamage":0.5, "knockback":2.0, "fetchRadius":4 },
    { "name":"Laser", "speed":50, "range":14, "cooldown":1, "piercing":true, "pierce":2, "piercingFactor":0.4 },
    { "name":"Plasma Grenade", "speed":16, "range":8, "cooldown":2, "piercing":false, "pierce":0, "blastRadius":1.2, "blastDuration":0.22 }
  ],
  "phases": [
    { "title":"Dock Rats", "start":0, "end":120, "spawnInterval":1, "populationTarget":14, "enemies":[{"mob":"Blob","weight":9,"groupSize":1,"groupSpread":0},{"mob":"Swarmer","weight":1,"groupSize":3,"groupSpread":1.1}] },
    { "title":"Swarmer Shower", "start":120, "end":240, "spawnInterval":0.9, "populationTarget":20, "enemies":[{"mob":"Blob","weight":4,"groupSize":1,"groupSpread":0},{"mob":"Swarmer","weight":3,"groupSize":4,"groupSpread":1.1},{"mob":"Rogue","weight":3,"groupSize":1,"groupSpread":0}] },
    { "title":"Plumbing Emergency", "start":240, "end":360, "spawnInterval":0.8, "populationTarget":26, "enemies":[{"mob":"Blob","weight":3,"groupSize":1,"groupSpread":0},{"mob":"Rogue","weight":4,"groupSize":1,"groupSpread":0},{"mob":"Leakwalker","weight":1,"groupSize":1,"groupSpread":0},{"mob":"Swarmer","weight":2,"groupSize":4,"groupSpread":1.1}] },
    { "title":"Gravity Union", "start":360, "end":480, "spawnInterval":0.7, "populationTarget":32, "enemies":[{"mob":"Blob","weight":3,"groupSize":1,"groupSpread":0},{"mob":"Rogue","weight":4,"groupSize":1,"groupSpread":0},{"mob":"Leakwalker","weight":1,"groupSize":1,"groupSpread":0},{"mob":"Brute","weight":1,"groupSize":1,"groupSpread":0},{"mob":"Swarmer","weight":2,"groupSize":4,"groupSpread":1.1}] },
    { "title":"Everybody Panic Nicely", "start":480, "end":600, "continuesAfterEnd":true, "spawnInterval":0.6, "populationTarget":42, "enemies":[{"mob":"Rogue","weight":5,"groupSize":1,"groupSpread":0},{"mob":"Blob","weight":2,"groupSize":1,"groupSpread":0},{"mob":"Leakwalker","weight":1,"groupSize":1,"groupSpread":0},{"mob":"Brute","weight":2,"groupSize":1,"groupSpread":0},{"mob":"Swarmer","weight":2,"groupSize":5,"groupSpread":1.25}] }
  ],
  "events": [
    {"label":"Charger","mob":"Charger","time":120,"count":1,"boss":false},{"label":"Charger pair","mob":"Charger","time":240,"count":2,"boss":false},{"label":"Charger rematch","mob":"Charger","time":360,"count":2,"boss":false},{"label":"Charger committee","mob":"Charger","time":480,"count":3,"boss":false},{"label":"THE BOSS","mob":"Solbebid","time":600,"count":1,"boss":true}
  ],
  "boss": { "projectileSpeed":5, "projectileRange":50, "projectileDamage":2, "projectiles":18, "cooldown":5, "musicFadeStart":590, "musicFadeEnd":595, "victoryLap":10 },
  "shrines": { "spawnTimes":[150,270,360,450], "spawnDistanceScreens":1.5, "guardHp":[{"mob":"Blob","times":1},{"mob":"Charger","times":1},{"mob":"Brute","times":1},{"mob":"Brute","times":2}], "guardRange":8, "guardDamage":0.6, "guardWarningDuration":0.85, "guardFireInterval":2.4, "guardInitialDelay":1.2, "guardProjectileSpeed":6, "guardProjectileRange":15, "frenzyAttackSpeedMultiplier":2, "frenzyDuration":10, "freezeDuration":5, "toughnessShieldBlocks":1, "swiftDashCharges":1 },
  "chests": { "readyAfter":360, "readyGrowth":0.000171, "droppedBy":["Brute","Charger"] },
  "currency": { "perRunCap":3, "guaranteeAfter":240, "bossDrops":2 },
  "charger": { "approachSpeed":2.4, "triggerDistance":6.5, "approachCooldown":0.8, "warningDuration":0.9, "chargeSpeed":15, "chargeDistance":9, "recoveryDuration":0.9 },
  "spitter": { "movementSpeed":2.2, "minimumRange":4.5, "preferredRange":6, "maximumRange":7.5, "warningDuration":0.85, "shotCooldown":2.4, "initialCooldown":1.2, "projectileSpeed":6, "projectileRange":15, "projectileDamage":0.6 },
  "balanceTargets": { "levelAtTenMinutes":[24,36], "secondsBetweenLevels":[8,30], "damageToSupply":[0.35,1.15], "bossSeconds":[45,150] },
  "upgrades": [
    {"name":"luck","baseValue":0,"step":3,"cap":30},
    {"name":"pullRange","baseValue":6,"step":1,"cap":25},
    {"name":"xpGain","baseValue":100,"step":10,"cap":150},
    {"name":"rerolls","baseValue":0,"step":1,"cap":10},
    {"name":"hp","baseValue":0,"step":1,"cap":3},
    {"name":"movementSpeed","baseValue":0,"step":0.5,"cap":1.5},
    {"name":"hpRegen","baseValue":0,"step":1,"cap":3}
  ]
}
