using EcsDeluXe.Entities;
using EcsDeluXe.Events;
using EcsDeluXe.Scenes;

namespace EcsDeluXe.EventHandlers;

public delegate void EcsEventHandler<T>(EcsScene scene, Entity senderEntity, T eventData) where T : struct, IEcsEvent;
