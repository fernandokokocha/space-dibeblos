#!/usr/bin/env ruby
# frozen_string_literal: true

# Locks every opaque candidate pixel to the approved Druid static-design palette. This keeps the
# coat, trousers, skin, hair, roots and sandals deterministic between generated animation frames.
#
#   ruby lock_druid_palette.rb APPROVED_STATIC.png CANDIDATE_STRIP.png OUTPUT.png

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

def palette(image)
  colors = {}
  image.height.times do |y|
    image.width.times do |x|
      offset = (y * image.width + x) * 4
      next if image.rgba.getbyte(offset + 3) < 128

      colors[image.rgba.byteslice(offset, 3).bytes] = true
    end
  end
  colors.keys.sort
end

def neutral_background_pixel?(image, x, y)
  offset = (y * image.width + x) * 4
  return true if image.rgba.getbyte(offset + 3).zero?

  rgb = image.rgba.byteslice(offset, 3).bytes
  rgb.min >= 170 && rgb.max - rgb.min <= 45
end

def clear_connected_background(image)
  visited = Array.new(image.width * image.height, false)
  queue = []
  image.width.times do |x|
    queue << [x, 0]
    queue << [x, image.height - 1]
  end
  image.height.times do |y|
    queue << [0, y]
    queue << [image.width - 1, y]
  end

  until queue.empty?
    x, y = queue.pop
    index = y * image.width + x
    next if visited[index]

    visited[index] = true
    next unless neutral_background_pixel?(image, x, y)

    image.rgba.setbyte(index * 4 + 3, 0)
    queue << [x - 1, y] if x.positive?
    queue << [x + 1, y] if x + 1 < image.width
    queue << [x, y - 1] if y.positive?
    queue << [x, y + 1] if y + 1 < image.height
  end
end

def nearest_color(rgb, colors)
  colors.min_by do |candidate|
    dr = rgb[0] - candidate[0]
    dg = rgb[1] - candidate[1]
    db = rgb[2] - candidate[2]
    dr * dr + dg * dg + db * db
  end
end

reference_path, candidate_path, output_path = ARGV
abort "usage: #{$PROGRAM_NAME} APPROVED_STATIC.png CANDIDATE.png OUTPUT.png" unless output_path

reference = read_png(reference_path)
candidate = read_png(candidate_path)
clear_connected_background(candidate)
approved = palette(reference)
raise 'approved Druid palette is empty' if approved.empty?

cache = {}
candidate.height.times do |y|
  candidate.width.times do |x|
    offset = (y * candidate.width + x) * 4
    next if candidate.rgba.getbyte(offset + 3).zero?

    rgb = candidate.rgba.byteslice(offset, 3).bytes
    locked = cache[rgb] ||= nearest_color(rgb, approved)
    candidate.rgba.bytesplice(offset, 3, locked.pack('C3'))
  end
end

write_png(output_path, candidate)
warn "locked #{cache.size} candidate colors to #{approved.size} approved Druid colors"
