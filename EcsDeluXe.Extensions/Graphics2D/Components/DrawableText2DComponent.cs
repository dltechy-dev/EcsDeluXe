using EcsDeluXe.Components;
using FontStashSharp;
using Microsoft.Xna.Framework;
using System.Collections.Generic;

namespace EcsDeluXe.Extensions.Graphics2D.Components;

public struct DrawableText2DComponent() : IEcsComponent
{
    public enum HorizontalAlignment
    {
        Left,
        Center,
        Right,
    }

    private SpriteFontBase _font;
    public SpriteFontBase Font
    {
        get => _font;
        set
        {
            _font = value;
            IsDirty = true;
        }
    }

    private HorizontalAlignment _textAlignment = HorizontalAlignment.Left;
    public HorizontalAlignment TextAlignment
    {
        get => _textAlignment;
        set
        {
            _textAlignment = value;
            IsDirty = true;
        }
    }

    private string _text = "";
    public string Text
    {
        get => _text;
        set
        {
            _text = value;
            IsDirty = true;
        }
    }

    public Color Color = Color.Black;

    public bool IsDirty = true;
    public readonly List<(string, Vector2)> Lines = [];
}
