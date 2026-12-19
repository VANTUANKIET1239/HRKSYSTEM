namespace GAME.Domain.Entities;

public sealed class HrkPlayerHeroDevelopmentHistory
{
    public long Id { get; set; }
    public long PlayerId { get; set; }
    public long PlayerHeroId { get; set; }
    public Guid RequestId { get; set; }
    public string Operation { get; set; } = "";
    public string RequestHash { get; set; } = "";
    public int OldLevel { get; set; }
    public int NewLevel { get; set; }
    public int OldExp { get; set; }
    public int NewExp { get; set; }
    public int OldPower { get; set; }
    public int NewPower { get; set; }
    public long? SettledByHistoryId { get; set; }
    public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
    public ICollection<HrkPlayerHeroDevelopmentResource> Resources { get; set; } = new List<HrkPlayerHeroDevelopmentResource>();
}
