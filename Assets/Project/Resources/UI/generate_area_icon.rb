# Regenerates area.png: two expanding rings with four blunt rays, kept chunky at text size.
require 'zlib'

SIZE = 32
SAMPLES = 4

def coverage(x, y)
  hits = 0
  SAMPLES.times do |sx|
    SAMPLES.times do |sy|
      px = x + (sx + 0.5) / SAMPLES
      py = y + (sy + 0.5) / SAMPLES
      dx = px - SIZE / 2.0
      dy = py - SIZE / 2.0
      distance = Math.hypot(dx, dy)
      rings = (distance - 6.0).abs <= 1.5 || (distance - 11.0).abs <= 1.5
      rays = (dx.abs <= 1.5 && dy.abs.between?(11.0, 15.0)) ||
        (dy.abs <= 1.5 && dx.abs.between?(11.0, 15.0))
      tips = (dx.abs <= 3.2 && dy.abs.between?(13.0, 15.0)) ||
        (dy.abs <= 3.2 && dx.abs.between?(13.0, 15.0))
      hits += 1 if rings || rays || tips
    end
  end
  hits.to_f / (SAMPLES * SAMPLES)
end

rows = (0...SIZE).map do |y|
  "\x00".b + (0...SIZE).map do |x|
    [255, 255, 255, (coverage(x, y) * 255).round].pack('C4')
  end.join
end
chunk = lambda do |type, data|
  [data.bytesize].pack('N') + type + data + [Zlib.crc32(type + data)].pack('N')
end
header = [SIZE, SIZE, 8, 6, 0, 0, 0].pack('NNCCCCC')
File.binwrite(File.join(__dir__, 'area.png'), "\x89PNG\r\n\x1a\n".b +
  chunk.call('IHDR', header) + chunk.call('IDAT', Zlib::Deflate.deflate(rows.join)) +
  chunk.call('IEND', ''))
