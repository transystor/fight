namespace FightingGame.Core;

public readonly record struct GameTime(int Tick, float DeltaSeconds)
{
    public const int TargetTicksPerSecond = 60;
    public const float FixedDeltaSeconds = 1f / TargetTicksPerSecond;
}
