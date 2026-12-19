namespace GAME.Application.DTOs;

/// <summary>A configured stat in display units, including equipped items.</summary>
public sealed record HeroDevelopmentStatDto(string Code, string Name, bool IsPercentage, decimal Before, decimal After);
