using EcsDeluXe.Common;
using EcsDeluXe.Components;
using Microsoft.Xna.Framework;

namespace EcsDeluXe.Graphics2D.Components;

public struct LocalTransform2DComponent() : IEcsComponent
{
    private EcsConstants.Sides _parentAnchor = EcsConstants.Sides.TopLeft;
    public EcsConstants.Sides ParentAnchor
    {
        get => _parentAnchor;
        set
        {
            _parentAnchor = value;
            DirtyState |= EcsConstants.TransformDirtyStates.Position;
        }
    }

    private Vector2 _position;
    public Vector2 Position
    {
        get => _position;
        set
        {
            _position = value;
            DirtyState |= EcsConstants.TransformDirtyStates.Position;
        }
    }

    private Vector2 _origin;
    public Vector2 Origin
    {
        get => _origin;
        set
        {
            _origin = value;
            DirtyState |= EcsConstants.TransformDirtyStates.Origin;
        }
    }

    private Vector2 _scale = Vector2.One;
    public Vector2 Scale
    {
        get => _scale;
        set
        {
            _scale = value;
            DirtyState |= EcsConstants.TransformDirtyStates.Scale;
        }
    }

    private float _rotation;
    public float Rotation
    {
        get => _rotation;
        set
        {
            _rotation = value;
            DirtyState |= EcsConstants.TransformDirtyStates.Rotation;
        }
    }

    public EcsConstants.TransformDirtyStates DirtyState = EcsConstants.TransformDirtyStates.All;
}
