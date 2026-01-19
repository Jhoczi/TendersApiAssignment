# Tenders API Assignment

REST API application that provides access to tender data available in **tenders.guru** with additional filtering, sorting and **pagination**.

Upstream source: https://tenders.guru/pl/api

---

### Functional requirements

- Retrieve tenders → `GET /api/tenders`
- Filter tenders by **price (EUR)** → `minPriceEur`, `maxPriceEur`
- Retrieve tenders **ordered by price (EUR)** → `sortBy=PriceEur`
- Filter tenders by **date** → `dateFrom`, `dateTo`
- Retrieve tenders **ordered by date** → `sortBy=Date`
- Retrieve tenders **won by supplier ID** → `GET /api/suppliers/{supplierId}/won-tenders`
- Retrieve tender by **ID** → `GET /api/tenders/{id}` (paged response)

---

## What is delivered

This repository contains a small system composed of:

- **TendersApiAssignment.Worker** — background service that imports tenders from `tenders.guru` (**limited to first 100 pages**).
- **TendersApiAssignment.Api** — REST API for querying imported tenders.
- **PostgreSQL** — local database (Docker container).

The API does **not** query tenders.guru on each request — it queries the local PostgreSQL database populated by the worker.

---

## Design notes & decisions (why it looks like this)

### 1) IDs: `ExternalId` as `int`

Upstream tender ID is a string, but in practice it’s numeric (e.g. `"586948"`).
To keep the DB + queries efficient, I store it as `int`:

- DB: `TenderEntity.Id` (technical PK) + `TenderEntity.ExternalId` (**unique**, indexed)
- API: uses **ExternalId** as public `Id` (routes + JSON)

### 2) Enums shown as **strings** in Swagger/JSON

Enums are serialized as strings (instead of ints) for readability and better Swagger UX.

### 5) Validation with FluentValidation (no hidden “clamps”)

Instead of silently clamping invalid values (e.g., `Math.Clamp`), parameters are validated:

- `pageNumber >= 1`
- `1 <= pageSize <= 100`
- `dateFrom <= dateTo` (when both provided)
- `minPriceEur <= maxPriceEur` (when both provided)

Invalid requests return **HTTP 400+** with validation details.

### 6) Importer separated from read API

Read API stays deterministic and fast.
The worker handles upstream interaction, batching, retries (per-page safe fetch), and persistence.

---

## Quick start (Docker Compose)

> Recommended way to run the whole solution.

From repository root:

```bash
docker compose -f ./scripts/docker-compose.assignment.yml up --build
```

After containers start:

- API: `http://localhost:8080`
- Swagger UI: `http://localhost:8080/swagger`

### Stop

```bash
docker compose -f ./scripts/docker-compose.assignment.yml down
```

### Reset database

```bash
docker compose -f ./scripts/docker-compose.assignment.yml down -v
```

---

## Configuration

Docker Compose passes configuration via environment variables.

### Worker import limits

- `TenderImport__MaxPages` — **100** (requirement)
- `TenderImport__BatchSize` — default 10
- `TenderImport__DelayBetweenBatchesMs` — default 2000

### Worker schedule

- `WorkerSettings__ImportIntervalHours` — import interval (hours)

> Note: Worker uses `PeriodicTimer`, so extremely large values may overflow `TimeSpan` (keep it reasonable).

### Upstream API settings

- `TendersGuru__BaseUrl` — `https://tenders.guru/api/pl/`
- `TendersGuru__TimeoutSeconds` — default 180

---

## API endpoints

Base URL: `http://localhost:8080`

### 1) List tenders (filtering/sorting/pagination)

`GET /api/tenders`

Query parameters:

- `tenderId` (optional) — filter by upstream tender id (ExternalId)
- `pageNumber` (default 1)
- `pageSize` (default 10, max 100)
- `minPriceEur` (optional)
- `maxPriceEur` (optional)
- `dateFrom` (optional)
- `dateTo` (optional)
- `sortBy` (enum: `Date` / `PriceEur`)
- `sortOrder` (enum: `Asc` / `Desc`)

Examples:

```bash
# First page, default sorting (Date desc, then ExternalId desc)
curl "http://localhost:8080/api/tenders?pageNumber=1&pageSize=10"
```

```bash
# Filter by EUR price
curl "http://localhost:8080/api/tenders?minPriceEur=1000&maxPriceEur=5000"
```

```bash
# Order by EUR price ascending
curl "http://localhost:8080/api/tenders?sortBy=PriceEur&sortOrder=Asc"
```

```bash
# Date range + order by date desc
curl "http://localhost:8080/api/tenders?dateFrom=2023-01-01&dateTo=2023-12-31&sortBy=Date&sortOrder=Desc"
```

```bash
# Filter by tender id through the main list endpoint
curl "http://localhost:8080/api/tenders?tenderId=586948"
```

Response shape:

- `items` (page of tenders)
- `totalItems`
- `pageNumber`
- `pageSize`

### 2) Get tender by ID

`GET /api/tenders/{id}`

Example:

```bash
curl "http://localhost:8080/api/tenders/586948"
```

### 3) Get tenders won by supplier

`GET /api/suppliers/{supplierId}/won-tenders`

Query parameters: same as `/api/tenders` (pagination/filter/sort), supplier is taken from route.

Example:

```bash
curl "http://localhost:8080/api/suppliers/28414/won-tenders?pageNumber=1&pageSize=20"
```

---

## Database & migrations

EF Core migrations are applied automatically by the **Worker** at the start of import:

- `dbContext.Database.MigrateAsync()`

So running Docker Compose is enough — no manual `dotnet ef database update` is required.

### Indexes / constraints (scalability & correctness)

- Unique index on `Tender.ExternalId`
- Index on `Tender.Date`
- Index on `Tender.AmountEuro`
- Index on `TenderSupplier.ExternalId`
- Unique index on `(TenderId, ExternalId)` in `TenderSuppliers`

---

## Worker import flow (A → Z)

1. **Start**: worker boots and runs EF migrations.
2. **Batching**: pages `1..MaxPages` are chunked into batches (`BatchSize`).
3. **Download**: each batch is fetched concurrently (`Task.WhenAll`) with per-page error isolation.
4. **Transform**:
  - parse `id` into `int externalId`
  - parse currency strings into decimals (fallback to `0`)
  - normalize all dates to `UTC`
  - de-duplicate suppliers per tender payload (`HashSet<int>`)
5. **Upsert**:
  - if `ExternalId` not found → insert
  - if found → update + refresh suppliers
6. **Persist**: `SaveChangesAsync`
7. **Delay**: wait `DelayBetweenBatchesMs` and continue

---

## Tests

Project contains **integration tests** executed against real PostgreSQL using **Testcontainers**.

Run from repository root:

```bash
dotnet test
```

## Project structure

```
src/
  TendersApiAssignment.Api/            # REST API controllers & Swagger
  TendersApiAssignment.Worker/         # Background importer
  TendersApiAssignment.Application/    # DTOs, interfaces, query parameters, pagination model
  TendersApiAssignment.Domain/         # Domain
  TendersApiAssignment.Infrastructure/ # EF Core, external API client, services

tests/
  TendersApiAssignment.Tests/          # Integration tests (Testcontainers)

scripts/
  docker-compose.assignment.yml        # local run: postgres + api + worker
```

---

## Notes for reviewers

- Import is intentionally separated from the API to keep request-time behavior deterministic.
- Import is configured to the first 100 pages to satisfy assignment constraints.
- Filtering/sorting is implemented in the DB query (EF Core), with stable ordering for paging.
- Integration tests validate real DB behavior (filters + ordering + paging), which is crucial for correctness.
- All architectural and implementation decisions were made with the assignment’s scope in mind and with a professional, production-oriented mindset. I intentionally applied patterns and safeguards only where they added clear value, avoiding unnecessary complexity and “over-engineering” beyond what the problem realistically requires.
