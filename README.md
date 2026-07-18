# Collection Tracker — Media Lookup App

Identify a **comic, book, film, TV show or video game** by scanning a barcode,
snapping a photo, or typing a search, and get back rich, normalised metadata.

See [`media-lookup-build-plan.md`](./media-lookup-build-plan.md) for the full
architecture and phased delivery plan. This repository is currently at the end
of **Phase 0 — Foundations**.

## Stack (confirmed)

| Concern | Choice |
|---|---|
| Backend | ASP.NET Core Web API (.NET 8), Dockerised for the Linux VPS |
| Frontend | Native app **and** a web front end (Phase 4) — the API stays client-agnostic |
| Store | MySQL (cache + saved collection) |
| Saved "my collection" | In v1 scope |
| Barcode scanning | `BarcodeDetector` + ZXing-JS fallback (Phase 4) |

## Architecture

Two stages, three input modes, one unified output schema:

```
INPUT ─┬─ barcode ─┐
       ├─ image ───┤──►  STAGE 1: IDENTIFY  ──►  {category, title, identifiers, confidence}
       └─ text ────┘         (resolvers)                        │
                                                                 ▼
                                                    STAGE 2: ENRICH
                                              (category metadata providers)
                                                                 │
                                                                 ▼
                                                    NORMALISER ──► MediaItem
```

Every external service sits behind an interface — category logic never calls a
vendor SDK directly.

## Projects

| Project | Responsibility |
|---|---|
| `src/MediaLookup.Domain` | `MediaItem` model, enums, and the three provider interfaces (`IMetadataProvider`, `IBarcodeResolver`, `IImageIdentifier`) + `IProviderNormaliser`, `IMediaLookupService` |
| `src/MediaLookup.Infrastructure` | Config/secrets registry, per-provider token-bucket rate limiter, cache skeleton, Phase 0 stub service |
| `src/MediaLookup.Api` | ASP.NET Core Web API exposing the §7 contract |
| `tests/MediaLookup.Tests` | xUnit tests: fixture-based normaliser harness, rate limiter, cache, provider registry, end-to-end API tests |

## API contract (§7)

```
GET  /api/search?category={cat}&q={query}          → MediaItem[]
GET  /api/lookup/barcode?code={digits}             → MediaItem[] (ranked by confidence)
POST /api/lookup/image        (multipart: image)   → MediaItem[] (ranked by confidence)
GET  /api/item/{internalId}                        → MediaItem (from cache)
GET  /health                                       → { "status": "ok" }
```

`category` is one of `book | film | tv | game | comic`. In Phase 0 every
endpoint returns deterministic **stub** `MediaItem`s (`"source": "stub"`) so the
full request pipeline can be exercised with no live provider keys.

## Running

Prerequisites: [.NET 8 SDK](https://dotnet.microsoft.com/download) (or Docker).

```bash
# Restore, build and test
dotnet test

# Run the API (Swagger UI at http://localhost:5xxx/swagger in Development)
dotnet run --project src/MediaLookup.Api

# Or the full stack (API + MySQL)
cp .env.example .env      # then fill in as you provision keys
docker compose up --build
```

For deploying to the Linux VPS (Docker Compose, HTTPS, updates), see
[`DEPLOYMENT.md`](./DEPLOYMENT.md).

### Example

```bash
curl "http://localhost:8080/api/search?q=dune&category=book"
curl "http://localhost:8080/api/lookup/barcode?code=9780441013593"
```

## Secrets

Provider credentials are **never committed**. Supply them via environment
variables (or a secret store) using the nested `Providers__<Name>__ApiKey`
convention — see [`.env.example`](./.env.example) and §8/§10 of the plan.

## Testing

Per §8, each provider response is captured as a fixture and its normaliser is
unit-tested against that fixture, so schema mapping is verified **offline with no
live keys**. `tests/MediaLookup.Tests/Fixtures` holds the captured payloads and
`NormaliserFixtureTests` demonstrates the harness. CI runs `dotnet test` on every
push (`.github/workflows/ci.yml`).

## Phase 0 status — complete

- [x] Repo scaffold, chosen stack, Docker setup
- [x] Config/secrets loader + provider key registry
- [x] `MediaItem` model + the three provider interfaces
- [x] §7 internal API contract with stub responses
- [x] Logging + per-provider rate-limiter + cache layer skeleton
- [x] Fixture-based test harness

**Acceptance:** endpoints return stubbed `MediaItem`s; tests run in CI with no
live keys. **Next:** Phase 1 — real text-search providers + normalisers.
