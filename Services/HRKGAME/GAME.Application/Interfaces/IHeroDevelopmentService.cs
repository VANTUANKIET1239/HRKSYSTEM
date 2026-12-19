using GAME.Application.DTOs;

namespace GAME.Application.Interfaces;

public interface IHeroDevelopmentService
{
    Task<HeroUpgradePreviewDto> PreviewUpgradeAsync(string userId, long heroId, int levels, int? targetLevel, bool maximum, CancellationToken ct);
    Task<HeroUpgradePreviewDto> PreviewResetAsync(string userId, long heroId, CancellationToken ct);
    Task<HeroDevelopmentResultDto> UpgradeAsync(string userId, long heroId, UpgradeHeroRequestDto request, CancellationToken ct);
    Task<HeroDevelopmentResultDto> ResetAsync(string userId, long heroId, ResetHeroRequestDto request, CancellationToken ct);
}
