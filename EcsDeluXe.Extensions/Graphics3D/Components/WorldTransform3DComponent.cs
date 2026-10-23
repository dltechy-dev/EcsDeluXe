using EcsDeluXe.Components;
using Microsoft.Xna.Framework;

namespace EcsDeluXe.Extensions.Graphics3D.Components;

public struct WorldTransform3DComponent : IEcsComponent
{
    public Vector3 Position;
    public Vector3 Origin;
    public Vector3 Scale;
    public Quaternion Rotation;

    public Matrix Transform;
}
