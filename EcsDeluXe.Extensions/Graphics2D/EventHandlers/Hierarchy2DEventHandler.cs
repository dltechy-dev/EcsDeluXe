using EcsDeluXe.Entities;
using EcsDeluXe.Events;
using EcsDeluXe.Extensions.Graphics2D.Components;
using EcsDeluXe.Extensions.Graphics2D.Utilities;
using EcsDeluXe.Scenes;
using EcsDeluXe.Utilities;
using System;
using System.Runtime.InteropServices;

namespace EcsDeluXe.Extensions.Graphics2D.EventHandlers;

public sealed class Hierarchy2DEventHandler
{
    public static void Initialize(EcsScene scene)
    {
        scene.EventManager.AddEventHandler<EntityCreateEvent>(null, ProcessEntityCreateEvent);
    }

    private static void ProcessEntityCreateEvent(EcsScene scene, Entity targetEntity, EntityCreateEvent eventData)
    {
        scene.EventManager.AddEventHandler<EntityUnloadEvent>(eventData.CreatedEntity, ProcessEntityUnloadEvent);
        scene.EventManager.AddEventHandler<ComponentsAddEvent>(eventData.CreatedEntity, ProcessAddLocalTransform2DEvent);
        scene.EventManager.AddEventHandler<ComponentsRemoveEvent>(eventData.CreatedEntity, ProcessRemoveTransform2DEvent);

        ProcessAddLocalTransform2DEvent(scene, eventData.CreatedEntity, new ComponentsAddEvent(eventData.CreatedEntitySignature));
    }

    private static void ProcessEntityUnloadEvent(EcsScene scene, Entity targetEntity, EntityUnloadEvent eventData)
    {
        if (eventData.UnloadedEntitySignature.Contains<Hierarchy2DComponent>())
        {
            ref var hierarchy2D = ref scene.EntityManager.GetComponent<Hierarchy2DComponent>(targetEntity);

            if (hierarchy2D.Parent != null)
            {
                Transform2DUtility.UnsetParentImmediate(scene, targetEntity);
            }

            Span<Entity> childEntities = CollectionsMarshal.AsSpan(hierarchy2D.ChildEntities);
            for (int childIndex = 0; childIndex < childEntities.Length; childIndex++)
            {
                ref var childHierarchy2D = ref scene.EntityManager.GetComponent<Hierarchy2DComponent>(childEntities[childIndex]);

                childHierarchy2D.Parent = null;

                scene.EntityManager.UnloadImmediate(childEntities[childIndex]);
            }

            EntityListPool.Return(scene.TotalGameTime, hierarchy2D.ChildEntities);
            hierarchy2D.ChildEntities = null;
        }
    }

    private static void ProcessAddLocalTransform2DEvent(EcsScene scene, Entity targetEntity, ComponentsAddEvent eventData)
    {
        if (!eventData.AddedComponentsSignature.Contains<LocalTransform2DComponent>())
        {
            return;
        }

        scene.EntityManager.AddComponentsImmediate(targetEntity, typeof(WorldTransform2DComponent));
    }

    private static void ProcessRemoveTransform2DEvent(EcsScene scene, Entity targetEntity, ComponentsRemoveEvent eventData)
    {
        if (eventData.RemovedComponentsSignature.Contains<Hierarchy2DComponent>())
        {
            CleanupHierarchy(scene, targetEntity);
        }

        if (eventData.RemovedComponentsSignature.Contains<LocalTransform2DComponent>())
        {
            if (eventData.RemovedComponentsSignature.Contains<Hierarchy2DComponent>())
            {
                if (!eventData.RemovedComponentsSignature.Contains<WorldTransform2DComponent>())
                {
                    scene.EntityManager.RemoveComponentsImmediate(targetEntity, typeof(WorldTransform2DComponent));
                }
            }
            else
            {
                if (eventData.RemovedComponentsSignature.Contains<WorldTransform2DComponent>())
                {
                    scene.EntityManager.RemoveComponentsImmediate(targetEntity, typeof(Hierarchy2DComponent));
                }
                else
                {
                    scene.EntityManager.RemoveComponentsImmediate(targetEntity, typeof(WorldTransform2DComponent), typeof(Hierarchy2DComponent));
                }
            }
        }
        else if (eventData.RemovedComponentsSignature.Contains<WorldTransform2DComponent>())
        {
            if (scene.EntityManager.HasComponent<Hierarchy2DComponent>(targetEntity))
            {
                scene.EntityManager.RemoveComponentsImmediate(targetEntity, typeof(Hierarchy2DComponent));
            }
        }
    }

    private static void CleanupHierarchy(EcsScene scene, Entity targetEntity)
    {
        ref var hierarchy2D = ref scene.EntityManager.GetComponent<Hierarchy2DComponent>(targetEntity);

        Transform2DUtility.UnsetChildImmediate(scene, targetEntity, hierarchy2D.Parent);

        Span<Entity> childEntities = CollectionsMarshal.AsSpan(hierarchy2D.ChildEntities);
        for (int childIndex = 0; childIndex < childEntities.Length; childIndex++)
        {
            ref var childHierarchy2D = ref scene.EntityManager.GetComponent<Hierarchy2DComponent>(childEntities[childIndex]);

            childHierarchy2D.Parent = null;
        }

        EntityListPool.Return(scene.TotalGameTime, hierarchy2D.ChildEntities);
        hierarchy2D.ChildEntities = null;
    }
}
