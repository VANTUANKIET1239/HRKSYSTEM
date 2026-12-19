using GAME.Domain.Entities;

namespace GAME.Application.Services;

/// <summary>Prices every purchased level, excluding levels earned through combat.</summary>
public static class HeroUpgradeCosts
{
    public static (long Gold, long Materials) Calculate(int current, int target, HrkHeroRarityUpgradeConfig config)
    {
        if (current < 1 || target < current || target > config.MaxLevel || config.MaxLevel < 1 ||
            config.BaseGoldCost < 0 || config.GoldCostPerLevel < 0 || config.BaseMaterialCost < 0 || config.MaterialCostPerLevel < 0)
            throw new ArgumentOutOfRangeException(nameof(target), "Invalid level progression configuration or target.");
        decimal count = target - current;
        decimal steps = count * (2m * (current - 1) + count - 1) / 2m;
        return (checked((long)(count * config.BaseGoldCost + steps * config.GoldCostPerLevel)),
            checked((long)(count * config.BaseMaterialCost + steps * config.MaterialCostPerLevel)));
    }

    public static int MaximumAffordable(int current, HrkHeroRarityUpgradeConfig config, long gold, int materials)
    {
        var low = current;
        var high = config.MaxLevel;
        while (low < high)
        {
            var middle = low + (int)(((long)high - low + 1) / 2);
            bool affordable;
            try
            {
                var cost = Calculate(current, middle, config);
                affordable = cost.Gold <= gold && cost.Materials <= materials;
            }
            catch (OverflowException) { affordable = false; }
            if (affordable) low = middle;
            else high = middle - 1;
        }
        return low;
    }

    public static long Refund(long spent, decimal percent)
    {
        if (spent < 0 || percent is < 0 or > 100) throw new ArgumentOutOfRangeException(nameof(percent));
        return checked((long)decimal.Floor(spent * percent / 100m));
    }
}
