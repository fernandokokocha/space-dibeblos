(function (root, factory) {
  const api = factory();
  if (typeof module === "object" && module.exports) module.exports = api;
  else root.BalanceModel = api;
})(typeof globalThis !== "undefined" ? globalThis : this, function () {
  "use strict";
  const RUN_SECONDS = 600;
  const SCHOOLS=["Firepower","Precision","Bulk","Swift","Greed","Control"];
  const NORMAL={Firepower:["dmg","knockback","big"],Precision:["crit_chance","crit_mult","crit_pop"],
    Bulk:["max_hp","hp_regen","slow"],Swift:["as","movement","dodge"],
    Greed:["reroll","gem_pop","double_gem"],Control:["freeze","armor","area"]};
  const SPECIAL={Firepower:"firepower_special",Precision:"crit_heal",Bulk:"bulk_burn",Swift:"dodge_zap",Greed:"gem_heal",Control:"shockwave"};
  const SHRINE_SCHOOLS=["Firepower","Precision","Control","Greed","Bulk","Swift"];
  const SITUATIONS = ["worst", "typical", "best"];
  const deepCopy = value => JSON.parse(JSON.stringify(value));

  function weapon(raw, levels, weaponLevel) {
    const t=(weaponLevel-1)/4,lerp=(a,b)=>+a+(+b-+a)*t;
    let kind = raw.name === "Dog Launcher" ? "dog" : raw.name === "Plasma Grenade" ? "grenade" :
      raw.name === "Binzooka" ? "bazooka" : raw.piercing ? "pierce" : "bullet";
    let factors = kind === "dog" ? [1, +raw.secondaryHitDamage] : kind === "grenade" ? [1] : raw.piercing ? Array.from({length: raw.pierce + 1}, (_, i) => Math.pow(raw.piercingFactor, i)) : [1];
    const damageMultiplier=lerp(levels.weaponDamageMultiplierAtLevel1,levels.weaponDamageMultiplierAtLevel5);
    if(kind==="dog")factors=[1,+raw.secondaryHitDamage*lerp(raw.secondaryHitDamageMultiplierAtLevel1,raw.secondaryHitDamageMultiplierAtLevel5)];
    if(kind==="pierce")factors=Array.from({length:raw.pierce+1},(_,i)=>Math.pow(lerp(raw.piercingFactorAtLevel1,raw.piercingFactorAtLevel5),i));
    if(kind==="bazooka")factors=Array.from({length:raw.pierce+1},(_,i)=>+raw.damageMultiplier*Math.pow(+raw.piercingFactor,i));
    factors=factors.map(value=>value*damageMultiplier);
    const grenadeScale = kind === "grenade" ? Math.pow(+raw.blastRadius / 1.2, 2) : 1;
    let reach = kind === "dog" ? [1, +raw.fetchTypicalMobs, +raw.fetchTypicalMobs] : kind === "grenade" ? [1, 2 * grenadeScale, 4 * grenadeScale] : kind === "bazooka" ? [1,2,2] : null;
    return {name: raw.name, kind, cd: kind==="grenade"?lerp(raw.cooldownAtLevel1,raw.cooldownAtLevel5):+raw.cooldown,
      critBonus:raw.name==="Beam"?lerp(raw.critChanceBonusAtLevel1,raw.critChanceBonusAtLevel5):0, range: +raw.range, factors, reach,
      fetchAreaThreshold:+raw.fetchAreaThreshold||0, fetchTypicalMobsWithArea:+raw.fetchTypicalMobsWithArea||0};
  }

  class Model {
    constructor(raw, passive = "None", itemLevel = 1, hero = "Dibeblos", heroLevel = 1, weaponLevel = 1) {
      this.raw = deepCopy(raw);
      this.passive = passive;
      this.itemLevel = Math.max(1, Math.min(5, +itemLevel || 1));
      this.hero = hero;
      this.heroLevel = Math.max(1, Math.min(5, +heroLevel || 1));
      this.weaponLevel = Math.max(1, Math.min(5, +weaponLevel || 1));
      this.mobs = Object.fromEntries(this.raw.mobs.map(m => [m.name, {...m, hp:+m.hp, speed:+m.speed}]));
      this.weapons = this.raw.weapons.map(w=>weapon(w,this.raw.levels,this.weaponLevel));
      this.phases = this.raw.phases.map(p => ({...p, start:+p.start, end:+p.end, interval:+p.spawnInterval,
        population:+p.populationTarget, continues:!!p.continuesAfterEnd,
        enemies:p.enemies.map(e => ({mob:this.mobs[e.mob], weight:+e.weight, group:+e.groupSize}))}));
      this.events = this.raw.events.map(e => ({...e, time:+e.time, count:+e.count, mob:this.mobs[e.mob]}));
    }
    heroData(){return this.raw.heroes.find(h=>h.name===this.hero)||{};}
    homeSchool(){return this.heroData().homeSchool;}
    bannedSchool(){return this.heroData().bannedSchool;}
    schoolStrength(school){const h=this.heroData();return school===h.homeSchool?1+(+h.homeSchoolBonus||0):1;}
    schoolBuilds(){const allowed=SCHOOLS.filter(s=>s!==this.homeSchool()&&s!==this.bannedSchool()),out=[];for(let i=0;i<allowed.length;i++)for(let j=i+1;j<allowed.length;j++)out.push([this.homeSchool(),allowed[i],allowed[j]]);return out;}
    meanRarity() {
      const r = this.raw.rarity;
      return r.rareAbove/100 + (r.epicAbove-r.rareAbove)/100*r.rareMultiplier + (100-r.epicAbove)/100*r.epicMultiplier;
    }
    phaseAt(t) { return this.phases.find(p => t >= p.start && (p.continues || t < p.end)); }
    mix(phase) {
      const total = phase.enemies.reduce((s,e)=>s+e.weight,0);
      return phase.enemies.map(e => [e.mob, e.weight*e.group/total]);
    }
    xpPerKill(m) { return (1-(m.upgradeReplacesGems ? m.upgradeGemChance : 0))*m.gemChance*m.gemsPerDrop; }
    supply(phase) {
      const mix=this.mix(phase), rate=1/phase.interval;
      const events=this.events.filter(e=>!e.boss && e.time>=phase.start && e.time<phase.end), span=phase.end-phase.start;
      return {
        mobs:rate*mix.reduce((s,x)=>s+x[1],0)+events.reduce((s,e)=>s+e.count,0)/span,
        hp:rate*mix.reduce((s,x)=>s+x[1]*x[0].hp,0)+events.reduce((s,e)=>s+e.count*e.mob.hp,0)/span,
        xp:rate*mix.reduce((s,x)=>s+x[1]*this.xpPerKill(x[0]),0)+events.reduce((s,e)=>s+e.count*this.xpPerKill(e.mob),0)/span
      };
    }
    effective(dmg, phase) {
      const mix=this.mix(phase), total=mix.reduce((s,x)=>s+x[1],0);
      return mix.reduce((s,x)=>s+x[1]/total*Math.min(dmg,x[0].hp),0);
    }
    hits(w, st, situation) {
      const reach=w.reach || (w.kind==="bullet" ? [1,1,1] : [1,2,w.factors.length]);
      let value=reach[SITUATIONS.indexOf(situation)];
      if(w.kind==="grenade")value*=1+st.area;
      else if(w.kind==="dog"&&situation==="typical"&&st.area>=w.fetchAreaThreshold)value=w.fetchTypicalMobsWithArea;
      return value;
    }
    shotDamage(w,dmg,phase,situation,st) {
      let n=this.hits(w,st,situation);
      if(w.kind==="grenade") return n*this.effective(dmg*w.factors[0],phase);
      if(w.kind!=="dog")n=Math.min(n,w.factors.length); const full=Math.floor(n);
      const factor=i=>w.factors[Math.min(i,w.factors.length-1)];
      let result=0; for(let i=0;i<full;i++) result+=this.effective(dmg*factor(i),phase);
      if(n>full) result+=(n-full)*this.effective(dmg*factor(full),phase);
      return result;
    }
    crowdDps(w,st,phase,situation,frenzy=1,shrineDamage=1) {
      const projectiles=this.damagingProjectiles(st,situation);
      const base=projectiles*this.shotDamage(w,st.damage,phase,situation,st);
      const critBonus=projectiles*this.shotCritBonus(w,st,phase,situation);
      const rate=st.attackSpeed*frenzy*this.standingStillAttackMultiplier(st);
      let weaponDps=(base+critBonus)*this.aimHitShare(st,"crowd")*this.bigShotAverage(st)*rate;
      weaponDps*=this.freezeDamageMultiplier(st,rate*projectiles*this.hits(w,st,situation));
      weaponDps+=this.druidSheepDps(weaponDps,st,phase);
      weaponDps+=this.critPopDps(weaponDps,st,phase,situation);
      const directDps=weaponDps+this.petRockCrowdDps(st,phase,situation);
      return (directDps+this.gemPopDps(st,phase,situation,directDps)+this.shockwaveDps(st,phase,situation)+this.bulkBurnDps(st,phase,situation)+this.dodgeZapDps(st,phase))*shrineDamage;
    }
    singleDps(w,st,frenzy=1,shrineDamage=1) {
      const crit=this.singleCritChance(st)*(st.critMult-1);
      const projectiles=this.damagingProjectiles(st,"boss");
      const directFactor=w.kind==="dog"?w.factors.reduce((sum,value)=>sum+value,0):w.factors[0];
      const rate=st.attackSpeed*frenzy*this.standingStillAttackMultiplier(st);
      let weaponDps=projectiles*st.damage*directFactor*(1+crit)*this.bigShotAverage(st)*rate*this.aimHitShare(st,"boss");
      weaponDps*=this.freezeDamageMultiplier(st,rate*projectiles);
      return (weaponDps+this.petRockSingleDps(st))*shrineDamage;
    }
    freezeDamageMultiplier(st,hitRate){const uptime=1-Math.exp(-hitRate*st.freeze*this.raw.perks.freezeDuration);return 1+uptime*(this.raw.perks.frozenDamageMultiplier-1);}
    heroLerp(a,b){const h=this.heroData(),start=+h[a],finish=h[b]===undefined?start:+h[b];return start+(finish-start)*(this.heroLevel-1)/4;}
    druidSheepDps(dps,st,phase){if(this.hero!=="Druid")return 0;const h=this.heroData(),duration=Math.min(+h.polymorphDuration*(1+st.area),+h.polymorphMaxDuration);return dps*Math.min(duration/this.heroLerp("polymorphInterval","polymorphIntervalAtLevel5"),1)/Math.max(phase.population,1);}
    areaReach(radius,st,situation){const p=this.raw.perks,base=+p.gemPopMobsInRadius[SITUATIONS.indexOf(situation)];return base*Math.pow(+radius*(1+st.area)/+p.gemPopRadius,2);}
    critPopDps(dps,st,phase,situation){if(st.critPop<=0)return 0;const mix=this.mix(phase),count=mix.reduce((s,x)=>s+x[1],0),hp=mix.reduce((s,x)=>s+x[0].hp*x[1],0)/count,kills=Math.min(dps/hp,this.supply(phase).mobs);return kills*this.naturalCritChance(st)*st.damage*st.critMult*st.critPop*this.areaReach(this.raw.perks.critPopRadius,st,situation);}
    shockwaveDps(st,phase,situation){if(st.shockwave<=0)return 0;const p=this.raw.perks,caught=Math.min(this.areaReach(p.shockwaveRadius,st,situation),+p.shockwaveDamageMobCap,phase.population),perMob=p.shockwaveDamagePerMob*caught*st.shockwaveStrength;return st.shockwave*caught*perMob/p.shockwaveInterval;}
    bulkBurnDps(st,phase,situation){if(st.bulkBurn<=0)return 0;const p=this.raw.perks,reach=Math.min(this.areaReach(p.bulkBurnRadius,st,situation),phase.population);return st.bulkBurn*this.incomingHitRate(st,phase)*st.maxHp*p.bulkBurnMaxHpMultiplier*st.bulkBurnStrength*reach;}
    dodgeZapDps(st,phase){if(st.dodgeZapRanks<=0)return 0;const p=this.raw.perks,m=p.closeCallMovementSpeedBaseMultiplier+(st.dodgeZapRanks-1)*p.closeCallMovementSpeedMultiplierPerPick,attempts=this.incomingHitRate(st,phase)/Math.max(1-st.dodge,.0001);return attempts*st.dodge*st.movementSpeed*m*st.dodgeZapStrength;}
    incomingHitRate(st,phase){const mix=this.mix(phase),count=mix.reduce((s,x)=>s+x[1],0),damage=mix.reduce((s,x)=>s+(+x[0].damage||0)*x[1],0)/count;return st.maxHp/Math.max(damage*RUN_SECONDS,.0001);}
    critHealingHps(w,st,phase,situation,ranks,frenzy=1) {
      let critsPerSecond=this.effectiveProjectiles(st,situation)*this.hits(w,st,situation)*st.attackSpeed*frenzy*this.standingStillAttackMultiplier(st)*this.aimHitShare(st,"crowd")*this.crowdCritChance(st,phase,st.damage);
      if(this.passive==="Pet Rock")critsPerSecond+=this.petRockCount()*this.petRockReach(situation)/this.raw.passives.petRockLapDuration*this.crowdCritChance(st,phase,st.damage,false);
      return st.maxHp*this.raw.perks.critHealMaxHpSharePerLevel*ranks*critsPerSecond;
    }
    petRockCount() {
      if(this.passive!=="Pet Rock")return 0;
      const p=this.raw.passives;
      if(this.itemLevel>=5)return +p.petRockCountAtLevel5;
      if(this.itemLevel>=+p.petRockSecondRockLevel)return +p.petRockCountAtLevel3;
      return +p.petRockCountAtLevel1;
    }
    petRockReach(situation) { return +this.raw.passives.petRockMobsInRing[SITUATIONS.indexOf(situation)]; }
    petRockCrowdDps(st,phase,situation) {
      if(this.passive!=="Pet Rock")return 0;
      const p=this.raw.passives,damage=st.damage*p.petRockDamageMultiplier;
      const normal=this.effective(damage,phase);
      const expected=normal+this.critBonusForPhase(st,phase,damage,false);
      return this.petRockCount()*this.petRockReach(situation)*expected/p.petRockLapDuration;
    }
    petRockSingleDps(st) {
      if(this.passive!=="Pet Rock")return 0;
      const p=this.raw.passives,damage=st.damage*p.petRockDamageMultiplier;
      return this.petRockCount()*damage*(1+this.singleCritChance(st,false)*(st.critMult-1))/p.petRockLapDuration;
    }
    effectiveProjectiles(st,situation) { return this.projectileHitFactor(st,situation)*(this.passive==="Magic Mirror"?2:1); }
    damagingProjectiles(st,situation) { return this.projectileHitFactor(st,situation)*(this.passive==="Magic Mirror"?1+this.mirrorDamageMultiplier():1); }
    projectileHitFactor(st,situation) {
      const count=Math.round(st.projectiles);
      if(count<=1)return count;
      const fixed=+this.raw.player.projectileFanDegrees;
      const maximum=+this.raw.player.projectileMaxFanDegrees;
      const spacing=Math.min(fixed,maximum/(count-1)),main=Math.floor((count-1)/2);
      let result=0;
      for(let i=0;i<count;i++) {
        const angle=spacing*Math.abs(i-main);
        result+=angle===0?1:this.projectileHitShare(angle,situation);
      }
      return result;
    }
    projectileHitShare(angle,situation) {
      return Math.max(0,Math.min(1,situation==="boss"?.9-.03*angle:.9-.015*angle));
    }
    mirrorDamageMultiplier() {
      const p=this.raw.passives, t=(this.itemLevel-1)/4;
      return +p.magicMirrorDamageMultiplierAtLevel1+(+p.magicMirrorDamageMultiplierAtLevel5-+p.magicMirrorDamageMultiplierAtLevel1)*t;
    }
    aimHitShare(st,situation) {
      if(st.aimWander<=0)return 1;
      const direct=Math.min(1,Math.sqrt((situation==="boss"?15:5)/st.aimWander));
      return situation==="boss"?direct:.6+.4*direct;
    }
    standingStillAttackMultiplier(st) {
      const hero=this.raw.heroes.find(h=>h.name===this.hero)||{};
      return 1+(st.standingStillMax-1)*(+hero.standingStillModelFraction||0);
    }
    firepowerStrength() {
      return this.schoolStrength("Firepower");
    }
    firepowerAvailable() {
      const hero=this.raw.heroes.find(h=>h.name===this.hero)||{};
      return hero.bannedSchool!=="Firepower";
    }
    greedStrength() {
      return this.schoolStrength("Greed");
    }
    controlStrength() {
      return this.schoolStrength("Control");
    }
    gemPopDps(st,phase,situation,directDps) {
      if(st.gemPopDamage<=0)return 0;
      const sup=this.supply(phase),gems=sup.xp*Math.min(directDps/sup.hp,1);
      const reach=this.raw.perks.gemPopMobsInRadius[SITUATIONS.indexOf(situation)];
      const doubleMultiplier=1+st.doubleGemChance*(this.raw.perks.doubleGemPopMultiplier-1);
      return gems*st.gemPopDamage*doubleMultiplier*reach;
    }
    naturalCritChance(st,includeWeapon=true) {
      const crit=st.crit+(includeWeapon?st.weaponCrit:0);
      if(this.hero!=="Developer") return crit;
      const hero=this.raw.heroes.find(h=>h.name==="Developer")||{}, share=+(hero.duckModelShotShare||0);
      return crit+share*(1-crit);
    }
    critChanceForMob(st,mob,damage,includeWeapon=true) {
      const natural=this.naturalCritChance(st,includeWeapon);
      const hitsToKill=Math.max(Math.ceil(mob.hp/Math.max(damage,.0001)),1);
      const forced=Math.min(st.firstHits/hitsToKill,1);
      return natural+forced*(1-natural);
    }
    crowdCritChance(st,phase,damage,includeWeapon=true) {
      const mix=this.mix(phase),total=mix.reduce((sum,x)=>sum+x[1],0);
      return mix.reduce((sum,x)=>sum+x[1]/total*this.critChanceForMob(st,x[0],damage,includeWeapon),0);
    }
    singleCritChance(st,includeWeapon=true) {
      const boss=this.events.find(event=>event.boss);
      return boss?this.critChanceForMob(st,boss.mob,st.damage,includeWeapon):this.naturalCritChance(st,includeWeapon);
    }
    critBonusForPhase(st,phase,damage,includeWeapon=true) {
      const mix=this.mix(phase),total=mix.reduce((sum,x)=>sum+x[1],0);
      return mix.reduce((sum,x)=>{
        const normal=Math.min(damage,x[0].hp),critical=Math.min(damage*st.critMult,x[0].hp);
        let bonus=(critical-normal)*this.critChanceForMob(st,x[0],damage,includeWeapon);
        if(this.hero==="Developer") {const h=this.raw.heroes.find(v=>v.name==="Developer")||{},share=+(h.duckModelShotShare||0),t=(this.heroLevel-1)/4,duck=+h.duckDamageBonus+(+h.duckDamageBonusAtLevel5-+h.duckDamageBonus)*t,boosted=Math.min(damage*st.critMult*(1+duck),x[0].hp);bonus+=share*(boosted-critical);}
        return sum+x[1]/total*bonus;
      },0);
    }
    shotCritBonus(w,st,phase,situation) {
      let count=this.hits(w,st,situation);
      if(w.kind==="grenade")return count*this.critBonusForPhase(st,phase,st.damage*w.factors[0]);
      if(w.kind!=="dog")count=Math.min(count,w.factors.length);const full=Math.floor(count);let result=0;
      const factor=i=>w.factors[Math.min(i,w.factors.length-1)];
      for(let i=0;i<full;i++)result+=this.critBonusForPhase(st,phase,st.damage*factor(i));
      if(count>full)result+=(count-full)*this.critBonusForPhase(st,phase,st.damage*factor(full));
      return result;
    }
    startStats(w) {
      const p=this.raw.player, homeStat=+this.raw.heroLevelStats[this.hero]*(this.heroLevel-1);
      const damage=+p.damage*(this.hero==="Dibeblos"?1+homeStat:1);
      const hero=this.raw.heroes.find(h=>h.name===this.hero)||{};
      const standingStart=+hero.standingStillMaxAttackSpeedMultiplier||1;
      const standingEnd=+hero.standingStillMaxAttackSpeedMultiplierAtLevel5||standingStart;
      const standingStillMax=this.hero==="Dibeblos"?standingStart+(standingEnd-standingStart)*(this.heroLevel-1)/4:1;
      return {damage,baseDamage:+p.damage,attackSpeed:1/w.cd,baseAs:1/w.cd,
        projectiles:+p.projectiles+this.raw.levels.weaponProjectileLevels.filter(level=>this.weaponLevel>=level).length,
        bigShot:0,crit:+p.critChance+(this.hero==="Developer"?homeStat:0),weaponCrit:w.critBonus,critMult:+p.critMultiplier,critPop:0,
        firstHits:0,maxHp:+p.hp+(this.hero==="Welder"?homeStat:0),range:+w.range,baseRange:+w.range,aimWander:0,standingStillMax,
        movementSpeed:+p.movementSpeed,dodge:this.hero==="Virus"?homeStat:0,freeze:0,
        knockback:0,slow:0,
        gemPopDamage:0,doubleGemChance:this.hero==="Politician"?homeStat:0,area:this.hero==="Druid"?homeStat:0,
        shockwave:0,shockwaveStrength:1,bulkBurn:0,bulkBurnStrength:1,dodgeZapRanks:0,dodgeZapStrength:1};
    }
    bigShotAverage(st) { return 1+st.bigShot/+this.raw.perks.bigShotInterval; }
    apply(st,perk,amount) {
      const p=this.raw.perks;
      const school=Object.keys(NORMAL).find(s=>NORMAL[s].includes(perk))||Object.keys(SPECIAL).find(s=>SPECIAL[s]===perk),strength=this.schoolStrength(school);
      amount*=strength;
      if(perk==="dmg") st.damage+=st.baseDamage*p.damage*amount;
      if(perk==="firepower_special") {
        st.damage+=st.baseDamage*p.firepowerRangeDamage*amount;
        st.range=Math.min(+p.maxRange,st.range+st.baseRange*p.range*amount);
        st.aimWander+=p.firepowerRangeAimWander*amount;
      }
      if(perk==="big") st.bigShot+=p.bigShotDamageBonus*amount;
      if(perk==="as") st.attackSpeed+=st.baseAs*p.attackSpeed*amount;
      if(perk==="crit_chance")st.crit=Math.min(Math.max(+p.maxCritChance-st.weaponCrit,0),st.crit+p.critChance*amount);
      if(perk==="crit_mult")st.critMult+=p.critMultiplier*amount;
      if(perk==="crit_pop")st.critPop+=p.critPopDamageFraction*amount;
      if(perk==="gem_pop") st.gemPopDamage+=p.gemPopDamagePerPick*amount;
      if(perk==="double_gem") st.doubleGemChance=Math.min(+p.maxDoubleGemChance,st.doubleGemChance+p.doubleGemChancePerPick*amount);
      if(perk==="area") st.area+=p.area*amount;
      if(perk==="max_hp")st.maxHp+=p.maxHp*amount;
      if(perk==="movement")st.movementSpeed=Math.max(+this.raw.player.movementSpeed,Math.min(st.movementSpeed+this.raw.player.movementSpeed*p.movementSpeed*amount,this.raw.player.movementSpeed*(1+p.maxMovementSpeedBonus)));
      if(perk==="dodge")st.dodge=Math.min(+p.maxDodge,st.dodge+p.dodge*amount);
      if(perk==="freeze")st.freeze=Math.min(+p.maxFreezeChance,st.freeze+p.freezeChance*amount);
      if(perk==="knockback")st.knockback=Math.min(+p.maxKnockback,st.knockback+p.knockback*amount);
      if(perk==="slow")st.slow=Math.min(+p.maxSlowAura,st.slow+p.slowAuraPerPick*amount);
      if(perk==="shockwave"){st.shockwave=Math.min(1,st.shockwave+amount/strength);st.shockwaveStrength=strength;}
      if(perk==="bulk_burn"){st.bulkBurn=Math.min(1,st.bulkBurn+amount/strength);st.bulkBurnStrength=strength;}
      if(perk==="dodge_zap"){st.dodgeZapRanks+=amount/strength;st.dodgeZapStrength=strength;}
    }
    specialAvailable(st,perk){if(perk==="bulk_burn")return st.bulkBurn<1;if(perk==="shockwave")return st.shockwave<1;return true;}
    applySpecial(st,w,picker,phase,build) {
      const schools=build||SCHOOLS.filter(s=>s!==this.bannedSchool()),perks=schools.map(s=>SPECIAL[s]).filter(p=>this.specialAvailable(st,p));if(!perks.length)return;
      if(picker==="random"){perks.forEach(p=>this.apply(st,p,1/perks.length));return;}
      const now=this.crowdDps(w,st,phase,"typical");let winner=perks[0],best=-Infinity;
      perks.forEach(p=>{const trial={...st};this.apply(trial,p,1);const gain=this.crowdDps(w,trial,phase,"typical")-now;if(gain>best){best=gain;winner=p;}});this.apply(st,winner,1);
    }
    normalAvailable(st,perk){const p=this.raw.perks;if(perk==="crit_chance")return st.crit+st.weaponCrit<p.maxCritChance;if(perk==="movement")return st.movementSpeed<this.raw.player.movementSpeed*(1+p.maxMovementSpeedBonus);if(perk==="dodge")return st.dodge<p.maxDodge;if(perk==="freeze")return st.freeze<p.maxFreezeChance;if(perk==="double_gem")return st.doubleGemChance<p.maxDoubleGemChance;if(perk==="knockback")return st.knockback<p.maxKnockback;if(perk==="slow")return st.slow<p.maxSlowAura;return true;}
    weightedPerks(school,st){const index={as:0,dmg:1,knockback:2,big:1,crit_chance:3,crit_mult:4,armor:5,hp_regen:6,max_hp:7,dodge:8,movement:9,reroll:10,gem_pop:11,double_gem:12,freeze:2,area:2,slow:2,crit_pop:3},perks=NORMAL[school].filter(p=>this.normalAvailable(st,p)),weights=perks.map(p=>+this.raw.perks.weights[index[p]]),total=weights.reduce((a,b)=>a+b,0);return perks.map((p,i)=>[p,weights[i]/total]);}
    randomLevelUp(st,quantity){const choices=SCHOOLS.filter(s=>s!==this.bannedSchool()).flatMap(s=>this.weightedPerks(s,st)),total=choices.reduce((s,x)=>s+x[1],0);choices.forEach(x=>this.apply(st,x[0],this.meanRarity()*x[1]/total*quantity));}
    focusedLevelUp(st,w,phase,build,quantity){const now=this.crowdDps(w,st,phase,"typical"),groups=build.map(s=>this.weightedPerks(s,st)),outcomes=new Map();
      groups[0].forEach(a=>groups[1].forEach(b=>groups[2].forEach(c=>{const cards=[a,b,c],prob=cards.reduce((s,x)=>s*x[1],1);let winner=cards[0][0],best=-Infinity;cards.forEach(x=>{const trial={...st};this.apply(trial,x[0],this.meanRarity());const gain=this.crowdDps(w,trial,phase,"typical")-now;if(gain>best){best=gain;winner=x[0];}});outcomes.set(winner,(outcomes.get(winner)||0)+prob);})));outcomes.forEach((prob,perk)=>this.apply(st,perk,prob*this.meanRarity()*quantity));
    }
    levelUp(st,w,picker,phase,quantity=1,build=null){picker==="random"?this.randomLevelUp(st,quantity):this.focusedLevelUp(st,w,phase,build,quantity);}
    shrineTimes() { return this.raw.shrines.spawnTimes.map(Math.round).filter(t=>t<RUN_SECONDS); }
    shrineWeight(school){const weights=this.raw.shrines.typeWeights.map(Number);return weights[SHRINE_SCHOOLS.indexOf(school)]/weights.reduce((a,b)=>a+b,0);}
    frenzyAt(t) {
      const s=this.raw.shrines, active=this.shrineTimes().some(at=>t>=at&&t<at+s.frenzyDuration);
      return active?1+(s.frenzyAttackSpeedMultiplier-1)*this.shrineWeight("Firepower"):1;
    }
    shrineDamageAt(t){const s=this.raw.shrines,active=this.shrineTimes().some(at=>t>=at&&t<at+s.freezeDuration);return active?1+(this.raw.perks.frozenDamageMultiplier-1)*this.shrineWeight("Control"):1;}
    shrineBombXp(phase) {
      const mix=this.mix(phase), count=mix.reduce((s,x)=>s+x[1],0);
      return phase.population*mix.reduce((s,x)=>s+x[1]*this.xpPerKill(x[0]),0)/count*this.shrineWeight("Precision");
    }
    applyShrinePerk(st,w,picker,phase){SHRINE_SCHOOLS.forEach(school=>{const weighted=this.weightedPerks(school,st),share=this.shrineWeight(school);if(picker==="random")weighted.forEach(x=>this.apply(st,x[0],share*x[1]));else{const now=this.crowdDps(w,st,phase,"typical");let winner=weighted[0][0],best=-Infinity;weighted.forEach(x=>{const trial={...st};this.apply(trial,x[0],1);const gain=this.crowdDps(w,trial,phase,"typical")-now;if(gain>best){best=gain;winner=x[0];}});this.apply(st,winner,share);}});}
    run(w,picker,build=null) {
      const st=this.startStats(w),points=[],times=this.shrineTimes(); let level=1,xp=0,need=+this.raw.xp.firstLevel,gapClock=0;
      const xpMultiplier=this.passive==="Greedy Wig"?this.raw.passives.greedyWigXp:1;
      for(let t=0;t<RUN_SECONDS;t++){
        const phase=this.phaseAt(t),sup=this.supply(phase),frenzy=this.frenzyAt(t),shrineDamage=this.shrineDamageAt(t),dps=this.crowdDps(w,st,phase,"typical",frenzy,shrineDamage);
        const killShare=Math.min(dps/sup.hp,1),mix=this.mix(phase),mixCount=mix.reduce((s,x)=>s+x[1],0);
        xp+=sup.xp*killShare*xpMultiplier*(1+st.doubleGemChance);
        const readySeconds=Math.floor(Math.max(t+1-this.raw.chests.readyAfter,0));
        const chests=1-Math.exp(-this.raw.chests.readyGrowth*readySeconds*(readySeconds+1)/2);
        if(times.includes(t)){this.applyShrinePerk(st,w,picker,phase);xp+=this.shrineBombXp(phase)*xpMultiplier*(1+st.doubleGemChance);}
        let leveled=false; while(xp>=need){xp-=need;need+=this.raw.xp.perLevel;level++;if(Math.trunc(level)%this.raw.perks.specialLevelInterval===0)this.applySpecial(st,w,picker,phase,build);else this.levelUp(st,w,picker,phase,1,build);leveled=true;}
        const levelGap=leveled?gapClock+1:null; gapClock=leveled?0:gapClock+1;
        const averageHp=mix.reduce((s,x)=>s+x[0].hp*x[1],0)/mixCount;
        const crowd=Object.fromEntries(SITUATIONS.map(s=>[s,this.crowdDps(w,st,phase,s,frenzy,shrineDamage)]));
        points.push({second:t+1,level,level_gap:levelGap,supply:sup.hp,schools:build,crowd,single:this.singleDps(w,st,frenzy,shrineDamage),
          crit_healing:[1,2,3].map(ranks=>this.critHealingHps(w,st,phase,"typical",ranks,frenzy)),
          bomb:times.includes(t)?phase.population*averageHp*this.shrineWeight("Precision"):0,chests});
      }
      return points;
    }
    allRuns() { return Object.fromEntries(this.weapons.map(w=>{const runs={random:this.run(w,"random")};this.schoolBuilds().forEach(build=>runs[`focused ${build.join("+")}`]=this.run(w,"focused",build));return [w.name,runs];})); }
  }

  function getPath(root,path){return path.split(".").reduce((v,key)=>v[+key===+key?+key:key],root);}
  function setPath(root,path,value){const keys=path.split("."),last=keys.pop();const target=keys.reduce((v,key)=>v[+key===+key?+key:key],root);target[+last===+last?+last:last]=value;}
  return {Model,RUN_SECONDS,SITUATIONS,deepCopy,getPath,setPath};
});
