using EcsDeluXe.Components;
using Microsoft.Xna.Framework;

namespace EcsDeluXe.Graphics3D.Components;

public struct CameraCacheComponent : IEcsComponent
{
    public Matrix ViewMatrix;
    public Matrix ProjectionMatrix;
}
