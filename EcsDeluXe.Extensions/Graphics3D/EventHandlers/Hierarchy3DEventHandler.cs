using EcsDeluXe.Entities;
using EcsDeluXe.Events;
using EcsDeluXe.Extensions.Graphics3D.Components;
using EcsDeluXe.Extensions.Graphics3D.Utilities;
using EcsDeluXe.Scenes;
using EcsDeluXe.Utilities;
using System;
using System.Runtime.InteropServices;

namespace EcsDeluXe.Extensions.Graphics3D.EventHandlers;

public sealed class Hierarchy3DEventHandler
{
    public static void Initialize(EcsScene scene)
    {
        scene.EventManager.AddEventHandler<EntityCreateEvent>(null, ProcessEntityCreateEvent);
    }

    private static void ProcessEntityCreateEvent(EcsScene scene, Entity targetEntity, EntityCreateEvent eventData)
    {
        scene.EventManager.AddEventHandler<EntityUnloadEvent>(eventData.CreatedEntity, ProcessEntityUnloadEvent);
        scene.EventManager.AddEventHandler<ComponentsAddEvent>(eventData.CreatedEntity, ProcessAddLocalTransform3DEvent);
        scene.EventManager.AddEventHandler<ComponentsRemoveEvent>(eventData.CreatedEntity, ProcessRemoveTransform3DEvent);

        ProcessAddLocalTransform3DEvent(scene, eventData.CreatedEntity, new ComponentsAddEvent(eventData.CreatedEntitySignature));
    }

    private static void ProcessEntityUnloadEvent(EcsScene scene, Entity targetEntity, EntityUnloadEvent eventData)
    {
        if (eventData.UnloadedEntitySignature.Contains<Hierarchy3DComponent>())
        {
            ref var hierarchy3D = ref scene.EntityManager.GetComponent<Hierarchy3DComponent>(targetEntity);

            if (hierarchy3D.Parent != null)
            {
                Transform3DUtility.UnsetParentImmediate(scene, targetEntity);
            }

            Span<Entity> childEntities = CollectionsMarshal.AsSpan(hierarchy3D.ChildEntities);
            for (int childIndex = 0; childIndex < childEntities.Length; childIndex++)
            {
                ref var childHierarchy3D = ref scene.EntityManager.GetComponent<Hierarchy3DComponent>(childEntities[childIndex]);

                childHierarchy3D.Parent = null;

                scene.EntityManager.UnloadImmediate(childEntities[childIndex]);
            }

            EntityListPool.Return(scene.TotalGameTime, hierarchy3D.ChildEntities);
            hierarchy3D.ChildEntities = null;
        }
    }

    private static void ProcessAddLocalTransform3DEvent(EcsScene scene, Entity targetEntity, ComponentsAddEvent eventData)
    {
        if (!eventData.AddedComponentsSignature.Contains<LocalTransform3DComponent>())
        {
            return;
        }

        scene.EntityManager.AddComponentsImmediate(targetEntity, typeof(WorldTransform3DComponent));
    }

    private static void ProcessRemoveTransform3DEvent(EcsScene scene, Entity targetEntity, ComponentsRemoveEvent eventData)
    {
        if (eventData.RemovedComponentsSignature.Contains<Hierarchy3DComponent>())
        {
            CleanupHierarchy(scene, targetEntity);
        }

        if (eventData.RemovedComponentsSignature.Contains<LocalTransform3DComponent>())
        {
            if (eventData.RemovedComponentsSignature.Contains<Hierarchy3DComponent>())
            {
                if (!eventData.RemovedComponentsSignature.Contains<WorldTransform3DComponent>())
                {
                    scene.EntityManager.RemoveComponentsImmediate(targetEntity, typeof(WorldTransform3DComponent));
                }
            }
            else
            {
                if (eventData.RemovedComponentsSignature.Contains<WorldTransform3DComponent>())
                {
                    scene.EntityManager.RemoveComponentsImmediate(targetEntity, typeof(Hierarchy3DComponent));
                }
                else
                {
                    scene.EntityManager.RemoveComponentsImmediate(targetEntity, typeof(WorldTransform3DComponent), typeof(Hierarchy3DComponent));
                }
            }
        }
        else if (eventData.RemovedComponentsSignature.Contains<WorldTransform3DComponent>())
        {
            if (scene.EntityManager.HasComponent<Hierarchy3DComponent>(targetEntity))
            {
                scene.EntityManager.RemoveComponentsImmediate(targetEntity, typeof(Hierarchy3DComponent));
            }
        }
    }

    private static void CleanupHierarchy(EcsScene scene, Entity targetEntity)
    {
        ref var hierarchy3D = ref scene.EntityManager.GetComponent<Hierarchy3DComponent>(targetEntity);

        Transform3DUtility.UnsetChildImmediate(scene, targetEntity, hierarchy3D.Parent);

        Span<Entity> childEntities = CollectionsMarshal.AsSpan(hierarchy3D.ChildEntities);
        for (int childIndex = 0; childIndex < childEntities.Length; childIndex++)
        {
            ref var childHierarchy3D = ref scene.EntityManager.GetComponent<Hierarchy3DComponent>(childEntities[childIndex]);

            childHierarchy3D.Parent = null;
        }

        EntityListPool.Return(scene.TotalGameTime, hierarchy3D.ChildEntities);
        hierarchy3D.ChildEntities = null;
    }
}
