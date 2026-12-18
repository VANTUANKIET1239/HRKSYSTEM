---
name: hrk-cqrs-feature
description: Add or change an HRK business use case that runs through a controller, command, query, or CQRS handler. Use for HRK-specific dispatch, validation, and layer decisions, not transport-only endpoints.
---

# Implement an HRK CQRS feature

Read the [dispatcher guide](../../../docs/cqrs-dispatcher.md) and trace the nearest feature from controller through handler, DI, and tests. [Check-in](../../../Services/HRKGAME/HRK.GAME/Controllers/CheckInController.cs) is a small example with both a query and a command.

1. Decide whether to extend an existing use case or introduce a separate one. A query reads and projects data without saving or initializing state. A command changes state or performs business orchestration. Choose by intent, not HTTP verb. If an existing GET must run a lifecycle write, keep it as a separate command before the query; do not hide it inside the query.
2. In a CQRS service, have the controller bind requests, resolve authenticated identity, forward cancellation, and call `ICqrsDispatcher.QueryAsync` or `CommandAsync`. Keep business decisions in the Application handler. Reuse existing policies, calculators, and read models instead of reintroducing a feature-wide service facade. In a non-CQRS service, follow the local pattern unless the change calls for adding CQRS.
3. Keep the request, handler, validator, and DTO in the owning feature and in separate files as applicable. Reuse the host's `AddCoreApplication` registration and validation pipeline; register the owning assembly if it is not already scanned. Preserve the service's [API response behavior](../../../docs/api-responses.md) and ownership checks. For GAME, use the existing request context rather than reading HTTP context in the handler; see [GAME CQRS](../../../docs/game-cqrs.md).
4. Verify through the dispatched entry point when DI, validation, or a pipeline behavior matters. Check the feature's HTTP contract if it changed, including binding and auth. Use handler-level tests for business decisions that do not depend on the pipeline. [Core CQRS tests](../../../Tests/Core.Cqrs.Tests) show how the shared dispatcher is verified.
