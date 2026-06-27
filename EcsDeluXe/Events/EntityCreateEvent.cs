using EcsDeluXe.Components;

namespace EcsDeluXe.Events;

public readonly struct EntityCreateEvent(in ComponentSignature createdEntitySignature) : IEcsEvent
{
    public readonly ComponentSignature CreatedEntitySignature = createdEntitySignature;
}
