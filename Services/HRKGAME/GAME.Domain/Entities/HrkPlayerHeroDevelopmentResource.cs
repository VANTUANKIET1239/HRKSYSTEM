namespace GAME.Domain.Entities;

public sealed class HrkPlayerHeroDevelopmentResource
{
    public long Id { get; set; }
    public long HistoryId { get; set; }
    public string ResourceCode { get; set; } = "";
    public string Kind { get; set; } = "";
    public long Amount { get; set; }
}
