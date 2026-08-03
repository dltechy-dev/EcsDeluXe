using EcsDeluXe.Components;
using Microsoft.Xna.Framework.Graphics;

namespace EcsDeluXe.Graphics3D.Components;

public struct CameraComponent : IEcsComponent
{
    public float FieldOfView;
    public float NearPlaneDistance;
    public float FarPlaneDistance;

    public SkinnedEffect Effect;
}
