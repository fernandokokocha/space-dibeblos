require 'yaml'

module GameData
  ROOT = File.expand_path('../..', __dir__)
  PROJECT = File.join(ROOT, 'Assets/Project')

  PLAYER_RADIUS = 0.4

  module_function

  def load
    @load ||= begin
      scene = unity_docs(File.join(PROJECT, 'Scenes/Game.unity'))
      director = mono(scene).find { |m| m.key?('phases') }
      {
        phases: director['phases'].map { |ph| phase(ph) },
        events: director['events'].map { |ev| event(ev) },
        player: player,
        heroes: heroes,
        weapons: weapons,
        xp: { first_level: int_field('Game/XP.cs', 'maxXPInLevel'), step: int_field('Game/XP.cs', 'nextLevelDiff') }
      }
    end
  end

  def unity_docs(path)
    YAML.load_stream(File.read(path).gsub(/^--- !u!\d+ &-?\d+.*$/, '---')).compact
  end

  def mono(docs) = docs.filter_map { |d| d['MonoBehaviour'] }

  def guid_index
    @guid_index ||= Dir.glob(File.join(PROJECT, '**/*.meta')).to_h do |meta|
      [File.read(meta)[/^guid: (\h+)/, 1], meta.delete_suffix('.meta')]
    end
  end

  def asset(ref) = guid_index.fetch(ref['guid'])

  def phase(ph)
    {
      title: ph['title'], start: ph['startTime'].to_f, end: ph['endTime'].to_f,
      continues: ph['continuesAfterEnd'].to_i == 1,
      interval: ph['spawnInterval'].to_f,
      enemies: ph['enemies'].map do |e|
        { mob: mob(asset(e['prefab'])), weight: e['weight'].to_i, group: e['groupSize'].to_i }
      end
    }
  end

  def event(ev)
    { time: ev['time'].to_f, mob: mob(asset(ev['prefab'])), count: ev['count'].to_i, boss: ev['isBoss'].to_i == 1 }
  end

  def mob(prefab_path)
    @mobs ||= {}
    @mobs[prefab_path] ||= begin
      definition = mono(unity_docs(asset(mono(unity_docs(prefab_path)).find { |m| m.key?('definition') }['definition']))).first
      {
        name: definition['displayName'], hp: definition['maxHealth'].to_f, speed: definition['movementSpeed'].to_f,
        xp: definition['xpDropChance'].to_f, gems: definition['xpGemCount'].to_i,
        up: definition['upgradeDropChance'].to_f
      }
    end
  end

  def code(file) = File.read(File.join(PROJECT, 'Code', file))

  def float_field(file, name) = code(file)[/\b#{name} = (-?[\d.]+)f?;/, 1].to_f
  def int_field(file, name) = code(file)[/\b#{name} = (-?\d+);/, 1].to_i

  def player
    {
      hp: int_field('Game/Stats.cs', 'baseHP'), ms: float_field('Game/Stats.cs', 'baseMovementSpeed'),
      damage: float_field('Game/Stats.cs', 'baseDamage'), sec_pct: float_field('Game/Stats.cs', 'baseProjectileDamagePercent'),
      crit_mult: float_field('Game/Stats.cs', 'baseCritMultiplier'), max_projectiles: int_field('GameSetup.cs', 'MaxProjectilesBase')
    }
  end

  def heroes
    bonuses = code('GameSetup.cs')[/void Setup\(\).*?\n    \}/m].scan(/case "(\w+)":(.*?)break;/m).to_h do |hero, body|
      [hero, body.scan(/(\w+) = (-?[\d.]+)f?;/).to_h { |k, v| [k, v.to_f] }]
    end
    %w[Dibeblos Druid Welder Virus].to_h do |hero|
      b = bonuses.fetch(hero, {})
      [hero, {
        hp: player[:hp] + b.fetch('bonusHP', 0), ms: player[:ms] + b.fetch('bonusMS', 0),
        armor: b.fetch('bonusArmor', 0), dodge: b.fetch('bonusDodge', 0),
        r: code('Game/PlayerMovement.cs').include?(%(klass == "#{hero}")) ? PLAYER_RADIUS / 2 : PLAYER_RADIUS
      }]
    end
  end

  def weapons
    pierces = code('Game/Bullet.cs')[/piercingsLeft = this\.hasPiercing \? (\d+)/, 1].to_i
    Dir.glob(File.join(PROJECT, 'Prefabs/Weapon*.prefab')).to_h do |path|
      w = mono(unity_docs(path)).find { |m| m.key?('itemName') }
      bullet = mono(unity_docs(asset(w['bulletPrefab']))).find { |m| m.key?('piercingFactor') }
      factor = bullet ? bullet['piercingFactor'].to_f : float_field('Game/Bullet.cs', 'piercingFactor')
      piercing = w['hasPiercing'].to_i == 1
      [w['itemName'], {
        kind: piercing ? 'pierce' : 'bullet', cd: w['cooldown'].to_f, range: w['range'].to_f,
        factors: piercing ? (0..pierces).map { |i| factor**i } : [1.0]
      }]
    end
  end
end

if $PROGRAM_NAME == __FILE__
  require 'pp'
  pp GameData.load
end
