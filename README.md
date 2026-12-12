# Distributed Payment Platform

A .NET 10 reference system for reliable simulated payment processing. The central problem is preserving financial correctness when requests are duplicated, messages are redelivered, or external providers fail.

**Status:** bootstrap / local reference implementation. No real funds, external payment credentials or production deployment.

## Architecture

```mermaid
flowchart LR
    Client --> API[Payment API]
    API --> Store[(In-memory store: bootstrap)]
    API -. planned .-> DB[(PostgreSQL)]
    DB -. transactional outbox .-> MQ[RabbitMQ]
    MQ -. planned .-> Ledger[Ledger consumer]
    MQ -. planned .-> Recon[Reconciliation]
```

The starter implements a thread-safe, process-local payment initiation API with idempotency and request conflict detection. The durable distributed architecture is the target, not an implemented capability.

| Capability | Status |
| --- | --- |
| Payment initiation and lookup | Starter implementation |
| Idempotency and conflicting payload detection | Process-local |
| Deterministic smoke checks | Included; execution pending |
| PostgreSQL, transactional outbox, RabbitMQ | Planned |
| Double-entry ledger and reconciliation | Planned |
| Distributed tracing and operations dashboard | Planned |

## Run locally

Requires .NET 10 SDK and curl (for smoke checks).

```sh
dotnet run --project src/Payments.Api --urls http://localhost:5080
```

In another terminal:

```sh
bash scripts/smoke.sh
```

POST /payments accepts an Idempotency-Key header and JSON with amount and currency. GET /payments/{id} retrieves the simulated payment. GET /health checks process liveness.

The starter is intentionally ephemeral and unauthenticated; bind only to localhost. Never use it to process real payments.

## Engineering documentation

- [Architecture and contracts](docs/architecture.md)
- [ADR 001: consistency before distribution](docs/adr/001-consistency.md)
- [Delivery roadmap and acceptance criteria](docs/roadmap.md)

No performance or reliability measurements have yet been published.
