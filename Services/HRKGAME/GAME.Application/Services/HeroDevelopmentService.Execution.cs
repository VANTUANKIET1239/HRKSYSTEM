using System.Text.Json;
using GAME.Application.DTOs;
using GAME.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GAME.Application.Services;

public sealed partial class HeroDevelopmentService
{
    public Task<HeroDevelopmentResultDto> UpgradeAsync(string userId, long heroId, UpgradeHeroRequestDto request, CancellationToken ct) =>
        ExecuteAsync(userId, heroId, "UPGRADE", request.RequestId, request.TargetLevel, request.PreviewToken, ct);

    public Task<HeroDevelopmentResultDto> ResetAsync(string userId, long heroId, ResetHeroRequestDto request, CancellationToken ct) =>
        ExecuteAsync(userId, heroId, "RESET", request.RequestId, 1, request.PreviewToken, ct);

    private async Task<HeroDevelopmentResultDto> ExecuteAsync(string userId, long heroId, string operation, Guid requestId, int target, string token, CancellationToken ct)
    {
        if (requestId == Guid.Empty || string.IsNullOrWhiteSpace(token) || token.Length != 64)
            throw Error("INVALID_HERO_DEVELOPMENT_REQUEST", "Yêu cầu phải có mã giao dịch và bản xem trước hợp lệ.", Core.Common.Errors.BusinessErrorKind.Validation);
        var state = await LoadAsync(userId, heroId, true, ct);
        var inputHash = Hash(JsonSerializer.Serialize(new { heroId, operation, target, token }));
        var prior = await uow.ReadOnlyRepository<HrkPlayerHeroDevelopmentHistory>().Query()
            .Include(x => x.Resources).SingleOrDefaultAsync(x => x.PlayerId == state.Hero.PlayerId && x.RequestId == requestId, ct);
        if (prior != null)
        {
            if (prior.RequestHash != inputHash) throw Error("REQUEST_ID_CONFLICT", "Mã giao dịch đã được dùng cho yêu cầu khác.");
            return await ResultAsync(userId, prior, ct);
        }
        var plan = await PlanAsync(state, operation, target, ct);
        var preview = plan.Preview;
        if (preview.PreviewToken != token) throw Error("HERO_PREVIEW_CHANGED", "Dữ liệu đã thay đổi. Vui lòng xem trước lại trước khi xác nhận.");
        if (!preview.CanExecute) throw Error("HERO_DEVELOPMENT_UNAVAILABLE", preview.Reason!);
        var history = new HrkPlayerHeroDevelopmentHistory
        {
            PlayerId = state.Hero.PlayerId, PlayerHeroId = heroId, RequestId = requestId, RequestHash = inputHash, Operation = operation,
            OldLevel = state.Hero.Level, NewLevel = target, OldExp = state.Hero.Exp, NewExp = preview.NextExp,
            OldPower = preview.CurrentPower, NewPower = preview.NextPower
        };
        if (operation == "UPGRADE")
        {
            AddResource(history, "GOLD", "SPEND", preview.GoldCost);
            AddResource(history, "UPGRADE_MATERIAL", "SPEND", preview.MaterialCost);
        }
        else
        {
            AddResource(history, "GOLD", "REFUND", preview.GoldRefund);
            AddResource(history, "UPGRADE_MATERIAL", "REFUND", preview.MaterialRefund);
            AddResource(history, "GOLD", "FEE", preview.GoldFee);
        }
        await uow.Repository<HrkPlayerHeroDevelopmentHistory>().AddAsync(history);
        state.Wallet.Gold = preview.GoldAfter;
        state.Wallet.UpgradeMaterials = checked((int)preview.MaterialsAfter);
        state.Wallet.UpdatedOn = DateTime.UtcNow;
        state.Hero.Level = target;
        state.Hero.Exp = preview.NextExp;
        var requirement = await experience.GetHeroRequirementAsync(target, ct);
        state.Hero.MaxExp = requirement.IsMaxLevel || target == state.Growth.MaxLevel ? 0 : requirement.RequiredExp;
        state.Hero.CurrentStats = JsonSerializer.Serialize(plan.BaseStats);
        state.Hero.Power = preview.NextPower;
        state.Hero.UpdatedOn = DateTime.UtcNow;
        await uow.SaveChangesAsync(ct);
        foreach (var investment in plan.Investments) investment.SettledByHistoryId = history.Id;
        await uow.SaveChangesAsync(ct);
        return await ResultAsync(userId, history, ct);
    }

    private async Task<HeroDevelopmentResultDto> ResultAsync(string userId, HrkPlayerHeroDevelopmentHistory history, CancellationToken ct)
    {
        var hero = await readModels.GetPlayerHeroDetailAsync(userId, history.PlayerHeroId, ct)
            ?? throw Error("HERO_NOT_FOUND", "Không tìm thấy võ tướng thuộc tài khoản này.", Core.Common.Errors.BusinessErrorKind.NotFound);
        return new(history.RequestId, history.Operation, history.OldLevel, history.NewLevel, history.OldPower, history.NewPower,
            history.Resources.OrderBy(x => x.ResourceCode).ThenBy(x => x.Kind)
                .Select(x => new HeroDevelopmentResourceDto(x.ResourceCode, x.Kind, x.Amount)).ToList(), hero);
    }

    private static void AddResource(HrkPlayerHeroDevelopmentHistory history, string code, string kind, long amount)
    {
        if (amount > 0) history.Resources.Add(new() { ResourceCode = code, Kind = kind, Amount = amount });
    }
}
