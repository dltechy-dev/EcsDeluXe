using EcsDeluXe.Components;
using Microsoft.Xna.Framework;

namespace EcsDeluXe.Graphics2D.Components;

public struct Transform2DComponent() : IEcsComponent
{
    public Vector2 Position;
    public Vector2 Origin;
    public Vector2 Scale = Vector2.One;
    public float Rotation;
}
