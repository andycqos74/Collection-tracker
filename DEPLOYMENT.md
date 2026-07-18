# Deployment

How to deploy the Media Lookup API to a Linux VPS with Docker Compose.

> **Note:** ASP.NET Core (.NET 8) is fully cross-platform and officially supported
> on Linux — the runtime image used here (`mcr.microsoft.com/dotnet/aspnet:8.0`)
> is Microsoft's Linux image. Linux + Docker is the cheapest, lightest, most
> conventional target; the same code and compose file also run on Windows or a
> managed container platform if you prefer.

> **Phase status:** deploying the current branch gives you the **Phase 0 stub
> API** — endpoints respond with placeholder `MediaItem`s (`"source":"stub"`).
> This proves the deploy pipeline and infrastructure; real provider data arrives
> in Phase 1.

---

## Prerequisites (on the VPS)

Docker Engine + the Compose plugin:

```bash
docker --version && docker compose version   # both must exist
```

Install Docker first if either is missing (see https://docs.docker.com/engine/install/).

---

## Step 1 — Get the code

```bash
git clone https://github.com/andycqos74/Collection-tracker.git
cd Collection-tracker
git checkout main            # or the feature branch before it is merged
```

## Step 2 — Create the `.env` file (never committed)

```bash
cp .env.example .env
nano .env
```

For Phase 0 you only need the database passwords — provider keys can stay blank
until Phase 1:

```
MYSQL_ROOT_PASSWORD=<strong-root-password>
MYSQL_APP_PASSWORD=<strong-app-password>
```

`docker-compose.yml` injects `MYSQL_APP_PASSWORD` into the API's
`ConnectionStrings__MediaLookupDb` automatically.

## Step 3 — Build and start (API + MySQL)

```bash
docker compose up -d --build
```

This builds the multi-stage image (SDK → publish → `aspnet:8.0` runtime), starts
MySQL with a healthcheck, and starts the API on **:8080** once the DB is healthy.

## Step 4 — Verify

```bash
docker compose ps                       # api running, db healthy
curl http://localhost:8080/health       # {"status":"ok"}
curl "http://localhost:8080/api/search?q=dune&category=book"
curl "http://localhost:8080/api/lookup/barcode?code=9780441013593"
```

(Phase 0 returns placeholder items with `"source":"stub"` — that is expected.)

## Step 5 — Manage / update

```bash
docker compose logs -f api     # follow logs (shows which provider served each result)
docker compose restart api     # restart after config changes
docker compose down            # stop (add -v to also drop the MySQL volume)

git pull && docker compose up -d --build   # deploy a new version
```

---

## Step 6 — HTTPS for production

The container serves plain HTTP on `:8080`. Terminate TLS in front of it with a
reverse proxy. [Caddy](https://caddyserver.com/) is simplest — it auto-provisions
Let's Encrypt certificates. `/etc/caddy/Caddyfile`:

```
media.yourdomain.com {
    reverse_proxy localhost:8080
}
```

Then expose only ports 80/443 publicly and remove (or bind to `127.0.0.1`) the
`8080` and `3306` host port mappings in `docker-compose.yml`, so the API and
database are not reachable directly from the internet.

---

## Alternative: single container, external MySQL

If you already run MySQL elsewhere, skip the `db` service and run just the API
image:

```bash
docker build -t medialookup-api .
docker run -d -p 8080:8080 \
  -e ASPNETCORE_ENVIRONMENT=Production \
  -e "ConnectionStrings__MediaLookupDb=Server=<host>;Port=3306;Database=medialookup;User=<u>;Password=<p>;" \
  --env-file .env \
  --name medialookup-api medialookup-api
```

---

## Alternative: run without Docker

On a host with the [.NET 8 runtime](https://dotnet.microsoft.com/download) installed:

```bash
dotnet publish src/MediaLookup.Api/MediaLookup.Api.csproj -c Release -o ./publish
ASPNETCORE_URLS=http://0.0.0.0:8080 dotnet ./publish/MediaLookup.Api.dll
```

Run it under a process manager (e.g. a `systemd` unit) so it restarts on failure
and boot, and put the same reverse proxy in front for TLS.

---

## Configuration reference

- **Provider secrets** use the nested env-var convention
  `Providers__<Name>__ApiKey` (e.g. `Providers__Tmdb__ApiKey`); OAuth providers
  add `__ClientId` / `__ClientSecret`. All are listed in
  [`.env.example`](./.env.example) and §10 of the build plan. The
  `ProviderKeyRegistry` logs which providers are configured at startup and which
  are not.
- **Ports:** API `8080`, MySQL `3306`. Change the left side of the `ports:`
  mappings in `docker-compose.yml` to remap on the host.
- **Environment:** set `ASPNETCORE_ENVIRONMENT=Production` in production (the
  compose file already does). Swagger UI is served only in `Development`.
