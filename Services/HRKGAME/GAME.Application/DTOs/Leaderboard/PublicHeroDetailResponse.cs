namespace GAME.Application.DTOs.Leaderboard;

/// <summary>A public hero detail restricted to the target player's default formation.</summary>
public sealed record PublicHeroDetailResponse(long Id, string Name, string? Avatar, string RarityCode,
    int Level, int Stars, long Power, string FactionName, string ClassName, CalculatedStatsDto Stats,
    IReadOnlyList<SkillTemplateDto> Skills, IReadOnlyList<PublicEquipmentResponse> Equipment)
{
    /// <summary>Hero stat display rows in catalog order; labels and percentage flags come from attribute definitions.</summary>
    public IReadOnlyList<PublicHeroStatResponse> StatAttributes { get; init; } = [];

    /// <summary>Configured equipment slots in catalog order, including slots without an equipped item.</summary>
    public IReadOnlyList<PublicEquipmentSlotResponse> EquipmentSlots { get; init; } = [];
}
