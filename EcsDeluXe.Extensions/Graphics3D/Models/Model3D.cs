namespace EcsDeluXe.Extensions.Graphics3D.Models;

public sealed class Model3D
{
    public Mesh[] Meshes { get; init; }
    public Skeleton[] Skeletons { get; init; }
    public MeshInstance[] MeshInstances { get; init; }

    public int MaxBoneCount { get; init; }
}
