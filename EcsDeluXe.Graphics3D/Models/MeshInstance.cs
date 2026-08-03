using Microsoft.Xna.Framework;

namespace EcsDeluXe.Graphics3D.Models;

public sealed class MeshInstance
{
    public int MeshIndex { get; init; }
    public int? SkeletonIndex { get; init; }

    public Matrix LocalTransform { get; init; }
}
