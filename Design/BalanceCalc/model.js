(function (root, factory) {
  const api = factory();
  if (typeof module === "object" && module.exports) module.exports = api;
  else root.BalanceModel = api;
})(typeof globalThis !== "undefined" ? globalThis : this, function () {
  "use strict";
  const RUN_SECONDS = 600;
  const PERK_COUNT = 16;
  const OFFENSIVE = ["dmg", "big", "as", "crit", "gem_pop", "double_gem"];
  const SITUATIONS = ["worst", "typical", "best"];
  const deepCopy = value => JSON.parse(JSON.stringify(value));

  function weapon(raw, levels) {
    let kind = raw.name === "Dog Launcher" ? "dog" : raw.name === "Plasma Grenade" ? "grenade" : raw.piercing ? "pierce" : "bullet";
    let factors = kind === "dog" ? [1, +raw.secondaryHitDamage] : kind === "grenade" ? [1] : raw.piercing ? Array.from({length: raw.pierce + 1}, (_, i) => Math.pow(raw.piercingFactor, i)) : [1];
    factors=factors.map(value=>value*(+levels.weaponDamageMultiplierAtLevel1));
    const grenadeScale = kind === "grenade" ? Math.pow(+raw.blastRadius / 1.2, 2) : 1;
    let reach = kind === "dog" ? [1, +raw.fetchTypicalMobs, +raw.fetchTypicalMobs] : kind === "grenade" ? [1, 2 * grenadeScale, 4 * grenadeScale] : null;
    return {name: raw.name, kind, cd: kind==="grenade"?+raw.cooldownAtLevel1:+raw.cooldown,
      critBonus:raw.name==="Beam"?+raw.critChanceBonusAtLevel1:0, range: +raw.range, factors, reach,
      fetchAreaThreshold:+raw.fetchAreaThreshold||0, fetchTypicalMobsWithArea:+raw.fetchTypicalMobsWithArea||0};
  }

  class Model {
    constructor(raw, passive = "None", itemLevel = 1, hero = "Dibeblos", heroLevel = 1) {
      this.raw = deepCopy(raw);
      this.passive = passive;
      this.itemLevel = Math.max(1, Math.min(5, +itemLevel || 1));
      this.hero = hero;
      this.heroLevel = Math.max(1, Math.min(5, +heroLevel || 1));
      this.mobs = Object.fromEntries(this.raw.mobs.map(m => [m.name, {...m, hp:+m.hp, speed:+m.speed}]));
      this.weapons = this.raw.weapons.map(w=>weapon(w,this.raw.levels));
      this.phases = this.raw.phases.map(p => ({...p, start:+p.start, end:+p.end, interval:+p.spawnInterval,
        population:+p.populationTarget, continues:!!p.continuesAfterEnd,
        enemies:p.enemies.map(e => ({mob:this.mobs[e.mob], weight:+e.weight, group:+e.groupSize}))}));
      this.events = this.raw.events.map(e => ({...e, time:+e.time, count:+e.count, mob:this.mobs[e.mob]}));
    }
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
    crowdDps(w,st,phase,situation,frenzy=1) {
      const projectiles=this.damagingProjectiles(st,situation);
      const base=projectiles*this.shotDamage(w,st.damage,phase,situation,st);
      const critBonus=projectiles*this.shotCritBonus(w,st,phase,situation);
      const weaponDps=(base+critBonus)*this.aimHitShare(st,"crowd")*this.bigShotAverage(st)*st.attackSpeed*frenzy*this.standingStillAttackMultiplier(st);
      const directDps=weaponDps+this.petRockCrowdDps(st,phase,situation);
      return directDps+this.gemPopDps(st,phase,situation,directDps);
    }
    singleDps(w,st,frenzy=1) {
      const crit=this.singleCritChance(st)*(st.critMult-1);
      const projectiles=this.damagingProjectiles(st,"boss");
      const directFactor=w.kind==="dog"?w.factors.reduce((sum,value)=>sum+value,0):w.factors[0];
      const weaponDps=projectiles*st.damage*directFactor*(1+crit)*this.bigShotAverage(st)*st.attackSpeed*frenzy*this.standingStillAttackMultiplier(st)*this.aimHitShare(st,"boss");
      return weaponDps+this.petRockSingleDps(st);
    }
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
      const hero=this.raw.heroes.find(h=>h.name===this.hero)||{};
      return hero.homeSchool==="Firepower"?1+(+hero.homeSchoolBonus||0):1;
    }
    firepowerAvailable() {
      const hero=this.raw.heroes.find(h=>h.name===this.hero)||{};
      return hero.bannedSchool!=="Firepower";
    }
    greedStrength() {
      const hero=this.raw.heroes.find(h=>h.name===this.hero)||{};
      return hero.homeSchool==="Greed"?1+(+hero.homeSchoolBonus||0):1;
    }
    controlStrength() {
      const hero=this.raw.heroes.find(h=>h.name===this.hero)||{};
      return hero.homeSchool==="Control"?1+(+hero.homeSchoolBonus||0):1;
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
        return sum+x[1]/total*(critical-normal)*this.critChanceForMob(st,x[0],damage,includeWeapon);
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
      const p=this.raw.player, damage=p.damage;
      const hero=this.raw.heroes.find(h=>h.name===this.hero)||{};
      const standingStart=+hero.standingStillMaxAttackSpeedMultiplier||1;
      const standingEnd=+hero.standingStillMaxAttackSpeedMultiplierAtLevel5||standingStart;
      const standingStillMax=this.hero==="Dibeblos"?standingStart+(standingEnd-standingStart)*(this.heroLevel-1)/4:1;
      return {damage,baseDamage:damage,attackSpeed:1/w.cd,baseAs:1/w.cd,
        projectiles:+p.projectiles+(this.weaponLevel>=3?1:0)+(this.weaponLevel>=5?1:0),
        bigShot:0,crit:+p.critChance,weaponCrit:w.critBonus,critMult:+p.critMultiplier,
        firstHits:0,maxHp:+p.hp,range:+w.range,baseRange:+w.range,aimWander:0,standingStillMax,
        gemPopDamage:0,doubleGemChance:0,area:0};
    }
    bigShotAverage(st) { return 1+st.bigShot/+this.raw.perks.bigShotInterval; }
    apply(st,perk,amount) {
      const p=this.raw.perks;
      if(perk==="dmg") st.damage+=st.baseDamage*p.damage*amount;
      if(perk==="firepower_special") {
        st.damage+=st.baseDamage*p.firepowerRangeDamage*amount*this.firepowerStrength();
        st.range=Math.min(+p.maxRange,st.range+st.baseRange*p.range*amount*this.firepowerStrength());
        st.aimWander+=p.firepowerRangeAimWander*amount;
      }
      if(perk==="big") st.bigShot+=p.bigShotDamageBonus*amount;
      if(perk==="as") st.attackSpeed+=st.baseAs*p.attackSpeed*amount;
      if(perk==="crit") { st.crit+=p.critChance*amount; st.critMult+=p.critMultiplier*amount; }
      if(perk==="gem_pop") st.gemPopDamage+=p.gemPopDamagePerPick*amount*this.greedStrength();
      if(perk==="double_gem") st.doubleGemChance=Math.min(1,st.doubleGemChance+p.doubleGemChancePerPick*amount*this.greedStrength());
      if(perk==="area") st.area+=p.area*amount*this.controlStrength();
    }
    offensivePerks(w) {
      const perks=[...OFFENSIVE];
      if(this.hero==="Druid"&&(w.kind==="dog"||w.kind==="grenade"))perks.push("area");
      return perks;
    }
    applySpecial(st,picker) {
      if(!this.firepowerAvailable())return;
      this.apply(st,"firepower_special",picker==="focused"?1:1/3);
    }
    levelUp(st,w,picker,phase,quantity=1) {
      const available=this.offensivePerks(w);
      if(picker==="random") { available.forEach(p=>this.apply(st,p,this.meanRarity()/PERK_COUNT*quantity)); return; }
      const now=this.crowdDps(w,st,phase,"typical");
      const ranked=available.map(p=>{const trial={...st};this.apply(trial,p,this.meanRarity());return [p,this.crowdDps(w,trial,phase,"typical")-now];})
        .sort((a,b)=>Math.round(b[1]*1e10)-Math.round(a[1]*1e10)||available.indexOf(a[0])-available.indexOf(b[0])).map(x=>x[0]);
      while(ranked.length<PERK_COUNT) ranked.push(null);
      const offers=PERK_COUNT*(PERK_COUNT-1)*(PERK_COUNT-2)/6;
      ranked.forEach((p,j)=>{const rest=PERK_COUNT-1-j,chance=rest*(rest-1)/2/offers;if(p)this.apply(st,p,chance*this.meanRarity()*quantity);});
    }
    shrineTimes() {
      const s=this.raw.shrines,out=[]; for(let i=0;i<s.spawnCount;i++){const t=Math.round(s.firstSpawnTime+i*s.spawnInterval);if(t<RUN_SECONDS)out.push(t);} return out;
    }
    frenzyAt(t) {
      const s=this.raw.shrines, active=this.shrineTimes().some(at=>t>=at&&t<at+s.frenzyDuration);
      return active?1+(s.frenzyAttackSpeedMultiplier-1)/5:1;
    }
    shrineBombXp(phase) {
      const mix=this.mix(phase), count=mix.reduce((s,x)=>s+x[1],0);
      return phase.population*mix.reduce((s,x)=>s+x[1]*this.xpPerKill(x[0]),0)/count/5;
    }
    run(w,picker) {
      const st=this.startStats(w),points=[],times=this.shrineTimes(); let level=1,xp=0,need=+this.raw.xp.firstLevel,gapClock=0;
      const xpMultiplier=this.passive==="Greedy Wig"?this.raw.passives.greedyWigXp:1;
      for(let t=0;t<RUN_SECONDS;t++){
        const phase=this.phaseAt(t),sup=this.supply(phase),frenzy=this.frenzyAt(t),dps=this.crowdDps(w,st,phase,"typical",frenzy);
        const killShare=Math.min(dps/sup.hp,1),mix=this.mix(phase),mixCount=mix.reduce((s,x)=>s+x[1],0);
        xp+=sup.xp*killShare*xpMultiplier*(1+st.doubleGemChance);
        const readySeconds=Math.floor(Math.max(t+1-this.raw.chests.readyAfter,0));
        const chests=1-Math.exp(-this.raw.chests.readyGrowth*readySeconds*(readySeconds+1)/2);
        if(times.includes(t)){const q=this.raw.shrines.freeLevels/5;level+=q;this.levelUp(st,w,picker,phase,q);xp+=this.shrineBombXp(phase)*xpMultiplier*(1+st.doubleGemChance);}
        let leveled=false; while(xp>=need){xp-=need;need+=this.raw.xp.perLevel;level++;if(Math.trunc(level)%this.raw.perks.specialLevelInterval===0)this.applySpecial(st,picker);else this.levelUp(st,w,picker,phase);leveled=true;}
        const levelGap=leveled?gapClock+1:null; gapClock=leveled?0:gapClock+1;
        const averageHp=mix.reduce((s,x)=>s+x[0].hp*x[1],0)/mixCount;
        const crowd=Object.fromEntries(SITUATIONS.map(s=>[s,this.crowdDps(w,st,phase,s,frenzy)]));
        points.push({second:t+1,level,level_gap:levelGap,supply:sup.hp,crowd,single:this.singleDps(w,st,frenzy),
          crit_healing:[1,2,3].map(ranks=>this.critHealingHps(w,st,phase,"typical",ranks,frenzy)),
          bomb:times.includes(t)?phase.population*averageHp/5:0,chests});
      }
      return points;
    }
    allRuns() { return Object.fromEntries(this.weapons.map(w=>[w.name,{random:this.run(w,"random"),focused:this.run(w,"focused")} ])); }
  }

  function getPath(root,path){return path.split(".").reduce((v,key)=>v[+key===+key?+key:key],root);}
  function setPath(root,path,value){const keys=path.split("."),last=keys.pop();const target=keys.reduce((v,key)=>v[+key===+key?+key:key],root);target[+last===+last?+last:last]=value;}
  return {Model,RUN_SECONDS,SITUATIONS,deepCopy,getPath,setPath};
});
