using Core.Application.CQRS;
using Core.Persistence.Repositories;
using GAME.Application.Interfaces;
using GAME.Application.Services;
using GAME.Application.Templates;
using GAME.Infrastructure.Data;
using Microsoft.Extensions.DependencyInjection;

namespace GAME.Domain.Tests;

internal sealed class HeroDevelopmentTestHarness : IDisposable
{
    private readonly ServiceProvider provider;
    public IHeroDevelopmentService Development { get; }
    public ICqrsDispatcher Dispatcher => provider.GetRequiredService<ICqrsDispatcher>();

    public HeroDevelopmentTestHarness(GameDbContext db, IGameTemplateCatalog catalog, string userId, IFormationPowerQueryService? rankingPower = null)
    {
        var uow = new UnitOfWork<GameDbContext>(db);
        var stats = new HeroStatCalculationService(new ItemStatCalculationService(uow, catalog));
        var combat = new CombatPowerService(uow, catalog);
        var formationStats = new FormationStatService(stats, combat);
        var formationPower = new FormationPowerQueryService(uow, stats, formationStats, combat, catalog);
        var players = TestGamePlayers.Create(uow);
        var readModels = new PlayerReadModels(uow, players, stats, combat, formationPower, catalog);
        Development = new HeroDevelopmentService(uow, players, catalog, new HeroProgressionStatService(), stats, combat,
            new LevelExperienceService(uow, catalog), readModels, RankingTestSupport.Locks(uow));
        var services = RankingTestSupport.PipelineServices(RankingTestSupport.Writer(uow, rankingPower ?? formationPower), new HeroDevelopmentTestActor(userId));
        services.AddSingleton(Development);
        provider = services.BuildServiceProvider();
    }

    public void Dispose() => provider.Dispose();
}
