using Core.Application.CQRS;
using Core.Common.Entity.MyCompany.Shared.Responses;
using GAME.Application.DTOs;
using GAME.Application.Interfaces;

namespace GAME.Application.Features.Queries.HeroUpgrade;

public sealed class GetHeroUpgradePreviewQueryHandler(IHeroDevelopmentService development)
    : IQueryHandler<GetHeroUpgradePreviewQuery, BaseResponse<HeroUpgradePreviewDto>>
{
    public async Task<BaseResponse<HeroUpgradePreviewDto>> Handle(GetHeroUpgradePreviewQuery query, CancellationToken ct) =>
        BaseResponse<HeroUpgradePreviewDto>.SuccessResponse(await development.PreviewUpgradeAsync(query.UserId, query.HeroId, query.Levels, query.TargetLevel, query.Maximum, ct));
}
