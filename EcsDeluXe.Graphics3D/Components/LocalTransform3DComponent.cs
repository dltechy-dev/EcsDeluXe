using EcsDeluXe.Components;
using Microsoft.Xna.Framework;

namespace EcsDeluXe.Graphics3D.Components;

public struct LocalTransform3DComponent() : IEcsComponent
{
    private Vector3 _position;
    public Vector3 Position
    {
        get => _position;
        set
        {
            _position = value;
            IsDirty = true;
        }
    }

    private Vector3 _scale = Vector3.One;
    public Vector3 Scale
    {
        get => _scale;
        set
        {
            _scale = value;
            IsDirty = true;
        }
    }

    private Quaternion _rotation;
    public Quaternion Rotation
    {
        get => _rotation;
        set
        {
            _rotation = value;
            IsDirty = true;
        }
    }

    public bool IsDirty = true;
}
