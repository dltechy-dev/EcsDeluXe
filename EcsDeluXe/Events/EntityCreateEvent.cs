using EcsDeluXe.Components;
using EcsDeluXe.Entities;

namespace EcsDeluXe.Events;

public readonly struct EntityCreateEvent(Entity createdEntity, in ComponentSignature createdEntitySignature) : IEcsEvent
{
    public readonly Entity CreatedEntity = createdEntity;

    public readonly ComponentSignature CreatedEntitySignature = createdEntitySignature;
}
