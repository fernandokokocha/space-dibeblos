require 'json'
require 'optparse'
require_relative 'game_data'

module Calc
  RUN_SECONDS = 600
  PERK_COUNT = 16
  OFFENSIVE_PERKS = %i[dmg firepower_range big as crit first gem_pop double_gem].freeze
  SITUATIONS = %i[worst typical best].freeze

  class Model
    attr_reader :raw, :data

    def initialize(raw = GameData.raw, passive: 'None', hero: 'Dibeblos', hero_level: 1, weapon_level: 1, item_level: 1)
      @raw = raw
      @data = GameData.load(raw, weapon_level: weapon_level)
      @passive = passive
      @hero = hero
      @hero_level = hero_level.clamp(1, 5)
      @weapon_level = weapon_level.clamp(1, 5)
      @item_level = item_level.clamp(1, 5)
    end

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
      events = data[:events].reject { |ev| ev[:boss] }
                            .select { |ev| ev[:time] >= phase[:start] && ev[:time] < phase[:end] }
      span = phase[:end] - phase[:start]
      { mobs: rate * per_tick.sum { |_, n| n } + events.sum { |ev| ev[:count] } / span,
        hp: rate * per_tick.sum { |m, n| n * m[:hp] } + events.sum { |ev| ev[:count] * ev[:mob][:hp] } / span,
        xp: rate * per_tick.sum { |m, n| n * xp_per_kill(m) } + events.sum { |ev| ev[:count] * xp_per_kill(ev[:mob]) } / span }
    end

    def xp_per_kill(m) = (1 - (m[:replace] ? m[:up] : 0)) * m[:xp] * m[:gems]

    def effective(dmg, phase)
      shares = mix(phase)
      total = shares.sum { |_, n| n }
      shares.sum do |m, n|
        n / total * [dmg, m[:hp]].min
      end
    end

    def hits(weapon, st, situation)
      reach = weapon[:reach] || default_reach(weapon)
      value = SITUATIONS.zip(reach).to_h.fetch(situation)
      if weapon[:kind] == 'grenade'
        value *= 1 + st[:area]
      elsif weapon[:kind] == 'dog' && situation == :typical &&
            st[:area] >= weapon[:fetch_area_threshold]
        value = weapon[:fetch_typical_mobs_with_area]
      end
      value
    end
    def default_reach(weapon) = weapon[:kind] == 'bullet' ? [1, 1, 1] : [1, 2, weapon[:factors].size]

    def shot_damage(weapon, dmg, phase, situation, st)
      n = hits(weapon, st, situation)
      return n * effective(dmg * weapon[:factors].first, phase) if weapon[:kind] == 'grenade'
      n = [n, weapon[:factors].size].min unless weapon[:kind] == 'dog'
      full = n.floor
      factor = ->(index) { weapon[:factors][[index, weapon[:factors].size - 1].min] }
      result = (0...full).sum { |i| effective(dmg * factor.call(i), phase) }
      result += (n - full) * effective(dmg * factor.call(full), phase) if n > full
      result
    end

    def crowd_dps(weapon, st, phase, situation, frenzy = 1.0)
      projectiles = damaging_projectiles(st, situation)
      base = projectiles * shot_damage(weapon, st[:damage], phase, situation, st)
      crit_bonus = projectiles * shot_crit_bonus(weapon, st, phase, situation)
      weapon_dps = (base + crit_bonus) * aim_hit_share(st, :crowd) * big_shot_average(st) *
        st[:attack_speed] * frenzy * standing_still_attack_multiplier(st)
      direct_dps = weapon_dps + pet_rock_crowd_dps(st, phase, situation)
      direct_dps + gem_pop_dps(st, phase, situation, direct_dps)
    end

    def single_dps(weapon, st, frenzy = 1.0)
      crit = single_crit_chance(st) * (st[:crit_mult] - 1)
      projectiles = damaging_projectiles(st, :boss)
      direct_factor = weapon[:kind] == 'dog' ? weapon[:factors].sum : weapon[:factors].first
      weapon_dps = projectiles * st[:damage] * direct_factor * (1 + crit) * big_shot_average(st) *
        st[:attack_speed] * frenzy * standing_still_attack_multiplier(st) * aim_hit_share(st, :boss)
      weapon_dps + pet_rock_single_dps(st)
    end

    def crit_healing_hps(weapon, st, phase, situation, ranks, frenzy = 1.0)
      crits_per_second = effective_projectiles(st, situation) * hits(weapon, st, situation) * st[:attack_speed] *
                         frenzy * standing_still_attack_multiplier(st) * aim_hit_share(st, :crowd) *
                         crowd_crit_chance(st, phase, st[:damage])
      if @passive == 'Pet Rock'
        crits_per_second += pet_rock_count * pet_rock_reach(situation) /
                            data[:passives]['petRockLapDuration'] *
                            crowd_crit_chance(st, phase, st[:damage], false)
      end
      st[:max_hp] * data[:perks]['critHealMaxHpSharePerLevel'] * ranks * crits_per_second
    end

    def pet_rock_count
      return 0 unless @passive == 'Pet Rock'
      return data[:passives]['petRockCountAtLevel5'] if @item_level >= 5
      return data[:passives]['petRockCountAtLevel3'] if @item_level >= data[:passives]['petRockSecondRockLevel']
      data[:passives]['petRockCountAtLevel1']
    end

    def pet_rock_reach(situation)
      data[:passives]['petRockMobsInRing'][SITUATIONS.index(situation)].to_f
    end

    def pet_rock_crowd_dps(st, phase, situation)
      return 0.0 unless @passive == 'Pet Rock'
      damage = st[:damage] * data[:passives]['petRockDamageMultiplier']
      normal = effective(damage, phase)
      expected = normal + crit_bonus_for_phase(st, phase, damage, false)
      pet_rock_count * pet_rock_reach(situation) * expected /
        data[:passives]['petRockLapDuration']
    end

    def pet_rock_single_dps(st)
      return 0.0 unless @passive == 'Pet Rock'
      damage = st[:damage] * data[:passives]['petRockDamageMultiplier']
      pet_rock_count * damage * (1 + single_crit_chance(st, false) * (st[:crit_mult] - 1)) /
        data[:passives]['petRockLapDuration']
    end

    def effective_projectiles(st, situation)
      projectile_hit_factor(st, situation) * (@passive == 'Magic Mirror' ? 2 : 1)
    end

    def damaging_projectiles(st, situation)
      projectile_hit_factor(st, situation) *
        (@passive == 'Magic Mirror' ? 1 + mirror_damage_multiplier : 1)
    end

    def projectile_hit_factor(st, situation)
      return st[:projectiles] unless @hero == 'Dibeblos'
      1 + (st[:projectiles] - 1) * dibeblos_side_hit_share(situation)
    end

    def dibeblos_side_hit_share(situation)
      hero = raw.fetch('heroes').find { |entry| entry['name'] == 'Dibeblos' }
      level_t = (@hero_level - 1) / 4.0
      fan = hero.fetch('projectileFanDegrees').to_f +
        (hero.fetch('projectileFanDegreesAtLevel5').to_f - hero.fetch('projectileFanDegrees').to_f) * level_t
      (situation == :boss ? 0.9 - 0.03 * fan : 0.9 - 0.015 * fan).clamp(0.0, 1.0)
    end

    def mirror_damage_multiplier
      passives = raw.fetch('passives')
      start = passives.fetch('magicMirrorDamageMultiplierAtLevel1').to_f
      finish = passives.fetch('magicMirrorDamageMultiplierAtLevel5').to_f
      start + (finish - start) * (@item_level - 1) / 4.0
    end

    def aim_hit_share(st, situation)
      wander = st[:aim_wander]
      return 1.0 if wander <= 0
      direct = [1.0, Math.sqrt((situation == :boss ? 15.0 : 5.0) / wander)].min
      situation == :boss ? direct : 0.6 + 0.4 * direct
    end

    def standing_still_attack_multiplier(st)
      share = data[:perks]['firepowerStandingStillModelFraction'].to_f
      1 + (st[:standing_still_max] - 1) * share
    end

    def firepower_strength
      hero = raw.fetch('heroes').find { |entry| entry['name'] == @hero } || {}
      hero['homeSchool'] == 'Firepower' ? 1 + hero.fetch('homeSchoolBonus', 0).to_f : 1.0
    end

    def firepower_available?
      hero = raw.fetch('heroes').find { |entry| entry['name'] == @hero } || {}
      hero['bannedSchool'] != 'Firepower'
    end

    def greed_strength
      hero = raw.fetch('heroes').find { |entry| entry['name'] == @hero } || {}
      hero['homeSchool'] == 'Greed' ? 1 + hero.fetch('homeSchoolBonus', 0).to_f : 1.0
    end

    def control_strength
      hero = raw.fetch('heroes').find { |entry| entry['name'] == @hero } || {}
      hero['homeSchool'] == 'Control' ? 1 + hero.fetch('homeSchoolBonus', 0).to_f : 1.0
    end

    def gem_pop_dps(st, phase, situation, direct_dps)
      return 0.0 if st[:gem_pop_damage] <= 0
      sup = supply(phase)
      gems_collected = sup[:xp] * [direct_dps / sup[:hp], 1.0].min
      reach = data[:perks]['gemPopMobsInRadius'][SITUATIONS.index(situation)].to_f
      double_multiplier = 1 + st[:double_gem_chance] *
        (data[:perks]['doubleGemPopMultiplier'] - 1)
      gems_collected * st[:gem_pop_damage] * double_multiplier * reach
    end

    def natural_crit_chance(st, include_weapon = true)
      crit = st[:crit] + (include_weapon ? st[:weapon_crit] : 0.0)
      return crit unless @hero == 'Developer'
      hero = raw.fetch('heroes').find { |entry| entry['name'] == 'Developer' } || {}
      share = hero.fetch('duckModelShotShare', 0).to_f
      crit + share * (1 - crit)
    end

    def crit_chance_for_mob(st, mob, damage, include_weapon = true)
      natural = natural_crit_chance(st, include_weapon)
      hits_to_kill = [(mob[:hp] / [damage, 0.0001].max).ceil, 1].max
      forced = [st[:first_hits] / hits_to_kill.to_f, 1.0].min
      natural + forced * (1 - natural)
    end

    def crowd_crit_chance(st, phase, damage, include_weapon = true)
      shares = mix(phase)
      total = shares.sum { |_, n| n }
      shares.sum { |mob, n| n / total * crit_chance_for_mob(st, mob, damage, include_weapon) }
    end

    def single_crit_chance(st, include_weapon = true)
      boss = data[:events].find { |event| event[:boss] }&.dig(:mob)
      boss ? crit_chance_for_mob(st, boss, st[:damage], include_weapon) :
        natural_crit_chance(st, include_weapon)
    end

    def crit_bonus_for_phase(st, phase, damage, include_weapon = true)
      shares = mix(phase)
      total = shares.sum { |_, n| n }
      shares.sum do |mob, n|
        normal = [damage, mob[:hp]].min
        critical = [damage * st[:crit_mult], mob[:hp]].min
        bonus = (critical - normal) * crit_chance_for_mob(st, mob, damage, include_weapon)
        if @hero == 'Developer'
          hero = raw.fetch('heroes').find { |entry| entry['name'] == 'Developer' } || {}
          share = hero.fetch('duckModelShotShare', 0).to_f
          level_t = (@hero_level - 1) / 4.0
          duck_bonus = hero.fetch('duckDamageBonus', 0).to_f +
            (hero.fetch('duckDamageBonusAtLevel5', 0).to_f - hero.fetch('duckDamageBonus', 0).to_f) * level_t
          boosted = [damage * st[:crit_mult] * (1 + duck_bonus), mob[:hp]].min
          bonus += share * (boosted - critical)
        end
        n / total * bonus
      end
    end

    def shot_crit_bonus(weapon, st, phase, situation)
      count = hits(weapon, st, situation)
      return count * crit_bonus_for_phase(st, phase,
        st[:damage] * weapon[:factors].first) if weapon[:kind] == 'grenade'
      count = [count, weapon[:factors].size].min unless weapon[:kind] == 'dog'
      full = count.floor
      result = (0...full).sum do |index|
        factor = weapon[:factors][[index, weapon[:factors].size - 1].min]
        crit_bonus_for_phase(st, phase, st[:damage] * factor)
      end
      if count > full
        factor = weapon[:factors][[full, weapon[:factors].size - 1].min]
        result += (count - full) * crit_bonus_for_phase(st, phase, st[:damage] * factor)
      end
      result
    end

    def start_stats(weapon)
      pl = data[:player]
      damage = pl[:damage]
      hero = raw.fetch('heroes').find { |entry| entry['name'] == @hero } || {}
      { damage: damage, base_damage: damage, attack_speed: 1.0 / weapon[:cd], base_as: 1.0 / weapon[:cd],
        projectiles: pl[:projectiles] + hero.fetch('extraProjectiles', 0).to_f,
        big_shot: 0.0, crit: pl[:crit], weapon_crit: weapon[:crit_bonus],
        crit_mult: pl[:crit_mult], first_hits: 0.0,
        max_hp: pl[:hp].to_f, range: weapon[:range], base_range: weapon[:range], aim_wander: 0.0,
        gem_pop_damage: 0.0, double_gem_chance: 0.0, area: 0.0,
        standing_still_max: 1.0 }
    end

    def big_shot_average(st)
      1 + st[:big_shot] / data[:perks]['bigShotInterval'].to_f
    end

    def apply(st, perk, amount)
      case perk
      when :dmg then st[:damage] += st[:base_damage] * data[:perks]['damage'] * amount
      when :firepower_range
        st[:damage] += st[:base_damage] * data[:perks]['firepowerRangeDamage'] * amount * firepower_strength
        st[:range] += weapon_range_bonus(st, amount)
        st[:aim_wander] += data[:perks]['firepowerRangeAimWander'] * amount / mean_rarity
      when :firepower_special
        st[:damage] += st[:base_damage] * data[:perks]['firepowerStandingStillDamage'] * amount * firepower_strength
        st[:standing_still_max] += data[:perks]['firepowerStandingStillAttackSpeed'] * amount * firepower_strength
        st[:aim_wander] += data[:perks]['firepowerStandingStillAimWander'] * amount
      when :big then st[:big_shot] += data[:perks]['bigShotDamageBonus'] * amount
      when :as then st[:attack_speed] += st[:base_as] * data[:perks]['attackSpeed'] * amount
      when :crit
        st[:crit] += data[:perks]['critChance'] * amount
        st[:crit_mult] += data[:perks]['critMultiplier'] * amount
      when :first then st[:first_hits] += data[:perks]['firstHitCrits'] * amount
      when :gem_pop
        st[:gem_pop_damage] += data[:perks]['gemPopDamagePerPick'] * amount * greed_strength
      when :double_gem
        st[:double_gem_chance] = [1.0, st[:double_gem_chance] +
          data[:perks]['doubleGemChancePerPick'] * amount * greed_strength].min
      when :area
        st[:area] += data[:perks]['area'] * amount * control_strength
      end
    end

    def offensive_perks(weapon)
      perks = OFFENSIVE_PERKS
      perks += [:area] if @hero == 'Druid' && %w[dog grenade].include?(weapon[:kind].to_s)
      perks
    end

    def weapon_range_bonus(st, amount)
      st[:base_range] * data[:perks]['range'] * amount * firepower_strength
    end

    def apply_special(st, picker)
      return unless firepower_available?
      share = picker == :focused ? 1.0 : 1.0 / 3.0
      apply(st, :firepower_special, share)
    end

    def level_up(st, weapon, picker, phase, quantity = 1.0)
      if picker == :random
        offensive_perks(weapon).each { |perk| apply(st, perk, mean_rarity / PERK_COUNT * quantity) }
        return
      end
      now = crowd_dps(weapon, st, phase, :typical)
      available = offensive_perks(weapon)
      gains = available.map do |perk|
        trial = st.dup
        apply(trial, perk, mean_rarity)
        [perk, crowd_dps(weapon, trial, phase, :typical) - now]
      end
      ranked = gains.sort_by { |perk, gain| [-gain.round(10), available.index(perk)] }
                    .map(&:first) + Array.new(PERK_COUNT - available.size)
      offers = PERK_COUNT * (PERK_COUNT - 1) * (PERK_COUNT - 2) / 6.0
      ranked.each_with_index do |perk, index|
        rest = PERK_COUNT - 1 - index
        chance = rest * (rest - 1) / 2.0 / offers
        apply(st, perk, chance * mean_rarity * quantity) if perk
      end
    end

    def shrine_times
      s = data[:shrines]
      Array.new(s['spawnCount'].to_i) { |i| (s['firstSpawnTime'] + i * s['spawnInterval']).round }
           .select { |t| t < RUN_SECONDS }
    end

    def frenzy_at(t)
      s = data[:shrines]
      active = shrine_times.any? { |at| t >= at && t < at + s['frenzyDuration'] }
      active ? 1 + (s['frenzyAttackSpeedMultiplier'] - 1) / 5.0 : 1.0
    end

    def shrine_bomb_xp(phase)
      average = mix(phase)
      count = average.sum { |_, n| n }
      phase[:population] * average.sum { |mob, n| n * xp_per_kill(mob) } / count / 5.0
    end

    def run(weapon, picker)
      weapon = weapon.merge(kind: weapon[:kind].to_s)
      st = start_stats(weapon)
      level = 1.0
      xp = 0.0
      need = data[:xp][:first_level].to_f
      xp_multiplier = @passive == 'Greedy Wig' ? data[:passives]['greedyWigXp'] : 1.0
      elapsed_since_level = 0
      points = []
      times = shrine_times
      (0...RUN_SECONDS).each do |t|
        phase = phase_at(t)
        sup = supply(phase)
        frenzy = frenzy_at(t)
        dps = crowd_dps(weapon, st, phase, :typical, frenzy)
        kill_share = [dps / sup[:hp], 1.0].min
        xp += sup[:xp] * kill_share * xp_multiplier * (1 + st[:double_gem_chance])
        mix_now = mix(phase)
        ready_seconds = [t + 1 - data[:chests]['readyAfter'], 0].max.floor
        chest_ready = 1 - Math.exp(-data[:chests]['readyGrowth'] * ready_seconds * (ready_seconds + 1) / 2.0)
        if times.include?(t)
          quantity = data[:shrines]['freeLevels'] / 5.0
          level += quantity
          level_up(st, weapon, picker, phase, quantity)
          xp += shrine_bomb_xp(phase) * xp_multiplier * (1 + st[:double_gem_chance])
        end
        leveled = false
        while xp >= need
          xp -= need
          need += data[:xp][:step]
          level += 1
          if level.to_i % data[:perks]['specialLevelInterval'] == 0
            apply_special(st, picker)
          else
            level_up(st, weapon, picker, phase)
          end
          leveled = true
        end
        gap = leveled ? elapsed_since_level + 1 : nil
        elapsed_since_level = leveled ? 0 : elapsed_since_level + 1
        average_hp = mix_now.sum { |mob, n| mob[:hp] * n } / mix_now.sum { |_, n| n }
        bomb = times.include?(t) ? phase[:population] * average_hp / 5.0 : 0
        points << { second: t + 1, level: level, level_gap: gap, supply: sup[:hp],
                    crowd: SITUATIONS.to_h { |sit| [sit, crowd_dps(weapon, st, phase, sit, frenzy)] },
                    single: single_dps(weapon, st, frenzy),
                    crit_healing: (1..3).map { |ranks| crit_healing_hps(weapon, st, phase, :typical, ranks, frenzy) },
                    bomb: bomb, chests: chest_ready }
      end
      points
    end

    def all_runs
      data[:weapons].to_h { |name, weapon| [name, %i[random focused].to_h { |picker| [picker, run(weapon, picker)] }] }
    end

    def contact_seconds(weapon)
      fastest = data[:phases].flat_map { |ph| ph[:enemies].map { |e| e[:mob] } }.max_by { |mob| mob[:speed] }
      [fastest[:name], weapon[:range] / fastest[:speed]]
    end
  end
end

def game_weapon(name) = GameData.load[:weapons].fetch(name)

if $PROGRAM_NAME == __FILE__
  options = { passive: 'None', hero: 'Dibeblos', json: false, weapons: nil, hero_level: 1, weapon_level: 1, item_level: 1 }
  OptionParser.new do |o|
    o.banner = 'usage: ruby calc.rb [--json] [--passive NAME]'
    o.on('--json') { options[:json] = true }
    o.on('--passive NAME') { |value| options[:passive] = value }
    o.on('--hero NAME') { |value| options[:hero] = value }
    o.on('--weapons FILE') { |value| options[:weapons] = value }
    o.on('--hero-level LEVEL', Integer) { |value| options[:hero_level] = value }
    o.on('--weapon-level LEVEL', Integer) { |value| options[:weapon_level] = value }
    o.on('--item-level LEVEL', Integer) { |value| options[:item_level] = value }
  end.parse!
  model = Calc::Model.new(GameData.raw, passive: options[:passive],
                          hero: options[:hero],
                          hero_level: options[:hero_level], weapon_level: options[:weapon_level],
                          item_level: options[:item_level])
  selected = if options[:weapons]
               eval(File.read(options[:weapons]), binding, options[:weapons])
             else
               model.data[:weapons]
             end
  if options[:json]
    puts JSON.generate(selected.to_h { |name, weapon| [name, %i[random focused].to_h { |picker| [picker, model.run(weapon, picker)] }] })
    exit
  end
  boss = model.data[:events].find { |event| event[:boss] }[:mob][:hp]
  puts 'Upper bound: every gem and shrine is collected; kills are limited by the weapon.'
  hero_values = GameData.raw.fetch('heroes').find { |hero| hero['name'] == options[:hero] } || {}
  if options[:hero] == 'Developer'
    level_t = (options[:hero_level] - 1) / 4.0
    duck_bonus = hero_values.fetch('duckDamageBonus', 0).to_f +
      (hero_values.fetch('duckDamageBonusAtLevel5', 0).to_f - hero_values.fetch('duckDamageBonus', 0).to_f) * level_t
    puts "Hero model: level #{options[:hero_level]} Developer's duck forces crits on #{(hero_values.fetch('duckModelShotShare', 0).to_f * 100).round}% of crowd hits and makes them take +#{(duck_bonus * 100).round}% damage; never on the boss."
  elsif options[:hero] == 'Dibeblos'
    crowd = model.dibeblos_side_hit_share(:crowd) * 100
    boss_hit = model.dibeblos_side_hit_share(:boss) * 100
    puts "Hero model: level #{options[:hero_level]} Dibeblos's two side shots each hit #{crowd.round}% in crowds and #{boss_hit.round}% on the boss."
  else
    puts "Hero model: level #{options[:hero_level]} #{options[:hero]} has one projectile."
  end
  puts "Weapon level: #{options[:weapon_level]}"
  puts "Passive: #{options[:passive]}"
  puts "Item level: #{options[:item_level]}" if options[:passive] != 'None'
  puts 'crowd damage/s = worst / typical / best reach; supply = mob HP spawned per second'
  puts
  selected.each do |name, weapon|
    mob, seconds = model.contact_seconds(weapon)
    puts "## #{name}   (a #{mob} crosses its range in #{seconds.round(1)} s)"
    %i[random focused].each do |picker|
      rows = model.run(weapon, picker)
      puts "  #{picker} perks"
      puts '    min  lvl  crowd dmg/s (w/t/b)    vs supply (t)  single dmg/s'
      [1, 3, 5, 8, 10].each do |minute|
        row = rows[minute * 60 - 1]
        c = row[:crowd]
        puts format('    %3d  %3.1f  %5.2f / %5.2f / %5.2f   %4.2fx          %5.2f',
                    minute, row[:level], c[:worst], c[:typical], c[:best], c[:typical] / row[:supply], row[:single])
      end
      last = rows.last
      puts format('    boss (%d HP) at 10:00: %.0f s; chest ready chance: %.0f%%', boss, boss / last[:single], last[:chests] * 100)
      puts '    crit healing HP/s (typical reach, 3 max HP)'
      puts '    min   rank 1 / rank 2 / rank 3'
      [1, 5, 10].each do |minute|
        healing = rows[minute * 60 - 1][:crit_healing]
        puts format('    %3d    %5.3f /  %5.3f /  %5.3f', minute, *healing)
      end
    end
    puts
  end
end
