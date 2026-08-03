using EcsDeluXe.Entities;
using EcsDeluXe.Events;
using EcsDeluXe.Graphics3D.Components;
using EcsDeluXe.Graphics3D.Utilities;
using EcsDeluXe.Scenes;
using EcsDeluXe.Utilities;
using System;
using System.Runtime.InteropServices;

namespace EcsDeluXe.Graphics3D.EventHandlers;

public sealed class Hierarchy3DEventHandler
{
    public static void Initialize(EcsScene scene)
    {
        scene.EventManager.AddEventHandler<EntityCreateEvent>(ProcessEntityCreateEvent);
        scene.EventManager.AddEventHandler<EntityUnloadEvent>(ProcessEntityUnloadEvent);
        scene.EventManager.AddEventHandler<ComponentsAddEvent>(ProcessAddLocalTransform3DEvent);
        scene.EventManager.AddEventHandler<ComponentsRemoveEvent>(ProcessRemoveTransform3DEvent);
    }

    private static void ProcessEntityCreateEvent(EcsScene scene, Entity senderEntity, EntityCreateEvent eventData)
    {
        ProcessAddLocalTransform3DEvent(scene, senderEntity, new ComponentsAddEvent(eventData.CreatedEntitySignature));
    }

    private static void ProcessEntityUnloadEvent(EcsScene scene, Entity senderEntity, EntityUnloadEvent eventData)
    {
        if (eventData.UnloadedEntitySignature.Contains<Hierarchy3DComponent>())
        {
            ref var hierarchy3D = ref scene.EntityManager.GetComponent<Hierarchy3DComponent>(senderEntity);

            if (hierarchy3D.Parent != null)
            {
                Transform3DUtility.UnsetParentImmediate(scene, senderEntity);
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

    private static void ProcessAddLocalTransform3DEvent(EcsScene scene, Entity senderEntity, ComponentsAddEvent eventData)
    {
        if (!eventData.AddedComponentsSignature.Contains<LocalTransform3DComponent>())
        {
            return;
        }

        scene.EntityManager.AddComponentsImmediate(senderEntity, typeof(WorldTransform3DComponent));
    }

    private static void ProcessRemoveTransform3DEvent(EcsScene scene, Entity senderEntity, ComponentsRemoveEvent eventData)
    {
        if (eventData.RemovedComponentsSignature.Contains<Hierarchy3DComponent>())
        {
            CleanupHierarchy(scene, senderEntity);
        }

        if (eventData.RemovedComponentsSignature.Contains<LocalTransform3DComponent>())
        {
            if (eventData.RemovedComponentsSignature.Contains<Hierarchy3DComponent>())
            {
                if (!eventData.RemovedComponentsSignature.Contains<WorldTransform3DComponent>())
                {
                    scene.EntityManager.RemoveComponentsImmediate(senderEntity, typeof(WorldTransform3DComponent));
                }
            }
            else
            {
                if (eventData.RemovedComponentsSignature.Contains<WorldTransform3DComponent>())
                {
                    scene.EntityManager.RemoveComponentsImmediate(senderEntity, typeof(Hierarchy3DComponent));
                }
                else
                {
                    scene.EntityManager.RemoveComponentsImmediate(senderEntity, typeof(WorldTransform3DComponent), typeof(Hierarchy3DComponent));
                }
            }
        }
        else if (eventData.RemovedComponentsSignature.Contains<WorldTransform3DComponent>())
        {
            if (scene.EntityManager.HasComponent<Hierarchy3DComponent>(senderEntity))
            {
                scene.EntityManager.RemoveComponentsImmediate(senderEntity, typeof(Hierarchy3DComponent));
            }
        }
    }

    private static void CleanupHierarchy(EcsScene scene, Entity senderEntity)
    {
        ref var hierarchy3D = ref scene.EntityManager.GetComponent<Hierarchy3DComponent>(senderEntity);

        Transform3DUtility.UnsetChildImmediate(scene, senderEntity, hierarchy3D.Parent);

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
