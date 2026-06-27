using EcsDeluXe.Components;

namespace EcsDeluXe.Events;

public readonly struct EntityUnloadEvent(in ComponentSignature unloadedEntitySignature) : IEcsEvent
{
    public readonly ComponentSignature UnloadedEntitySignature = unloadedEntitySignature;
}
