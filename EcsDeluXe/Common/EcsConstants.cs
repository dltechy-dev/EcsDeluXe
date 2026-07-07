using System;

namespace EcsDeluXe.Common;

public static class EcsConstants
{
    public enum HorizontalAlignment
    {
        Left,
        Center,
        Right,
    }

    [Flags]
    public enum Sides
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

    public static readonly TimeSpan MaxEmptyTime = new(0, 0, 10);
}
