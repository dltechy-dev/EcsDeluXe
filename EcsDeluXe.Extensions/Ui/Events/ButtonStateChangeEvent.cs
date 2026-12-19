using EcsDeluXe.Events;
using EcsDeluXe.Extensions.Ui.Components;

namespace EcsDeluXe.Extensions.Ui.Events;

public readonly struct ButtonStateChangeEvent(ButtonComponent.ButtonState previousState, ButtonComponent.ButtonState newState) : IEcsEvent
{
    public readonly ButtonComponent.ButtonState PreviousState = previousState;
    public readonly ButtonComponent.ButtonState NewState = newState;
}
