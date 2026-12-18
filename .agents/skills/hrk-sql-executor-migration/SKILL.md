---
name: hrk-sql-executor-migration
description: Audit HRK production SQL execution or migrate it to the shared ISqlExecutor. Use for raw ADO.NET, direct Dapper, or EF raw-SQL call sites that may bypass the UnitOfWork executor.
---

# Audit or migrate SQL execution

Use the [SQL execution guide](../../../docs/sql-object-execution.md) and [executor contract](../../../CoreEngine/Core.Persistence.Abstractions/Sql/ISqlExecutor.cs) to check whether the executor supports the call's command and result shape.

## Audit without editing

- Search the requested production scope for connection creation, `GetDbConnection`, `CreateCommand`, reader/scalar/non-query execution, direct Dapper calls, and EF raw-SQL APIs. Follow private wrappers and registrations to find actual callers.
- Separate runtime bypasses with a supported replacement from migration scripts, test setup, the executor itself, and calls that need distinct behavior. Check whether an apparently unused wrapper has callers before recommending a change. EF LINQ and tracked entity updates are not executor migrations.
- Report the path and caller, proposed executor method, and any transaction or mapping caveat. Do not edit on an audit-only request.

## Migrate requested callers

1. Use `IUnitOfWork.Sql` when the caller already has that UnitOfWork. In infrastructure that owns a context, bind `ISqlExecutor` to that exact context, not an unrelated default DI registration. Keep transaction start, commit, and retries in their current owner; the executor only participates in the current transaction.
2. Use `ExecuteAsync` for affected-row counts, `QueryAsync<T>` for buffered rows (including `UPDATE ... OUTPUT`), and the named-object APIs for supported procedures, views, and table-valued functions. Do not substitute an affected-row count for a procedure return code. If output parameters, streaming, or a provider-specific behavior cannot be preserved, identify the gap instead of forcing a replacement.
3. Preserve SQL, parameter types and null semantics, row counts, cancellation, and concurrency predicates. Verify column names and types against the result object before removing a manual mapper. In the [Inbox store](../../../CoreEngine/Core.TransactionalMessaging/Inbox/SqlServerInboxStore.cs), reservation still requires a transaction and exactly one affected row; in the [Outbox store](../../../CoreEngine/Core.TransactionalMessaging/Outbox/SqlServerOutboxStore.cs), the claim still owns its retry and transaction.
4. Build the affected projects and exercise the SQL-backed behavior where available. Check both success and the contract that could regress: claim mapping, duplicate reservation, lock ownership, or rollback as relevant. Check Docker restore inputs if a project reference changed.
