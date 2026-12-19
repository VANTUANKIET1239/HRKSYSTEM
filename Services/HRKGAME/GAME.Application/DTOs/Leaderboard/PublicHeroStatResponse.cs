namespace GAME.Application.DTOs.Leaderboard;

/// <summary>A calculated hero stat with catalog metadata. Percentage values are percentage points: 0.5 means 0.5%.</summary>
public sealed record PublicHeroStatResponse(string Code, string Name, decimal Value, bool IsPercentage, int DisplayOrder);
