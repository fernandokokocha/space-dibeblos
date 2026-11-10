require 'json'
require 'optparse'
require_relative 'game_data'

module Calc
  RUN_SECONDS = 600
  SCHOOLS = %w[Firepower Precision Bulk Swift Greed Control].freeze
  NORMAL_PERKS = {
    'Firepower' => %i[dmg knockback big],
    'Precision' => %i[crit_chance crit_mult crit_pop],
    'Bulk' => %i[max_hp hp_regen slow],
    'Swift' => %i[as movement dodge],
    'Greed' => %i[reroll gem_pop double_gem],
    'Control' => %i[freeze armor area]
  }.freeze
  SPECIAL_PERKS = {
    'Firepower' => :firepower_special, 'Precision' => :crit_heal,
    'Bulk' => :bulk_burn, 'Swift' => :dodge_zap,
    'Greed' => :gem_heal, 'Control' => :shockwave
  }.freeze
  SHRINE_SCHOOLS = %w[Firepower Precision Control Greed Bulk Swift].freeze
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

    def hero_data = raw.fetch('heroes').find { |entry| entry['name'] == @hero } || {}
    def home_school = hero_data['homeSchool']
    def banned_school = hero_data['bannedSchool']
    def school_strength(school) = school == home_school ? 1 + hero_data.fetch('homeSchoolBonus', 0).to_f : 1.0

    def school_builds
      allowed = SCHOOLS - [home_school, banned_school]
      allowed.combination(2).map { |pair| [home_school, *pair] }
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

    def crowd_dps(weapon, st, phase, situation, frenzy = 1.0, shrine_damage = 1.0)
      projectiles = damaging_projectiles(st, situation)
      base = projectiles * shot_damage(weapon, st[:damage], phase, situation, st)
      crit_bonus = projectiles * shot_crit_bonus(weapon, st, phase, situation)
      rate = st[:attack_speed] * frenzy * standing_still_attack_multiplier(st)
      weapon_dps = (base + crit_bonus) * aim_hit_share(st, :crowd) * big_shot_average(st) *
        st[:attack_speed] * frenzy * standing_still_attack_multiplier(st)
      weapon_dps *= freeze_damage_multiplier(st, rate * projectiles * hits(weapon, st, situation))
      weapon_dps += druid_sheep_dps(weapon_dps, st, phase)
      weapon_dps += crit_pop_dps(weapon_dps, st, phase, situation)
      direct_dps = weapon_dps + pet_rock_crowd_dps(st, phase, situation)
      (direct_dps + gem_pop_dps(st, phase, situation, direct_dps) +
        shockwave_dps(st, phase, situation) + bulk_burn_dps(st, phase, situation) + dodge_zap_dps(st, phase)) * shrine_damage
    end

    def single_dps(weapon, st, frenzy = 1.0, shrine_damage = 1.0)
      crit = single_crit_chance(st) * (st[:crit_mult] - 1)
      projectiles = damaging_projectiles(st, :boss)
      direct_factor = weapon[:kind] == 'dog' ? weapon[:factors].sum : weapon[:factors].first
      rate = st[:attack_speed] * frenzy * standing_still_attack_multiplier(st)
      weapon_dps = projectiles * st[:damage] * direct_factor * (1 + crit) * big_shot_average(st) *
        st[:attack_speed] * frenzy * standing_still_attack_multiplier(st) * aim_hit_share(st, :boss)
      weapon_dps *= freeze_damage_multiplier(st, rate * projectiles)
      (weapon_dps + pet_rock_single_dps(st)) * shrine_damage
    end

    def freeze_damage_multiplier(st, hit_rate)
      uptime = 1 - Math.exp(-hit_rate * st[:freeze] * data[:perks]['freezeDuration'])
      1 + uptime * (data[:perks]['frozenDamageMultiplier'] - 1)
    end

    def druid_sheep_dps(dps, st, phase)
      return 0.0 unless @hero == 'Druid'
      interval = hero_lerp('polymorphInterval', 'polymorphIntervalAtLevel5')
      duration = [hero_data.fetch('polymorphDuration').to_f * (1 + st[:area]),
                  hero_data.fetch('polymorphMaxDuration').to_f].min
      dps * [duration / interval, 1.0].min / [phase[:population], 1].max
    end

    def crit_pop_dps(dps, st, phase, situation)
      return 0.0 if st[:crit_pop] <= 0
      average_hp = mix(phase).sum { |mob, n| mob[:hp] * n } / mix(phase).sum { |_, n| n }
      kills = [dps / average_hp, supply(phase)[:mobs]].min
      reach = area_reach(data[:perks]['critPopRadius'], st, situation)
      kills * natural_crit_chance(st) * st[:damage] * st[:crit_mult] * st[:crit_pop] * reach
    end

    def area_reach(radius, st, situation)
      base = data[:perks]['gemPopMobsInRadius'][SITUATIONS.index(situation)].to_f
      base * (radius.to_f * (1 + st[:area]) / data[:perks]['gemPopRadius'].to_f)**2
    end

    def shockwave_dps(st, phase, situation)
      return 0.0 if st[:shockwave] <= 0
      caught = [area_reach(data[:perks]['shockwaveRadius'], st, situation),
                data[:perks]['shockwaveDamageMobCap'].to_f, phase[:population].to_f].min
      per_mob = data[:perks]['shockwaveDamagePerMob'] * caught * st[:shockwave_strength]
      st[:shockwave] * caught * per_mob / data[:perks]['shockwaveInterval']
    end

    def bulk_burn_dps(st, phase, situation)
      return 0.0 if st[:bulk_burn] <= 0
      reach = [area_reach(data[:perks]['bulkBurnRadius'], st, situation), phase[:population].to_f].min
      st[:bulk_burn] * incoming_hit_rate(st, phase) * st[:max_hp] * data[:perks]['bulkBurnMaxHpMultiplier'] *
        st[:bulk_burn_strength] * reach
    end

    def dodge_zap_dps(st, phase)
      return 0.0 if st[:dodge_zap_ranks] <= 0
      multiplier = data[:perks]['closeCallMovementSpeedBaseMultiplier'] +
        (st[:dodge_zap_ranks] - 1) * data[:perks]['closeCallMovementSpeedMultiplierPerPick']
      attempts = incoming_hit_rate(st, phase) / [1 - st[:dodge], 0.0001].max
      attempts * st[:dodge] * st[:movement_speed] * multiplier * st[:dodge_zap_strength]
    end

    def incoming_hit_rate(st, phase)
      shares = mix(phase)
      average_damage = shares.sum { |mob, count| mob[:damage] * count } / shares.sum { |_, count| count }
      st[:max_hp] / [average_damage * RUN_SECONDS, 0.0001].max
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
      count = st[:projectiles].round
      return count if count <= 1
      player = raw.fetch('player')
      fixed = player.fetch('projectileFanDegrees').to_f
      maximum = player.fetch('projectileMaxFanDegrees').to_f
      spacing = [fixed, maximum / (count - 1)].min
      main = (count - 1) / 2
      (0...count).sum do |index|
        angle = spacing * (index - main).abs
        angle.zero? ? 1.0 : projectile_hit_share(angle, situation)
      end
    end

    def projectile_hit_share(angle, situation)
      (situation == :boss ? 0.9 - 0.03 * angle : 0.9 - 0.015 * angle).clamp(0.0, 1.0)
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
      hero = raw.fetch('heroes').find { |entry| entry['name'] == @hero } || {}
      share = hero.fetch('standingStillModelFraction', 0).to_f
      1 + (st[:standing_still_max] - 1) * share
    end

    def firepower_strength
      school_strength('Firepower')
    end

    def firepower_available?
      hero = raw.fetch('heroes').find { |entry| entry['name'] == @hero } || {}
      hero['bannedSchool'] != 'Firepower'
    end

    def greed_strength
      school_strength('Greed')
    end

    def control_strength
      school_strength('Control')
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
      hero = hero_data
      home_stat = raw.fetch('heroLevelStats').fetch(@hero).to_f * (@hero_level - 1)
      damage *= 1 + home_stat if @hero == 'Dibeblos'
      area = @hero == 'Druid' ? home_stat : 0.0
      max_hp = pl[:hp].to_f + (@hero == 'Welder' ? home_stat : 0.0)
      dodge = @hero == 'Virus' ? home_stat : 0.0
      crit = pl[:crit] + (@hero == 'Developer' ? home_stat : 0.0)
      double_gem = @hero == 'Politician' ? home_stat : 0.0
      { damage: damage, base_damage: pl[:damage], attack_speed: 1.0 / weapon[:cd], base_as: 1.0 / weapon[:cd],
        projectiles: pl[:projectiles] + raw.fetch('levels').fetch('weaponProjectileLevels')
          .count { |level| @weapon_level >= level },
        big_shot: 0.0, crit: crit, weapon_crit: weapon[:crit_bonus], crit_pop: 0.0,
        crit_mult: pl[:crit_mult], first_hits: 0.0,
        max_hp: max_hp, range: weapon[:range], base_range: weapon[:range], aim_wander: 0.0,
        movement_speed: pl[:ms], dodge: dodge, freeze: 0.0,
        knockback: 0.0, slow: 0.0,
        gem_pop_damage: 0.0, double_gem_chance: double_gem, area: area,
        shockwave: 0.0, shockwave_strength: 1.0, bulk_burn: 0.0, bulk_burn_strength: 1.0,
        dodge_zap_ranks: 0.0, dodge_zap_strength: 1.0,
        standing_still_max: hero_standing_still_max(hero) }
    end

    def hero_lerp(start_key, finish_key)
      start = hero_data.fetch(start_key).to_f
      finish = hero_data.fetch(finish_key, start).to_f
      start + (finish - start) * (@hero_level - 1) / 4.0
    end

    def hero_standing_still_max(hero)
      return 1.0 unless @hero == 'Dibeblos'
      start = hero.fetch('standingStillMaxAttackSpeedMultiplier', 1).to_f
      finish = hero.fetch('standingStillMaxAttackSpeedMultiplierAtLevel5', start).to_f
      start + (finish - start) * (@hero_level - 1) / 4.0
    end

    def big_shot_average(st)
      1 + st[:big_shot] / data[:perks]['bigShotInterval'].to_f
    end

    def apply(st, perk, amount)
      school = NORMAL_PERKS.find { |_, perks| perks.include?(perk) }&.first ||
        SPECIAL_PERKS.find { |_, special| special == perk }&.first
      strength = school_strength(school)
      amount *= strength
      case perk
      when :dmg then st[:damage] += st[:base_damage] * data[:perks]['damage'] * amount
      when :firepower_special
        st[:damage] += st[:base_damage] * data[:perks]['firepowerRangeDamage'] * amount
        st[:range] = [data[:perks]['maxRange'].to_f, st[:range] + weapon_range_bonus(st, amount)].min
        st[:aim_wander] += data[:perks]['firepowerRangeAimWander'] * amount
      when :big then st[:big_shot] += data[:perks]['bigShotDamageBonus'] * amount
      when :as then st[:attack_speed] += st[:base_as] * data[:perks]['attackSpeed'] * amount
      when :crit_chance
        limit = [data[:perks]['maxCritChance'] - st[:weapon_crit], 0].max
        st[:crit] = [limit, st[:crit] + data[:perks]['critChance'] * amount].min
      when :crit_mult then st[:crit_mult] += data[:perks]['critMultiplier'] * amount
      when :crit_pop then st[:crit_pop] += data[:perks]['critPopDamageFraction'] * amount
      when :gem_pop
        st[:gem_pop_damage] += data[:perks]['gemPopDamagePerPick'] * amount
      when :double_gem
        st[:double_gem_chance] = [data[:perks]['maxDoubleGemChance'].to_f,
          st[:double_gem_chance] + data[:perks]['doubleGemChancePerPick'] * amount].min
      when :area then st[:area] += data[:perks]['area'] * amount
      when :max_hp then st[:max_hp] += data[:perks]['maxHp'] * amount
      when :movement
        st[:movement_speed] = [[st[:movement_speed] + data[:player][:ms] * data[:perks]['movementSpeed'] * amount,
          data[:player][:ms] * (1 + data[:perks]['maxMovementSpeedBonus'])].min, data[:player][:ms]].max
      when :dodge
        st[:dodge] = [data[:perks]['maxDodge'].to_f, st[:dodge] + data[:perks]['dodge'] * amount].min
      when :freeze
        st[:freeze] = [data[:perks]['maxFreezeChance'].to_f, st[:freeze] + data[:perks]['freezeChance'] * amount].min
      when :knockback
        st[:knockback] = [data[:perks]['maxKnockback'].to_f, st[:knockback] + data[:perks]['knockback'] * amount].min
      when :slow
        st[:slow] = [data[:perks]['maxSlowAura'].to_f, st[:slow] + data[:perks]['slowAuraPerPick'] * amount].min
      when :shockwave
        st[:shockwave] = [1.0, st[:shockwave] + amount / strength].min
        st[:shockwave_strength] = strength
      when :bulk_burn
        st[:bulk_burn] = [1.0, st[:bulk_burn] + amount / strength].min
        st[:bulk_burn_strength] = strength
      when :dodge_zap
        st[:dodge_zap_ranks] += amount / strength
        st[:dodge_zap_strength] = strength
      end
    end

    def weapon_range_bonus(st, amount)
      st[:base_range] * data[:perks]['range'] * amount
    end

    def special_available?(st, perk)
      return st[:bulk_burn] < 1 if perk == :bulk_burn
      return st[:shockwave] < 1 if perk == :shockwave
      true
    end

    def apply_special(st, weapon, picker, phase, build)
      schools = build || (SCHOOLS - [banned_school])
      perks = schools.map { |school| SPECIAL_PERKS.fetch(school) }.select { |perk| special_available?(st, perk) }
      return if perks.empty?
      if picker == :random
        perks.each { |perk| apply(st, perk, 1.0 / perks.length) }
      else
        now = crowd_dps(weapon, st, phase, :typical)
        perk = perks.max_by do |candidate|
          trial = st.dup
          apply(trial, candidate, 1.0)
          crowd_dps(weapon, trial, phase, :typical) - now
        end
        apply(st, perk, 1.0)
      end
    end

    def normal_available?(st, perk)
      return st[:crit] + st[:weapon_crit] < data[:perks]['maxCritChance'] if perk == :crit_chance
      return st[:movement_speed] < data[:player][:ms] * (1 + data[:perks]['maxMovementSpeedBonus']) if perk == :movement
      return st[:dodge] < data[:perks]['maxDodge'] if perk == :dodge
      return st[:freeze] < data[:perks]['maxFreezeChance'] if perk == :freeze
      return st[:double_gem_chance] < data[:perks]['maxDoubleGemChance'] if perk == :double_gem
      return st[:knockback] < data[:perks]['maxKnockback'] if perk == :knockback
      return st[:slow] < data[:perks]['maxSlowAura'] if perk == :slow
      true
    end

    def weighted_perks(school, st)
      perks = NORMAL_PERKS.fetch(school).select { |perk| normal_available?(st, perk) }
      weights = perks.map do |perk|
        index = { as: 0, dmg: 1, knockback: 2, big: 1, crit_chance: 3, crit_mult: 4,
                  armor: 5, hp_regen: 6, max_hp: 7, dodge: 8, movement: 9,
                  reroll: 10, gem_pop: 11, double_gem: 12, freeze: 2, area: 2, slow: 2,
                  crit_pop: 3 }.fetch(perk)
        data[:perks]['weights'][index].to_f
      end
      total = weights.sum
      perks.zip(weights.map { |weight| weight / total })
    end

    def random_level_up(st, quantity)
      schools = SCHOOLS - [banned_school]
      choices = schools.flat_map { |school| weighted_perks(school, st) }
      total = choices.sum(&:last)
      choices.each { |perk, probability| apply(st, perk, mean_rarity * probability / total * quantity) }
    end

    def focused_level_up(st, weapon, phase, build, quantity)
      now = crowd_dps(weapon, st, phase, :typical)
      outcomes = Hash.new(0.0)
      weighted = build.map { |school| weighted_perks(school, st) }
      weighted[0].product(*weighted.drop(1)).each do |cards|
        probability = cards.reduce(1.0) { |memo, (_, chance)| memo * chance }
        offered = cards.map(&:first)
        winner = offered.max_by do |perk|
          trial = st.dup
          apply(trial, perk, mean_rarity)
          crowd_dps(weapon, trial, phase, :typical) - now
        end
        outcomes[winner] += probability
      end
      outcomes.each { |perk, probability| apply(st, perk, probability * mean_rarity * quantity) }
    end

    def level_up(st, weapon, picker, phase, quantity = 1.0, build = nil)
      picker == :random ? random_level_up(st, quantity) :
        focused_level_up(st, weapon, phase, build, quantity)
    end

    def shrine_times
      s = data[:shrines]
      s.fetch('spawnTimes').map(&:round).select { |t| t < RUN_SECONDS }
    end

    def shrine_weight(school)
      weights = data[:shrines].fetch('typeWeights').map(&:to_f)
      weights[SHRINE_SCHOOLS.index(school)] / weights.sum
    end

    def frenzy_at(t)
      s = data[:shrines]
      active = shrine_times.any? { |at| t >= at && t < at + s['frenzyDuration'] }
      active ? 1 + (s['frenzyAttackSpeedMultiplier'] - 1) * shrine_weight('Firepower') : 1.0
    end


    def shrine_damage_at(t)
      s = data[:shrines]
      active = shrine_times.any? { |at| t >= at && t < at + s['freezeDuration'] }
      active ? 1 + (data[:perks]['frozenDamageMultiplier'] - 1) * shrine_weight('Control') : 1.0
    end

    def shrine_bomb_xp(phase)
      average = mix(phase)
      count = average.sum { |_, n| n }
      phase[:population] * average.sum { |mob, n| n * xp_per_kill(mob) } / count * shrine_weight('Precision')
    end


    def apply_shrine_perk(st, weapon, picker, phase)
      SHRINE_SCHOOLS.each do |school|
        weighted = weighted_perks(school, st)
        if picker == :random
          weighted.each { |perk, chance| apply(st, perk, shrine_weight(school) * chance) }
        else
          now = crowd_dps(weapon, st, phase, :typical)
          perk = weighted.map(&:first).max_by do |candidate|
            trial = st.dup
            apply(trial, candidate, 1.0)
            crowd_dps(weapon, trial, phase, :typical) - now
          end
          apply(st, perk, shrine_weight(school))
        end
      end
    end

    def run(weapon, picker, build = nil)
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
        shrine_damage = shrine_damage_at(t)
        dps = crowd_dps(weapon, st, phase, :typical, frenzy, shrine_damage)
        kill_share = [dps / sup[:hp], 1.0].min
        xp += sup[:xp] * kill_share * xp_multiplier * (1 + st[:double_gem_chance])
        mix_now = mix(phase)
        ready_seconds = [t + 1 - data[:chests]['readyAfter'], 0].max.floor
        chest_ready = 1 - Math.exp(-data[:chests]['readyGrowth'] * ready_seconds * (ready_seconds + 1) / 2.0)
        if times.include?(t)
          apply_shrine_perk(st, weapon, picker, phase)
          xp += shrine_bomb_xp(phase) * xp_multiplier * (1 + st[:double_gem_chance])
        end
        leveled = false
        while xp >= need
          xp -= need
          need += data[:xp][:step]
          level += 1
          if level.to_i % data[:perks]['specialLevelInterval'] == 0
            apply_special(st, weapon, picker, phase, build)
          else
            level_up(st, weapon, picker, phase, 1.0, build)
          end
          leveled = true
        end
        gap = leveled ? elapsed_since_level + 1 : nil
        elapsed_since_level = leveled ? 0 : elapsed_since_level + 1
        average_hp = mix_now.sum { |mob, n| mob[:hp] * n } / mix_now.sum { |_, n| n }
        bomb = times.include?(t) ? phase[:population] * average_hp * shrine_weight('Precision') : 0
        points << { second: t + 1, level: level, level_gap: gap, supply: sup[:hp], schools: build,
                    crowd: SITUATIONS.to_h { |sit| [sit, crowd_dps(weapon, st, phase, sit, frenzy, shrine_damage)] },
                    single: single_dps(weapon, st, frenzy, shrine_damage),
                    crit_healing: (1..3).map { |ranks| crit_healing_hps(weapon, st, phase, :typical, ranks, frenzy) },
                    bomb: bomb, chests: chest_ready }
      end
      points
    end

    def all_runs
      data[:weapons].to_h do |name, weapon|
        focused = school_builds.to_h { |build| ["focused #{build.join('+')}", run(weapon, :focused, build)] }
        [name, { random: run(weapon, :random) }.merge(focused)]
      end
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
    puts JSON.generate(selected.to_h do |name, weapon|
      focused = model.school_builds.to_h { |build| ["focused #{build.join('+')}", model.run(weapon, :focused, build)] }
      [name, { random: model.run(weapon, :random) }.merge(focused)]
    end)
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
    maximum = model.send(:hero_standing_still_max, hero_values)
    puts "Hero model: level #{options[:hero_level]} Dibeblos reaches #{maximum.round(2)}× fire rate while standing still."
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
    runs = { 'random' => model.run(weapon, :random) }
    model.school_builds.each do |build|
      runs["focused · #{build.join(' + ')}"] = model.run(weapon, :focused, build)
    end
    runs.each do |label, rows|
      puts "  #{label} perks"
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
