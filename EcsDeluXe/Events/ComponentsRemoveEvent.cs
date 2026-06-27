using EcsDeluXe.Components;

namespace EcsDeluXe.Events;

public readonly struct ComponentsRemoveEvent(in ComponentSignature removedComponentsSignature) : IEcsEvent
{
    public readonly ComponentSignature RemovedComponentsSignature = removedComponentsSignature;
}
