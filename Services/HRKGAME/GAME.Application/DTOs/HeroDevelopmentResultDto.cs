namespace GAME.Application.DTOs;

/// <summary>Immutable operation receipt and the hero's current detail, also returned on retry.</summary>
public sealed record HeroDevelopmentResultDto(Guid RequestId, string Operation, int OldLevel, int NewLevel,
    int OldPower, int NewPower, IReadOnlyList<HeroDevelopmentResourceDto> Resources, PlayerHeroDetailDto Hero);
