# HRK engineering instructions

## Follow the existing architecture

- Before adding code, trace the closest working feature from its entry point through the handler, dependencies, and tests. Search the owning service and [CoreEngine](./CoreEngine) for existing contracts, implementations, and DI registrations. Reuse what fits; extend the right existing module rather than adding a second executor, wrapper, or utility for the same job. See the [Core module map](./docs/core-modules.md).
- Consider CQRS first for new business operations exposed by a controller. In CQRS services, dispatch reads with `ICqrsDispatcher.QueryAsync` and writes with `CommandAsync`. Choose by intent, not by HTTP verb. Keep queries read-only and keep business orchestration in the handler, not in the controller or a pass-through service. Controllers own HTTP binding, authenticated identity, and response mapping. Keep simple transport-only endpoints and existing non-CQRS services consistent with their local patterns; do not migrate an entire service for an unrelated change. See the [dispatcher guide](./docs/cqrs-dispatcher.md) and [GAME CQRS guide](./docs/game-cqrs.md).
- Put use cases and their contracts in Application, domain rules in Domain where the service has one, and database, broker, and HTTP client implementations in Infrastructure. Keep the API host responsible for transport and DI composition. Do not make Application depend on the host or Infrastructure, or add framework dependencies to Domain or the dependency-free Core.Common project. Follow the [service guide](./docs/new-service-guide.md).
- Match the owning feature's naming and layout. Put each new standalone C# type in its own matching file, including requests, handlers, validators, and DTOs. Do not broaden visibility just to split a file. See the [C# layout conventions](./docs/csharp-type-layout.md).

## Reuse the shared runtime paths

- Use the service's existing persistence path. Where it uses UnitOfWork, use its repositories for EF work and `IUnitOfWork.Sql` for parameterized SQL. Infrastructure that already owns a context can use `ISqlExecutor` bound to that same context. Do not add local connection, command, parameter-binding, or reader helpers when the shared executor fits. Keep transaction and retry ownership with the existing caller; do not add nested transactions or retry an individual command that belongs to a larger operation. See the [SQL execution guide](./docs/sql-object-execution.md).
- Reuse [transactional messaging](./CoreEngine/Core.TransactionalMessaging/README.md) for durable events. Write the Outbox record in the same transaction as the business changes and use the Inbox for consumer deduplication. Preserve existing lock, idempotency, and retry behavior when altering a workflow.
- Reuse the existing validation, authorization, response, and logging paths. Forward cancellation through async I/O. Preserve client-facing routes, DTOs, and stable error codes unless the task calls for a contract change. Use the shared response envelope where that API already uses it; do not wrap file or other non-JSON responses. See the [API response guide](./docs/api-responses.md).
- For UI changes, follow the owning feature and reuse shared components, styles, and API clients before adding new ones. Keep game styling scoped as described in the [game UI design system](./docs/game-ui-design-system.md).

## Verify the change

- Keep the diff scoped to the requested behavior. If a project reference changes, check the affected hosts' Docker restore stages for the complete project graph.
- Build and run focused tests for affected code. When correctness depends on DI, pipeline behavior, SQL transactions, or messaging, verify through the real entry point or the relevant integration suite when available. Report what passed, what was skipped or blocked, and why. Do not claim that an integration was verified if only a build or unit tests ran.
