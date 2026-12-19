namespace GAME.Application.DTOs;

/// <summary>A read-only plan for a level upgrade or level reset. Percentage stats use percentage points.</summary>
public sealed record HeroUpgradePreviewDto
{
    public long HeroId { get; init; }
    public string Operation { get; init; } = "UPGRADE";
    public int CurrentLevel { get; init; }
    public int NextLevel { get; init; }
    public int CurrentExp { get; init; }
    public int NextExp { get; init; }
    public int MaxLevel { get; init; }
    public long GoldCost { get; init; }
    public long MaterialCost { get; init; }
    public long GoldRefund { get; init; }
    public long MaterialRefund { get; init; }
    public long GoldFee { get; init; }
    public long WalletGold { get; init; }
    public int WalletMaterials { get; init; }
    public long GoldAfter { get; init; }
    public long MaterialsAfter { get; init; }
    public int CurrentPower { get; init; }
    public int NextPower { get; init; }
    public bool CanExecute { get; init; }
    public string? Reason { get; init; }
    public string PreviewToken { get; init; } = "";
    public CalculatedStatsDto CurrentStats { get; init; } = new();
    public CalculatedStatsDto NextStats { get; init; } = new();
    public CalculatedStatsDto StatIncrease { get; init; } = new();
    public IReadOnlyList<HeroDevelopmentStatDto> Stats { get; init; } = [];
}
