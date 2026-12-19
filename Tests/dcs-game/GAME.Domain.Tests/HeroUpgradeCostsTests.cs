using GAME.Application.Services;
using GAME.Domain.Entities;
using Xunit;

namespace GAME.Domain.Tests;

public sealed class HeroUpgradeCostsTests
{
    [Fact]
    public void PricesAllFiveLevelsAndRespectsBothWalletResources()
    {
        var config = new HrkHeroRarityUpgradeConfig { MaxLevel = 100, BaseGoldCost = 10, GoldCostPerLevel = 2, BaseMaterialCost = 1, MaterialCostPerLevel = 1 };
        Assert.Equal((70L, 15L), HeroUpgradeCosts.Calculate(1, 6, config));
        Assert.Equal(6, HeroUpgradeCosts.MaximumAffordable(1, config, 70, 15));
        Assert.Equal(5, HeroUpgradeCosts.MaximumAffordable(1, config, 69, 15));
        Assert.Equal(5, HeroUpgradeCosts.MaximumAffordable(1, config, 70, 14));
        Assert.Equal(1, HeroUpgradeCosts.MaximumAffordable(1, config, 9, 100));
    }

    [Fact]
    public void MaximumHandlesFreeUpgradesAndLargePricesWithoutARepeatedLevelLoop()
    {
        var config = new HrkHeroRarityUpgradeConfig { MaxLevel = 1000000 };
        Assert.Equal(1000000, HeroUpgradeCosts.MaximumAffordable(1, config, 0, 0));
        config.BaseGoldCost = long.MaxValue;
        Assert.Equal(2, HeroUpgradeCosts.MaximumAffordable(1, config, long.MaxValue, 0));
        Assert.Throws<OverflowException>(() => HeroUpgradeCosts.Calculate(1, 3, config));
    }

    [Theory]
    [InlineData(101, 50, 50)]
    [InlineData(101, 100, 101)]
    [InlineData(101, 0, 0)]
    public void RefundRoundsDownAndNeverExceedsRecordedInvestment(long spent, int percent, long expected) =>
        Assert.Equal(expected, HeroUpgradeCosts.Refund(spent, percent));
}
