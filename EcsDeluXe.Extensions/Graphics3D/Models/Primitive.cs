using Microsoft.Xna.Framework.Graphics;

namespace EcsDeluXe.Extensions.Graphics3D.Models;

public sealed class Primitive
{
    public VertexBuffer VertexBuffer { get; init; }
    public IndexBuffer IndexBuffer { get; init; }

    public int PrimitiveCount { get; init; }
}
