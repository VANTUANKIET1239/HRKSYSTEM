namespace GAME.Application.DTOs;

/// <summary>Confirms the exact reset preview previously displayed to the player.</summary>
public sealed record ResetHeroRequestDto(Guid RequestId, string PreviewToken);
