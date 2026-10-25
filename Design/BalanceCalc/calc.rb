require 'optparse'
require_relative 'game_data'

module Calc
  RUN_SECONDS = 600
  PERK_COUNT = 11
  OFFENSIVE_PERKS = %i[dmg as proj crit critm sec].freeze
  SITUATIONS = %i[worst typical best].freeze

  module_function

  def data = GameData.load
  def mean_rarity
    r = data[:rarity]
    r['rareAbove'] / 100.0 + (r['epicAbove'] - r['rareAbove']) / 100.0 * r['rareMultiplier'] +
      (100 - r['epicAbove']) / 100.0 * r['epicMultiplier']
  end

  def phase_at(t) = data[:phases].find { |ph| t >= ph[:start] && (ph[:continues] || t < ph[:end]) }

  def mix(phase)
    total = phase[:enemies].sum { |e| e[:weight] }
    phase[:enemies].map { |e| [e[:mob], e[:weight] * e[:group] / total.to_f] }
  end

  def supply(phase)
    per_tick = mix(phase)
    rate = 1.0 / phase[:interval]
    events = data[:events].reject { |ev| ev[:boss] }.select { |ev| ev[:time] >= phase[:start] && ev[:time] < phase[:end] }
    span = phase[:end] - phase[:start]
    {
      mobs: rate * per_tick.sum { |_, n| n } + events.sum { |ev| ev[:count] } / span,
      hp: rate * per_tick.sum { |m, n| n * m[:hp] } + events.sum { |ev| ev[:count] * ev[:mob][:hp] } / span,
      xp: rate * per_tick.sum { |m, n| n * xp_per_kill(m) } + events.sum { |ev| ev[:count] * xp_per_kill(ev[:mob]) } / span
    }
  end

  def xp_per_kill(m) = (1 - m[:up]) * m[:xp] * m[:gems]

  def effective(dmg, phase)
    shares = mix(phase)
    total = shares.sum { |_, n| n }
    shares.sum { |m, n| n / total * [dmg, m[:hp]].min }
  end

  def hits(weapon, situation)
    SITUATIONS.zip(weapon.fetch(:reach) { default_reach(weapon) }).to_h.fetch(situation)
  end
  
  def default_reach(weapon)
    weapon[:kind] == :bullet ? [1, 1, 1] : [1, 2, weapon[:factors].size]
  end

  def shot_damage(weapon, st, dmg, phase, situation)
    n = hits(weapon, situation)
    case weapon[:kind]
    when :grenade then n * effective(dmg * weapon[:dmg], phase)
    else
      n = [n, weapon[:factors].size].min
      full = n.floor
      partial = n - full
      list = weapon[:factors]
      (0...full).sum { |i| effective(dmg * list[i], phase) } + (partial > 0 ? partial * effective(dmg * list[full], phase) : 0)
    end
  end

  def crit_avg(st, dmg) = yield(dmg) * (1 - st[:crit]) + yield(dmg * st[:crit_mult]) * st[:crit]

  def crowd_dps(weapon, st, phase, situation)
    side = st[:projectiles] - 1
    main = shot_damage(weapon, st, st[:damage], phase, situation)
    secondary = side * shot_damage(weapon, st, st[:damage] * st[:sec_pct], phase, situation)
    crit_bonus = crit_avg(st, st[:damage] * (side > 0 ? st[:sec_pct] : 1)) { |d| shot_damage(weapon, st, d, phase, situation) } -
                 shot_damage(weapon, st, st[:damage] * (side > 0 ? st[:sec_pct] : 1), phase, situation)
    (main + secondary + crit_bonus) * st[:attack_speed]
  end

  def single_dps(weapon, st)
    first = weapon[:kind] == :grenade ? weapon[:dmg] : weapon[:factors].first
    crit = st[:projectiles] > 1 ? 0 : st[:crit] * (st[:crit_mult] - 1)
    st[:damage] * first * (1 + crit) * st[:attack_speed]
  end

  def start_stats(weapon)
    pl = data[:player]
    {
      damage: pl[:damage], attack_speed: 1.0 / weapon[:cd], base_as: 1.0 / weapon[:cd], projectiles: 1.0,
      max_projectiles: pl[:max_projectiles], sec_pct: pl[:sec_pct], crit: 0.0, crit_mult: pl[:crit_mult]
    }
  end

  def apply(st, perk, amount, base_damage)
    case perk
    when :dmg then st[:damage] += base_damage * data[:perks]['damage'] * amount
    when :as then st[:attack_speed] += st[:base_as] * data[:perks]['attackSpeed'] * amount
    when :proj then st[:projectiles] = [st[:projectiles] + amount, st[:max_projectiles]].min
    when :crit then st[:crit] += data[:perks]['critChance'] * amount
    when :critm then st[:crit_mult] += data[:perks]['critMultiplier'] * amount
    when :sec then st[:sec_pct] += data[:perks]['secondaryProjectileDamage'] * amount
    end
  end

  def level_up(st, weapon, picker, phase)
    base_damage = data[:player][:damage]
    if picker == :random
      OFFENSIVE_PERKS.each { |p| apply(st, p, mean_rarity / PERK_COUNT, base_damage) }
      return
    end
    now = crowd_dps(weapon, st, phase, :typical)
    gains = OFFENSIVE_PERKS.map do |p|
      trial = st.dup
      apply(trial, p, mean_rarity, base_damage)
      [p, crowd_dps(weapon, trial, phase, :typical) - now]
    end
    ranked = gains.sort_by { |_, g| -g }.map(&:first) + Array.new(PERK_COUNT - OFFENSIVE_PERKS.size)
    offers = PERK_COUNT * (PERK_COUNT - 1) * (PERK_COUNT - 2) / 6.0
    ranked.each_with_index do |p, j|
      rest = PERK_COUNT - 1 - j
      chance = rest * (rest - 1) / 2.0 / offers
      apply(st, p, chance * mean_rarity, base_damage) if p
    end
  end

  def run(weapon, picker)
    st = start_stats(weapon)
    level = 1
    xp = 0.0
    need = data[:xp][:first_level]
    minutes = []
    (0...RUN_SECONDS).each do |t|
      phase = phase_at(t)
      sup = supply(phase)
      kill_share = [crowd_dps(weapon, st, phase, :typical) / sup[:hp], 1.0].min
      xp += sup[:xp] * kill_share
      while xp >= need
        xp -= need
        need += data[:xp][:step]
        level += 1
        level_up(st, weapon, picker, phase)
      end
      next unless t % 60 == 59
      minutes << {
        minute: t / 60 + 1, level: level, supply: sup[:hp],
        crowd: SITUATIONS.to_h { |s| [s, crowd_dps(weapon, st, phase, s)] }, single: single_dps(weapon, st)
      }
    end
    minutes
  end

  def contact_seconds(weapon)
    fastest = data[:phases].flat_map { |ph| ph[:enemies].map { |e| e[:mob] } }.max_by { |m| m[:speed] }
    [fastest[:name], weapon[:range] / fastest[:speed]]
  end
end

def game_weapon(name)
  w = GameData.load[:weapons].fetch(name)
  w.merge(kind: w[:kind].to_sym)
end

file = File.join(__dir__, 'weapons.rb')
OptionParser.new do |o|
  o.banner = 'usage: ruby calc.rb [--weapons FILE]'
  o.on('--weapons FILE') { |v| file = v }
end.parse!

weapons = eval(File.read(file), binding, file)
boss = GameData.load[:events].find { |ev| ev[:boss] }[:mob][:hp]

puts 'Upper bound: every gem is collected, kills limited only by the weapon.'
puts 'crowd damage/s = worst / typical / best situation (how many mobs one shot reaches)'
puts 'supply = mob HP spawned per second at that minute; above 1x the crowd shrinks, below it grows to the cap'
puts
weapons.each do |name, w|
  w = w.merge(kind: w[:kind].to_sym)
  mob, seconds = Calc.contact_seconds(w)
  puts "## #{name}   (a #{mob} crosses its range in #{seconds.round(1)} s#{w[:knock] ? ", knockback #{w[:knock]} per bite" : ''})"
  %i[random focused].each do |picker|
    rows = Calc.run(w, picker)
    puts "  #{picker == :random ? 'random perks' : 'focused perks'}"
    puts '    min  lvl  crowd dmg/s (w/t/b)    vs supply (t)  single dmg/s'
    rows.select { |r| [1, 3, 5, 8, 10].include?(r[:minute]) }.each do |r|
      c = r[:crowd]
      puts format('    %3d  %3d  %5.2f / %5.2f / %5.2f   %4.2fx          %5.2f', r[:minute], r[:level], c[:worst], c[:typical], c[:best],
                  c[:typical] / r[:supply], r[:single])
    end
    puts format('    boss (%d HP) at 10:00: %.0f s of focused fire', boss, boss / rows.last[:single])
  end
  puts
end
puts '## Heroes (damage is the same for every hero; they differ in how much damage they can take)'
GameData.load[:heroes].each do |hero, h|
  ehp = h[:hp] / (1 - h[:armor] / (h[:armor] + 50.0)) / (1 - h[:dodge])
  puts format('  %-9s effective HP %4.1f   speed %4.1f   hitbox %.1f', hero, ehp, h[:ms], h[:r])
end
