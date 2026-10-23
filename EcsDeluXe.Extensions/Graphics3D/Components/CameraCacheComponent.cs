using EcsDeluXe.Components;
using Microsoft.Xna.Framework;

namespace EcsDeluXe.Extensions.Graphics3D.Components;

public struct CameraCacheComponent : IEcsComponent
{
    public Matrix ViewMatrix;
    public Matrix ProjectionMatrix;
}
