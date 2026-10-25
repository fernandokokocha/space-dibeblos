# Dibeblos Headquarter

This is the tiny, standard-library-only Ruby receiver for Space Dibeblos run JSON. It stores one
pretty-printed JSON document per run in `/data`. Kamal mounts the host's `/dibeblos-hq` there.

## First deployment

Run all Kamal commands from this `Server/` directory. Docker Hub must already have a repository
named `bartoszkrajka/dibeblos-hq` (it may be private).

1. Put both secrets in your shell, using the same shared key compiled into
   `Assets/Project/Code/RunSubmission.cs`:

       export KAMAL_REGISTRY_PASSWORD='your Docker Hub token'
       export DIBEBLOS_API_KEY='dibeblos-friends-7a3f4c9e1d826b50'

2. Create `Server/.kamal/secrets` (it is ignored by Kamal's standard setup) with:

       mkdir -p .kamal

   Then put this in `.kamal/secrets`:

       KAMAL_REGISTRY_PASSWORD=$KAMAL_REGISTRY_PASSWORD
       DIBEBLOS_API_KEY=$DIBEBLOS_API_KEY

3. Check the resolved config before touching the server:

       kamal config

   It should show service `dibeblos-hq`, image `bartoszkrajka/dibeblos-hq`, host
   `izabela163.mikrus.xyz`, SSH port `10163`, proxy host `dibeblos.mikrus.dev`, proxy SSL off,
   app port 80, and the `/dibeblos-hq:/data` volume. The service name gives this app its own Kamal
   containers while the already-running shared kamal-proxy keeps routing papi independently.

4. Deploy:

       kamal setup

   Later updates use `kamal deploy`. Do not run `kamal proxy reboot`; the proxy is shared with papi.

## Check it

Health check through Mikrus TLS termination:

    curl -i https://dibeblos.mikrus.dev/up

CORS preflight:

    curl -i -X OPTIONS https://dibeblos.mikrus.dev/runs \
      -H 'Origin: https://play.unity.com' \
      -H 'Access-Control-Request-Method: POST' \
      -H 'Access-Control-Request-Headers: content-type,x-dibeblos-key'

Send a representative run:

    curl -i https://dibeblos.mikrus.dev/runs \
      -H 'Content-Type: application/json' \
      -H "X-Dibeblos-Key: $DIBEBLOS_API_KEY" \
      --data '{"ended":"2026-10-25T12:34:56Z","klass":"Druid","items":["Dog Launcher"],"level":12,"secondsSurvived":345,"upgradesGathered":4,"success":false,"killedBy":"Gravity Goon","playerId":"0123456789abcdef0123456789abcdef","build":{"version":"0.8.0","commit":"95e20a71a193ab0824bad5d8b334cb73bcbb8d99","calibrationHash":""},"telemetry":{"version":1}}'

The response is `201 Created`. On the server, the new file appears under `/dibeblos-hq`.

## Local Docker and editor check

From `Server/`:

    docker build -t dibeblos-hq-local .
    mkdir -p tmp/runs
    docker run --rm -p 9292:80 \
      -e DIBEBLOS_API_KEY='dibeblos-friends-7a3f4c9e1d826b50' \
      -v "$PWD/tmp/runs:/data" dibeblos-hq-local

Temporarily change `RunSubmissionConfig.Endpoint` in
`Assets/Project/Code/RunSubmission.cs` to `http://localhost:9292/runs`, enter Play mode, and finish a
run. The summary should gain “Run sent to Dibeblos Headquarter”, and a JSON file should appear in
`Server/tmp/runs/`. Restore the production URL before committing or publishing. If the container is
down, finishing remains immediate; that run is retained and is sent before the new run next time a
run ends.

Run the server tests without Docker using `ruby test_app.rb`.

## Download stored runs

From anywhere in the repository:

    Server/download_runs.sh

The script uses SSH port 10163 and refreshes the stored JSON files in the gitignored
`Design/Telemetry/runs/` directory.
