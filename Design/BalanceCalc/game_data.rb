require 'json'

module GameData
  ROOT = File.expand_path('../..', __dir__)
  FILE = File.join(ROOT, 'Assets/Project/Resources/calibration.json')
  module_function
  def raw = @raw ||= JSON.parse(File.read(FILE))
  def load(source = raw)
    begin
      mobs = source.fetch('mobs').to_h { |m| [m.fetch('name'), mob(m)] }
      { phases: source.fetch('phases').map { |p| phase(p, mobs) },
        events: source.fetch('events').map { |e| event(e, mobs) }, player: player(source),
        heroes: heroes(source), weapons: weapons(source), mobs: mobs,
        xp: { first_level: source.dig('xp', 'firstLevel'), step: source.dig('xp', 'perLevel') },
        perks: source.fetch('perks'), rarity: source.fetch('rarity'),
        passives: source.fetch('passives'), shrines: source.fetch('shrines'),
        chests: source.fetch('chests'), targets: source['balanceTargets'] || {} }
    end
  end
  def mob(m) = { name: m['name'], hp: m['hp'].to_f, speed: m['speed'].to_f,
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
    { hp: p['hp'], ms: p['movementSpeed'].to_f, damage: p['damage'].to_f, projectiles: p['projectiles'].to_f,
      sec_pct: p['secondaryProjectileDamage'].to_f, crit_mult: p['critMultiplier'].to_f,
      max_projectiles: p['maxProjectiles'].to_i }
  end
  def heroes(source = raw)
    source.fetch('heroes').to_h do |h|
      [h['name'], { hp: player(source)[:hp] + h['hpBonus'].to_i, ms: player(source)[:ms] + h['movementSpeedBonus'].to_f,
                    armor: h['armorBonus'].to_f, dodge: h['dodgeBonus'].to_f, r: 0.4 * h['hitboxScale'].to_f }]
    end
  end
  def weapons(source = raw)
    source.fetch('weapons').to_h do |w|
      factor = w.fetch('piercingFactor', 0).to_f
      kind = case w['name']
             when 'Dog Launcher' then 'dog'
             when 'Plasma Grenade' then 'grenade'
             else w['piercing'] ? 'pierce' : 'bullet'
             end
      factors = if kind == 'dog'
                  [1.0, w.fetch('secondaryHitDamage').to_f]
                elsif kind == 'grenade'
                  [1.0]
                else
                  w['piercing'] ? (0..w['pierce'].to_i).map { |i| factor**i } : [1.0]
                end
      reach = case kind
              when 'dog' then [1, 2, 2]
              when 'grenade' then [1, 2, 4]
              end
      [w['name'], { kind: kind, cd: w['cooldown'].to_f,
                    range: w['range'].to_f,
                    factors: factors, reach: reach }]
    end
  end
end
pp GameData.load if $PROGRAM_NAME == __FILE__
