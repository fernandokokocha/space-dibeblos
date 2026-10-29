#!/usr/bin/env ruby
# frozen_string_literal: true

# The generated sheets don't place figures on an even grid, so cutting them by cell makes the hero
# drift inside each frame, which plays as sliding. This finds every figure and re-centers it: head on
# the vertical center line, feet on one baseline, one scale for the whole sheet.
#
#   ruby align_frames.rb SOURCE.png OUT_DIR NAME
#   ruby align_frames.rb SOURCE.png OUT_DIR NAME --size-of TURNAROUND.png DIRECTION ...
#
# Writes OUT_DIR/NAME-DIRECTION-{0..3}.png as squares that scale to 96 game pixels. Without
# --size-of, SOURCE is a four-row turnaround. With it, SOURCE is a companion sheet with the given
# rows, scaled so its figures stand as tall as the turnaround's up and down walks.

require 'zlib'

TURNAROUND_DIRECTIONS = %w[idle up down side].freeze
WALK_ROWS = [1, 2].freeze
COLUMNS = 4
FIT_PIXELS = 88
FRAME_PIXELS = 96
FEET_MARGIN_PIXELS = 4
OPAQUE = 128
EDGE_REACH = 2
HEAD_SHARE_OF_HEIGHT = 0.3

Image = Struct.new(:width, :height, :rgba) do
  def alpha(x, y) = rgba.getbyte((y * width + x) * 4 + 3)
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
    case type
    when 'IHDR'
      width, height, depth, color, _, _, interlace = chunk.unpack('NNCCCCC')
      raise "#{path}: needs 8-bit RGBA, non-interlaced" unless depth == 8 && color == 6 && interlace.zero?
    when 'IDAT' then idat << chunk
    end
    pos += 12 + length
  end
  Image.new(width, height, unfilter(Zlib::Inflate.inflate(idat), width, height))
end

def unfilter(raw, width, height)
  stride = width * 4
  out = String.new(capacity: stride * height, encoding: Encoding::BINARY)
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
    out << line.pack('C*')
    previous = line
  end
  out
end

def predict(filter, a, b, c)
  case filter
  when 0 then 0
  when 1 then a
  when 2 then b
  when 3 then (a + b) / 2
  when 4 then paeth(a, b, c)
  else raise "unknown PNG filter #{filter}"
  end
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

def write_png(path, width, height, rgba)
  stride = width * 4
  raw = String.new(encoding: Encoding::BINARY)
  height.times { |y| raw << "\0" << rgba.byteslice(y * stride, stride) }
  header = [width, height, 8, 6, 0, 0, 0].pack('NNCCCCC')
  File.binwrite(path, "\x89PNG\r\n\x1a\n".b + chunk('IHDR', header) +
                      chunk('IDAT', Zlib::Deflate.deflate(raw)) + chunk('IEND', ''))
end

def chunk(type, data)
  [data.bytesize].pack('N') + type.b + data.b + [Zlib.crc32(type + data)].pack('N')
end

Figure = Struct.new(:id, :left, :right, :top, :bottom, :head_x)

def label_blobs(image)
  w = image.width
  labels = Array.new(w * image.height, -1)
  blobs = []
  labels.each_index do |start|
    next if labels[start] >= 0 || image.alpha(start % w, start / w) < OPAQUE

    id = blobs.size
    labels[start] = id
    pixels = []
    stack = [start]
    until stack.empty?
      i = stack.pop
      pixels << i
      x = i % w
      y = i / w
      [[x + 1, y], [x - 1, y], [x, y + 1], [x, y - 1]].each do |nx, ny|
        next unless nx.between?(0, w - 1) && ny.between?(0, image.height - 1)

        n = ny * w + nx
        next if labels[n] >= 0 || image.alpha(nx, ny) < OPAQUE

        labels[n] = id
        stack << n
      end
    end
    blobs << pixels
  end
  [labels, blobs]
end

def find_figures(image, labels, blobs, rows)
  figures = blobs.each_with_index.max_by(COLUMNS * rows) { |pixels, _| pixels.size }
  grid = Array.new(rows) { Array.new(COLUMNS) }
  figures.each do |pixels, id|
    xs = pixels.map { |i| i % image.width }
    ys = pixels.map { |i| i / image.width }
    row = [ys.sum / ys.size * rows / image.height, rows - 1].min
    column = [xs.sum / xs.size * COLUMNS / image.width, COLUMNS - 1].min
    raise "two figures in cell #{row},#{column}" if grid[row][column]

    grid[row][column] = measure(image, labels, id, xs.minmax, ys.minmax)
  end
  raise 'a cell has no figure' if grid.flatten.include?(nil)

  grid
end

def measure(image, labels, id, (left, right), (top, bottom))
  head_bottom = top + ((bottom - top) * HEAD_SHARE_OF_HEIGHT).round
  weight = sum_x = 0
  (top..head_bottom).each do |y|
    (left..right).each do |x|
      next unless labels[y * image.width + x] == id

      a = image.alpha(x, y)
      weight += a
      sum_x += a * x
    end
  end
  Figure.new(id, left - EDGE_REACH, right + EDGE_REACH, top - EDGE_REACH, bottom, sum_x.to_f / weight)
end

def belongs?(image, labels, figure, x, y)
  return false unless x.between?(0, image.width - 1) && y.between?(0, image.height - 1)

  label = labels[y * image.width + x]
  return label == figure.id if label >= 0
  return false if image.alpha(x, y).zero?

  (-EDGE_REACH..EDGE_REACH).any? do |dy|
    (-EDGE_REACH..EDGE_REACH).any? do |dx|
      nx = x + dx
      ny = y + dy
      nx.between?(0, image.width - 1) && ny.between?(0, image.height - 1) &&
        labels[ny * image.width + nx] == figure.id
    end
  end
end

def place(image, labels, figure, side, feet_y)
  out = "\0".b * (side * side * 4)
  shift_x = (side / 2.0 - figure.head_x).round
  shift_y = feet_y - figure.bottom
  (figure.top..figure.bottom + EDGE_REACH).each do |y|
    (figure.left..figure.right).each do |x|
      next unless belongs?(image, labels, figure, x, y)

      tx = x + shift_x
      ty = y + shift_y
      raise 'figure does not fit its frame' unless tx.between?(0, side - 1) && ty.between?(0, side - 1)

      out.bytesplice((ty * side + tx) * 4, 4, image.rgba.byteslice((y * image.width + x) * 4, 4))
    end
  end
  out
end

def fit_scale(image, rows) = FIT_PIXELS.to_f / [image.width / COLUMNS, image.height / rows].max

def mean_height(figures) = figures.sum { |f| f.bottom - f.top }.to_f / figures.size

def figures_of(path, rows)
  image = read_png(path)
  labels, blobs = label_blobs(image)
  [image, labels, find_figures(image, labels, blobs, rows)]
end

def walk_height_in_game_pixels(turnaround)
  image, _, grid = figures_of(turnaround, TURNAROUND_DIRECTIONS.length)
  mean_height(grid.values_at(*WALK_ROWS).flatten) * fit_scale(image, TURNAROUND_DIRECTIONS.length)
end

source, out_dir, name, *rest = ARGV
if rest.first == '--size-of'
  turnaround, *directions = rest.drop(1)
  image, labels, grid = figures_of(source, directions.length)
  scale = walk_height_in_game_pixels(turnaround) / mean_height(grid.flatten)
else
  directions = TURNAROUND_DIRECTIONS
  image, labels, grid = figures_of(source, directions.length)
  scale = fit_scale(image, directions.length)
end
side = (FRAME_PIXELS / scale).round
feet_y = side - 1 - (FEET_MARGIN_PIXELS / scale).round

grid.each_with_index do |row, r|
  row.each_with_index do |figure, column|
    write_png(File.join(out_dir, "#{name}-#{directions[r]}-#{column}.png"), side, side,
              place(image, labels, figure, side, feet_y))
  end
end
