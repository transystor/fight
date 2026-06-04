namespace FightingGame.Graphics;

public interface IRenderDevice
{
    void BeginFrame(ColorRgba clearColor);
    void DrawRect(Vector2f position, Size2f size, ColorRgba color);
    void EndFrame();
}
