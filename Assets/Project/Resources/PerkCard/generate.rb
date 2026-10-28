# All sprites are white; PerkButton tints them.
require 'zlib'

def write_png(path, size)
  rows = (0...size).map do |y|
    "\x00".b + (0...size).map { |x| [255, 255, 255, (yield(x, y) * 255).round.clamp(0, 255)].pack('C4') }.join
  end
  chunk = ->(type, data) { [data.bytesize].pack('N') + type + data + [Zlib.crc32(type + data)].pack('N') }
  header = [size, size, 8, 6, 0, 0, 0].pack('NNCCCCC')
  File.binwrite(path, "\x89PNG\r\n\x1a\n".b + chunk.('IHDR', header) +
    chunk.('IDAT', Zlib::Deflate.deflate(rows.join)) + chunk.('IEND', ''))
end

def supersampled(x, y, samples = 4)
  hits = 0
  samples.times { |i| samples.times { |j| hits += 1 if yield(x + (i + 0.5) / samples, y + (j + 0.5) / samples) } }
  hits.to_f / (samples * samples)
end

dir = __dir__

GLOW_SIZE = 64
GLOW_SPREAD = 24
write_png(File.join(dir, 'glow.png'), GLOW_SIZE) do |x, y|
  dx = [GLOW_SPREAD - (x + 0.5), (x + 0.5) - (GLOW_SIZE - GLOW_SPREAD), 0].max
  dy = [GLOW_SPREAD - (y + 0.5), (y + 0.5) - (GLOW_SIZE - GLOW_SPREAD), 0].max
  fade = 1 - Math.sqrt(dx * dx + dy * dy) / GLOW_SPREAD
  fade.positive? ? fade**2 : 0
end

def inside_polygon?(px, py, points)
  inside = false
  points.each_with_index do |(x1, y1), i|
    x2, y2 = points[i - 1]
    inside = !inside if (y1 > py) != (y2 > py) && px < (x2 - x1) * (py - y1) / (y2 - y1) + x1
  end
  inside
end

STAR = (0...10).map do |i|
  radius = i.even? ? 15.5 : 6.5
  angle = -Math::PI / 2 + i * Math::PI / 5
  [16 + radius * Math.cos(angle), 17 + radius * Math.sin(angle)]
end
write_png(File.join(dir, 'star.png'), 32) { |x, y| supersampled(x, y) { |px, py| inside_polygon?(px, py, STAR) } }

write_png(File.join(dir, 'padlock.png'), 32) do |x, y|
  supersampled(x, y) do |px, py|
    body = px.between?(5, 27) && py.between?(14, 30)
    ring = Math.hypot(px - 16, py - 12)
    shackle = py <= 14 && ring.between?(5.5, 9.5) || py.between?(12, 15) && (px.between?(6.5, 10.5) || px.between?(21.5, 25.5))
    body || shackle
  end
end

HOUSE_ROOF = [[2, 15], [16, 2], [30, 15], [26, 19], [16, 10], [6, 19]]
write_png(File.join(dir, 'house.png'), 32) do |x, y|
  supersampled(x, y) do |px, py|
    roof = inside_polygon?(px, py, HOUSE_ROOF)
    walls = px.between?(7, 25) && py.between?(15, 29)
    door = px.between?(13, 19) && py.between?(21, 30)
    roof || walls && !door
  end
end
