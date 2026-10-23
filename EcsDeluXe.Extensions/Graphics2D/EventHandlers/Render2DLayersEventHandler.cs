using EcsDeluXe.Entities;
using EcsDeluXe.Events;
using EcsDeluXe.Extensions.Graphics2D.Components;
using EcsDeluXe.Extensions.Graphics2D.Utilities;
using EcsDeluXe.Scenes;

namespace EcsDeluXe.Extensions.Graphics2D.EventHandlers;

public sealed class Render2DLayersEventHandler
{
    public static void Initialize(EcsScene scene)
    {
        scene.EventManager.AddEventHandler<EntityCreateEvent>(null, ProcessEntityCreateEvent);
    }

    private static void ProcessEntityCreateEvent(EcsScene scene, Entity targetEntity, EntityCreateEvent eventData)
    {
        scene.EventManager.AddEventHandler<EntityUnloadEvent>(eventData.CreatedEntity, ProcessEntityUnloadEvent);
        scene.EventManager.AddEventHandler<ComponentsAddEvent>(eventData.CreatedEntity, ProcessComponentsAddEvent);
        scene.EventManager.AddEventHandler<ComponentsRemoveEvent>(eventData.CreatedEntity, ProcessComponentsRemoveEvent);

        ProcessComponentsAddEvent(scene, eventData.CreatedEntity, new ComponentsAddEvent(eventData.CreatedEntitySignature));
    }

    private static void ProcessEntityUnloadEvent(EcsScene scene, Entity targetEntity, EntityUnloadEvent eventData)
    {
        ProcessComponentsRemoveEvent(scene, targetEntity, new ComponentsRemoveEvent(eventData.UnloadedEntitySignature));
    }

    private static void ProcessComponentsAddEvent(EcsScene scene, Entity targetEntity, ComponentsAddEvent eventData)
    {
        if (!eventData.AddedComponentsSignature.Contains<Drawable2DComponent>() &&
            !eventData.AddedComponentsSignature.Contains<DrawableText2DComponent>() &&
            !eventData.AddedComponentsSignature.Contains<WorldTransform2DComponent>())
        {
            return;
        }

        ref var render2DLayers = ref scene.EntityManager.GetComponent<Render2DLayersComponent>(scene.EntityManager.RootEntity);

        if (Render2DLayersUtility.GetLayerId(targetEntity, ref render2DLayers).HasValue)
        {
            return;
        }

        if ((
                scene.EntityManager.HasComponent<Drawable2DComponent>(targetEntity) ||
                scene.EntityManager.HasComponent<DrawableText2DComponent>(targetEntity)) &&
            scene.EntityManager.HasComponent<WorldTransform2DComponent>(targetEntity))
        {
            Render2DLayersUtility.SetLayer(targetEntity, ref render2DLayers, 0);
        }
    }

    private static void ProcessComponentsRemoveEvent(EcsScene scene, Entity targetEntity, ComponentsRemoveEvent eventData)
    {
        if (!eventData.RemovedComponentsSignature.Contains<Drawable2DComponent>() &&
            !eventData.RemovedComponentsSignature.Contains<DrawableText2DComponent>() &&
            !eventData.RemovedComponentsSignature.Contains<WorldTransform2DComponent>())
        {
            return;
        }

        Render2DLayersUtility.RemoveFromLayer(scene, targetEntity);
    }
}
