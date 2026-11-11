#!/usr/bin/env ruby
# Regenerates the Binzooka projectile: a wheelie bin with a rocket taped to it.
require 'zlib'

WIDTH = 192
HEIGHT = 96
PIXELS = Array.new(WIDTH * HEIGHT) { [0, 0, 0, 0] }

def pixel(x, y, color)
  return unless x.between?(0, WIDTH - 1) && y.between?(0, HEIGHT - 1)
  PIXELS[y * WIDTH + x] = color
end

def rect(x, y, width, height, color)
  y.upto(y + height - 1) { |py| x.upto(x + width - 1) { |px| pixel(px, py, color) } }
end

def circle(cx, cy, radius, color)
  (cy - radius).upto(cy + radius) do |y|
    (cx - radius).upto(cx + radius) do |x|
      pixel(x, y, color) if (x - cx)**2 + (y - cy)**2 <= radius**2
    end
  end
end

def polygon(points, color)
  min_y, max_y = points.map(&:last).minmax
  min_y.upto(max_y) do |y|
    crossings = []
    points.each_with_index do |(x1, y1), index|
      x2, y2 = points[(index + 1) % points.length]
      next if y1 == y2 || y < [y1, y2].min || y >= [y1, y2].max
      crossings << (x1 + (y - y1).to_f * (x2 - x1) / (y2 - y1)).round
    end
    crossings.sort.each_slice(2) { |left, right| left.upto(right || left) { |x| pixel(x, y, color) } }
  end
end

INK = [50, 50, 50, 255]
BIN = [126, 224, 207, 255]
BIN_DARK = [74, 181, 170, 255]
PINK = [240, 166, 195, 255]
YELLOW = [255, 232, 135, 255]
WHITE = [245, 245, 245, 255]
FLAME = [255, 126, 82, 255]

# Exhaust, fins and ludicrous taped-on rocket.
polygon([[8, 48], [34, 35], [34, 61]], YELLOW)
polygon([[15, 48], [39, 40], [39, 56]], FLAME)
rect(32, 40, 25, 16, INK)
rect(37, 43, 20, 10, PINK)
polygon([[48, 40], [65, 25], [70, 43]], INK)
polygon([[53, 39], [64, 29], [66, 43]], PINK)
polygon([[48, 56], [65, 71], [70, 53]], INK)
polygon([[53, 57], [64, 67], [66, 53]], PINK)

# The wheelie bin body and jaunty lid.
polygon([[62, 28], [151, 28], [143, 72], [70, 72]], INK)
polygon([[67, 33], [145, 33], [138, 67], [75, 67]], BIN)
polygon([[59, 21], [157, 17], [160, 29], [61, 34]], INK)
polygon([[65, 23], [152, 20], [154, 26], [65, 31]], BIN_DARK)
rect(91, 33, 10, 34, YELLOW)
rect(94, 33, 4, 34, WHITE)
rect(126, 40, 7, 18, BIN_DARK)
rect(128, 42, 3, 14, INK)

# Wheels and an alarmed banana peel passenger.
circle(82, 76, 10, INK)
circle(82, 76, 4, PINK)
circle(132, 76, 10, INK)
circle(132, 76, 4, PINK)
polygon([[105, 23], [112, 6], [118, 22], [127, 8], [124, 25]], INK)
polygon([[109, 22], [112, 11], [116, 23], [124, 13], [121, 25]], YELLOW)

# Blunt impact bumper.
polygon([[145, 34], [179, 42], [179, 57], [140, 66]], INK)
polygon([[146, 39], [173, 45], [173, 54], [142, 61]], PINK)
rect(164, 46, 12, 7, WHITE)

raw = PIXELS.each_slice(WIDTH).map { |row| "\x00".b + row.flatten.pack('C*') }.join
chunk = lambda do |type, data|
  type = type.b
  data = data.b
  [data.bytesize].pack('N') + type + data + [Zlib.crc32(type + data)].pack('N')
end
png = "\x89PNG\r\n\x1a\n".b +
  chunk.call('IHDR', [WIDTH, HEIGHT, 8, 6, 0, 0, 0].pack('NNC5')) +
  chunk.call('IDAT', Zlib::Deflate.deflate(raw, Zlib::BEST_COMPRESSION)) +
  chunk.call('IEND', ''.b)
File.binwrite(File.join(__dir__, 'binzooka.png'), png)
runtime = File.expand_path('../../Resources/Binzooka/binzooka.png', __dir__)
File.binwrite(runtime, png)
