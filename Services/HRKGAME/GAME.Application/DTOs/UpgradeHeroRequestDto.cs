namespace GAME.Application.DTOs;

/// <summary>Confirms a target level; MAX is resolved by preview and never submitted as an open-ended purchase.</summary>
public sealed record UpgradeHeroRequestDto(Guid RequestId, int TargetLevel, string PreviewToken);
