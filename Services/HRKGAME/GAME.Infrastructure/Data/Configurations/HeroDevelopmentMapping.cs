using GAME.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GAME.Infrastructure.Data.Configurations;

public static class HeroDevelopmentMapping
{
    public static void ConfigureHeroDevelopment(this ModelBuilder model)
    {
        model.Entity<HrkHeroResetConfig>(b =>
        {
            b.ToTable("HRK_HeroResetConfigs", t => t.HasCheckConstraint("CK_HeroResetConfig_Values", "[Id]=1 AND [GoldRefundPercent] BETWEEN 0 AND 100 AND [MaterialRefundPercent] BETWEEN 0 AND 100 AND [GoldFee]>=0"));
            b.HasKey(x => x.Id);
            b.Property(x => x.Id).ValueGeneratedNever();
            b.Property(x => x.GoldRefundPercent).HasPrecision(5, 2);
            b.Property(x => x.MaterialRefundPercent).HasPrecision(5, 2);
        });
        model.Entity<HrkPlayerHeroDevelopmentHistory>(b =>
        {
            b.ToTable("HRK_PlayerHeroDevelopmentHistories");
            b.HasKey(x => x.Id);
            b.Property(x => x.Operation).HasMaxLength(16).IsRequired();
            b.Property(x => x.RequestHash).HasMaxLength(64).IsRequired();
            b.HasIndex(x => new { x.PlayerId, x.RequestId }).IsUnique();
            b.HasIndex(x => new { x.PlayerHeroId, x.Operation, x.SettledByHistoryId });
            b.HasOne<HrkPlayer>().WithMany().HasForeignKey(x => x.PlayerId).OnDelete(DeleteBehavior.NoAction);
            b.HasOne<HrkPlayerHero>().WithMany().HasForeignKey(x => x.PlayerHeroId).OnDelete(DeleteBehavior.NoAction);
            b.HasOne<HrkPlayerHeroDevelopmentHistory>().WithMany().HasForeignKey(x => x.SettledByHistoryId).OnDelete(DeleteBehavior.NoAction);
            b.HasMany(x => x.Resources).WithOne().HasForeignKey(x => x.HistoryId).OnDelete(DeleteBehavior.NoAction);
        });
        model.Entity<HrkPlayerHeroDevelopmentResource>(b =>
        {
            b.ToTable("HRK_PlayerHeroDevelopmentResources", t => t.HasCheckConstraint("CK_HeroDevelopmentResource_Values", "[Amount]>=0 AND [ResourceCode] IN ('GOLD','UPGRADE_MATERIAL') AND [Kind] IN ('SPEND','REFUND','FEE')"));
            b.HasKey(x => x.Id);
            b.Property(x => x.ResourceCode).HasMaxLength(32).IsRequired();
            b.Property(x => x.Kind).HasMaxLength(16).IsRequired();
            b.HasIndex(x => new { x.HistoryId, x.ResourceCode, x.Kind }).IsUnique();
        });
    }
}
