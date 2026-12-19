using GAME.Application.Interfaces;

namespace GAME.Domain.Tests;

internal sealed record HeroDevelopmentTestActor(string UserId) : IGameRequestContext;
