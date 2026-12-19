using GAME.Application.Common.Helpers;
using GAME.Application.DTOs;
using GAME.Application.DTOs.Leaderboard;
using GAME.Application.Services;
using GAME.Domain.Entities;

namespace GAME.Application.Common.Mappings;

/// <summary>Combines calculated hero values with cached catalog metadata for the public read-only view.</summary>
public static class PublicHeroDisplayMapper
{
    public static IReadOnlyList<PublicHeroStatResponse> Stats(PlayerHeroDetailDto hero, IReadOnlyList<HrkAttributeType> definitions)
    {
        // Breakdown totals already use the hero calculator's display units. Do not guess
        // whether a small number is a ratio: 0.5 percentage points must remain 0.5%.
        var totals = hero.StatBreakdowns.ToDictionary(x => x.StatCode, x => x.Total, StringComparer.OrdinalIgnoreCase);
        return definitions.Select(definition => new { Definition = definition, StatCode = HeroStatCode.Normalize(definition.Code) })
            .Where(x => x.StatCode is not null && totals.ContainsKey(x.StatCode))
            .GroupBy(x => x.StatCode!, StringComparer.OrdinalIgnoreCase)
            // A catalog may contain both ATK and PHYSICAL_ATK. Prefer the canonical
            // definition, otherwise use the first configured alias; display each stat once.
            .Select(group => group.OrderByDescending(x => string.Equals(x.Definition.Code, x.StatCode, StringComparison.OrdinalIgnoreCase))
                .ThenBy(x => x.Definition.DisplayOrder).ThenBy(x => x.Definition.Id).First())
            .OrderBy(x => x.Definition.DisplayOrder).ThenBy(x => x.Definition.Id)
            .Select(x => new PublicHeroStatResponse(x.Definition.Code, x.Definition.Name,
                totals[x.StatCode!], x.Definition.IsPercentage, x.Definition.DisplayOrder)).ToList();
    }

    public static IReadOnlyList<PublicEquipmentSlotResponse> Slots(IReadOnlyList<HrkItemCategory> categories) =>
        categories.Where(x => x.IsEquipment).OrderBy(x => x.DisplayOrder).ThenBy(x => x.Id)
            .Select(x => new PublicEquipmentSlotResponse(x.Code, x.Name, x.DisplayOrder)).ToList();

    public static PublicAttributeResponse EquipmentAttribute(ItemAttributeDto attribute) =>
        new(attribute.AttributeCode, attribute.AttributeName, attribute.Value, attribute.IsPercentage)
        {
            // Preserve the existing equipment value convention at the API boundary.
            // Raw Value remains available; the UI renders DisplayValue without conversion.
            DisplayValue = attribute.IsPercentage ? CombatPowerService.NormalizePercentageStat(attribute.Value) : attribute.Value
        };
}
