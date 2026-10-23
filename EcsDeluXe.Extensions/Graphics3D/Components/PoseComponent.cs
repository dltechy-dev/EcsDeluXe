using EcsDeluXe.Components;
using Microsoft.Xna.Framework;

namespace EcsDeluXe.Extensions.Graphics3D.Components;

public struct PoseComponent : IEcsComponent
{
    public LocalTransform3DComponent[][] BoneLocalTransforms;
    public WorldTransform3DComponent[][] BoneWorldTransforms;

    public Matrix[][] BoneSkinTransforms;
}
