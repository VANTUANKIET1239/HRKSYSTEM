using Core.Persistence.SqlExecutor;
using Core.TransactionalMessaging.Entities;
using Core.TransactionalMessaging.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Core.TransactionalMessaging.Inbox;

public sealed class SqlServerInboxStore<TDbContext> : IInboxStore
    where TDbContext : DbContext
{
    private readonly TDbContext _db;
    private readonly ISqlExecutor _sql;
    private readonly string _qualifiedTable;

    public SqlServerInboxStore(TDbContext db)
    {
        _db = db;
        _sql = new SqlExecutor(db);
        _qualifiedTable = SqlIdentifier.FromEntity<InboxMessage>(db);
    }

    public async Task<bool> TryReserveAsync(
        string consumerName,
        string messageId,
        CancellationToken ct = default)
    {
        if (_db.Database.CurrentTransaction is null)
        {
            throw new InvalidOperationException(
                "Inbox reservation must run inside the same transaction as the business operation.");
        }

        var sql = $"""
            INSERT INTO {_qualifiedTable} (ConsumerName, MessageId, ProcessedAt)
            SELECT @ConsumerName, @MessageId, SYSUTCDATETIME()
            WHERE NOT EXISTS
            (
                SELECT 1
                FROM {_qualifiedTable} WITH (UPDLOCK, HOLDLOCK)
                WHERE ConsumerName = @ConsumerName
                  AND MessageId = @MessageId
            );
            """;

        return await _sql.ExecuteAsync(sql, new { ConsumerName = consumerName, MessageId = messageId }, ct) == 1;
    }

    public Task<int> DeleteExpiredAsync(
        DateTime olderThanUtc,
        int batchSize,
        CancellationToken ct = default)
    {
        var sql = $"""
            DELETE TOP (@BatchSize)
            FROM {_qualifiedTable} WITH (ROWLOCK, READPAST)
            WHERE ProcessedAt < @OlderThanUtc;
            """;
        return _sql.ExecuteAsync(sql, new { BatchSize = Math.Max(1, batchSize), OlderThanUtc = olderThanUtc }, ct);
    }
}
