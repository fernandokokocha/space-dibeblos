#!/usr/bin/env ruby
# frozen_string_literal: true

# Copies the approved Developer diagonal leg animation pixel-for-pixel beneath one fixed Politician
# upper body, recolouring trousers and shoes deterministically. This preserves the approved motion
# and rendered knee shapes instead of approximating them with vector paths.
#
#   ruby copy_developer_walk_legs.rb POLITICIAN_BASE.png DEVELOPER_WALK.png OUTPUT.png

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

  position = 8
  idat = +''.b
  width = height = nil
  while position < data.bytesize
    length = data[position, 4].unpack1('N')
    type = data[position + 4, 4]
    chunk = data[position + 8, length]
    if type == 'IHDR'
      width, height, depth, color, _, _, interlace = chunk.unpack('NNCCCCC')
      raise "#{path}: needs 8-bit RGBA, non-interlaced" unless depth == 8 && color == 6 && interlace.zero?
    elsif type == 'IDAT'
      idat << chunk
    end
    position += 12 + length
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

def pixel(image, x, y)
  image.rgba.byteslice((y * image.width + x) * 4, 4).bytes
end

def put(image, x, y, rgba)
  image.rgba.bytesplice((y * image.width + x) * 4, 4, rgba.pack('C4'))
end

def politician_leg_color(red, green, blue)
  maximum = [red, green, blue].max
  minimum = [red, green, blue].min
  light = (red * 3 + green * 6 + blue) / 10

  return [20, 18, 23] if maximum < 48

  # Developer teal and white sneaker pixels become shaded brown leather and sole pixels.
  teal = green > red * 1.18 && blue > red * 1.15
  pale = minimum > 145 && maximum - minimum < 75
  if teal || pale
    shade = [[(light - 45) * 0.45, 0].max, 42].min.to_i
    return [49 + shade, 34 + (shade * 0.68).to_i, 31 + (shade * 0.52).to_i]
  end

  # Developer charcoal trousers become the Politician's navy while retaining source shading.
  shade = [[light - 28, 0].max, 55].min
  [20 + (shade * 0.30).to_i, 34 + (shade * 0.42).to_i, 62 + (shade * 0.62).to_i]
end

politician_path, developer_path, output_path = ARGV
abort "usage: #{$PROGRAM_NAME} POLITICIAN_BASE.png DEVELOPER_WALK.png OUTPUT.png" unless output_path

politician = read_png(politician_path)
developer = read_png(developer_path)
raise 'both strips must be 384x96' unless [politician.width, politician.height, developer.width, developer.height] == [384, 96, 384, 96]

output = Image.new(384, 96, "\0".b * (384 * 96 * 4))

# Copy the approved Developer leg pixels from each matching frame. The Politician body overlays the
# hip seam, so only the rendered legs remain visible.
4.times do |frame|
  96.times do |y|
    next if y < 57

    96.times do |x|
      red, green, blue, alpha = pixel(developer, frame * 96 + x, y)
      next if alpha.zero?

      put(output, frame * 96 + x, y, politician_leg_color(red, green, blue) + [alpha])
    end
  end
end

# Freeze the first Politician upper body in all four cells. Preserve the red tie below the hip crop,
# including a two-pixel halo for its inked edge.
tie = Array.new(96 * 96, false)
96.times do |y|
  96.times do |x|
    red, green, blue, alpha = pixel(politician, x, y)
    tie[y * 96 + x] = alpha.positive? && red > 105 && red > green * 1.45 && red > blue * 1.25
  end
end

4.times do |frame|
  96.times do |y|
    96.times do |x|
      preserve_tie = (-2..2).any? do |dy|
        (-2..2).any? do |dx|
          nx = x + dx
          ny = y + dy
          nx.between?(0, 95) && ny.between?(0, 95) && tie[ny * 96 + nx]
        end
      end
      next unless y <= 66 || preserve_tie

      rgba = pixel(politician, x, y)
      next if rgba[3].zero?

      put(output, frame * 96 + x, y, rgba)
    end
  end
end

write_png(output_path, output)
