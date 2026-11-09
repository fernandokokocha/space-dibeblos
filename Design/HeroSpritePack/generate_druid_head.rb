#!/usr/bin/env ruby
# frozen_string_literal: true

# Keeps the approved Druid drawing intact while changing only the head geometry. The original
# candidate rows are kept in druid-head/source, so running this repeatedly never compounds the
# resize. It also writes the three proportion studies used by druid-head-preview.html.

require 'fileutils'
require 'zlib'

ROOT = File.expand_path('../..', __dir__)
PACK = File.join(ROOT, 'Design/HeroSpritePack')
WORK = File.join(PACK, 'druid-head')
SOURCE = File.join(WORK, 'source')
CANDIDATES = File.join(PACK, 'candidates')

DIRECTIONS = {
  'idle' => 39,
  'up' => 36,
  'up-right' => 38,
  # The front walk collars start higher than the first version assumed. Keeping them out of the
  # head crop is what makes the apparent head height match the idle, rear and side drawings.
  'down' => 36,
  'down-right' => 38,
  'side' => 40
}.freeze

VARIANTS = {
  'current' => [1.0, 1.0, 0],
  'smaller' => [0.86, 0.86, 0],
  'lower' => [1.0, 1.0, 3],
  'narrower' => [0.82, 1.0, 0]
}.freeze
PICK = 'smaller'
# The side source's swept hair and profile read much larger than their pixel box. It needs a
# stronger reduction than the other views to look like the same head in motion.
APPLIED_OVERRIDES = { 'side' => [0.72, 0.72, 0] }.freeze

Image = Struct.new(:width, :height, :pixels) do
  def pixel(x, y) = pixels.byteslice((y * width + x) * 4, 4).bytes
  def set_pixel(x, y, rgba) = pixels.bytesplice((y * width + x) * 4, 4, rgba.pack('C4'))
end

def paeth(a, b, c)
  p = a + b - c
  pa = (p - a).abs
  pb = (p - b).abs
  pc = (p - c).abs
  return a if pa <= pb && pa <= pc
  return b if pb <= pc

  c
end

def read_png(path)
  data = File.binread(path)
  raise "#{path}: not a PNG" unless data.start_with?("\x89PNG\r\n\x1a\n".b)

  position = 8
  compressed = +''.b
  width = height = nil
  while position < data.bytesize
    length = data[position, 4].unpack1('N')
    type = data[position + 4, 4]
    contents = data[position + 8, length]
    if type == 'IHDR'
      width, height, depth, color, _, _, interlace = contents.unpack('NNCCCCC')
      raise "#{path}: needs 8-bit RGBA" unless depth == 8 && color == 6 && interlace.zero?
    elsif type == 'IDAT'
      compressed << contents
    end
    position += length + 12
  end

  raw = Zlib::Inflate.inflate(compressed)
  stride = width * 4
  pixels = String.new(capacity: stride * height, encoding: Encoding::BINARY)
  previous = Array.new(stride, 0)
  height.times do |y|
    filter = raw.getbyte(y * (stride + 1))
    line = raw.byteslice(y * (stride + 1) + 1, stride).bytes
    stride.times do |i|
      a = i >= 4 ? line[i - 4] : 0
      b = previous[i]
      c = i >= 4 ? previous[i - 4] : 0
      prediction = case filter
                   when 0 then 0
                   when 1 then a
                   when 2 then b
                   when 3 then (a + b) / 2
                   when 4 then paeth(a, b, c)
                   else raise "unknown PNG filter #{filter}"
                   end
      line[i] = (line[i] + prediction) & 0xff
    end
    pixels << line.pack('C*')
    previous = line
  end
  Image.new(width, height, pixels)
end

def chunk(type, data)
  [data.bytesize].pack('N') + type.b + data.b + [Zlib.crc32(type + data)].pack('N')
end

def write_png(path, image)
  stride = image.width * 4
  raw = String.new(encoding: Encoding::BINARY)
  image.height.times { |y| raw << "\0" << image.pixels.byteslice(y * stride, stride) }
  header = [image.width, image.height, 8, 6, 0, 0, 0].pack('NNCCCCC')
  FileUtils.mkdir_p(File.dirname(path))
  File.binwrite(path, "\x89PNG\r\n\x1a\n".b + chunk('IHDR', header) +
                      chunk('IDAT', Zlib::Deflate.deflate(raw)) + chunk('IEND', ''))
end

def frame_from(row, column)
  pixels = "\0".b * (96 * 96 * 4)
  96.times do |y|
    source = (y * row.width + column * 96) * 4
    pixels.bytesplice(y * 96 * 4, 96 * 4, row.pixels.byteslice(source, 96 * 4))
  end
  Image.new(96, 96, pixels)
end

def row_from(frames)
  pixels = "\0".b * (384 * 96 * 4)
  frames.each_with_index do |frame, column|
    96.times do |y|
      target = (y * 384 + column * 96) * 4
      pixels.bytesplice(target, 96 * 4, frame.pixels.byteslice(y * 96 * 4, 96 * 4))
    end
  end
  Image.new(384, 96, pixels)
end

def background?(pixel, background)
  return pixel[3] < 16 if background[3] < 16

  pixel.zip(background).first(3).sum { |a, b| (a - b).abs } < 24
end

def head_bounds(frame, cutoff)
  background = frame.pixel(0, 0)
  points = []
  cutoff.times do |y|
    96.times do |x|
      points << [x, y] unless background?(frame.pixel(x, y), background)
    end
  end
  raise 'head region is empty' if points.empty?

  xs = points.map(&:first)
  ys = points.map(&:last)
  [[xs.min - 1, 0].max, [ys.min - 1, 0].max, [xs.max + 1, 95].min, cutoff - 1]
end

def sample(image, x, y)
  x0 = [[x.floor, 0].max, image.width - 1].min
  y0 = [[y.floor, 0].max, image.height - 1].min
  x1 = [x0 + 1, image.width - 1].min
  y1 = [y0 + 1, image.height - 1].min
  fx = x - x.floor
  fy = y - y.floor
  samples = [[x0, y0, (1 - fx) * (1 - fy)], [x1, y0, fx * (1 - fy)],
             [x0, y1, (1 - fx) * fy], [x1, y1, fx * fy]]
  alpha = samples.sum { |sx, sy, weight| image.pixel(sx, sy)[3] * weight }
  return [0, 0, 0, 0] if alpha < 0.5

  rgb = 3.times.map do |channel|
    samples.sum do |sx, sy, weight|
      pixel = image.pixel(sx, sy)
      pixel[channel] * pixel[3] * weight
    end / alpha
  end
  rgb.map(&:round) + [alpha.round]
end

def source_over(destination, source)
  sa = source[3] / 255.0
  da = destination[3] / 255.0
  alpha = sa + da * (1 - sa)
  return [0, 0, 0, 0] if alpha.zero?

  rgb = 3.times.map do |channel|
    ((source[channel] * sa + destination[channel] * da * (1 - sa)) / alpha).round
  end
  rgb + [(alpha * 255).round]
end

def transform_head(frame, cutoff, scale_x, scale_y, shift_y)
  left, top, right, bottom = head_bounds(frame, cutoff)
  crop = Image.new(right - left + 1, bottom - top + 1,
                   "\0".b * ((right - left + 1) * (bottom - top + 1) * 4))
  crop.height.times do |y|
    crop.width.times { |x| crop.set_pixel(x, y, frame.pixel(left + x, top + y)) }
  end

  output = Image.new(96, 96, frame.pixels.dup)
  background = frame.pixel(0, 0)
  cutoff.times { |y| 96.times { |x| output.set_pixel(x, y, background) } }

  width = [(crop.width * scale_x).round, 1].max
  height = [(crop.height * scale_y).round, 1].max
  center_x = (left + right) / 2.0
  target_left = (center_x - (width - 1) / 2.0).round
  target_top = bottom - height + 1 + shift_y
  height.times do |y|
    width.times do |x|
      source_x = (x + 0.5) * crop.width / width - 0.5
      source_y = (y + 0.5) * crop.height / height - 0.5
      pixel = sample(crop, source_x, source_y)
      next if pixel[3].zero?

      tx = target_left + x
      ty = target_top + y
      next unless tx.between?(0, 95) && ty.between?(0, 95)

      output.set_pixel(tx, ty, source_over(output.pixel(tx, ty), pixel))
    end
  end
  output
end

FileUtils.mkdir_p(SOURCE)
DIRECTIONS.each_key do |direction|
  candidate = File.join(CANDIDATES, "druid-#{direction}-candidate.png")
  source = File.join(SOURCE, "druid-#{direction}.png")
  FileUtils.cp(candidate, source) unless File.exist?(source)
end

DIRECTIONS.each do |direction, cutoff|
  source = read_png(File.join(SOURCE, "druid-#{direction}.png"))
  columns = direction == 'idle' ? 1 : 4
  originals = columns.times.map { |column| frame_from(source, column) }
  VARIANTS.each do |variant, (scale_x, scale_y, shift_y)|
    frames = originals.map { |frame| transform_head(frame, cutoff, scale_x, scale_y, shift_y) }
    output = columns == 1 ? frames.first : row_from(frames)
    write_png(File.join(WORK, variant, "druid-#{direction}.png"), output) if direction == 'idle'
  end

  scale_x, scale_y, shift_y = APPLIED_OVERRIDES.fetch(direction, VARIANTS.fetch(PICK))
  frames = originals.map { |frame| transform_head(frame, cutoff, scale_x, scale_y, shift_y) }
  output = columns == 1 ? frames.first : row_from(frames)
  write_png(File.join(CANDIDATES, "druid-#{direction}-candidate.png"), output)
end

VARIANTS.each_key do |variant|
  DIRECTIONS.each_key do |direction|
    next if direction == 'idle'

    FileUtils.rm_f(File.join(WORK, variant, "druid-#{direction}.png"))
  end
end

puts "Druid head variants regenerated; applied calibrated per-direction scales to the candidate rows."
