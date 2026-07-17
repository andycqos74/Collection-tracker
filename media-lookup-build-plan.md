# Media Lookup App — Build Plan

**Working title:** _[TBD]_
**Scope (v1):** Comics · Books · Films · TV shows · Video games
**Deferred to a later phase:** Star Wars toys & replica models (3D object recognition — see Phase 5)
**Lookup modes:** barcode scan · image/photo · text search
**Audience for this doc:** Claude Code (execute phase by phase, tick the task lists, meet the acceptance criteria)

---

## 1. Goal

A single app where a user can identify a comic, book, film, TV show or video game by **scanning a barcode**, **taking/selecting a photo**, or **typing a search**, and get back rich, normalised metadata (title, creators, release date, cover, description, identifiers, external links).

The hard architectural truth this plan is built around: **only books have a barcode that is also the catalogue ID (ISBN).** Everything else needs a two-stage pipeline — resolve the input to a clean title/identifier first, then enrich it. Image lookup is really "identify → then run the text/enrich path."

---

## 2. Core architecture

Two stages, three input modes, one unified output schema.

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

Design rules:

- **Provider abstraction.** Every external service sits behind an interface (`IMetadataProvider`, `IBarcodeResolver`, `IImageIdentifier`). Category logic never calls a vendor SDK directly.
- **Fallback cascades.** Each category has a primary provider and one or more fallbacks. If the primary misses or is rate-limited, fall through.
- **Single normaliser.** Every provider response maps to one `MediaItem` schema. The app UI only ever sees `MediaItem`.
- **Everything cached by identifier.** Respect provider rate limits and terms (see §8).

---

## 3. Unified data model

One schema for all five categories.

```jsonc
MediaItem {
  "internalId": "uuid",
  "category": "book | film | tv | game | comic",
  "title": "string",
  "sortTitle": "string",
  "subtitle": "string|null",          // e.g. comic issue, edition
  "series": "string|null",
  "seriesPosition": "number|null",    // issue #, season, volume
  "creators": [ { "role": "author|director|developer|writer|artist|studio", "name": "string" } ],
  "publisher": "string|null",         // publisher / studio / label
  "releaseDate": "ISO8601|null",
  "year": "number|null",
  "identifiers": {                     // whatever we resolved
    "isbn13": "string|null",
    "isbn10": "string|null",
    "upc": "string|null",
    "ean": "string|null",
    "tmdbId": "string|null",
    "imdbId": "string|null",
    "tvmazeId": "string|null",
    "igdbId": "string|null",
    "rawgId": "string|null",
    "comicVineId": "string|null"
  },
  "coverImageUrl": "string|null",
  "description": "string|null",
  "genres": ["string"],
  "externalUrls": [ { "source": "string", "url": "string" } ],
  "source": "string",                  // which provider produced this record
  "confidence": "number",              // 0–1, for image/barcode-resolved results
  "rawProviderPayload": { }            // keep the original for debugging/enrichment
}
```

---

## 4. Provider map

All free-tier-viable unless marked. Cost is acceptable where it buys capability.

| Category | Primary | Fallback / supplement | Auth | Notable limits |
|---|---|---|---|---|
| **Books** | Google Books API | Open Library (covers + fallback); ISBNdb _(paid, richer)_ | API key (Google); none (Open Library); key (ISBNdb) | Google generous; ISBNdb ~1 req/s |
| **Film** | TMDB | OMDb (ratings/fallback) | API key both | TMDB ~40 req/10s; OMDb 1,000/day free |
| **TV** | TVmaze | TMDB (fallback) | **none** (TVmaze keyless) | TVmaze rate-limited but keyless |
| **Games** | IGDB | RAWG (breadth/fallback) | IGDB via **Twitch OAuth**; RAWG key | IGDB 4 req/s free |
| **Comics** | Comic Vine | Metron (fallback); Marvel API (Marvel-only supplement) | API key each | Comic Vine per-key throttling |
| **Barcode → product** (non-book) | UPCitemdb | eBay Browse API (GTIN lookup) | key/trial; eBay OAuth | UPCitemdb free ~100/day |
| **Image identify** | Vision LLM (Anthropic Messages API) | Ximilar _(comics, paid)_; Google Lens via SerpApi | API keys | SerpApi free 100/mo |
| **Cover → text (OCR)** | On-device (browser `BarcodeDetector`/ML Kit) | Google Cloud Vision OCR | none / GCP key | Cloud Vision 1,000 units/mo free |

---

## 5. Lookup flows

### 5a. Barcode
```
scan → get digits
 ├─ EAN-13 starts 978/979  OR valid ISBN-10  → treat as BOOK
 │      → Google Books by ISBN → (miss) → Open Library by ISBN
 └─ otherwise UPC/EAN (product barcode)
        → resolve to a title string:  UPCitemdb  → (miss) → eBay Browse by GTIN
        → classify category (heuristic keywords, else Vision-LLM/ text-classifier)
        → run §5b text search against that category's provider
```
Note: product-barcode titles are messy ("BLU-RAY Blade Runner Final Cut 2-Disc"). Add a title-clean step before the enrich search.

### 5b. Text
```
query (+ optional category selector; if none, fan out across categories)
 → category provider search → rank candidates → enrich top match(es) → MediaItem[]
```

### 5c. Image
```
photo
 ├─ if user tags it as a COMIC → Ximilar collectibles recognition (returns clean metadata)
 └─ else → Vision LLM (Anthropic Messages API):
        prompt → {category, title, creators?, year?, identifiers?, confidence} as strict JSON
        → route that into §5b enrich path
 Optional fallbacks: Google Lens (SerpApi) exact_matches/products; OCR-then-text.
```
The Vision-LLM step doubles as the normaliser for image input: it outputs the clean structured object the enrich path expects.

---

## 6. Recommended stack & decisions to confirm

**Confirmed decisions (2026-07-17):**
- **Backend:** ASP.NET Core Web API (.NET). Runs in Docker on the existing Linux VPS. Exposes the internal contract in §7.
- **Frontend:** Native app **and** a web front end (the §7 API stays client-agnostic to serve both).
- **Store:** MySQL for cache + saved user collection.
- **Barcode scanning:** `BarcodeDetector` (Chromium) with **ZXing-JS** fallback for unsupported browsers.
- **Saved "my collection":** in v1 scope.

---

## 7. Internal API contract

Keep the app decoupled from providers behind these endpoints:

```
GET  /api/search?category={cat}&q={query}          → MediaItem[]
GET  /api/lookup/barcode?code={digits}             → MediaItem[] (0–n, ranked by confidence)
POST /api/lookup/image        (multipart: image)   → MediaItem[] (ranked by confidence)
GET  /api/item/{internalId}                        → MediaItem (from cache)
```
Every provider integration must produce `MediaItem`; the frontend consumes only this contract.

---

## 8. Cross-cutting concerns (apply in every phase)

- **Secrets/config:** `.env` / secret store, one key set per provider. OAuth flows needed for **IGDB (via Twitch)** and **eBay**. Never commit keys.
- **Rate limiting & resilience:** per-provider token-bucket limiter + exponential backoff; on limit/error, fall through to the fallback provider. Log which provider served each result.
- **Caching:** cache by identifier (ISBN/UPC/provider-ID) and by normalised query. Respect terms — some providers prohibit permanent bulk storage; cache normalised `MediaItem` + TTL, keep `rawProviderPayload` only for debugging.
- **Attribution / ToS:** honour required attribution (TMDB, IGDB/Twitch, Comic Vine). Add an "About / data sources" screen. Confirm commercial-use terms before shipping (TMDB has separate commercial licensing).
- **Confidence scoring:** barcode-direct = high; text exact-match = high; image/LLM = model-reported confidence. Surface it in the UI for ambiguous results.
- **Error handling:** graceful degradation — a dead provider must never break the request; return best-available + a `source` note.
- **Testing:** capture a fixture response per provider; unit-test each normaliser against fixtures so schema mapping is verified offline (no live keys needed in CI).

---

## 9. Phased delivery

### Phase 0 — Foundations
- [x] Repo scaffold, chosen stack, Docker setup for the VPS
- [x] Config/secrets loader; provider key registry
- [x] Define `MediaItem` model + the three provider interfaces
- [x] Implement the §7 internal API contract with stub responses
- [x] Logging + per-provider rate-limiter + cache layer skeleton
- [x] Fixture-based test harness
- **Acceptance:** endpoints return stubbed `MediaItem`s; tests run in CI with no live keys.

### Phase 1 — Text search (proves the enrich layer)
- [ ] Implement `IMetadataProvider` for: Google Books, TMDB, TVmaze, IGDB, Comic Vine
- [ ] Add one fallback each: Open Library, OMDb, (TMDB for TV), RAWG, Metron
- [ ] Wire `/api/search` with category routing + fallback cascade
- [ ] Normalisers + fixture tests for all providers
- [ ] Caching on query + identifier
- **Acceptance:** text search returns correct normalised results across all 5 categories; fallbacks trigger when primary is forced to fail.

### Phase 2 — Barcode
- [ ] ISBN detection (978/979 prefix, ISBN-10 checksum) → direct book path
- [ ] UPC/EAN resolver: UPCitemdb → eBay Browse (GTIN) fallback
- [ ] Category classifier + title-clean step for messy product titles
- [ ] Route resolved title into Phase 1 enrich path
- [ ] Wire `/api/lookup/barcode`
- **Acceptance:** ISBN barcode returns the book directly; a DVD/game/comic UPC resolves → classifies → enriches to the right `MediaItem`.

### Phase 3 — Image identify
- [ ] Vision-LLM identifier via Anthropic Messages API (`POST /v1/messages`, a current Claude vision model — e.g. Claude Haiku 4.5 for cost or Sonnet 5 for accuracy; **verify current model list at docs.claude.com**). Strict-JSON prompt → `{category, title, ..., confidence}`
- [ ] Ximilar integration for comic photos (paid, optional toggle)
- [ ] Google Lens via SerpApi for general exact-match (optional)
- [ ] OCR-then-text fallback (browser/ML Kit, else Cloud Vision)
- [ ] Route identifier output into the enrich path; wire `POST /api/lookup/image`
- **Acceptance:** a photo of a book/DVD/game/comic cover is identified and enriched to a `MediaItem` with a confidence score; comic path can be routed to Ximilar.

### Phase 4 — Frontend / app
- [ ] Camera capture + barcode scanner (`BarcodeDetector` + ZXing-JS fallback)
- [ ] Search UI, results list, item detail view (cover, creators, description, external links)
- [ ] "Data sources / attribution" screen
- [ ] Saved collection persisted to DB (in v1 scope)
- **Acceptance:** end-to-end on a phone — scan, snap and search all return usable results.

### Phase 5 — Future
- [ ] **Star Wars toys & replica models (3D):** no turnkey API exists. Build a Vision-LLM identify step (character/line level) + eBay Browse image search for match+price; barcode while boxed as the reliable shortcut. For exact variant ID, build a **multi-angle reference embedding index** (CLIP or fine-tuned) per line in a vector DB (Qdrant/Pinecone/Weaviate/Marqo). Set expectations: line-level easy, exact SKU/variant hard.
- [ ] **"Browse & compare against my own library":** index own cover/reference images as embeddings → nearest-neighbour visual search in-app.

---

## 10. Keys / accounts to provision

- [ ] Google Books API key
- [ ] TMDB API key (check commercial terms)
- [ ] OMDb API key
- [ ] Twitch dev app (for IGDB OAuth)
- [ ] RAWG API key
- [ ] Comic Vine API key
- [ ] Metron account
- [ ] Marvel developer keys (optional)
- [ ] UPCitemdb account
- [ ] eBay developer account (Browse API OAuth)
- [ ] Anthropic API key (image identify)
- [ ] Ximilar account (optional, paid — comics)
- [ ] SerpApi key (optional — Google Lens)
- [ ] Google Cloud Vision (optional — OCR fallback)

---

## 11. Claude Code kickoff

Suggested first instruction to Claude Code:

> "Read `media-lookup-build-plan.md`. Confirm the stack decisions in §6, then execute Phase 0: scaffold the repo, define the `MediaItem` model and the three provider interfaces, stub the §7 endpoints, and set up the fixture test harness and rate-limiter/cache skeletons. Stop at the Phase 0 acceptance criteria for review before Phase 1."

Build one phase at a time; each phase's acceptance criteria is the gate to the next.
