# frozen_string_literal: true

require "minitest/autorun"
require "tmpdir"
require_relative "app"

class DibeblosHQTest < Minitest::Test
  KEY = "test-secret"

  def setup
    @directory = Dir.mktmpdir
    @app = DibeblosHQ::App.new(api_key: KEY, data_dir: @directory)
  end

  def teardown
    FileUtils.remove_entry(@directory)
  end

  def test_accepts_and_stores_a_run
    response = post(valid_run)

    assert_equal 201, response.status
    files = Dir[File.join(@directory, "*.json")]
    assert_equal 1, files.length
    assert_equal "Druid", JSON.parse(File.read(files.first))["klass"]
  end

  def test_rejects_missing_or_wrong_key
    assert_equal 401, post(valid_run, key: nil).status
    assert_equal 401, post(valid_run, key: "space-intruder").status
    assert_empty Dir[File.join(@directory, "*.json")]
  end

  def test_rejects_body_over_64_kilobytes
    assert_equal 413, post("x" * (DibeblosHQ::MAX_BODY + 1)).status
  end

  def test_rejects_malformed_and_non_run_json
    assert_equal 422, post("not json").status
    assert_equal 422, post(JSON.generate(telemetry: { version: 1 })).status
  end

  def test_limits_each_ip_to_30_requests_per_hour
    now = 1000.0
    limiter = DibeblosHQ::RateLimiter.new(clock: -> { now })
    app = DibeblosHQ::App.new(api_key: KEY, data_dir: @directory, limiter: limiter)
    30.times { assert_equal 422, post("{}", app: app).status }

    assert_equal 429, post(valid_run, app: app).status
    now += DibeblosHQ::RATE_WINDOW + 1
    assert_equal 201, post(valid_run, app: app).status
  end

  def test_preflight_has_cors_headers_and_needs_no_key
    response = @app.call(method: "OPTIONS", path: "/runs", ip: "127.0.0.1")

    assert_equal 204, response.status
    assert_equal "*", response.headers["Access-Control-Allow-Origin"]
    assert_includes response.headers["Access-Control-Allow-Headers"], "X-Dibeblos-Key"
  end

  def test_health_check
    assert_equal 200, @app.call(method: "GET", path: "/up").status
  end

  private

  def post(body, key: KEY, app: @app)
    app.call(method: "POST", path: "/runs", ip: "192.0.2.10",
      headers: { "x-dibeblos-key" => key, "content-type" => "application/json" }, body: body)
  end

  def valid_run
    JSON.generate(
      ended: "2026-10-25T12:34:56Z",
      klass: "Druid",
      items: ["Dog Launcher"],
      level: 12,
      secondsSurvived: 345,
      upgradesGathered: 4,
      success: false,
      killedBy: "Gravity Goon",
      playerId: "0123456789abcdef0123456789abcdef",
      build: { version: "0.8.0", commit: "95e20a71a193ab0824bad5d8b334cb73bcbb8d99" },
      telemetry: { version: 1 }
    )
  end
end
