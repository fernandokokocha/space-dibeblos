require 'json'
require_relative 'calc'

def numeric_paths(value, prefix = '', result = [])
  case value
  when Hash
    value.each { |key, child| numeric_paths(child, [prefix, key].reject(&:empty?).join('.'), result) }
  when Array
    value.each_with_index { |child, index| numeric_paths(child, [prefix, index.to_s].reject(&:empty?).join('.'), result) }
  when Numeric
    result << prefix unless prefix.start_with?('balanceTargets')
  end
  result
end

def at(root, path)
  path.split('.').reduce(root) { |value, key| value.is_a?(Array) ? value[key.to_i] : value[key] }
end

def put(root, path, replacement)
  keys = path.split('.')
  final = keys.pop
  parent = keys.reduce(root) { |value, key| value.is_a?(Array) ? value[key.to_i] : value[key] }
  parent.is_a?(Array) ? parent[final.to_i] = replacement : parent[final] = replacement
end

def vector(raw)
  model = Calc::Model.new(raw)
  model.all_runs.values.flat_map do |pickers|
    pickers.values.flat_map do |points|
      samples = [59, 179, 299, 479, 599].map { |i| points[i] }
      samples.flat_map { |p| [p[:level], p[:crowd][:typical], p[:crowd][:typical] / p[:supply]] } +
        [model.data[:events].find { |event| event[:boss] }[:mob][:hp] / points.last[:single]]
    end
  end
end

raw = JSON.parse(File.read(GameData::FILE))
baseline = vector(raw)
scores = numeric_paths(raw).filter_map do |path|
  value = at(raw, path)
  next if value.zero?
  changed = Marshal.load(Marshal.dump(raw))
  put(changed, path, value * 1.1)
  begin
    candidate = vector(changed)
  rescue StandardError
    next
  end
  score = Math.sqrt(candidate.zip(baseline).sum { |a, b| ((a - b) / [b.abs, 0.01].max)**2 } / baseline.length)
  [path, score]
end

scores.sort_by { |_, score| -score }.each { |path, score| puts format('%-42s %.4f', path, score) }
