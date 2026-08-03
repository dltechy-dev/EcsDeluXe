using EcsDeluXe.Entities;
using EcsDeluXe.Events;
using EcsDeluXe.Graphics2D.Components;
using EcsDeluXe.Graphics2D.Utilities;
using EcsDeluXe.Scenes;
using EcsDeluXe.Utilities;
using System;
using System.Runtime.InteropServices;

namespace EcsDeluXe.Graphics2D.EventHandlers;

public sealed class Hierarchy2DEventHandler
{
    public static void Initialize(EcsScene scene)
    {
        scene.EventManager.AddEventHandler<EntityCreateEvent>(ProcessEntityCreateEvent);
        scene.EventManager.AddEventHandler<EntityUnloadEvent>(ProcessEntityUnloadEvent);
        scene.EventManager.AddEventHandler<ComponentsAddEvent>(ProcessAddLocalTransform2DEvent);
        scene.EventManager.AddEventHandler<ComponentsRemoveEvent>(ProcessRemoveTransform2DEvent);
    }

    private static void ProcessEntityCreateEvent(EcsScene scene, Entity senderEntity, EntityCreateEvent eventData)
    {
        ProcessAddLocalTransform2DEvent(scene, senderEntity, new ComponentsAddEvent(eventData.CreatedEntitySignature));
    }

    private static void ProcessEntityUnloadEvent(EcsScene scene, Entity senderEntity, EntityUnloadEvent eventData)
    {
        if (eventData.UnloadedEntitySignature.Contains<Hierarchy2DComponent>())
        {
            ref var hierarchy2D = ref scene.EntityManager.GetComponent<Hierarchy2DComponent>(senderEntity);

            if (hierarchy2D.Parent != null)
            {
                Transform2DUtility.UnsetParentImmediate(scene, senderEntity);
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

    private static void ProcessAddLocalTransform2DEvent(EcsScene scene, Entity senderEntity, ComponentsAddEvent eventData)
    {
        if (!eventData.AddedComponentsSignature.Contains<LocalTransform2DComponent>())
        {
            return;
        }

        scene.EntityManager.AddComponentsImmediate(senderEntity, typeof(WorldTransform2DComponent));
    }

    private static void ProcessRemoveTransform2DEvent(EcsScene scene, Entity senderEntity, ComponentsRemoveEvent eventData)
    {
        if (eventData.RemovedComponentsSignature.Contains<Hierarchy2DComponent>())
        {
            CleanupHierarchy(scene, senderEntity);
        }

        if (eventData.RemovedComponentsSignature.Contains<LocalTransform2DComponent>())
        {
            if (eventData.RemovedComponentsSignature.Contains<Hierarchy2DComponent>())
            {
                if (!eventData.RemovedComponentsSignature.Contains<WorldTransform2DComponent>())
                {
                    scene.EntityManager.RemoveComponentsImmediate(senderEntity, typeof(WorldTransform2DComponent));
                }
            }
            else
            {
                if (eventData.RemovedComponentsSignature.Contains<WorldTransform2DComponent>())
                {
                    scene.EntityManager.RemoveComponentsImmediate(senderEntity, typeof(Hierarchy2DComponent));
                }
                else
                {
                    scene.EntityManager.RemoveComponentsImmediate(senderEntity, typeof(WorldTransform2DComponent), typeof(Hierarchy2DComponent));
                }
            }
        }
        else if (eventData.RemovedComponentsSignature.Contains<WorldTransform2DComponent>())
        {
            if (scene.EntityManager.HasComponent<Hierarchy2DComponent>(senderEntity))
            {
                scene.EntityManager.RemoveComponentsImmediate(senderEntity, typeof(Hierarchy2DComponent));
            }
        }
    }

    private static void CleanupHierarchy(EcsScene scene, Entity senderEntity)
    {
        ref var hierarchy2D = ref scene.EntityManager.GetComponent<Hierarchy2DComponent>(senderEntity);

        Transform2DUtility.UnsetChildImmediate(scene, senderEntity, hierarchy2D.Parent);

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
