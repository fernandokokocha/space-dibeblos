#!/usr/bin/env ruby
# frozen_string_literal: true

# Keeps one approved Politician down-right upper body fixed and draws only four separately rigged
# leg pairs. All shoes follow the same down-right/up-left axis; planted feet share one baseline.
#
#   ruby rig_politician_down_right_legs.rb BASE_STRIP.png OUTPUT_STRIP.png

require 'base64'
require 'fileutils'
require 'tmpdir'

source, output = ARGV
abort "usage: #{$PROGRAM_NAME} BASE_STRIP.png OUTPUT_STRIP.png" unless output

source = File.expand_path(source)
output = File.expand_path(output)
encoded = Base64.strict_encode64(File.binread(source))

def shoe(x, y, angle, scale = 1.0, flip = false)
  mirror = flip ? -1 : 1
  <<~SVG
    <g transform="translate(#{x} #{y}) rotate(#{angle}) scale(#{scale * mirror} #{scale})">
      <path d="M-8-5 Q-6-9 1-9 Q7-8 11-3 L12 2 Q11 6 6 7 L-8 7 Q-12 5-11 0Z" fill="#17131a"/>
      <path d="M-7-4 Q-4-7 1-7 Q7-6 9-2 L10 1 Q2 3-9 2 Q-9-1-7-4Z" fill="#553a35"/>
      <path d="M-9 2 Q1 2 10 0 L10 4 Q7 6 3 6 L-7 6 Q-10 5-9 2Z" fill="#241b1b"/>
      <path d="M-5-3 Q0-5 6-2" fill="none" stroke="#76554a" stroke-width="1.3" stroke-linecap="round"/>
    </g>
  SVG
end

def leg(path, front: false)
  outline = front ? 15 : 13
  fill = front ? 10 : 8
  <<~SVG
    <path d="#{path}" fill="none" stroke="#151723" stroke-width="#{outline}" stroke-linecap="round" stroke-linejoin="round"/>
    <path d="#{path}" fill="none" stroke="#{front ? '#20365e' : '#1a2d50'}" stroke-width="#{fill}" stroke-linecap="round" stroke-linejoin="round"/>
  SVG
end

# Contact, early passing, opposite contact, late passing. The body stays fixed and the foot heights
# remain close together, avoiding the alternating vertical rise that made the generated row trot.
frames = [
  leg('M45 61 Q40 69 37 78') + shoe(36, 81, 16, 0.68) +
    leg('M50 61 Q57 70 64 80', front: true) + shoe(67, 83, 10, 0.82),

  leg('M45 61 Q48 72 51 82', front: true) + shoe(52, 85, 5, 0.80) +
    leg('M50 61 Q58 66 55 71 Q53 74 55 76') + shoe(56, 77, -5, 0.66),

  leg('M50 61 Q47 70 45 78') + shoe(44, 81, 14, 0.67) +
    leg('M45 61 Q52 71 58 80', front: true) + shoe(61, 83, 9, 0.78),

  leg('M50 61 Q54 73 57 82', front: true) + shoe(58, 85, 5, 0.80) +
    leg('M45 61 Q54 68 57 72 Q60 77 65 80') + shoe(67, 82, 3, 0.72)
]

cells = frames.each_with_index.map do |legs, index|
  x = (index % 2) * 96
  y = (index / 2) * 96
  <<~SVG
    <g transform="translate(#{x} #{y})">
      #{legs}
      <svg x="0" y="0" width="96" height="66" viewBox="0 0 96 66" overflow="hidden">
        <image href="data:image/png;base64,#{encoded}" x="0" y="0" width="384" height="96"/>
      </svg>
    </g>
  SVG
end.join

svg = <<~SVG
  <svg xmlns="http://www.w3.org/2000/svg" width="768" height="768" viewBox="0 0 192 192">
    #{cells}
  </svg>
SVG

Dir.mktmpdir('dibeblos-politician-leg-rig') do |directory|
  svg_path = File.join(directory, 'rig.svg')
  large_png = File.join(directory, 'rig-large.png')
  File.write(svg_path, svg)
  FileUtils.mkdir_p(File.dirname(output))
  node = '/Users/bartoszkrajka/.cache/codex-runtimes/codex-primary-runtime/dependencies/node/bin/node'
  modules = '/Users/bartoszkrajka/.cache/codex-runtimes/codex-primary-runtime/dependencies/node/node_modules'
  javascript = "require('sharp')(process.argv[1]).png().toFile(process.argv[2]).catch(error => { console.error(error); process.exit(1); })"
  success = system({ 'NODE_PATH' => modules }, node, '-e', javascript, svg_path, large_png)
  abort 'Sharp could not render the leg rig' unless success && File.exist?(large_png)

  filter = 'format=rgba,scale=192:192:flags=lanczos,split=2[grid_a][grid_b];' \
           '[grid_a]crop=192:96:0:0[top];[grid_b]crop=192:96:0:96[bottom];' \
           '[top][bottom]hstack=inputs=2'
  success = system('ffmpeg', '-v', 'error', '-y', '-i', large_png, '-filter_complex', filter,
                   '-frames:v', '1', output)
  abort 'ffmpeg could not render the leg rig' unless success
end
