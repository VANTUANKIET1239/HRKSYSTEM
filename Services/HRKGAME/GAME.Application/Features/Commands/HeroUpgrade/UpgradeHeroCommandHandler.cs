using Core.Application.CQRS;
using Core.Common.Entity.MyCompany.Shared.Responses;
using GAME.Application.DTOs;
using GAME.Application.Interfaces;

namespace GAME.Application.Features.Commands.HeroUpgrade;

public sealed class UpgradeHeroCommandHandler(IHeroDevelopmentService development)
    : ICommandHandler<UpgradeHeroCommand, BaseResponse<HeroDevelopmentResultDto>>
{
    public async Task<BaseResponse<HeroDevelopmentResultDto>> Handle(UpgradeHeroCommand command, CancellationToken ct) =>
        BaseResponse<HeroDevelopmentResultDto>.SuccessResponse(await development.UpgradeAsync(command.UserId, command.HeroId, command.Request, ct));
}
