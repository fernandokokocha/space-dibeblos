#!/usr/bin/env ruby
# frozen_string_literal: true

# Deterministically turns the original generated item art into clean Unity icons.
# No image gems are required; this intentionally only supports the RGBA PNG files
# kept in originals/ beside this script.

require "fileutils"
require "zlib"

module RgbaPng
  SIGNATURE = "\x89PNG\r\n\x1a\n".b

  Image = Struct.new(:width, :height, :pixels, keyword_init: true)

  module_function

  def read(path)
    data = File.binread(path)
    raise "#{path}: not a PNG" unless data.start_with?(SIGNATURE)

    cursor = SIGNATURE.bytesize
    idat = +"".b
    width = height = nil
    until cursor >= data.bytesize
      length = data.byteslice(cursor, 4).unpack1("N")
      type = data.byteslice(cursor + 4, 4)
      body = data.byteslice(cursor + 8, length)
      cursor += 12 + length
      case type
      when "IHDR"
        width, height, depth, color, compression, filter, interlace = body.unpack("NNCCCCC")
        unless depth == 8 && color == 6 && compression.zero? && filter.zero? && interlace.zero?
          raise "#{path}: expected a non-interlaced, 8-bit RGBA PNG"
        end
      when "IDAT" then idat << body
      when "IEND" then break
      end
    end

    bytes = Zlib::Inflate.inflate(idat).bytes
    stride = width * 4
    previous = Array.new(stride, 0)
    pixels = Array.new(width * height)
    offset = 0

    height.times do |y|
      filter_type = bytes[offset]
      offset += 1
      row = bytes.slice(offset, stride)
      offset += stride
      decoded = Array.new(stride, 0)
      stride.times do |x|
        left = x >= 4 ? decoded[x - 4] : 0
        up = previous[x]
        up_left = x >= 4 ? previous[x - 4] : 0
        prediction = case filter_type
                     when 0 then 0
                     when 1 then left
                     when 2 then up
                     when 3 then (left + up) / 2
                     when 4 then paeth(left, up, up_left)
                     else raise "#{path}: unsupported PNG filter #{filter_type}"
                     end
        decoded[x] = (row[x] + prediction) & 0xff
      end
      width.times { |x| pixels[y * width + x] = decoded.slice(x * 4, 4) }
      previous = decoded
    end

    Image.new(width: width, height: height, pixels: pixels)
  end

  def write(path, image)
    raw = +"".b
    image.height.times do |y|
      raw << 0
      image.width.times { |x| raw << image.pixels[y * image.width + x].pack("C4") }
    end
    ihdr = [image.width, image.height, 8, 6, 0, 0, 0].pack("NNCCCCC")
    png = SIGNATURE + chunk("IHDR", ihdr) + chunk("IDAT", Zlib::Deflate.deflate(raw, 9)) + chunk("IEND", "".b)
    File.binwrite(path, png)
  end

  def chunk(type, body)
    [body.bytesize].pack("N") + type + body + [Zlib.crc32(type + body)].pack("N")
  end

  def paeth(left, up, up_left)
    estimate = left + up - up_left
    distances = [(estimate - left).abs, (estimate - up).abs, (estimate - up_left).abs]
    [left, up, up_left][distances.index(distances.min)]
  end
end

class IconCleaner
  # Generated art has a soft fringe. Pixels below CORE_ALPHA do not define the
  # object; only a two-pixel antialiasing ring around its main solid component
  # survives. The remap makes that ring crisp without producing jagged stairs.
  CORE_ALPHA = 176
  EDGE_RADIUS = 2
  EDGE_FLOOR = 32

  NEIGHBORS = [-1, 0, 1].product([-1, 0, 1]).reject { |dx, dy| dx.zero? && dy.zero? }

  ERASE_CIRCLES = {
    # These generated sparkles touch the painted outline, so connectivity alone
    # cannot distinguish them from the object.
    "magic-mirror.png" => [[102, 48, 18], [104, 38, 6]],
    "plot-armor.png" => [[55, 73, 20], [61, 52, 6], [52, 128, 23], [47, 154, 7]]
  }.freeze

  def clean(image, filename)
    core = image.pixels.map { |pixel| pixel[3] >= CORE_ALPHA }
    object = largest_component(core, image.width, image.height)
    raise "icon has no opaque object" if object.empty?

    keep = dilate(object, image.width, image.height, EDGE_RADIUS)
    pixels = image.pixels.each_with_index.map do |pixel, index|
      red, green, blue, alpha = pixel
      next [0, 0, 0, 0] unless keep[index] && alpha > EDGE_FLOOR

      cleaned_alpha = [[((alpha - EDGE_FLOOR) * 255) / (255 - EDGE_FLOOR), 0].max, 255].min
      [red, green, blue, cleaned_alpha]
    end

    erase_circles!(pixels, image.width, ERASE_CIRCLES.fetch(filename, []))
    keep_fangs_only!(pixels, image.width, image.height) if filename == "vampire-fangs.png"
    keep_largest_visible_component!(pixels, image.width, image.height)
    RgbaPng::Image.new(width: image.width, height: image.height, pixels: pixels)
  end

  private

  def largest_component(mask, width, height)
    visited = Array.new(mask.length, false)
    largest = []
    mask.each_index do |start|
      next unless mask[start] && !visited[start]

      component = []
      queue = [start]
      visited[start] = true
      until queue.empty?
        index = queue.pop
        component << index
        x = index % width
        y = index / width
        NEIGHBORS.each do |dx, dy|
          nx = x + dx
          ny = y + dy
          next if nx.negative? || ny.negative? || nx >= width || ny >= height

          neighbor = ny * width + nx
          next unless mask[neighbor] && !visited[neighbor]

          visited[neighbor] = true
          queue << neighbor
        end
      end
      largest = component if component.length > largest.length
    end
    largest
  end

  def dilate(indices, width, height, radius)
    result = Array.new(width * height, false)
    indices.each do |index|
      x = index % width
      y = index / width
      (-radius..radius).each do |dy|
        (-radius..radius).each do |dx|
          nx = x + dx
          ny = y + dy
          result[ny * width + nx] = true if nx.between?(0, width - 1) && ny.between?(0, height - 1)
        end
      end
    end
    result
  end

  def erase_circles!(pixels, width, circles)
    circles.each do |center_x, center_y, radius|
      pixels.each_index do |index|
        x = index % width
        y = index / width
        pixels[index] = [0, 0, 0, 0] if (x - center_x)**2 + (y - center_y)**2 <= radius**2
      end
    end
  end

  def keep_fangs_only!(pixels, width, height)
    # The fangs were generated tangled in purple smoke. Build a mask from the
    # ivory enamel, then retain its nearby painted outline and bloody tips.
    enamel = pixels.map do |red, green, blue, alpha|
      alpha >= CORE_ALPHA && red >= 170 && green >= 105 && blue >= 85 && red > green
    end
    enamel_components = all_components(enamel, width, height).sort_by { |part| -part.length }.first(2)
    keep = dilate(enamel_components.flatten, width, height, 8)
    pixels.each_index { |index| pixels[index] = [0, 0, 0, 0] unless keep[index] }
  end

  def keep_largest_visible_component!(pixels, width, height)
    visible = pixels.map { |pixel| pixel[3].positive? }
    object = all_components(visible, width, height).max_by(&:length)
    keep = Array.new(pixels.length, false)
    object.each { |index| keep[index] = true }
    pixels.each_index { |index| pixels[index] = [0, 0, 0, 0] unless keep[index] }
  end

  def all_components(mask, width, height)
    visited = Array.new(mask.length, false)
    components = []
    mask.each_index do |start|
      next unless mask[start] && !visited[start]

      component = []
      queue = [start]
      visited[start] = true
      until queue.empty?
        index = queue.pop
        component << index
        x = index % width
        y = index / width
        NEIGHBORS.each do |dx, dy|
          nx = x + dx
          ny = y + dy
          next if nx.negative? || ny.negative? || nx >= width || ny >= height

          neighbor = ny * width + nx
          next unless mask[neighbor] && !visited[neighbor]

          visited[neighbor] = true
          queue << neighbor
        end
      end
      components << component
    end
    components
  end
end

root = File.expand_path("../../..", __dir__)
source_dir = File.join(__dir__, "originals")
target_dir = File.join(root, "Assets/Project/Resources/PassiveItems")
icon_names = %w[feather.png greedy-wig.png magic-mirror.png pet-rock.png plot-armor.png vampire-fangs.png]
icons = icon_names.map { |name| File.join(source_dir, name) }
missing = icons.reject { |path| File.file?(path) }
abort "Missing original icons: #{missing.join(', ')}" unless missing.empty?

cleaner = IconCleaner.new
icons.each do |source|
  target = File.join(target_dir, File.basename(source))
  original = RgbaPng.read(source)
  cleaned = cleaner.clean(original, File.basename(source))
  RgbaPng.write(target, cleaned)
  visible_before = original.pixels.count { |pixel| pixel[3].positive? }
  visible_after = cleaned.pixels.count { |pixel| pixel[3].positive? }
  puts format("%-20s %6d -> %6d visible pixels", File.basename(source), visible_before, visible_after)
end
