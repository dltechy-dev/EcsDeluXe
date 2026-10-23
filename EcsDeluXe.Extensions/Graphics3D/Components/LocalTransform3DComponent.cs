using EcsDeluXe.Components;
using Microsoft.Xna.Framework;
using System;

namespace EcsDeluXe.Extensions.Graphics3D.Components;

public struct LocalTransform3DComponent() : IEcsComponent
{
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

    private Vector3 _position;
    public Vector3 Position
    {
        get => _position;
        set
        {
            _position = value;
            DirtyState |= TransformDirtyStates.Position;
        }
    }

    private Vector3 _origin;
    public Vector3 Origin
    {
        get => _origin;
        set
        {
            _origin = value;
            DirtyState |= TransformDirtyStates.Origin;
        }
    }

    private Vector3 _scale = Vector3.One;
    public Vector3 Scale
    {
        get => _scale;
        set
        {
            _scale = value;
            DirtyState |= TransformDirtyStates.Scale;
        }
    }

    private Quaternion _rotation = Quaternion.Identity;
    public Quaternion Rotation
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
