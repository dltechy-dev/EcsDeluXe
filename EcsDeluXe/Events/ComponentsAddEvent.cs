using EcsDeluXe.Components;

namespace EcsDeluXe.Events;

public readonly struct ComponentsAddEvent(in ComponentSignature addedComponentsSignature) : IEcsEvent
{
    public readonly ComponentSignature AddedComponentsSignature = addedComponentsSignature;
}
