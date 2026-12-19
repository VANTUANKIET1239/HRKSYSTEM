using GAME.Application.Common.Mappings;
using GAME.Application.DTOs;
using GAME.Domain.Entities;
using Xunit;

namespace GAME.Domain.Tests;

public sealed class PublicHeroDisplayMapperTests
{
    [Fact]
    public void CatalogControlsNamesFlagsAndOrderAndAliasesDoNotDuplicateStats()
    {
        var hero = new PlayerHeroDetailDto
        {
            StatBreakdowns = [new() { StatCode = "ATK", Total = 120 }, new() { StatCode = "MAGIC_DAMAGE", Total = 70 },
                new() { StatCode = "CRIT_RATE", Total = .5m }]
        };
        HrkAttributeType[] definitions = [
            new() { Id = 1, Code = "PHYSICAL_ATK", Name = "Legacy attack", DisplayOrder = 0 },
            new() { Id = 2, Code = "ATK", Name = "Configured attack", DisplayOrder = 8 },
            new() { Id = 3, Code = "CRIT_RATE", Name = "Configured crit", IsPercentage = true, DisplayOrder = 1 },
            new() { Id = 4, Code = "MAGIC_ATK", Name = "Configured magic", DisplayOrder = 4 },
            new() { Id = 5, Code = "UNKNOWN", Name = "Not a calculated hero stat", DisplayOrder = 2 }
        ];
        var rows = PublicHeroDisplayMapper.Stats(hero, definitions);
        Assert.Equal(new[] { "CRIT_RATE", "MAGIC_ATK", "ATK" }, rows.Select(x => x.Code));
        Assert.Equal(new[] { "Configured crit", "Configured magic", "Configured attack" }, rows.Select(x => x.Name));
        Assert.Equal(.5m, rows[0].Value); // 0.5%, not 50%.
        Assert.True(rows[0].IsPercentage);
        Assert.Equal(70, rows[1].Value);
        Assert.Equal(120, rows[2].Value);
        Assert.False(rows[2].IsPercentage);
    }

    [Fact]
    public void EmptyMetadataDoesNotFallBackToAStaticStatOrSlotList()
    {
        Assert.Empty(PublicHeroDisplayMapper.Stats(new() { StatBreakdowns = [new() { StatCode = "HP", Total = 100 }] }, []));
        Assert.Empty(PublicHeroDisplayMapper.Slots([]));
    }

    [Fact]
    public void EquipmentCategoriesSupplySlotLabelsAndOrderAndExcludeMaterials()
    {
        var slots = PublicHeroDisplayMapper.Slots([
            new() { Id = 2, Code = "BOOTS", Name = "Configured boots", IsEquipment = true, DisplayOrder = 7 },
            new() { Id = 1, Code = "WEAPON", Name = "Configured weapon", IsEquipment = true, DisplayOrder = 2 },
            new() { Id = 3, Code = "MATERIAL", Name = "Not a slot", IsEquipment = false, DisplayOrder = 0 }
        ]);
        Assert.Equal(new[] { "WEAPON", "BOOTS" }, slots.Select(x => x.Code));
        Assert.Equal("Configured boots", slots[1].Name);
    }

    [Theory]
    [InlineData(.2, true, 20)]
    [InlineData(20, true, 20)]
    [InlineData(.5, false, .5)]
    public void EquipmentPreservesRawValueAndSuppliesItsDisplayValue(decimal raw, bool percentage, decimal display)
    {
        var attribute = PublicHeroDisplayMapper.EquipmentAttribute(new()
        { AttributeCode = "TEST", AttributeName = "Configured name", Value = raw, IsPercentage = percentage });
        Assert.Equal(raw, attribute.Value);
        Assert.Equal(display, attribute.DisplayValue);
        Assert.Equal(percentage, attribute.IsPercentage);
    }
}
