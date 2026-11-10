require 'json'
require 'open3'
require_relative 'calc'

ROOT = File.expand_path('../..', __dir__)
CALIBRATION = File.join(ROOT, 'Assets/Project/Resources/calibration.json')
raw = JSON.parse(File.read(CALIBRATION))

embedded_text = File.read(File.join(__dir__, 'calibration-data.js'))
embedded = JSON.parse(embedded_text.sub(/\Awindow\.EMBEDDED_CALIBRATION = /, '').sub(/;\s*\z/, ''))
abort 'FAIL: calibration-data.js is stale; copy the game calibration into it.' unless embedded == raw

hero_models = raw.fetch('heroes').to_h do |hero|
  model = Calc::Model.new(raw, hero: hero.fetch('name'))
  builds = model.school_builds
  abort "FAIL: #{hero['name']} has #{builds.length} school builds instead of 6." unless builds.length == 6
  abort "FAIL: #{hero['name']} has a build containing banned #{hero['bannedSchool']}." if
    builds.any? { |build| build.include?(hero.fetch('bannedSchool')) }
  abort "FAIL: #{hero['name']} has a build without home #{hero['homeSchool']}." if
    builds.any? { |build| !build.include?(hero.fetch('homeSchool')) }
  [hero.fetch('name'), model]
end

welder = hero_models.fetch('Welder')
virus = hero_models.fetch('Virus')
weapon = welder.data[:weapons].fetch('Beam')
welder_results = welder.school_builds.map { |build| welder.run(weapon, :focused, build).last[:crowd][:typical] }
virus_results = virus.school_builds.map { |build| virus.run(weapon, :focused, build).last[:crowd][:typical] }
abort 'FAIL: Welder and Virus still produce identical focused school runs.' if welder_results == virus_results

ruby_result = Calc::Model.new(raw).all_runs
ruby_probes = raw.fetch('heroes').to_h do |hero|
  levels = [1, 5].to_h do |level|
    model = Calc::Model.new(raw, hero: hero.fetch('name'), hero_level: level, weapon_level: level)
    weapon = model.data[:weapons].fetch('Beam')
    values = model.school_builds.map do |build|
      point = model.run(weapon, :focused, build).last
      [build.join('+'), [point[:level], point[:crowd][:typical], point[:single]]]
    end.to_h
    [level.to_s, values]
  end
  [hero.fetch('name'), levels]
end
node_script = <<~'JS'
  const fs=require('fs'), api=require('./model.js');
  const raw=JSON.parse(fs.readFileSync(process.argv[1],'utf8'));
  const probes={};
  raw.heroes.forEach(hero=>{probes[hero.name]={};[1,5].forEach(level=>{
    const model=new api.Model(raw,"None",1,hero.name,level,level),weapon=model.weapons.find(value=>value.name==="Beam");
    probes[hero.name][level]=Object.fromEntries(model.schoolBuilds().map(build=>{const point=model.run(weapon,"focused",build).at(-1);return [build.join("+"),[point.level,point.crowd.typical,point.single]];}));
  });});
  process.stdout.write(JSON.stringify({runs:new api.Model(raw).allRuns(),probes}));
JS
stdout, stderr, status = Open3.capture3('node', '-e', node_script, CALIBRATION, chdir: __dir__)
abort "FAIL: JavaScript model did not run\n#{stderr}" unless status.success?
js_output = JSON.parse(stdout)
js_result = js_output.fetch('runs')

ruby_probes.each do |hero, levels|
  levels.each do |level, builds|
    builds.each do |build, values|
      values.zip(js_output.fetch('probes').fetch(hero).fetch(level).fetch(build)).each do |ruby_value, js_value|
        abort "FAIL: browser and Ruby differ for #{hero} level #{level} #{build}." if
          (ruby_value.to_f - js_value.to_f).abs > 1e-8
      end
    end
  end
end

max_error = 0.0
comparisons = 0
ruby_result.each do |weapon, pickers|
  pickers.each do |picker, points|
    js_points = js_result.fetch(weapon).fetch(picker.to_s)
    points.each_with_index do |point, index|
      %i[level supply single bomb chests].each do |key|
        error = (point.fetch(key).to_f - js_points[index].fetch(key.to_s).to_f).abs
        max_error = [max_error, error].max
        comparisons += 1
      end
      point[:crit_healing].each_with_index do |value, rank|
        error = (value.to_f - js_points[index]['crit_healing'][rank].to_f).abs
        max_error = [max_error, error].max
        comparisons += 1
      end
      Calc::SITUATIONS.each do |situation|
        error = (point[:crowd].fetch(situation).to_f - js_points[index]['crowd'].fetch(situation.to_s).to_f).abs
        max_error = [max_error, error].max
        comparisons += 1
      end
    end
  end
end

abort "FAIL: browser and Ruby differ by #{max_error}" if max_error > 1e-8
puts "PASS: six ban-safe school builds per hero; Welder and Virus differ; embedded calibration is current; browser matches calc.rb across #{comparisons} timeline values plus every hero's level 1/5 build probes (max error #{max_error})."
