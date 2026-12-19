using Core.Application.CQRS;
using Core.Common.Entity.MyCompany.Shared.Responses;
using GAME.Application.DTOs;
using GAME.Application.Interfaces;

namespace GAME.Application.Features.Commands.HeroUpgrade;

public sealed record UpgradeHeroCommand(string UserId, long HeroId, UpgradeHeroRequestDto Request)
    : ICommand<BaseResponse<HeroDevelopmentResultDto>>, IPlayerPowerChangeCommand;
