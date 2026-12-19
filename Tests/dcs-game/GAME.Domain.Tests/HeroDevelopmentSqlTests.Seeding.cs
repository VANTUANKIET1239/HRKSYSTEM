using System.Text.Json;
using GAME.Application.Services;
using GAME.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GAME.Domain.Tests;

public sealed partial class HeroDevelopmentSqlTests
{
    private async Task<(HrkPlayer Player, HrkPlayerHero Hero)> SeedAsync(int level = 1)
    {
        var player = await database.PlayerAsync(gold: 10000);
        await using var db = database.Context();
        var template = await db.HeroTemplates.FirstAsync();
        var ownTemplate = new HrkHeroTemplate
        {
            Name = "Development hero", Avatar = "/hero.png", RarityId = template.RarityId,
            FactionId = template.FactionId, ClassId = template.ClassId,
            BaseHp = 1000, BaseAtk = 100, BaseDef = 50, BaseSpd = 10, BaseCrit = 5, BaseCritDmg = 150
        };
        db.Add(ownTemplate);
        var config = await db.HeroRarityUpgradeConfigs.SingleAsync(x => x.RarityId == template.RarityId);
        config.BaseGoldCost = 10;
        config.GoldCostPerLevel = 2;
        config.BaseMaterialCost = 1;
        config.MaterialCostPerLevel = 1;
        config.StatGrowthRate = .05m;
        config.MaxLevel = 100;
        var levels = await db.HeroLevelConfigs.Select(x => x.Level).ToListAsync();
        foreach (var n in Enumerable.Range(1, 100).Except(levels)) db.HeroLevelConfigs.Add(new() { Level = n, RequiredExp = n * 500, IsMaxLevel = n == 100, IsActive = true });
        var resetConfig = await db.Set<HrkHeroResetConfig>().SingleOrDefaultAsync();
        if (resetConfig == null) db.Add(resetConfig = new HrkHeroResetConfig());
        resetConfig.IsEnabled = true;
        resetConfig.GoldFee = 0;
        resetConfig.GoldRefundPercent = resetConfig.MaterialRefundPercent = 100;
        var hp = await db.AttributeTypes.SingleOrDefaultAsync(x => x.Code == "HP");
        if (hp == null) db.Add(hp = new HrkAttributeType { Code = "HP", Name = "Health", DisplayOrder = 1 });
        if (!await db.CombatPowerConfigs.AnyAsync(x => x.StatCode == "HP")) db.CombatPowerConfigs.Add(new() { StatCode = "HP", PowerPerUnit = 1, IsEnabled = true });
        await db.SaveChangesAsync();
        var crit = await db.AttributeTypes.SingleAsync(x => x.Code == "CRIT_RATE");
        var hero = new HrkPlayerHero
        {
            PlayerId = player.Id, HeroTemplateId = ownTemplate.Id, HeroTemplate = ownTemplate, Level = level, Exp = 17, MaxExp = level * 500,
            Stars = 2, AuraTier = 2, IsLocked = true, IsFavorite = true,
            CurrentStats = JsonSerializer.Serialize(new HeroProgressionStatService().Calculate(ownTemplate, level, .05m, 0, [("CRIT_RATE", 2m)]))
        };
        db.Add(hero);
        var wallet = await db.PlayerWallets.SingleAsync(x => x.PlayerId == player.Id);
        wallet.UpgradeMaterials = 1000;
        await db.SaveChangesAsync();
        db.Add(new HrkPlayerHeroBonusAttribute { PlayerHeroId = hero.Id, AttributeTypeId = crit.Id, Value = 2, IsPercentage = true, UnlockedAtStar = 2, RollSeed = Guid.NewGuid() });
        var item = new HrkItemTemplate { Code = "DEV_" + Guid.NewGuid().ToString("N"), Name = "Test equipment", RarityId = template.RarityId,
            Category = new HrkItemCategory { Code = "DEV_" + Guid.NewGuid().ToString("N"), Name = "Equipment", IsEquipment = true } };
        var inventory = new HrkPlayerInventory { PlayerId = player.Id, ItemTemplate = item, IsEquipped = true, EquippedHeroId = hero.Id,
            Attributes = [new() { AttributeTypeId = hp.Id, BaseRolledValue = 500, CurrentValue = 500 }] };
        db.Add(inventory);
        await db.SaveChangesAsync();
        db.Add(new HrkPlayerEquipment { PlayerId = player.Id, HeroId = hero.Id, WeaponId = inventory.Id });
        var stoneId = await db.ItemTemplates.Select(x => x.Id).FirstAsync();
        var formation = new HrkFormationTemplate { Code = "DEV_" + Guid.NewGuid().ToString("N"), Name = "Default", MaxLevel = 1,
            Slots = [new() { Slot = 1 }], LevelConfigs = [new() { Level = 1, StoneItemTemplateId = stoneId, StatBonusJson = "{}" }] };
        db.Add(new HrkPlayerFormation { PlayerId = player.Id, FormationTemplate = formation, Position1 = hero.Id, IsSelected = true });
        await db.SaveChangesAsync();
        return (player, hero);
    }
}
