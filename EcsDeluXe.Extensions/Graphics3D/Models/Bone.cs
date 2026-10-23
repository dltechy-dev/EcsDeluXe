using Microsoft.Xna.Framework;

namespace EcsDeluXe.Extensions.Graphics3D.Models;

public sealed class Bone
{
    public string Name { get; init; }

    public int ParentIndex { get; internal set; }
    public int FirstChildIndex { get; internal set; }
    public int NextSiblingIndex { get; internal set; }

    public Matrix LocalBindTransform { get; init; }

    public Matrix InverseBindMatrix { get; init; }
}
