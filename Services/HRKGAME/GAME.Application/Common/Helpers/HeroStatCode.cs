namespace GAME.Application.Common.Helpers;

/// <summary>Maps attribute catalog aliases to the stats supported by the hero calculator.</summary>
public static class HeroStatCode
{
    public static string? Normalize(string? code) => (code ?? "").Trim().ToUpperInvariant() switch
    {
        "HP" or "HEALTH" or "MAXHP" => "HP",
        "ATK" or "PHYSICAL_ATK" or "PHYSICALATK" or "ATTACK" => "ATK",
        "MAGIC_DAMAGE" or "MAGIC_ATK" or "MAGICATK" or "MATK" or "MDMG" => "MAGIC_DAMAGE",
        "DEF" or "ARMOR" or "DEFENSE" or "DEFENCE" => "DEF",
        "MAGIC_RESISTANCE" or "MAGIC_RESIST" or "MRES" or "MDEF" => "MAGIC_RESISTANCE",
        "SPD" or "SPEED" => "SPD",
        "CRIT" or "CRIT_RATE" or "CRITRATE" or "CRITICAL" => "CRIT_RATE",
        "CRITDMG" or "CRIT_DMG" or "CRIT_DAMAGE" or "CRITDAMAGE" or "CRITICAL_DAMAGE" => "CRIT_DAMAGE",
        "LIFESTEAL" or "LIFE_STEAL" or "VAMP" => "LIFESTEAL",
        "ACCURACY" or "ACC" => "ACCURACY",
        "RESISTANCE" or "RES" or "CRIT_RESIST" or "EFFECT_RESIST" => "RESISTANCE",
        _ => null
    };
}
