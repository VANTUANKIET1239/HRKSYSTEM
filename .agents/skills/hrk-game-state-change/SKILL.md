---
name: hrk-game-state-change
description: Change HRK GAME player state involving wallets, spending, rewards, inventory, formation power, rankings, or tower progress while preserving transaction, lock, and retry behavior. Not for display-only changes.
---

# Change GAME player state safely

Start with the existing command/runner in [GAME CQRS](../../../docs/game-cqrs.md). Read the [transaction lock guide](../../../docs/game-transaction-locks.md) when the change touches concurrent state, and the [ranking and spending guide](../../../docs/player-leaderboards.md) when it affects power or diamond spend.

1. Identify the transaction owner before adding writes. For power-affecting CQRS commands that do not already own a transaction, follow the existing `IPlayerPowerChangeCommand` pattern; the pipeline acquires the lock and updates power before commit. Do not open a nested transaction or dispatch a marked command from inside another transaction owner. In tower and Quick Climb, keep the existing `TowerOperationRunner` path and refresh behavior.
2. Check ownership and current mutable state inside the correct transaction. Reuse `IGameTransactionLock` and the existing resource name for writers to the same state. Where several locks are needed, preserve tower → player state → wallet row ordering. Keep `RowVersion` checks and rebuild tracked state on retries rather than reusing entities from a failed attempt.
3. Use `DiamondSpendingService` for diamond spending. Preserve the existing request ID and receipt semantics, including conflict for a request ID reused for a different operation. Keep spending, receipt, and reward effects atomic. Reuse the feature's reward and progression components instead of duplicating calculations or granting logic.
4. Preserve existing pending-state and version checks where a worker advances progress. Do not let retries, duplicate commands, or messages advance a floor or grant a reward twice. Reuse Inbox/Outbox boundaries where the feature already uses them.

Verify the feature's successful state change and the applicable failure cases: wrong owner, concurrent modification, retry with the same request ID, or rollback after part of the work. Use the [GAME tests](../../../Tests/dcs-game/GAME.Domain.Tests) with the dispatcher when pipeline behavior needs coverage; calling the handler directly bypasses it.
