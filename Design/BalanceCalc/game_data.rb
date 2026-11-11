require 'json'

module GameData
  ROOT = File.expand_path('../..', __dir__)
  FILE = File.join(ROOT, 'Assets/Project/Resources/calibration.json')
  module_function
  def raw = @raw ||= JSON.parse(File.read(FILE))
  def load(source = raw, weapon_level: 1)
    begin
      mobs = source.fetch('mobs').to_h { |m| [m.fetch('name'), mob(m)] }
      { phases: source.fetch('phases').map { |p| phase(p, mobs) },
        events: source.fetch('events').map { |e| event(e, mobs) }, player: player(source),
        heroes: heroes(source), weapons: weapons(source, weapon_level), mobs: mobs,
        xp: { first_level: source.dig('xp', 'firstLevel'), step: source.dig('xp', 'perLevel') },
        perks: source.fetch('perks'), rarity: source.fetch('rarity'),
        passives: source.fetch('passives'), shrines: source.fetch('shrines'),
        chests: source.fetch('chests'), targets: source['balanceTargets'] || {} }
    end
  end
  def mob(m) = { name: m['name'], hp: m['hp'].to_f, speed: m['speed'].to_f, damage: m['damage'].to_f,
                 xp: m['gemChance'].to_f, gems: m['gemsPerDrop'].to_i, up: m['upgradeGemChance'].to_f,
                 replace: !!m['upgradeReplacesGems'] }
  def phase(p, mobs)
    { title: p['title'], start: p['start'].to_f, end: p['end'].to_f, population: p['populationTarget'].to_i,
      continues: !!p['continuesAfterEnd'], interval: p['spawnInterval'].to_f,
      enemies: p.fetch('enemies').map { |e| { mob: mobs.fetch(e['mob']), weight: e['weight'].to_i, group: e['groupSize'].to_i } } }
  end
  def event(e, mobs) = { time: e['time'].to_f, mob: mobs.fetch(e['mob']), count: e['count'].to_i, boss: !!e['boss'] }
  def player(source = raw)
    p = source.fetch('player')
    { hp: p['hp'], ms: p['movementSpeed'].to_f, damage: p['damage'].to_f,
      projectiles: p['projectiles'].to_f, crit: p['critChance'].to_f,
      crit_mult: p['critMultiplier'].to_f }
  end
  def heroes(source = raw)
    source.fetch('heroes').to_h do |h|
      [h['name'], { hp: player(source)[:hp] + h['hpBonus'].to_i, ms: player(source)[:ms] + h['movementSpeedBonus'].to_f,
                    armor: h['armorBonus'].to_f, dodge: h['dodgeBonus'].to_f, r: 0.4 * h['hitboxScale'].to_f }]
    end
  end
  def weapons(source = raw, weapon_level = 1)
    level_t = (weapon_level.clamp(1, 5) - 1) / 4.0
    levels = source.fetch('levels')
    damage_multiplier = lerp(levels.fetch('weaponDamageMultiplierAtLevel1'),
                             levels.fetch('weaponDamageMultiplierAtLevel5'), level_t)
    source.fetch('weapons').to_h do |w|
      factor = w.fetch('piercingFactor', 0).to_f
      kind = case w['name']
             when 'Dog Launcher' then 'dog'
             when 'Plasma Grenade' then 'grenade'
             when 'Bazooka' then 'bazooka'
             else w['piercing'] ? 'pierce' : 'bullet'
             end
      factors = if kind == 'dog'
                  second_multiplier = lerp(w.fetch('secondaryHitDamageMultiplierAtLevel1'),
                                           w.fetch('secondaryHitDamageMultiplierAtLevel5'), level_t)
                  [damage_multiplier,
                   w.fetch('secondaryHitDamage').to_f * second_multiplier * damage_multiplier]
                elsif kind == 'grenade'
                  [damage_multiplier]
                elsif kind == 'bazooka'
                  (0..w.fetch('pierce').to_i).map do |i|
                    w.fetch('piercingFactor').to_f**i * damage_multiplier *
                      w.fetch('damageMultiplier').to_f
                  end
                else
                  factor = lerp(w.fetch('piercingFactorAtLevel1'),
                                w.fetch('piercingFactorAtLevel5'), level_t) if kind == 'pierce'
                  base = kind == 'bazooka' ? [1.0] : (w['piercing'] ? (0..w['pierce'].to_i).map { |i| factor**i } : [1.0])
                  base.map { |value| value * damage_multiplier }
                end
      reach = case kind
              when 'dog' then [1, w.fetch('fetchTypicalMobs'), w.fetch('fetchTypicalMobs')]
              when 'grenade'
                radius_scale = (w.fetch('blastRadius').to_f / 1.2)**2
                [1, 2 * radius_scale, 4 * radius_scale]
              when 'bazooka' then [1, 2, 2]
              end
      cooldown = kind == 'grenade' ?
        lerp(w.fetch('cooldownAtLevel1'), w.fetch('cooldownAtLevel5'), level_t) :
        w['cooldown'].to_f
      crit_bonus = w['name'] == 'Beam' ?
        lerp(w.fetch('critChanceBonusAtLevel1'), w.fetch('critChanceBonusAtLevel5'), level_t) : 0.0
      [w['name'], { kind: kind, cd: cooldown, crit_bonus: crit_bonus,
                    range: w['range'].to_f,
                    factors: factors, reach: reach,
                    fetch_area_threshold: w.fetch('fetchAreaThreshold', 0).to_f,
                    fetch_typical_mobs_with_area: w.fetch('fetchTypicalMobsWithArea', 0).to_f }]
    end
  end
  def lerp(start, finish, amount) = start.to_f + (finish.to_f - start.to_f) * amount
end
pp GameData.load if $PROGRAM_NAME == __FILE__
