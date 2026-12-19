using Core.Application.CQRS;
using Core.Common.Entity.MyCompany.Shared.Responses;
using GAME.Application.DTOs;

namespace GAME.Application.Features.Queries.HeroUpgrade;

public sealed record GetHeroUpgradePreviewQuery(string UserId, long HeroId, int Levels = 1, int? TargetLevel = null, bool Maximum = false)
    : IQuery<BaseResponse<HeroUpgradePreviewDto>>;
