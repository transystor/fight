using FightingGame.Core;
using FightingGame.Game;
using kruGL.OpenGL;
using kruGL.Platform;
using kruGL.Platform.Glfw;

var simulation = new BootstrapSimulation();
var tickCounter = 0;

using var window = new KruWindow(
    new WindowSettings
    {
        Title = "FightingGame Desktop",
        Width = 1280,
        Height = 720
    },
    settings => new GlfwWindowPlatform(settings));

window.Render += _ =>
{
    if (window.Gl is null)
    {
        return;
    }

    tickCounter++;
    simulation.Tick(new GameTime(tickCounter, GameTime.FixedDeltaSeconds));

    window.Gl.ClearColor(0.07f, 0.09f, 0.14f, 1.0f);
    window.Gl.Clear(GlClearMask.ColorBufferBit);
};

window.Run();
