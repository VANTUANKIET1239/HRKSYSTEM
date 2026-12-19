using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using GAME.Application.Common.Helpers;
using GAME.Application.DTOs;
using GAME.Application.Templates;
using GAME.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GAME.Application.Services;

public sealed partial class HeroDevelopmentService
{
    private async Task<HeroDevelopmentPlan> PlanAsync(HeroDevelopmentState state, string operation, int target, CancellationToken ct)
    {
        var (hero, wallet, template, config) = state;
        var reset = operation == "RESET";
        if (target < (reset ? 1 : hero.Level) || target > config.MaxLevel)
            throw Error("INVALID_UPGRADE_LEVELS", "Lựa chọn cấp nâng không hợp lệ.", Core.Common.Errors.BusinessErrorKind.Validation);
        var investment = reset ? await uow.Repository<HrkPlayerHeroDevelopmentHistory>().Query()
            .Where(x => x.PlayerHeroId == hero.Id && x.Operation == "UPGRADE" && x.SettledByHistoryId == null)
            .Include(x => x.Resources).OrderBy(x => x.Id).ToListAsync(ct) : [];
        long goldCost = 0, materialCost = 0, goldRefund = 0, materialRefund = 0, fee = 0;
        string? reason = null;
        HrkHeroResetConfig? resetConfig = null;
        if (reset)
        {
            resetConfig = await uow.ReadOnlyRepository<HrkHeroResetConfig>().Query().SingleOrDefaultAsync(x => x.Id == 1, ct);
            if (resetConfig?.IsEnabled != true) reason = "Hoàn nguyên cấp độ đang tạm ngừng.";
            else
            {
                var amounts = investment.SelectMany(x => x.Resources).Where(x => x.Kind == "SPEND").ToList();
                goldRefund = HeroUpgradeCosts.Refund(amounts.Where(x => x.ResourceCode == "GOLD").Sum(x => x.Amount), resetConfig.GoldRefundPercent);
                materialRefund = HeroUpgradeCosts.Refund(amounts.Where(x => x.ResourceCode == "UPGRADE_MATERIAL").Sum(x => x.Amount), resetConfig.MaterialRefundPercent);
                fee = resetConfig.GoldFee;
            }
            if (hero.Level == 1 && hero.Exp == 0) reason = "Võ tướng đã ở cấp 1 và không có EXP để hoàn nguyên.";
        }
        else
        {
            (goldCost, materialCost) = HeroUpgradeCosts.Calculate(hero.Level, target, config);
            if (target == hero.Level) reason = hero.Level >= config.MaxLevel ? "Võ tướng đã đạt cấp tối đa." : "Không đủ tài nguyên để nâng thêm cấp.";
        }
        var goldBalance = (decimal)wallet.Gold - goldCost + goldRefund - fee;
        var goldAfter = (long)Math.Clamp(goldBalance, long.MinValue, long.MaxValue);
        var materialsAfter = checked((long)wallet.UpgradeMaterials - materialCost + materialRefund);
        if (goldAfter < 0) reason = "Không đủ vàng để thực hiện.";
        if (materialsAfter < 0) reason = "Không đủ đá nâng cấp để thực hiện.";
        if (materialsAfter > int.MaxValue) reason = "Đá nâng cấp sau hoàn nguyên vượt giới hạn ví.";
        if (goldBalance > long.MaxValue) reason = "Vàng sau hoàn nguyên vượt giới hạn ví.";
        var bonuses = await TemplateHydration.HeroBonusesAsync(uow, templates, hero.Id, ct);
        var starGrowth = (await templates.GetAllAsync<HrkHeroStarUpgradeConfig>(ct))
            .Where(x => x.RarityId == template.RarityId && x.NextStar == hero.Stars && x.IsEnabled)
            .Select(x => x.GrowthBonusPercent).FirstOrDefault();
        var nextBase = progression.Calculate(template, target, config.StatGrowthRate, starGrowth, bonuses.Select(x => (x.Code, x.Value)));
        var equipment = await EquipmentBatchLoader.LoadForHeroesAsync(uow, hero.PlayerId, [hero.Id], ct, templates);
        equipment.TryGetValue(hero.Id, out var equipped);
        var before = stats.CalculateStats(View(hero, template, hero.Level, hero.CurrentStats), equipped);
        var after = stats.CalculateStats(View(hero, template, target, JsonSerializer.Serialize(nextBase)), equipped);
        var definitions = (await templates.GetAllAsync<HrkAttributeType>(ct))
            .Select(x => (Definition: x, Code: HeroStatCode.Normalize(x.Code)))
            .Where(x => x.Code != null).GroupBy(x => x.Code!)
            .Select(g => g.OrderByDescending(x => x.Definition.Code.Equals(x.Code, StringComparison.OrdinalIgnoreCase))
                .ThenBy(x => x.Definition.DisplayOrder).ThenBy(x => x.Definition.Id).First())
            .OrderBy(x => x.Definition.DisplayOrder).ThenBy(x => x.Definition.Id).ToList();
        var changes = definitions.Select(x => new HeroDevelopmentStatDto(x.Code!, x.Definition.Name, x.Definition.IsPercentage,
            before.Breakdowns.FirstOrDefault(b => b.StatCode == x.Code)?.Total ?? 0,
            after.Breakdowns.FirstOrDefault(b => b.StatCode == x.Code)?.Total ?? 0)).ToList();
        var requirement = await experience.GetHeroRequirementAsync(target, ct);
        var preview = new HeroUpgradePreviewDto
        {
            HeroId = hero.Id, Operation = operation, CurrentLevel = hero.Level, NextLevel = target,
            CurrentExp = hero.Exp, NextExp = reset || requirement.IsMaxLevel || target == config.MaxLevel ? 0 : hero.Exp, MaxLevel = config.MaxLevel,
            GoldCost = goldCost, MaterialCost = materialCost, GoldRefund = goldRefund, MaterialRefund = materialRefund, GoldFee = fee,
            WalletGold = wallet.Gold, WalletMaterials = wallet.UpgradeMaterials, GoldAfter = goldAfter, MaterialsAfter = materialsAfter,
            CurrentPower = await power.CalculateAsync(before.FinalStats, ct), NextPower = await power.CalculateAsync(after.FinalStats, ct),
            CurrentStats = before.FinalStats, NextStats = after.FinalStats, StatIncrease = progression.Subtract(after.FinalStats, before.FinalStats),
            Stats = changes, CanExecute = reason == null, Reason = reason
        };
        // Stable content fingerprint: no preview rows or expiring server-side sessions are needed.
        // Include progression inputs even when their rounded result has not changed.
        var token = Hash(JsonSerializer.Serialize(new { Preview = preview, HeroStars = hero.Stars, hero.AuraTier,
            Growth = new { config.StatGrowthRate, config.MaxLevel, config.BaseGoldCost, config.GoldCostPerLevel, config.BaseMaterialCost, config.MaterialCostPerLevel },
            Reset = resetConfig, Requirement = requirement,
            Investments = investment.Select(x => x.Id).ToArray() }));
        return new(preview with { PreviewToken = token }, nextBase, investment);
    }

    private static HrkPlayerHero View(HrkPlayerHero hero, HrkHeroTemplate template, int level, string? currentStats) => new()
    {
        Id = hero.Id, PlayerId = hero.PlayerId, HeroTemplateId = hero.HeroTemplateId, HeroTemplate = template,
        Level = level, Stars = hero.Stars, AuraTier = hero.AuraTier, CurrentStats = currentStats
    };

    private static string Hash(string value) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value)));
}
