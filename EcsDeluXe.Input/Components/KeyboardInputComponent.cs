using EcsDeluXe.Components;
using Microsoft.Xna.Framework.Input;

namespace EcsDeluXe.Input.Components;

public struct KeyboardInputComponent : IEcsComponent
{
    public KeyboardState KeyboardState;

    public KeyboardState PreviousKeyboardState;
}
