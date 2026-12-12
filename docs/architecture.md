# Architecture and contracts

## Boundaries

Payment initiation owns payment identity and request idempotency. A future provider adapter will perform simulated authorisation using a stable provider reference. The ledger will own immutable balanced postings. Reconciliation will compare provider records to internal payment and ledger state.

## API semantics

POST /payments: positive decimal amount with no more than two fractional digits, three-letter currency code, nonempty idempotency key (maximum 128 characters). First request returns 201; identical replay returns 200 and the original identifier; same key with different amount or currency returns 409. Invalid requests return 400. GET /payments/{id} returns 200 or 404.

Bootstrap idempotency is global within one process and disappears on restart. Production scope must be tenant plus key, backed by a unique constraint and transaction. Authentication, authorisation, durable state and currency-specific precision rules must precede public deployment.

## Target event contract

PaymentInitiated v1: eventId, paymentId, tenantId, amount, currency, occurredAtUtc, correlationId. Use decimal amounts and explicitly defined currency precision. Consumers must store processed event identifiers atomically with side effects. Do not put secrets or card data into events.

## Failure model

- Lost response: client retries with the same key.
- Ambiguous provider timeout: query provider status before retrying authorisation.
- Database committed but broker unavailable: outbox relay retries publication.
- Duplicate delivery: inbox uniqueness protects consumer effects.
- Ledger imbalance: reject posting atomically; reconciliation records exceptions.

## Observability and security

Future metrics: request latency, outbox age, retry count, reconciliation discrepancies. Trace correlation across boundaries; redact sensitive fields. Use synthetic data, least privilege and isolated local dependencies.
