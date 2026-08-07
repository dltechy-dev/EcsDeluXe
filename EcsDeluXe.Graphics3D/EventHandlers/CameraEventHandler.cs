using EcsDeluXe.Entities;
using EcsDeluXe.Events;
using EcsDeluXe.Graphics3D.Components;
using EcsDeluXe.Scenes;

namespace EcsDeluXe.Graphics3D.EventHandlers;

public sealed class CameraEventHandler
{
    public static void Initialize(EcsScene scene)
    {
        scene.EventManager.AddEventHandler<EntityCreateEvent>(ProcessEntityCreateEvent);
        scene.EventManager.AddEventHandler<ComponentsAddEvent>(ProcessAddCameraCacheEvent);
        scene.EventManager.AddEventHandler<ComponentsRemoveEvent>(ProcessRemoveCameraCacheEvent);
    }

    private static void ProcessEntityCreateEvent(EcsScene scene, Entity senderEntity, EntityCreateEvent eventData)
    {
        ProcessAddCameraCacheEvent(scene, senderEntity, new ComponentsAddEvent(eventData.CreatedEntitySignature));
    }

    private static void ProcessAddCameraCacheEvent(EcsScene scene, Entity senderEntity, ComponentsAddEvent eventData)
    {
        if (!eventData.AddedComponentsSignature.Contains<CameraComponent>())
        {
            return;
        }

        scene.EntityManager.AddComponentsImmediate(senderEntity, typeof(CameraCacheComponent));
    }

    private static void ProcessRemoveCameraCacheEvent(EcsScene scene, Entity senderEntity, ComponentsRemoveEvent eventData)
    {
        if (!eventData.RemovedComponentsSignature.Contains<CameraComponent>())
        {
            return;
        }

        scene.EntityManager.RemoveComponentsImmediate(senderEntity, typeof(CameraCacheComponent));
    }
}
