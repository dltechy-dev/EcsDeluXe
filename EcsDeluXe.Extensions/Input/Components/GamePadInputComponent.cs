using EcsDeluXe.Components;
using Microsoft.Xna.Framework.Input;

namespace EcsDeluXe.Extensions.Input.Components;

public struct GamePadInputComponent : IEcsComponent
{
    public GamePadState[] GamePadStates;

    public GamePadState[] PreviousGamePadStates;
}
