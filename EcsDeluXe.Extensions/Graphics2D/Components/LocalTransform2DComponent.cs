using EcsDeluXe.Components;
using Microsoft.Xna.Framework;
using System;

namespace EcsDeluXe.Extensions.Graphics2D.Components;

public struct LocalTransform2DComponent() : IEcsComponent
{
    [Flags]
    public enum AnchorPoints
    {
        None = 0x00,
        Center = None,

        Top = 0x01,
        Right = 0x02,
        Bottom = 0x04,
        Left = 0x08,

        TopLeft = Top | Left,
        TopRight = Top | Right,
        BottomRight = Bottom | Right,
        BottomLeft = Bottom | Left,
        TopBottom = Top | Bottom,
        LeftRight = Left | Right,

        RightBottomLeft = Right | Bottom | Left,
        TopBottomLeft = Top | Bottom | Left,
        TopRightLeft = Top | Right | Left,
        TopRightBottom = Top | Right | Bottom,

        All = Top | Right | Bottom | Left,
    }

    [Flags]
    public enum TransformDirtyStates
    {
        Clean = 0x00,

        Position = 0x01,
        Rotation = 0x02,
        Scale = 0x04,
        Origin = 0x08,

        All = 0x0F,
    }

    private AnchorPoints _parentAnchor = AnchorPoints.TopLeft;
    public AnchorPoints ParentAnchor
    {
        get => _parentAnchor;
        set
        {
            _parentAnchor = value;
            DirtyState |= TransformDirtyStates.Position;
        }
    }

    private Vector2 _position;
    public Vector2 Position
    {
        get => _position;
        set
        {
            _position = value;
            DirtyState |= TransformDirtyStates.Position;
        }
    }

    private Vector2 _origin;
    public Vector2 Origin
    {
        get => _origin;
        set
        {
            _origin = value;
            DirtyState |= TransformDirtyStates.Origin;
        }
    }

    private Vector2 _scale = Vector2.One;
    public Vector2 Scale
    {
        get => _scale;
        set
        {
            _scale = value;
            DirtyState |= TransformDirtyStates.Scale;
        }
    }

    private float _rotation;
    public float Rotation
    {
        get => _rotation;
        set
        {
            _rotation = value;
            DirtyState |= TransformDirtyStates.Rotation;
        }
    }

    public TransformDirtyStates DirtyState = TransformDirtyStates.All;
}
