using FightingGame.Core;
using FightingGame.Game;
using FightingGame.Graphics;
using FightingGame.Platform.Desktop;

var renderDevice = new ConsoleRenderDevice();
var simulation = new BootstrapSimulation();

for (var tick = 1; tick <= 3; tick++)
{
    var gameTime = new GameTime(tick, GameTime.FixedDeltaSeconds);
    simulation.Tick(gameTime);

    renderDevice.BeginFrame(ColorRgba.CornflowerBlue);
    renderDevice.DrawRect(new Vector2f(16, 16), new Size2f(64, 64), ColorRgba.White);
    renderDevice.EndFrame();

    Console.WriteLine($"Simulation tick: {simulation.TickCount}");
    Console.WriteLine();
    Thread.Sleep(150);
}
