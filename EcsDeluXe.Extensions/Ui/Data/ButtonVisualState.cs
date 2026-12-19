using EcsDeluXe.Extensions.Graphics2D.Components;
using FontStashSharp;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace EcsDeluXe.Extensions.Ui.Data;

public sealed class ButtonVisualState
{
    public Texture2D BackgroundTexture;
    public Color BackgroundColor = Color.White;

    public SpriteFontBase Font;
    public string Text;
    public DrawableText2DComponent.HorizontalAlignment TextAlignment = DrawableText2DComponent.HorizontalAlignment.Center;
    public Color TextColor = Color.Black;
}
