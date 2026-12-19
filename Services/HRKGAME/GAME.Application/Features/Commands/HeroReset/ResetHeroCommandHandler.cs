using Core.Application.CQRS;
using Core.Common.Entity.MyCompany.Shared.Responses;
using GAME.Application.DTOs;
using GAME.Application.Interfaces;

namespace GAME.Application.Features.Commands.HeroReset;

public sealed class ResetHeroCommandHandler(IHeroDevelopmentService development)
    : ICommandHandler<ResetHeroCommand, BaseResponse<HeroDevelopmentResultDto>>
{
    public async Task<BaseResponse<HeroDevelopmentResultDto>> Handle(ResetHeroCommand command, CancellationToken ct) =>
        BaseResponse<HeroDevelopmentResultDto>.SuccessResponse(await development.ResetAsync(command.UserId, command.HeroId, command.Request, ct));
}
