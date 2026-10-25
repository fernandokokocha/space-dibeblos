# frozen_string_literal: true

require "fileutils"
require "json"
require "securerandom"
require "socket"
require "time"

module DibeblosHQ
  MAX_BODY = 64 * 1024
  MAX_HEADERS = 16 * 1024
  RATE_LIMIT = 30
  RATE_WINDOW = 60 * 60

  Response = Data.define(:status, :headers, :body)

  class RateLimiter
    def initialize(limit: RATE_LIMIT, window: RATE_WINDOW, clock: -> { Time.now.to_f })
      @limit = limit
      @window = window
      @clock = clock
      @requests = {}
      @mutex = Mutex.new
    end

    def allow?(ip)
      now = @clock.call
      @mutex.synchronize do
        @requests.delete_if { |_address, times| times.empty? || times.last <= now - @window }
        recent = (@requests[ip] ||= [])
        recent.delete_if { |at| at <= now - @window }
        return false if recent.length >= @limit

        recent << now
        true
      end
    end
  end

  class App
    def initialize(api_key:, data_dir:, limiter: RateLimiter.new)
      @api_key = api_key.to_s
      @data_dir = data_dir
      @limiter = limiter
    end

    def call(method:, path:, headers: {}, body: "", ip: "unknown")
      return respond(204, "") if method == "OPTIONS" && path == "/runs"
      return respond(200, "up\n", "text/plain") if method == "GET" && path == "/up"
      return respond(404, error("not found")) unless method == "POST" && path == "/runs"
      return respond(429, error("rate limit exceeded")) unless @limiter.allow?(ip)
      return respond(401, error("wrong API key")) unless secure_equal(headers["x-dibeblos-key"].to_s, @api_key)
      return respond(413, error("body is larger than 64 KB")) if body.bytesize > MAX_BODY
      unless headers["content-type"].to_s.downcase.start_with?("application/json")
        return respond(415, error("content type must be application/json"))
      end

      run = parse_run(body)
      return respond(422, error("body is not a run JSON")) unless run

      store(run)
      respond(201, JSON.generate(stored: true))
    rescue SystemCallError => exception
      warn "Could not store run: #{exception.class}: #{exception.message}"
      respond(500, error("could not store run"))
    end

    private

    def parse_run(body)
      run = JSON.parse(body)
      return unless run.is_a?(Hash)
      return unless iso8601?(run["ended"])
      return unless nonempty_string?(run["klass"])
      return unless run["items"].is_a?(Array) && !run["items"].empty?
      return unless run["items"].all? { |item| nonempty_string?(item) }
      return unless %w[level secondsSurvived upgradesGathered].all? do |key|
        run[key].is_a?(Integer) && run[key] >= 0
      end
      return unless run["success"] == true || run["success"] == false
      return unless nonempty_string?(run["killedBy"])
      return unless run["playerId"].is_a?(String) && run["playerId"].match?(/\A[0-9a-f]{32}\z/i)
      return unless run["build"].is_a?(Hash)
      return unless nonempty_string?(run.dig("build", "version"))
      return unless nonempty_string?(run.dig("build", "commit"))
      return unless run["telemetry"].is_a?(Hash) && run.dig("telemetry", "version").is_a?(Integer)

      run
    rescue JSON::ParserError
      nil
    end

    def store(run)
      FileUtils.mkdir_p(@data_dir)
      stem = "#{Time.now.utc.strftime('%Y%m%dT%H%M%S.%6NZ')}-#{SecureRandom.hex(8)}"
      final_path = File.join(@data_dir, "#{stem}.json")
      temporary_path = File.join(@data_dir, ".#{stem}.tmp")
      File.write(temporary_path, JSON.pretty_generate(run) + "\n", mode: "wx")
      File.rename(temporary_path, final_path)
    ensure
      File.delete(temporary_path) if temporary_path && File.exist?(temporary_path)
    end

    def iso8601?(value)
      value.is_a?(String) && Time.iso8601(value)
    rescue ArgumentError
      false
    end

    def nonempty_string?(value)
      value.is_a?(String) && !value.strip.empty?
    end

    def secure_equal(left, right)
      return false if left.empty? || left.bytesize != right.bytesize

      difference = 0
      left.bytes.zip(right.bytes) { |a, b| difference |= a ^ b }
      difference.zero?
    end

    def error(message)
      JSON.generate(error: message)
    end

    def respond(status, body, content_type = "application/json")
      Response.new(status, {
        "Content-Type" => content_type,
        "Access-Control-Allow-Origin" => "*",
        "Access-Control-Allow-Methods" => "POST, OPTIONS",
        "Access-Control-Allow-Headers" => "Content-Type, X-Dibeblos-Key",
        "Vary" => "Origin"
      }, body)
    end
  end

  class Server
    STATUS_TEXT = {
      200 => "OK", 201 => "Created", 204 => "No Content", 400 => "Bad Request",
      401 => "Unauthorized", 404 => "Not Found", 413 => "Payload Too Large",
      415 => "Unsupported Media Type", 422 => "Unprocessable Content",
      429 => "Too Many Requests", 500 => "Internal Server Error"
    }.freeze

    def initialize(app, port: 80, workers: 4)
      @app = app
      @socket = TCPServer.new("0.0.0.0", port)
      @connections = SizedQueue.new(workers * 2)
      workers.times { Thread.new { work } }
    end

    def start
      warn "Dibeblos Headquarter listening on #{@socket.local_address.ip_port}"
      loop { @connections.push(@socket.accept) }
    end

    private

    def work
      loop do
        socket = @connections.pop
        begin
          handle(socket)
        rescue StandardError => exception
          warn "Request failed: #{exception.class}: #{exception.message}"
        ensure
          socket.close
        end
      end
    end

    def handle(socket)
      head, remainder = read_headers(socket)
      return write(socket, simple_response(400, "bad request")) unless head

      request_line, *header_lines = head.split("\r\n")
      method, path, = request_line.to_s.split(" ", 3)
      headers = header_lines.to_h do |line|
        name, value = line.split(":", 2)
        [name.to_s.downcase, value.to_s.strip]
      end
      if headers["transfer-encoding"].to_s.downcase.split(",").map(&:strip).include?("chunked")
        body = read_chunked_body(socket, remainder)
        return write(socket, simple_response(413, "body is larger than 64 KB")) if body == :too_large
        return write(socket, simple_response(400, "incomplete body")) unless body
      else
        length = Integer(headers.fetch("content-length", "0"), 10)
        return write(socket, simple_response(413, "body is larger than 64 KB")) if length > MAX_BODY

        body = remainder
        while body.bytesize < length
          chunk = read_more(socket, [length - body.bytesize, 16_384].min)
          break unless chunk
          body << chunk
        end
        return write(socket, simple_response(400, "incomplete body")) unless body.bytesize == length
      end

      forwarded = headers["x-forwarded-for"].to_s.split(",").first&.strip
      ip = forwarded.nil? || forwarded.empty? ? socket.peeraddr[3] : forwarded
      response = @app.call(method: method, path: path, headers: headers, body: body, ip: ip)
      write(socket, response)
    rescue ArgumentError
      write(socket, simple_response(400, "bad content length"))
    end

    def read_headers(socket)
      buffer = +""
      until (boundary = buffer.index("\r\n\r\n"))
        return unless IO.select([socket], nil, nil, 5)
        chunk = socket.readpartial(4096)
        buffer << chunk
        return if buffer.bytesize > MAX_HEADERS
      end
      [buffer.byteslice(0, boundary), buffer.byteslice(boundary + 4..)]
    rescue EOFError
      nil
    end

    def read_chunked_body(socket, buffer)
      body = +""
      loop do
        until (line_end = buffer.index("\r\n"))
          chunk = read_more(socket, 4096)
          return unless chunk
          buffer << chunk
        end
        size_line = buffer.slice!(0, line_end + 2).delete_suffix("\r\n")
        size = Integer(size_line.split(";", 2).first, 16)
        return body if size.zero?
        return :too_large if body.bytesize + size > MAX_BODY

        while buffer.bytesize < size + 2
          chunk = read_more(socket, [size + 2 - buffer.bytesize, 16_384].min)
          return unless chunk
          buffer << chunk
        end
        return unless buffer.byteslice(size, 2) == "\r\n"

        body << buffer.slice!(0, size)
        buffer.slice!(0, 2)
      end
    end

    def read_more(socket, maximum)
      return unless IO.select([socket], nil, nil, 5)
      socket.readpartial(maximum)
    rescue EOFError
      nil
    end

    def simple_response(status, message)
      Response.new(status, { "Content-Type" => "application/json", "Access-Control-Allow-Origin" => "*" },
        JSON.generate(error: message))
    end

    def write(socket, response)
      body = response.status == 204 ? "" : response.body.to_s
      headers = response.headers.merge("Content-Length" => body.bytesize.to_s, "Connection" => "close")
      socket.write("HTTP/1.1 #{response.status} #{STATUS_TEXT.fetch(response.status)}\r\n")
      headers.each { |name, value| socket.write("#{name}: #{value}\r\n") }
      socket.write("\r\n#{body}")
    end
  end
end

if $PROGRAM_NAME == __FILE__
  key = ENV.fetch("DIBEBLOS_API_KEY")
  abort "DIBEBLOS_API_KEY must not be empty" if key.empty?
  data_dir = ENV.fetch("DATA_DIR", "/data")
  port = Integer(ENV.fetch("PORT", "80"), 10)
  app = DibeblosHQ::App.new(api_key: key, data_dir: data_dir)
  DibeblosHQ::Server.new(app, port: port).start
end
