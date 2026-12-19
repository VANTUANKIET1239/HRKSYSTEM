using Core.Application.CQRS;
using Core.Common.Entity.MyCompany.Shared.Responses;
using GAME.Application.DTOs;

namespace GAME.Application.Features.Queries.HeroReset;

public sealed record GetHeroResetPreviewQuery(string UserId, long HeroId) : IQuery<BaseResponse<HeroUpgradePreviewDto>>;
