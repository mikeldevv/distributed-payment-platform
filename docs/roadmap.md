# Delivery roadmap

1. Bootstrap: run smoke checks; add automated unit and HTTP integration tests for validation, replays and conflicts. Exit: clean build and passing checks.
2. Durable payments: PostgreSQL migrations, tenant-scoped unique keys, transaction state machine. Exit: restart and concurrent-request tests pass.
3. Messaging: transactional outbox, RabbitMQ publisher confirms, inbox deduplication, bounded retries and dead-letter handling. Exit: broker outage and replay tests pass.
4. Ledger: balanced debit/credit entries per currency, immutable postings and reversal workflow. Exit: invariant tests under concurrent processing.
5. Reconciliation: simulated provider feed and exception reporting. Exit: missing, delayed and duplicated record scenarios verified.
6. Operations: OpenTelemetry, health/readiness, Docker Compose, dashboard and k6 workload. Exit: publish reproducible results, limitations and deployment instructions.

No stage is considered complete without execution evidence. Never deploy this unauthenticated bootstrap publicly.
