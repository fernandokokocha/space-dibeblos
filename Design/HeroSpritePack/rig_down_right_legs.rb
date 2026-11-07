#!/usr/bin/env ruby
# frozen_string_literal: true

# Builds the Developer's down-right row with a locked upper body and two persistent, separately
# rigged legs. Both legs move along the same down-right/up-left axis, so the walk cannot zigzag.
# The result is intentionally rendered large and reduced to 96 px per frame for smooth edges.
#
#   ruby rig_down_right_legs.rb BASE_STRIP.png OUTPUT_STRIP.png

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
      <path d="M-8-5 Q-7-9 0-9 Q5-8 9-4 L12 1 Q12 5 7 7 L-7 7 Q-11 5-11 1Z" fill="#15131d"/>
      <path d="M-7-4 Q-5-7 0-7 Q5-6 8-3 L10 1 L-8 2 Q-9-1-7-4Z" fill="#168497"/>
      <path d="M-9 2 Q0 1 10 1 L10 4 Q8 6 5 6 L-7 6 Q-10 5-9 2Z" fill="#eee9dc"/>
      <path d="M-4-4 L1-3 M-2-6 L3-4" fill="none" stroke="#eee9dc" stroke-width="1.5" stroke-linecap="round"/>
    </g>
  SVG
end

def leg(path, front: false)
  width = front ? 14 : 12
  inner = front ? 9 : 7
  <<~SVG
    <path d="#{path}" fill="none" stroke="#15131d" stroke-width="#{width}" stroke-linecap="round" stroke-linejoin="round"/>
    <path d="#{path}" fill="none" stroke="#2b2734" stroke-width="#{inner}" stroke-linecap="round" stroke-linejoin="round"/>
  SVG
end

# The contact frames share one travel axis. A long first contact and shorter opposite contact keep
# the silhouettes readable without rotating the stride. Draw order swaps to preserve leg identity.
frames = [
  # Right leg crosses forward/down-right at full length; left reaches back/up-left on its toe.
  leg('M46 57 Q53 68 61 80', front: true) + shoe(63, 82, 13, 0.78) +
    leg('M50 57 Q46 68 42 75') + shoe(41, 77, 17, 0.72),

  # Right leg supports; left leg is already moving past the hips toward down-right.
  leg('M46 57 Q52 69 57 80', front: true) + shoe(58, 83, 8, 0.78) +
    leg('M50 57 Q55 68 60 74') + shoe(61, 77, -4, 0.68),

  # Left leg completes the forward contact; right remains full length at the rear toe.
  leg('M46 57 Q43 68 42 76') + shoe(42, 78, 17, 0.72) +
    leg('M50 57 Q55 68 59 79', front: true) + shoe(60, 82, 12, 0.78),

  # Left leg supports; right leg swings through and visibly continues forward/down-right.
  leg('M50 57 Q54 69 56 81', front: true) + shoe(57, 83, 8, 0.78) +
    leg('M46 57 Q53 69 62 77') + shoe(64, 80, 2, 0.72)
]

cells = frames.each_with_index.map do |legs, index|
  x = (index % 2) * 96
  y = (index / 2) * 96
  <<~SVG
    <g transform="translate(#{x} #{y})">
      #{legs}
      <svg x="0" y="0" width="96" height="62" viewBox="0 0 96 62" overflow="hidden">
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

Dir.mktmpdir('dibeblos-leg-rig') do |directory|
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
