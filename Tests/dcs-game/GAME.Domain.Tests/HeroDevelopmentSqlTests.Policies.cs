using GAME.Application.Features.Commands.HeroReset;
using GAME.Application.Features.Commands.HeroUpgrade;
using GAME.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace GAME.Domain.Tests;

public sealed partial class HeroDevelopmentSqlTests
{
    [SummonSqlFact]
    public async Task ConcurrentResetsWithDifferentRequestIdsCannotRefundTheSameInvestmentTwice()
    {
        var (player, hero) = await SeedAsync();
        GAME.Application.DTOs.HeroUpgradePreviewDto reset;
        await using (var db = database.Context())
        using (var harness = new HeroDevelopmentTestHarness(db, database.Templates(), player.UserId))
        {
            var upgrade = await harness.Development.PreviewUpgradeAsync(player.UserId, hero.Id, 5, null, false, default);
            await harness.Dispatcher.CommandAsync(new UpgradeHeroCommand(player.UserId, hero.Id, new(Guid.NewGuid(), upgrade.NextLevel, upgrade.PreviewToken)));
            reset = await harness.Development.PreviewResetAsync(player.UserId, hero.Id, default);
        }
        async Task<bool> Run()
        {
            await using var db = database.Context();
            using var harness = new HeroDevelopmentTestHarness(db, database.Templates(), player.UserId);
            try
            {
                await harness.Dispatcher.CommandAsync(new ResetHeroCommand(player.UserId, hero.Id, new(Guid.NewGuid(), reset.PreviewToken)));
                return true;
            }
            catch (Core.Common.Errors.BusinessException) { return false; }
        }
        Assert.Equal(1, (await Task.WhenAll(Run(), Run())).Count(x => x));
        await using var verify = database.Context();
        Assert.Equal(10000, (await verify.PlayerWallets.SingleAsync(x => x.PlayerId == player.Id)).Gold);
        Assert.Equal(2, await verify.Set<HrkPlayerHeroDevelopmentHistory>().CountAsync(x => x.PlayerId == player.Id));
    }

    [SummonSqlFact]
    public async Task FailedResetRollsBackRefundAndSettlementAndRemainsRefundable()
    {
        var (player, hero) = await SeedAsync();
        await using var db = database.Context();
        using var harness = new HeroDevelopmentTestHarness(db, database.Templates(), player.UserId);
        var upgrade = await harness.Development.PreviewUpgradeAsync(player.UserId, hero.Id, 5, null, false, default);
        await harness.Dispatcher.CommandAsync(new UpgradeHeroCommand(player.UserId, hero.Id, new(Guid.NewGuid(), upgrade.NextLevel, upgrade.PreviewToken)));
        var reset = await harness.Development.PreviewResetAsync(player.UserId, hero.Id, default);
        using var failing = new HeroDevelopmentTestHarness(db, database.Templates(), player.UserId,
            new RankingTestSupport.Power { Failure = new InvalidOperationException("Projection failed") });
        await Assert.ThrowsAsync<InvalidOperationException>(() => failing.Dispatcher.CommandAsync(new ResetHeroCommand(player.UserId, hero.Id, new(Guid.NewGuid(), reset.PreviewToken))));
        Assert.Equal(6, (await db.PlayerHeroes.AsNoTracking().SingleAsync(x => x.Id == hero.Id)).Level);
        Assert.Equal(9930, (await db.PlayerWallets.AsNoTracking().SingleAsync(x => x.PlayerId == player.Id)).Gold);
        var investment = await db.Set<HrkPlayerHeroDevelopmentHistory>().AsNoTracking().SingleAsync(x => x.PlayerId == player.Id);
        Assert.Null(investment.SettledByHistoryId);
        Assert.Equal(70, (await harness.Development.PreviewResetAsync(player.UserId, hero.Id, default)).GoldRefund);
    }

    [SummonSqlFact]
    public async Task PartialRefundAndFeeSettleTheWholeInvestmentAndDoNotCarryRemainderIntoNextCycle()
    {
        var (player, hero) = await SeedAsync();
        await using var db = database.Context();
        using var harness = new HeroDevelopmentTestHarness(db, database.Templates(), player.UserId);
        var upgrade = await harness.Development.PreviewUpgradeAsync(player.UserId, hero.Id, 5, null, false, default);
        await harness.Dispatcher.CommandAsync(new UpgradeHeroCommand(player.UserId, hero.Id, new(Guid.NewGuid(), upgrade.NextLevel, upgrade.PreviewToken)));
        var config = await db.Set<HrkHeroResetConfig>().SingleAsync();
        config.GoldRefundPercent = config.MaterialRefundPercent = 50;
        config.GoldFee = 3;
        await db.SaveChangesAsync();
        var reset = await harness.Development.PreviewResetAsync(player.UserId, hero.Id, default);
        Assert.Equal(35, reset.GoldRefund);
        Assert.Equal(7, reset.MaterialRefund);
        Assert.Equal(9962, reset.GoldAfter);
        await harness.Dispatcher.CommandAsync(new ResetHeroCommand(player.UserId, hero.Id, new(Guid.NewGuid(), reset.PreviewToken)));
        var second = await harness.Development.PreviewUpgradeAsync(player.UserId, hero.Id, 1, null, false, default);
        await harness.Dispatcher.CommandAsync(new UpgradeHeroCommand(player.UserId, hero.Id, new(Guid.NewGuid(), second.NextLevel, second.PreviewToken)));
        var secondReset = await harness.Development.PreviewResetAsync(player.UserId, hero.Id, default);
        Assert.Equal(5, secondReset.GoldRefund);
        Assert.Equal(0, secondReset.MaterialRefund);
    }

    [SummonSqlFact]
    public async Task InsufficientResourcesDisabledResetAndWalletOverflowProduceNonExecutablePreviews()
    {
        var (player, hero) = await SeedAsync();
        await using var db = database.Context();
        using var harness = new HeroDevelopmentTestHarness(db, database.Templates(), player.UserId);
        var wallet = await db.PlayerWallets.SingleAsync(x => x.PlayerId == player.Id);
        wallet.UpgradeMaterials = 0;
        await db.SaveChangesAsync();
        Assert.False((await harness.Development.PreviewUpgradeAsync(player.UserId, hero.Id, 5, null, false, default)).CanExecute);
        var max = await harness.Development.PreviewUpgradeAsync(player.UserId, hero.Id, 1, null, true, default);
        Assert.Equal(hero.Level, max.NextLevel);
        Assert.False(max.CanExecute);
        wallet.UpgradeMaterials = 1000;
        await db.SaveChangesAsync();
        var upgrade = await harness.Development.PreviewUpgradeAsync(player.UserId, hero.Id, 5, null, false, default);
        await harness.Dispatcher.CommandAsync(new UpgradeHeroCommand(player.UserId, hero.Id, new(Guid.NewGuid(), upgrade.NextLevel, upgrade.PreviewToken)));
        db.ChangeTracker.Clear();
        wallet = await db.PlayerWallets.SingleAsync(x => x.PlayerId == player.Id);
        wallet.Gold = long.MaxValue;
        wallet.UpgradeMaterials = int.MaxValue;
        await db.SaveChangesAsync();
        Assert.False((await harness.Development.PreviewResetAsync(player.UserId, hero.Id, default)).CanExecute);
        var config = await db.Set<HrkHeroResetConfig>().SingleAsync();
        config.IsEnabled = false;
        await db.SaveChangesAsync();
        Assert.False((await harness.Development.PreviewResetAsync(player.UserId, hero.Id, default)).CanExecute);
    }

    [SummonSqlFact]
    public async Task MigrationCreatesActualTablesAndIsRerunnableWithoutOverwritingBalance()
    {
        await using var db = database.Context();
        await db.Database.ExecuteSqlRawAsync("DROP TABLE dbo.HRK_PlayerHeroDevelopmentResources; DROP TABLE dbo.HRK_PlayerHeroDevelopmentHistories; DROP TABLE dbo.HRK_HeroResetConfigs;");
        const string path = "Services/HRKGAME/GAME.Infrastructure/Data/Scripts/Migration_HeroDevelopment.sql";
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory != null && !File.Exists(Path.Combine(directory.FullName, path))) directory = directory.Parent;
        var script = await File.ReadAllTextAsync(Path.Combine(directory!.FullName, path));
        await db.Database.ExecuteSqlRawAsync(script);
        var config = await db.Set<HrkHeroResetConfig>().SingleAsync();
        Assert.Equal(100, config.GoldRefundPercent);
        config.GoldRefundPercent = 75;
        await db.SaveChangesAsync();
        await db.Database.ExecuteSqlRawAsync(script);
        Assert.Equal(75, (await db.Set<HrkHeroResetConfig>().AsNoTracking().SingleAsync()).GoldRefundPercent);
        Assert.Empty(await db.Set<HrkPlayerHeroDevelopmentHistory>().ToListAsync());
        Assert.Empty(await db.Set<HrkPlayerHeroDevelopmentResource>().ToListAsync());
    }
}
