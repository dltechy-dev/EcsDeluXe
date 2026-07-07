using EcsDeluXe.Common;
using EcsDeluXe.Components;
using FontStashSharp;
using Microsoft.Xna.Framework;
using System.Collections.Generic;

namespace EcsDeluXe.Graphics2D.Components;

public struct DrawableText2DComponent() : IEcsComponent
{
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

    private EcsConstants.HorizontalAlignment _textAlignment = EcsConstants.HorizontalAlignment.Left;
    public EcsConstants.HorizontalAlignment TextAlignment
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
