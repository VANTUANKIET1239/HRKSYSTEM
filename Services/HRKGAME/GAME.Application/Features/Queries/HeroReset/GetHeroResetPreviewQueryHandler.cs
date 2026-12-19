using Core.Application.CQRS;
using Core.Common.Entity.MyCompany.Shared.Responses;
using GAME.Application.DTOs;
using GAME.Application.Interfaces;

namespace GAME.Application.Features.Queries.HeroReset;

public sealed class GetHeroResetPreviewQueryHandler(IHeroDevelopmentService development)
    : IQueryHandler<GetHeroResetPreviewQuery, BaseResponse<HeroUpgradePreviewDto>>
{
    public async Task<BaseResponse<HeroUpgradePreviewDto>> Handle(GetHeroResetPreviewQuery query, CancellationToken ct) =>
        BaseResponse<HeroUpgradePreviewDto>.SuccessResponse(await development.PreviewResetAsync(query.UserId, query.HeroId, ct));
}
