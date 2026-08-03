using EcsDeluXe.Components;
using Microsoft.Xna.Framework;

namespace EcsDeluXe.Graphics3D.Components;

public struct WorldTransform3DComponent : IEcsComponent
{
    public Matrix Transform;
}
