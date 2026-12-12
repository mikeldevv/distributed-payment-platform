# ADR 001 — Establish consistency before distribution

Status: accepted for bootstrap.

Context: introducing a broker and multiple databases before domain invariants are established obscures correctness failures.

Decision: start with a single API and explicit idempotency semantics. Use one lock to protect the in-memory key and ID indexes. Replace both with durable transactional persistence before introducing distributed consumers.

Alternatives: distributed services from day one (higher operational and consistency cost); a simple CRUD API without idempotency (insufficient for retries).

Consequences: deterministic local behaviour, limited throughput, no restart durability or multi-instance guarantee. A later ADR must specify database uniqueness, outbox publication semantics and consumer deduplication.
