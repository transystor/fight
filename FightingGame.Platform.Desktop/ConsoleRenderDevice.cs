using FightingGame.Graphics;

namespace FightingGame.Platform.Desktop;

internal sealed class ConsoleRenderDevice : IRenderDevice
{
    public void BeginFrame(ColorRgba clearColor)
    {
        Console.Clear();
        Console.WriteLine($"BeginFrame clear=rgba({clearColor.R}, {clearColor.G}, {clearColor.B}, {clearColor.A})");
    }

    public void DrawRect(Vector2f position, Size2f size, ColorRgba color)
    {
        Console.WriteLine($"DrawRect pos=({position.X:0.##}, {position.Y:0.##}) size=({size.Width:0.##}, {size.Height:0.##}) color=rgba({color.R}, {color.G}, {color.B}, {color.A})");
    }

    public void EndFrame()
    {
        Console.WriteLine("EndFrame");
    }
}
