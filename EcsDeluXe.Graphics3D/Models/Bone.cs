using Microsoft.Xna.Framework;

namespace EcsDeluXe.Graphics3D.Models;

public sealed class Bone
{
    public string Name { get; init; }

    public int ParentIndex { get; init; }

    public Matrix LocalBindTransform { get; init; }

    public Matrix InverseBindMatrix { get; init; }
}
