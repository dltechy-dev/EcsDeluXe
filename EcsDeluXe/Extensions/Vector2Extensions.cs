using Microsoft.Xna.Framework;

namespace EcsDeluXe.Extensions;

public static class Vector2Extensions
{
    public static Vector2 Half { get; } = new(0.5f);
    public static Vector2 HalfX { get; } = new(0.5f, 0f);
    public static Vector2 HalfY { get; } = new(0f, 0.5f);
    public static Vector2 UnitXHalfY { get; } = new(1f, 0.5f);
    public static Vector2 HalfXUnitY { get; } = new(0.5f, 1f);
}
