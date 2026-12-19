using Core.Common.Errors;
using Core.Persistence.Repositories;
using GAME.Application.DTOs;
using GAME.Application.Interfaces;
using GAME.Application.Templates;
using GAME.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GAME.Application.Services;

public sealed partial class HeroDevelopmentService(IUnitOfWork uow, IGamePlayerService players,
    IGameTemplateCatalog templates, IHeroProgressionStatService progression, IHeroStatCalculationService stats,
    ICombatPowerService power, ILevelExperienceService experience, IPlayerReadModels readModels,
    IGameTransactionLock locks) : IHeroDevelopmentService
{
    public async Task<HeroUpgradePreviewDto> PreviewUpgradeAsync(string userId, long heroId, int levels, int? targetLevel, bool maximum, CancellationToken ct)
    {
        var state = await LoadAsync(userId, heroId, false, ct);
        if ((maximum && targetLevel.HasValue) || (!targetLevel.HasValue && !maximum && levels < 1))
            throw Error("INVALID_UPGRADE_LEVELS", "Lựa chọn cấp nâng không hợp lệ.", BusinessErrorKind.Validation);
        var target = maximum ? HeroUpgradeCosts.MaximumAffordable(state.Hero.Level, state.Growth, state.Wallet.Gold, state.Wallet.UpgradeMaterials)
            : targetLevel ?? (int)Math.Min((long)state.Hero.Level + levels, state.Growth.MaxLevel);
        return (await PlanAsync(state, "UPGRADE", target, ct)).Preview;
    }

    public async Task<HeroUpgradePreviewDto> PreviewResetAsync(string userId, long heroId, CancellationToken ct) =>
        (await PlanAsync(await LoadAsync(userId, heroId, false, ct), "RESET", 1, ct)).Preview;

    private async Task<HeroDevelopmentState> LoadAsync(string userId, long heroId, bool write, CancellationToken ct)
    {
        var player = await players.GetPlayerByUserIdAsync(userId, ct)
            ?? throw Error("PLAYER_NOT_FOUND", "Không tìm thấy người chơi.", BusinessErrorKind.NotFound);
        if (write) await locks.LockWalletAsync(player.Id, ct);
        var heroes = write ? uow.Repository<HrkPlayerHero>().Query() : uow.ReadOnlyRepository<HrkPlayerHero>().Query();
        var hero = await heroes.FirstOrDefaultAsync(x => x.Id == heroId && x.PlayerId == player.Id && x.IsActive, ct)
            ?? throw Error("HERO_NOT_FOUND", "Không tìm thấy võ tướng thuộc tài khoản này.", BusinessErrorKind.NotFound);
        var wallets = write ? uow.Repository<HrkPlayerWallet>().Query() : uow.ReadOnlyRepository<HrkPlayerWallet>().Query();
        var wallet = await wallets.SingleOrDefaultAsync(x => x.PlayerId == player.Id, ct)
            ?? throw Error("PLAYER_WALLET_NOT_FOUND", "Không tìm thấy ví người chơi.", BusinessErrorKind.NotFound);
        var template = (await templates.GetAllAsync<HrkHeroTemplate>(ct)).Single(x => x.Id == hero.HeroTemplateId);
        var config = (await templates.GetAllAsync<HrkHeroRarityUpgradeConfig>(ct)).Single(x => x.RarityId == template.RarityId);
        return new(hero, wallet, template, config);
    }

    private static BusinessException Error(string code, string message, BusinessErrorKind kind = BusinessErrorKind.Conflict) => new(code, message, kind);
}
