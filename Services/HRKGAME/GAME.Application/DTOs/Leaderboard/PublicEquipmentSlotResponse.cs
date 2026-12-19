namespace GAME.Application.DTOs.Leaderboard;

/// <summary>An equipment slot's display metadata from the item category catalog, including empty slots.</summary>
public sealed record PublicEquipmentSlotResponse(string Code, string Name, int DisplayOrder);
