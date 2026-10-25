require 'json'

module GameData
  ROOT = File.expand_path('../..', __dir__)
  FILE = File.join(ROOT, 'Assets/Project/Resources/calibration.json')
  module_function
  def raw = @raw ||= JSON.parse(File.read(FILE))
  def load
    @load ||= begin
      mobs = raw.fetch('mobs').to_h { |m| [m.fetch('name'), mob(m)] }
      { phases: raw.fetch('phases').map { |p| phase(p, mobs) },
        events: raw.fetch('events').map { |e| event(e, mobs) }, player: player,
        heroes: heroes, weapons: weapons,
        xp: { first_level: raw.dig('xp', 'firstLevel'), step: raw.dig('xp', 'perLevel') },
        perks: raw.fetch('perks'), rarity: raw.fetch('rarity') }
    end
  end
  def mob(m) = { name: m['name'], hp: m['hp'].to_f, speed: m['speed'].to_f,
                 xp: m['gemChance'].to_f, gems: m['gemsPerDrop'].to_i, up: m['upgradeGemChance'].to_f }
  def phase(p, mobs)
    { title: p['title'], start: p['start'].to_f, end: p['end'].to_f,
      continues: !!p['continuesAfterEnd'], interval: p['spawnInterval'].to_f,
      enemies: p.fetch('enemies').map { |e| { mob: mobs.fetch(e['mob']), weight: e['weight'].to_i, group: e['groupSize'].to_i } } }
  end
  def event(e, mobs) = { time: e['time'].to_f, mob: mobs.fetch(e['mob']), count: e['count'].to_i, boss: !!e['boss'] }
  def player
    p = raw.fetch('player')
    { hp: p['hp'], ms: p['movementSpeed'].to_f, damage: p['damage'].to_f,
      sec_pct: p['secondaryProjectileDamage'].to_f, crit_mult: p['critMultiplier'].to_f,
      max_projectiles: p['maxProjectiles'].to_i }
  end
  def heroes
    raw.fetch('heroes').to_h do |h|
      [h['name'], { hp: player[:hp] + h['hpBonus'].to_i, ms: player[:ms] + h['movementSpeedBonus'].to_f,
                    armor: h['armorBonus'].to_f, dodge: h['dodgeBonus'].to_f, r: 0.4 * h['hitboxScale'].to_f }]
    end
  end
  def weapons
    raw.fetch('weapons').to_h do |w|
      factor = w.fetch('piercingFactor', 0).to_f
      [w['name'], { kind: w['piercing'] ? 'pierce' : 'bullet', cd: w['cooldown'].to_f,
                    range: w['range'].to_f,
                    factors: w['piercing'] ? (0..w['pierce'].to_i).map { |i| factor**i } : [1.0] }]
    end
  end
end
pp GameData.load if $PROGRAM_NAME == __FILE__
