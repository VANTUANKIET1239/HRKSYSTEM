namespace GAME.Domain.Entities;

public sealed class HrkHeroResetConfig
{
    public int Id { get; set; } = 1;
    public bool IsEnabled { get; set; } = true;
    public decimal GoldRefundPercent { get; set; } = 100;
    public decimal MaterialRefundPercent { get; set; } = 100;
    public long GoldFee { get; set; }
}
