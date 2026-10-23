using EcsDeluXe.Components;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace EcsDeluXe.Extensions.Graphics3D.Components;

public struct CameraComponent() : IEcsComponent
{
    public BasicEffect BasicEffect;
    public SkinnedEffect SkinnedEffect;
    public RenderTarget2D RenderTarget;

    public Color BlendFactor;
    public BlendState BlendState = BlendState.Opaque;
    public DepthStencilState DepthStencilState = DepthStencilState.Default;
    public RasterizerState RasterizerState = RasterizerState.CullCounterClockwise;

    public float FieldOfView;
    public float NearPlaneDistance;
    public float FarPlaneDistance;
}
