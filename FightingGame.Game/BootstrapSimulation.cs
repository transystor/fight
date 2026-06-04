using FightingGame.Core;

namespace FightingGame.Game;

public sealed class BootstrapSimulation : IGameSimulation
{
    public int TickCount { get; private set; }

    public void Tick(GameTime time)
    {
        TickCount = time.Tick;
    }
}
