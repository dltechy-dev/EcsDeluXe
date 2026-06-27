using EcsDeluXe.Components;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace EcsDeluXe.Graphics2D.Components;

public struct Drawable2DComponent() : IEcsComponent
{
    public Texture2D Texture2D;
    public Color Color = Color.White;
    public float LayerDepth;
}
