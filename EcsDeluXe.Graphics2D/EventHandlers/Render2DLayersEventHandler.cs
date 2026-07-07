using EcsDeluXe.Entities;
using EcsDeluXe.Events;
using EcsDeluXe.Graphics2D.Components;
using EcsDeluXe.Graphics2D.Utilities;
using EcsDeluXe.Scenes;

namespace EcsDeluXe.Graphics2D.EventHandlers;

public sealed class Render2DLayersEventHandler
{
    public static void Initialize(EcsScene scene)
    {
        scene.EventManager.AddEventHandler<EntityCreateEvent>(ProcessEntityCreateEvent);
        scene.EventManager.AddEventHandler<EntityUnloadEvent>(ProcessEntityUnloadEvent);
        scene.EventManager.AddEventHandler<ComponentsAddEvent>(ProcessComponentsAddEvent);
        scene.EventManager.AddEventHandler<ComponentsRemoveEvent>(ProcessComponentsRemoveEvent);
    }

    private static void ProcessEntityCreateEvent(EcsScene scene, Entity senderEntity, EntityCreateEvent eventData)
    {
        ProcessComponentsAddEvent(scene, senderEntity, new ComponentsAddEvent(eventData.CreatedEntitySignature));
    }

    private static void ProcessEntityUnloadEvent(EcsScene scene, Entity senderEntity, EntityUnloadEvent eventData)
    {
        ProcessComponentsRemoveEvent(scene, senderEntity, new ComponentsRemoveEvent(eventData.UnloadedEntitySignature));
    }

    private static void ProcessComponentsAddEvent(EcsScene scene, Entity senderEntity, ComponentsAddEvent eventData)
    {
        if (!eventData.AddedComponentsSignature.Contains<Drawable2DComponent>() &&
            !eventData.AddedComponentsSignature.Contains<DrawableText2DComponent>() &&
            !eventData.AddedComponentsSignature.Contains<WorldTransform2DComponent>())
        {
            return;
        }

        ref var render2DLayers = ref scene.EntityManager.GetComponent<Render2DLayersComponent>(scene.EntityManager.RootEntity);

        if (Render2DLayersUtility.GetLayerId(senderEntity, ref render2DLayers).HasValue)
        {
            return;
        }

        if ((
                scene.EntityManager.HasComponent<Drawable2DComponent>(senderEntity) ||
                scene.EntityManager.HasComponent<DrawableText2DComponent>(senderEntity)) &&
            scene.EntityManager.HasComponent<WorldTransform2DComponent>(senderEntity))
        {
            Render2DLayersUtility.SetLayer(senderEntity, ref render2DLayers, 0);
        }
    }

    private static void ProcessComponentsRemoveEvent(EcsScene scene, Entity senderEntity, ComponentsRemoveEvent eventData)
    {
        if (!eventData.RemovedComponentsSignature.Contains<Drawable2DComponent>() &&
            !eventData.RemovedComponentsSignature.Contains<DrawableText2DComponent>() &&
            !eventData.RemovedComponentsSignature.Contains<WorldTransform2DComponent>())
        {
            return;
        }

        Render2DLayersUtility.RemoveFromLayer(scene, senderEntity);
    }
}
