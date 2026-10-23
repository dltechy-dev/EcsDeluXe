using EcsDeluXe.Components;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace EcsDeluXe.Extensions.Input.Components;

public struct MouseInputComponent : IEcsComponent
{
    public MouseState MouseState;
    public Vector2 MouseDelta;

    public MouseState PreviousMouseState;
    public Vector2 PreviousMouseDelta;
}
