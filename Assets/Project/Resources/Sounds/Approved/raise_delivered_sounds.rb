# Copies the user's prototype clips from Design/SoundPolish/delivered into their approved folders,
# GAIN_DB louder (set by ear against the music in the Sound Audition) and as 16-bit mono. A soft
# limit keeps the peaks from clipping. Ruby standard library only:
#   ruby raise_delivered_sounds.rb

DELIVERED = File.expand_path("../../../../../Design/SoundPolish/delivered", __dir__)
GAIN_DB = 10.0
KNEE = 0.8

SOUNDS = {
  "shrine-appears/shrine.wav" => "ShrineAppears/shrine_appears.wav",
  "chest-pickup/chest.wav" => "ChestPickup/chest_pickup.wav",
  "hero-unlock/hero.wav" => "HeroUnlock/hero_unlock.wav",
  "player-death/player_death.wav" => "PlayerDeath/player_death.wav",
  "bazooka/bazooka.wav" => "BazookaShot/bazooka_shot.wav",
  "shrine-bomb/bomb.wav" => "ShrineBomb/shrine_bomb.wav"
}.freeze

def read_mono(path)
  data = File.binread(path)
  offset = 12
  format = body = nil
  while offset < data.bytesize
    id, size = data[offset, 8].unpack("a4V")
    format = data[offset + 8, 16].unpack("vvVVvv") if id == "fmt "
    body = data[offset + 8, size] if id == "data"
    offset += 8 + size + (size % 2)
  end
  audio_format, channels, rate, _, _, bits = format
  raise "#{path}: expected PCM mono" unless audio_format == 1 && channels == 1
  samples = case bits
            when 8 then body.unpack("C*").map { |v| (v - 128) / 128.0 }
            when 16 then body.unpack("s<*").map { |v| v / 32768.0 }
            else raise "#{path}: #{bits}-bit is not supported"
            end
  [rate, samples]
end

def soft_limit(x)
  magnitude = x.abs
  return x if magnitude <= KNEE
  (x <=> 0.0) * (KNEE + (1 - KNEE) * Math.tanh((magnitude - KNEE) / (1 - KNEE)))
end

def write_mono16(path, rate, samples)
  data = samples.map { |s| (s * 32767).round.clamp(-32768, 32767) }.pack("s<*")
  header = ["RIFF", 36 + data.bytesize, "WAVE", "fmt ", 16, 1, 1, rate, rate * 2, 2, 16,
            "data", data.bytesize].pack("a4Va4a4VvvVVvva4V")
  File.binwrite(path, header + data)
end

gain = 10**(GAIN_DB / 20)
SOUNDS.each do |source, target|
  rate, samples = read_mono(File.join(DELIVERED, source))
  output = File.join(__dir__, target)
  write_mono16(output, rate, samples.map { |s| soft_limit(s * gain) })
  puts "wrote #{output}"
end
