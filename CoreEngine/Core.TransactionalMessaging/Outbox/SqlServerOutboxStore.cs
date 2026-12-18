using Core.Persistence.SqlExecutor;
using Core.TransactionalMessaging.Configuration;
using Core.TransactionalMessaging.Entities;
using Core.TransactionalMessaging.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace Core.TransactionalMessaging.Outbox;

public sealed class SqlServerOutboxStore<TDbContext> : IOutboxStore
    where TDbContext : DbContext
{
    private readonly TDbContext _db;
    private readonly ISqlExecutor _sql;
    private readonly string _qualifiedTable;

    public SqlServerOutboxStore(TDbContext db)
    {
        _db = db;
        _sql = new SqlExecutor(db);
        _qualifiedTable = SqlIdentifier.FromEntity<OutboxMessage>(db);
    }

    public Task<IReadOnlyList<OutboxMessage>> ClaimAsync(
        int batchSize,
        string lockToken,
        int leaseSeconds,
        CancellationToken ct)
    {
        var sql = $"""
            ;WITH Claimable AS
            (
                SELECT TOP (@BatchSize) *
                FROM {_qualifiedTable} WITH (UPDLOCK, READPAST, ROWLOCK, READCOMMITTEDLOCK)
                WHERE
                    (
                        Status = @Pending
                        OR
                        (
                            Status = @Processing
                            AND
                            (
                                LockedUntil < SYSUTCDATETIME()
                                OR LockToken = @LockToken
                            )
                        )
                    )
                    AND (NextAttemptAt IS NULL OR NextAttemptAt <= SYSUTCDATETIME())
                ORDER BY CreatedAt, Id
            )
            UPDATE Claimable
            SET
                Status = @Processing,
                LockToken = @LockToken,
                LockedUntil = DATEADD(SECOND, @LeaseSeconds, SYSUTCDATETIME())
            OUTPUT
                inserted.Id, inserted.EventName, inserted.EventVersion,
                inserted.PublisherName, inserted.RoutingKey, inserted.Payload,
                inserted.Status, inserted.RetryCount, inserted.CreatedAt,
                inserted.NextAttemptAt, inserted.LastAttemptAt, inserted.PublishedAt,
                inserted.LockToken, inserted.LockedUntil, inserted.LastError,
                inserted.PartitionKey, inserted.Sequence,
                inserted.CorrelationId, inserted.TraceParent, inserted.TraceState;
            """;
        var parameters = new
        {
            BatchSize = Math.Max(1, batchSize),
            Pending = (byte)OutboxStatus.Pending,
            Processing = (byte)OutboxStatus.Processing,
            LockToken = lockToken,
            LeaseSeconds = Math.Max(1, leaseSeconds)
        };

        var strategy = _db.Database.CreateExecutionStrategy();
        return strategy.ExecuteAsync(async token =>
        {
            await using var transaction = await _db.Database.BeginTransactionAsync(token);
            var rows = await _sql.QueryAsync<OutboxMessage>(sql, parameters, token);
            var messages = rows as IReadOnlyList<OutboxMessage> ?? rows.ToList();
            await transaction.CommitAsync(token);
            return messages;
        }, ct);
    }

    public Task<int> MarkPublishedAsync(Guid id, string lockToken, CancellationToken ct)
    {
        var sql = $"""
            UPDATE {_qualifiedTable}
            SET Status = @Status,
                PublishedAt = SYSUTCDATETIME(), LastAttemptAt = SYSUTCDATETIME(),
                LockToken = NULL, LockedUntil = NULL, LastError = NULL
            WHERE Id = @Id
              AND Status = @Processing
              AND LockToken = @LockToken;
            """;

        return _sql.ExecuteAsync(sql, new
        {
            Status = (byte)OutboxStatus.Published,
            Id = id,
            Processing = (byte)OutboxStatus.Processing,
            LockToken = lockToken
        }, ct);
    }

    public Task<int> MarkFailedAttemptAsync(
        OutboxMessage message,
        string lockToken,
        OutboxOptions options,
        Exception exception,
        bool permanent,
        CancellationToken ct)
    {
        var nextRetryCount = message.RetryCount + 1;
        var exhausted = permanent || nextRetryCount >= Math.Max(1, options.MaxRetryCount);
        var status = exhausted ? OutboxStatus.Failed : OutboxStatus.Pending;
        DateTime? nextAttemptAt = exhausted
            ? null
            : DateTime.UtcNow.AddMilliseconds(ResolveDelay(options.RetryDelaysMs, nextRetryCount - 1));
        // Error messages can contain tokens, SQL parameters or connection strings.
        var error = Truncate(exception.GetType().Name, options.ErrorMaxLength);
        var sql = $"""
            UPDATE {_qualifiedTable}
            SET Status = @Status, RetryCount = @RetryCount,
                NextAttemptAt = @NextAttemptAt, LastAttemptAt = SYSUTCDATETIME(),
                LockToken = NULL, LockedUntil = NULL, LastError = @LastError
            WHERE Id = @Id
              AND Status = @Processing
              AND LockToken = @LockToken;
            """;

        return _sql.ExecuteAsync(sql, new
        {
            Status = (byte)status,
            RetryCount = nextRetryCount,
            NextAttemptAt = nextAttemptAt,
            LastError = error,
            message.Id,
            Processing = (byte)OutboxStatus.Processing,
            LockToken = lockToken
        }, ct);
    }

    private static int ResolveDelay(IReadOnlyList<int> delays, int attemptIndex)
    {
        if (delays.Count == 0)
        {
            return 1000;
        }

        return Math.Max(1, delays[Math.Min(Math.Max(0, attemptIndex), delays.Count - 1)]);
    }

    private static string Truncate(string value, int maxLength)
    {
        var length = Math.Max(1, maxLength);
        return value.Length <= length ? value : value[..length];
    }
}
