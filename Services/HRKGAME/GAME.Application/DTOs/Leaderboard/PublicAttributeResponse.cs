namespace GAME.Application.DTOs.Leaderboard;

/// <summary>A displayed equipment or hero attribute.</summary>
public sealed record PublicAttributeResponse(string Code, string Name, decimal Value, bool IsPercentage)
{
    /// <summary>Value formatted for display; percentage values are percentage points, never a ratio for the UI to infer.</summary>
    public decimal DisplayValue { get; init; } = Value;
}
