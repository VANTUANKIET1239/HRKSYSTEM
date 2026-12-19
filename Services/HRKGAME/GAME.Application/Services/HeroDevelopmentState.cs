using GAME.Domain.Entities;

namespace GAME.Application.Services;

internal sealed record HeroDevelopmentState(HrkPlayerHero Hero, HrkPlayerWallet Wallet,
    HrkHeroTemplate Template, HrkHeroRarityUpgradeConfig Growth);
