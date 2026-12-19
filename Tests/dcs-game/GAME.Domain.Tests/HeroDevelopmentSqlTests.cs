using Core.Common.Errors;
using GAME.Application.DTOs;
using GAME.Application.Features.Commands.HeroReset;
using GAME.Application.Features.Commands.HeroUpgrade;
using GAME.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace GAME.Domain.Tests;

public sealed partial class HeroDevelopmentSqlTests(SummonDatabaseFixture database) : IClassFixture<SummonDatabaseFixture>
{
    [SummonSqlFact]
    public async Task UpgradeAndResetMatchPreviewRetainStarBonusesGearFlagsAndPeakAndReplayOnlyOnce()
    {
        var (player, hero) = await SeedAsync();
        await using var db = database.Context();
        using var harness = new HeroDevelopmentTestHarness(db, database.Templates(), player.UserId);
        var preview = await harness.Development.PreviewUpgradeAsync(player.UserId, hero.Id, 5, null, false, default);
        Assert.Equal(6, preview.NextLevel);
        Assert.Equal(70, preview.GoldCost);
        Assert.Equal(15, preview.MaterialCost);
        Assert.Equal(17, preview.NextExp);
        Assert.Equal(1500, preview.CurrentStats.Hp); // base HP 1000 + equipped 500
        Assert.Equal(1750, preview.NextStats.Hp);
        Assert.Equal(7, preview.NextStats.Crit); // permanent star bonus +2 retained
        Assert.Equal(Assert.Single(preview.Stats, x => x.Code == "HP").After, preview.NextStats.Hp);
        var command = new UpgradeHeroCommand(player.UserId, hero.Id, new(Guid.NewGuid(), preview.NextLevel, preview.PreviewToken));
        var first = (await harness.Dispatcher.CommandAsync(command)).Data!;
        Assert.Equal(preview.NextPower, first.Hero.Power);
        Assert.Equal(preview.NextStats.Hp, first.Hero.Stats.Hp);
        var replay = (await harness.Dispatcher.CommandAsync(command)).Data!;
        Assert.Equal(first.RequestId, replay.RequestId);
        Assert.Equal(9930, (await db.PlayerWallets.AsNoTracking().SingleAsync(x => x.PlayerId == player.Id)).Gold);
        Assert.Equal(1, await db.Set<HrkPlayerHeroDevelopmentHistory>().CountAsync(x => x.PlayerId == player.Id));
        var reset = await harness.Development.PreviewResetAsync(player.UserId, hero.Id, default);
        Assert.Equal(70, reset.GoldRefund);
        Assert.Equal(15, reset.MaterialRefund);
        var resetCommand = new ResetHeroCommand(player.UserId, hero.Id, new(Guid.NewGuid(), reset.PreviewToken));
        var done = (await harness.Dispatcher.CommandAsync(resetCommand)).Data!;
        Assert.Equal(1, done.Hero.Level);
        Assert.Equal(0, done.Hero.Exp);
        Assert.Equal(2, done.Hero.Stars);
        Assert.True(done.Hero.IsFavorite);
        Assert.True(done.Hero.IsLocked);
        Assert.Equal(7, done.Hero.Stats.Crit);
        Assert.NotNull(done.Hero.Equipment!.Weapon);
        await harness.Dispatcher.CommandAsync(resetCommand);
        Assert.Equal(10000, (await db.PlayerWallets.AsNoTracking().SingleAsync(x => x.PlayerId == player.Id)).Gold);
        Assert.Equal(2, await db.Set<HrkPlayerHeroDevelopmentHistory>().CountAsync(x => x.PlayerId == player.Id));
        var again = await harness.Development.PreviewResetAsync(player.UserId, hero.Id, default);
        Assert.False(again.CanExecute);
        Assert.Equal(0, again.GoldRefund);
        var rank = await db.Set<HrkPlayerRankingStats>().AsNoTracking().SingleAsync(x => x.PlayerId == player.Id);
        Assert.True(rank.PeakFormationPower > rank.CurrentFormationPower);
        Assert.Equal(hero.Id, (await db.PlayerFormations.AsNoTracking().SingleAsync(x => x.PlayerId == player.Id)).Position1);
    }

    [SummonSqlFact]
    public async Task CombatLevelsAndOldHeroesDoNotInventPaidInvestmentAndRefundUsesOriginalPrice()
    {
        var (player, hero) = await SeedAsync(level: 10);
        await using var db = database.Context();
        using var harness = new HeroDevelopmentTestHarness(db, database.Templates(), player.UserId);
        Assert.Equal(0, (await harness.Development.PreviewResetAsync(player.UserId, hero.Id, default)).GoldRefund);
        var preview = await harness.Development.PreviewUpgradeAsync(player.UserId, hero.Id, 1, null, false, default);
        await harness.Dispatcher.CommandAsync(new UpgradeHeroCommand(player.UserId, hero.Id, new(Guid.NewGuid(), preview.NextLevel, preview.PreviewToken)));
        var config = await db.HeroRarityUpgradeConfigs.SingleAsync(x => x.RarityId == hero.HeroTemplate.RarityId);
        config.BaseGoldCost *= 100;
        await db.SaveChangesAsync();
        var reset = await harness.Development.PreviewResetAsync(player.UserId, hero.Id, default);
        Assert.Equal(preview.GoldCost, reset.GoldRefund);
        Assert.Equal(preview.MaterialCost, reset.MaterialRefund);
    }

    [SummonSqlFact]
    public async Task ChangedPreviewAndReusedRequestIdAreRejectedAndOtherPlayersCannotAccessHero()
    {
        var (player, hero) = await SeedAsync();
        await using var db = database.Context();
        using var harness = new HeroDevelopmentTestHarness(db, database.Templates(), player.UserId);
        var preview = await harness.Development.PreviewUpgradeAsync(player.UserId, hero.Id, 1, null, false, default);
        var wallet = await db.PlayerWallets.SingleAsync(x => x.PlayerId == player.Id);
        wallet.Gold++;
        await db.SaveChangesAsync();
        var stale = new UpgradeHeroCommand(player.UserId, hero.Id, new(Guid.NewGuid(), preview.NextLevel, preview.PreviewToken));
        await Assert.ThrowsAsync<BusinessException>(() => harness.Dispatcher.CommandAsync(stale));
        Assert.False(await db.Set<HrkPlayerHeroDevelopmentHistory>().AnyAsync(x => x.PlayerId == player.Id));
        var fresh = await harness.Development.PreviewUpgradeAsync(player.UserId, hero.Id, 1, null, false, default);
        var request = new UpgradeHeroRequestDto(Guid.NewGuid(), fresh.NextLevel, fresh.PreviewToken);
        await harness.Dispatcher.CommandAsync(new UpgradeHeroCommand(player.UserId, hero.Id, request));
        await Assert.ThrowsAsync<BusinessException>(() => harness.Dispatcher.CommandAsync(new UpgradeHeroCommand(player.UserId, hero.Id, request with { TargetLevel = 4 })));
        var other = await database.PlayerAsync();
        await Assert.ThrowsAsync<BusinessException>(() => harness.Development.PreviewResetAsync(other.UserId, hero.Id, default));
        await Assert.ThrowsAsync<BusinessException>(() => harness.Dispatcher.CommandAsync(new ResetHeroCommand(other.UserId, hero.Id, new(Guid.NewGuid(), fresh.PreviewToken))));
    }

    [SummonSqlFact]
    public async Task MaximumUsesBothResourcesAndClampsAtConfiguredCapAndClearsExpOnlyAtCap()
    {
        var (player, hero) = await SeedAsync(level: 98);
        await using var db = database.Context();
        using var harness = new HeroDevelopmentTestHarness(db, database.Templates(), player.UserId);
        var cap = await harness.Development.PreviewUpgradeAsync(player.UserId, hero.Id, 5, null, false, default);
        Assert.Equal(100, cap.NextLevel);
        Assert.Equal(0, cap.NextExp);
        await harness.Dispatcher.CommandAsync(new UpgradeHeroCommand(player.UserId, hero.Id, new(Guid.NewGuid(), 100, cap.PreviewToken)));
        Assert.False((await harness.Development.PreviewUpgradeAsync(player.UserId, hero.Id, 1, null, true, default)).CanExecute);
        Assert.Equal(0, (await db.PlayerHeroes.AsNoTracking().SingleAsync(x => x.Id == hero.Id)).MaxExp);
    }

    [SummonSqlFact]
    public async Task FailureAfterHistoryAndWalletSaveRollsBackTheWholeOperation()
    {
        var (player, hero) = await SeedAsync();
        await using var db = database.Context();
        using var harness = new HeroDevelopmentTestHarness(db, database.Templates(), player.UserId,
            new RankingTestSupport.Power { Failure = new InvalidOperationException("Projection failed") });
        var preview = await harness.Development.PreviewUpgradeAsync(player.UserId, hero.Id, 5, null, false, default);
        await Assert.ThrowsAsync<InvalidOperationException>(() => harness.Dispatcher.CommandAsync(new UpgradeHeroCommand(player.UserId, hero.Id,
            new(Guid.NewGuid(), preview.NextLevel, preview.PreviewToken))));
        Assert.Equal(1, (await db.PlayerHeroes.AsNoTracking().SingleAsync(x => x.Id == hero.Id)).Level);
        Assert.Equal(10000, (await db.PlayerWallets.AsNoTracking().SingleAsync(x => x.PlayerId == player.Id)).Gold);
        Assert.False(await db.Set<HrkPlayerHeroDevelopmentHistory>().AnyAsync(x => x.PlayerId == player.Id));
    }

    [SummonSqlFact]
    public async Task ConcurrentRetryAppliesOneOperationOnly()
    {
        var (player, hero) = await SeedAsync();
        HeroUpgradePreviewDto preview;
        await using (var read = database.Context())
        using (var harness = new HeroDevelopmentTestHarness(read, database.Templates(), player.UserId))
            preview = await harness.Development.PreviewUpgradeAsync(player.UserId, hero.Id, 5, null, false, default);
        var command = new UpgradeHeroCommand(player.UserId, hero.Id, new(Guid.NewGuid(), preview.NextLevel, preview.PreviewToken));
        async Task Run()
        {
            await using var db = database.Context();
            using var harness = new HeroDevelopmentTestHarness(db, database.Templates(), player.UserId);
            await harness.Dispatcher.CommandAsync(command);
        }
        await Task.WhenAll(Run(), Run());
        await using var verify = database.Context();
        Assert.Equal(1, await verify.Set<HrkPlayerHeroDevelopmentHistory>().CountAsync(x => x.PlayerId == player.Id));
        Assert.Equal(9930, (await verify.PlayerWallets.SingleAsync(x => x.PlayerId == player.Id)).Gold);
    }
}
