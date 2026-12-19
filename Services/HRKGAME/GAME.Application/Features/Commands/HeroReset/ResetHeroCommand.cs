using Core.Application.CQRS;
using Core.Common.Entity.MyCompany.Shared.Responses;
using GAME.Application.DTOs;
using GAME.Application.Interfaces;

namespace GAME.Application.Features.Commands.HeroReset;

public sealed record ResetHeroCommand(string UserId, long HeroId, ResetHeroRequestDto Request)
    : ICommand<BaseResponse<HeroDevelopmentResultDto>>, IPlayerPowerChangeCommand;
