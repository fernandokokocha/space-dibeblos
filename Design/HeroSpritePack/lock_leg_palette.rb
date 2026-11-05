#!/usr/bin/env ruby
# frozen_string_literal: true

# Deterministically constrains the lower half of a candidate walk strip to colors that already
# exist in the matching original 96 px row. This prevents AI color drift in trousers, legs and
# shoes without asking the image model to distinguish a differently colored "far" leg.
#
#   ruby lock_leg_palette.rb ORIGINAL_STRIP.png CANDIDATE_STRIP.png OUTPUT.png [START_Y]

require 'zlib'

Image = Struct.new(:width, :height, :rgba)

def predict(filter, a, b, c)
  case filter
  when 0 then 0
  when 1 then a
  when 2 then b
  when 3 then (a + b) / 2
  when 4
    p = a + b - c
    pa = (p - a).abs
    pb = (p - b).abs
    pc = (p - c).abs
    pa <= pb && pa <= pc ? a : (pb <= pc ? b : c)
  else raise "unknown PNG filter #{filter}"
  end
end

def read_png(path)
  data = File.binread(path)
  raise "#{path}: not a PNG" unless data.start_with?("\x89PNG\r\n\x1a\n".b)

  pos = 8
  idat = +''.b
  width = height = nil
  while pos < data.bytesize
    length = data[pos, 4].unpack1('N')
    type = data[pos + 4, 4]
    chunk = data[pos + 8, length]
    if type == 'IHDR'
      width, height, depth, color, _, _, interlace = chunk.unpack('NNCCCCC')
      raise "#{path}: needs 8-bit RGBA, non-interlaced" unless depth == 8 && color == 6 && interlace.zero?
    elsif type == 'IDAT'
      idat << chunk
    end
    pos += 12 + length
  end

  stride = width * 4
  raw = Zlib::Inflate.inflate(idat)
  rgba = String.new(capacity: stride * height, encoding: Encoding::BINARY)
  previous = Array.new(stride, 0)
  height.times do |y|
    filter = raw.getbyte(y * (stride + 1))
    line = raw.byteslice(y * (stride + 1) + 1, stride).bytes
    stride.times do |i|
      a = i >= 4 ? line[i - 4] : 0
      b = previous[i]
      c = i >= 4 ? previous[i - 4] : 0
      line[i] = (line[i] + predict(filter, a, b, c)) & 0xff
    end
    rgba << line.pack('C*')
    previous = line
  end
  Image.new(width, height, rgba)
end

def png_chunk(type, data)
  [data.bytesize].pack('N') + type.b + data.b + [Zlib.crc32(type + data)].pack('N')
end

def write_png(path, image)
  stride = image.width * 4
  raw = String.new(encoding: Encoding::BINARY)
  image.height.times { |y| raw << "\0" << image.rgba.byteslice(y * stride, stride) }
  header = [image.width, image.height, 8, 6, 0, 0, 0].pack('NNCCCCC')
  File.binwrite(path, "\x89PNG\r\n\x1a\n".b + png_chunk('IHDR', header) +
                      png_chunk('IDAT', Zlib::Deflate.deflate(raw)) + png_chunk('IEND', ''))
end

def lower_palette(image, start_y)
  colors = {}
  (start_y...image.height).each do |y|
    image.width.times do |x|
      offset = (y * image.width + x) * 4
      next if image.rgba.getbyte(offset + 3) < 128

      rgb = image.rgba.byteslice(offset, 3).bytes
      colors[rgb] = true
    end
  end
  colors.keys.sort
end

def nearest_color(rgb, palette)
  palette.min_by do |candidate|
    dr = rgb[0] - candidate[0]
    dg = rgb[1] - candidate[1]
    db = rgb[2] - candidate[2]
    dr * dr + dg * dg + db * db
  end
end

original_path, candidate_path, output_path, start_y_arg = ARGV
abort "usage: #{$PROGRAM_NAME} ORIGINAL.png CANDIDATE.png OUTPUT.png [START_Y]" unless output_path

original = read_png(original_path)
candidate = read_png(candidate_path)
raise 'original and candidate dimensions differ' unless [original.width, original.height] == [candidate.width, candidate.height]

start_y = Integer(start_y_arg || (candidate.height * 0.52).round)
raise 'START_Y is outside the image' unless start_y.between?(0, candidate.height - 1)

palette = lower_palette(original, start_y)
raise 'original lower-body palette is empty' if palette.empty?

cache = {}
(start_y...candidate.height).each do |y|
  candidate.width.times do |x|
    offset = (y * candidate.width + x) * 4
    next if candidate.rgba.getbyte(offset + 3).zero?

    rgb = candidate.rgba.byteslice(offset, 3).bytes
    locked = cache[rgb] ||= nearest_color(rgb, palette)
    candidate.rgba.bytesplice(offset, 3, locked.pack('C3'))
  end
end

write_png(output_path, candidate)
warn "locked #{cache.size} candidate colors to #{palette.size} original colors from y=#{start_y}"
