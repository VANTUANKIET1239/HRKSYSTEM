---
name: hrk-transactional-messaging
description: Implement or review HRK durable producers, RabbitMQ consumers, and transactional Outbox or Inbox flows. Use when database changes and message delivery must remain consistent across failure or redelivery.
---

# Change an HRK transactional messaging flow

Read the [transactional messaging guide](../../../CoreEngine/Core.TransactionalMessaging/README.md). Trace the owning service from event contract and routing through its transaction owner, hosted worker, and consumer. Reuse the existing message ID, versioning, and routing conventions.

## Producer

- Use `IOutboxWriter` for durable events written with business state. Stage the Outbox row on the same context and in the same transaction as the business change. The writer tracks the row; it does not save, commit, or publish. Let the existing transaction owner save and commit.
- Delivery is at least once. Preserve the current claim lease, lock-token checks, retry schedule, and partition/sequence behavior when touching the publisher. Broker success followed by a failed status update can cause redelivery; do not promise exactly-once broker delivery.

## Consumer

- Use `IInboxExecutor.ExecuteAsync` when the Inbox should own the transaction. Use `ExecuteInCurrentTransactionAsync` when a service-specific runner already owns it. Deduplicate on the stable consumer name and message ID. Keep reservation and business effects in the same transaction; a failed operation must not commit the reservation or block a valid redelivery.
- Match the existing adapter's retry and error classification. Keep the adapter focused on translating messages into use cases rather than moving business logic into the transport.

When onboarding a service, follow the shared DI and EF mapping extensions and the owning service's migration pattern. Do not share physical Inbox/Outbox tables between services. When changing cleanup, preserve a deduplication window longer than the possible redelivery window.

Verify the relevant boundary: a rollback leaves no committed event or reservation, duplicate delivery does not repeat effects, and transient failures use the intended retry path. The [observability integration tests](../../../Tests/Oservability.Tests) contain existing messaging and transaction coverage.
