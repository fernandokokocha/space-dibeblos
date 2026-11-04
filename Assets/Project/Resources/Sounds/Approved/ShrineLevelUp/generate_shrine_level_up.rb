# Regenerates shrine_level_up.wav from the regular level-up: ring modulation for the robot voice,
# a lower sample rate and fewer levels for the crunch. Ruby standard library only:
#   ruby generate_shrine_level_up.rb

SOURCE = File.expand_path("../LevelUp/barcelona_square.wav", __dir__)
OUTPUT = File.expand_path("shrine_level_up.wav", __dir__)

RING_HZ = 58.0
RING_MIX = 0.75
HOLD_SAMPLES = 4
LEVELS = 48

def read_mono16(path)
  data = File.binread(path)
  offset = 12
  format = samples = nil
  while offset < data.bytesize
    id, size = data[offset, 8].unpack("a4V")
    body = data[offset + 8, size]
    format = body.unpack("vvV") if id == "fmt "
    samples = body.unpack("s<*") if id == "data"
    offset += 8 + size + (size % 2)
  end
  audio_format, channels, rate = format
  raise "expected 16-bit PCM mono" unless audio_format == 1 && channels == 1
  [rate, samples]
end

def write_mono16(path, rate, samples)
  data = samples.pack("s<*")
  header = ["RIFF", 36 + data.bytesize, "WAVE", "fmt ", 16, 1, 1, rate, rate * 2, 2, 16,
            "data", data.bytesize].pack("a4Va4a4VvvVVvva4V")
  File.binwrite(path, header + data)
end

rate, source = read_mono16(SOURCE)
peak = source.map(&:abs).max.to_f

robot = source.each_with_index.map do |sample, i|
  ring = Math.sin(2 * Math::PI * RING_HZ * i / rate)
  sample * ((1 - RING_MIX) + RING_MIX * ring)
end

held = robot.each_index.map { |i| robot[i - i % HOLD_SAMPLES] }
step = 2.0 / LEVELS
crushed = held.map { |s| ((s / peak) / step).round * step }
loudest = crushed.map(&:abs).max
write_mono16(OUTPUT, rate, crushed.map { |s| (s / loudest * peak).round.clamp(-32768, 32767) })
puts "wrote #{OUTPUT}"
