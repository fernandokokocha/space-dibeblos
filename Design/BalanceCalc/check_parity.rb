require 'json'
require 'open3'
require_relative 'calc'

ROOT = File.expand_path('../..', __dir__)
CALIBRATION = File.join(ROOT, 'Assets/Project/Resources/calibration.json')
raw = JSON.parse(File.read(CALIBRATION))

embedded_text = File.read(File.join(__dir__, 'calibration-data.js'))
embedded = JSON.parse(embedded_text.sub(/\Awindow\.EMBEDDED_CALIBRATION = /, '').sub(/;\s*\z/, ''))
abort 'FAIL: calibration-data.js is stale; copy the game calibration into it.' unless embedded == raw

ruby_result = Calc::Model.new(raw).all_runs
node_script = <<~'JS'
  const fs=require('fs'), api=require('./model.js');
  const raw=JSON.parse(fs.readFileSync(process.argv[1],'utf8'));
  process.stdout.write(JSON.stringify(new api.Model(raw).allRuns()));
JS
stdout, stderr, status = Open3.capture3('node', '-e', node_script, CALIBRATION, chdir: __dir__)
abort "FAIL: JavaScript model did not run\n#{stderr}" unless status.success?
js_result = JSON.parse(stdout)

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
puts "PASS: embedded calibration is current; browser matches calc.rb across #{comparisons} values (max error #{max_error})."
