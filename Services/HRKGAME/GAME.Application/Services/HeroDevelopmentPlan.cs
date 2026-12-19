using GAME.Application.DTOs;
using GAME.Domain.Entities;

namespace GAME.Application.Services;

internal sealed record HeroDevelopmentPlan(HeroUpgradePreviewDto Preview, CalculatedStatsDto BaseStats,
    IReadOnlyList<HrkPlayerHeroDevelopmentHistory> Investments);
