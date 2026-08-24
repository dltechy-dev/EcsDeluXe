using EcsDeluXe.Entities;
using EcsDeluXe.Events;
using EcsDeluXe.Graphics3D.Components;
using EcsDeluXe.Graphics3D.Utilities;
using EcsDeluXe.Scenes;

namespace EcsDeluXe.Graphics3D.EventHandlers;

public sealed class PoseEventHandler
{
    public static void Initialize(EcsScene scene)
    {
        scene.EventManager.AddEventHandler<EntityCreateEvent>(null, ProcessEntityCreateEvent);
    }

    private static void ProcessEntityCreateEvent(EcsScene scene, Entity targetEntity, EntityCreateEvent eventData)
    {
        if (!eventData.CreatedEntitySignature.Contains<PoseComponent>())
        {
            return;
        }

        PoseUtility.InitializePose(scene, eventData.CreatedEntity);
    }
}
