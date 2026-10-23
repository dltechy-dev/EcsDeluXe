using EcsDeluXe.Entities;
using EcsDeluXe.Events;
using EcsDeluXe.Extensions.Graphics3D.Components;
using EcsDeluXe.Scenes;

namespace EcsDeluXe.Extensions.Graphics3D.EventHandlers;

public sealed class CameraEventHandler
{
    public static void Initialize(EcsScene scene)
    {
        scene.EventManager.AddEventHandler<EntityCreateEvent>(null, ProcessEntityCreateEvent);
    }

    private static void ProcessEntityCreateEvent(EcsScene scene, Entity targetEntity, EntityCreateEvent eventData)
    {
        scene.EventManager.AddEventHandler<ComponentsAddEvent>(eventData.CreatedEntity, ProcessAddCameraCacheEvent);
        scene.EventManager.AddEventHandler<ComponentsRemoveEvent>(eventData.CreatedEntity, ProcessRemoveCameraCacheEvent);

        ProcessAddCameraCacheEvent(scene, eventData.CreatedEntity, new ComponentsAddEvent(eventData.CreatedEntitySignature));
    }

    private static void ProcessAddCameraCacheEvent(EcsScene scene, Entity targetEntity, ComponentsAddEvent eventData)
    {
        if (!eventData.AddedComponentsSignature.Contains<CameraComponent>())
        {
            return;
        }

        scene.EntityManager.AddComponentsImmediate(targetEntity, typeof(CameraCacheComponent));
    }

    private static void ProcessRemoveCameraCacheEvent(EcsScene scene, Entity targetEntity, ComponentsRemoveEvent eventData)
    {
        if (!eventData.RemovedComponentsSignature.Contains<CameraComponent>())
        {
            return;
        }

        scene.EntityManager.RemoveComponentsImmediate(targetEntity, typeof(CameraCacheComponent));
    }
}
