using EcsDeluXe.Components;
using Microsoft.Xna.Framework;

namespace EcsDeluXe.Extensions.Graphics2D.Components;

public struct WorldTransform2DComponent : IEcsComponent
{
    public Vector2 Position;
    public Vector2 Origin;
    public Vector2 Scale;
    public float Rotation;
}
