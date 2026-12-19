namespace GAME.Application.DTOs;

/// <summary>An actual resource movement in a hero development receipt.</summary>
public sealed record HeroDevelopmentResourceDto(string ResourceCode, string Kind, long Amount);
