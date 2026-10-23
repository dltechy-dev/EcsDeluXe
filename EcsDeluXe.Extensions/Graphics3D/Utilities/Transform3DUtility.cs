using EcsDeluXe.Entities;
using EcsDeluXe.Extensions.Graphics3D.Components;
using EcsDeluXe.Extensions.Graphics3D.EventHandlers;
using EcsDeluXe.Scenes;
using Microsoft.Xna.Framework;
using System;
using System.Runtime.InteropServices;

namespace EcsDeluXe.Extensions.Graphics3D.Utilities;

public static class Transform3DUtility
{
    public static void Initialize(EcsScene scene)
    {
        Hierarchy3DEventHandler.Initialize(scene);
        PoseEventHandler.Initialize(scene);
    }

    public static void SetParent(EcsScene scene, Entity entity, Entity parentEntity)
    {
        scene.EntityManager.QueueDeferredAction(entity, (scene, entity) =>
        {
            SetParentImmediate(scene, entity, parentEntity);
        });
    }

    public static void SetParentImmediate(EcsScene scene, Entity entity, Entity parentEntity)
    {
        if (!scene.EntityManager.HasComponent<Hierarchy3DComponent>(entity))
        {
            scene.EntityManager.AddComponentsImmediate(entity, typeof(Hierarchy3DComponent));
        }

        ref var hierarchy3D = ref scene.EntityManager.GetComponent<Hierarchy3DComponent>(entity);
        ref var localTransform3D = ref scene.EntityManager.GetComponent<LocalTransform3DComponent>(entity);

        UnsetChildImmediate(scene, entity, hierarchy3D.Parent);

        hierarchy3D.Parent = parentEntity;
        localTransform3D.DirtyState = LocalTransform3DComponent.TransformDirtyStates.All;

        SetChildImmediate(scene, entity, parentEntity);
    }

    public static void UnsetParent(EcsScene scene, Entity entity)
    {
        scene.EntityManager.QueueDeferredAction(entity, (scene, entity) =>
        {
            UnsetParentImmediate(scene, entity);
        });
    }

    public static void UnsetParentImmediate(EcsScene scene, Entity entity)
    {
        if (!scene.EntityManager.HasComponent<Hierarchy3DComponent>(entity))
        {
            return;
        }

        ref var hierarchy3D = ref scene.EntityManager.GetComponent<Hierarchy3DComponent>(entity);
        ref var localTransform3D = ref scene.EntityManager.GetComponent<LocalTransform3DComponent>(entity);

        UnsetChildImmediate(scene, entity, hierarchy3D.Parent);

        hierarchy3D.Parent = null;
        localTransform3D.DirtyState = LocalTransform3DComponent.TransformDirtyStates.All;

        if (hierarchy3D.ChildEntities.Count == 0)
        {
            scene.EntityManager.RemoveComponentsImmediate(entity, typeof(Hierarchy3DComponent));
        }
    }

    internal static void SetChildImmediate(EcsScene scene, Entity entity, Entity parentEntity)
    {
        if (!scene.EntityManager.HasComponent<Hierarchy3DComponent>(parentEntity))
        {
            scene.EntityManager.AddComponentsImmediate(parentEntity, typeof(Hierarchy3DComponent));

            ref var parentHierarchy3D = ref scene.EntityManager.GetComponent<Hierarchy3DComponent>(parentEntity);

            parentHierarchy3D.ChildEntities.Add(entity);
        }
        else
        {
            ref var parentHierarchy3D = ref scene.EntityManager.GetComponent<Hierarchy3DComponent>(parentEntity);

            if (!parentHierarchy3D.ChildEntities.Contains(entity))
            {
                parentHierarchy3D.ChildEntities.Add(entity);
            }
        }
    }

    internal static void UnsetChildImmediate(EcsScene scene, Entity entity, Entity parentEntity)
    {
        if (parentEntity == null)
        {
            return;
        }
        if (!scene.EntityManager.HasComponent<Hierarchy3DComponent>(parentEntity))
        {
            return;
        }

        ref var parentHierarchy3D = ref scene.EntityManager.GetComponent<Hierarchy3DComponent>(parentEntity);

        int entityIndex = parentHierarchy3D.ChildEntities.IndexOf(entity);
        if (entityIndex == -1)
        {
            return;
        }

        parentHierarchy3D.ChildEntities[entityIndex] = parentHierarchy3D.ChildEntities[^1];
        parentHierarchy3D.ChildEntities.RemoveAt(parentHierarchy3D.ChildEntities.Count - 1);

        if (parentHierarchy3D.Parent == null && parentHierarchy3D.ChildEntities.Count == 0)
        {
            scene.EntityManager.RemoveComponentsImmediate(parentEntity, typeof(Hierarchy3DComponent));
        }
    }

    public static ref WorldTransform3DComponent ResolveWorldTransform(EcsScene scene, Entity entity)
    {
        UpdateWorldTransform(scene, entity);

        ref var worldTransform3D = ref scene.EntityManager.GetComponent<WorldTransform3DComponent>(entity);
        return ref worldTransform3D;
    }

    private static void UpdateWorldTransform(EcsScene scene, Entity entity)
    {
        ref var localTransform3D = ref scene.EntityManager.GetComponent<LocalTransform3DComponent>(entity);
        ref var worldTransform3D = ref scene.EntityManager.GetComponent<WorldTransform3DComponent>(entity);

        bool hasParent = false;
        if (scene.EntityManager.HasComponent<Hierarchy3DComponent>(entity))
        {
            ref var hierarchy3D = ref scene.EntityManager.GetComponent<Hierarchy3DComponent>(entity);

            if (hierarchy3D.Parent != null)
            {
                UpdateWorldTransform(scene, hierarchy3D.Parent);

                hasParent = true;
            }

            if (localTransform3D.DirtyState != LocalTransform3DComponent.TransformDirtyStates.Clean)
            {
                Span<Entity> childEntities = CollectionsMarshal.AsSpan(hierarchy3D.ChildEntities);
                for (int childIndex = 0; childIndex < childEntities.Length; childIndex++)
                {
                    ref Entity childEntity = ref childEntities[childIndex];

                    ref var childLocalTransform3D = ref scene.EntityManager.GetComponent<LocalTransform3DComponent>(childEntity);

                    childLocalTransform3D.DirtyState |= localTransform3D.DirtyState;
                }
            }
        }

        if (localTransform3D.DirtyState == LocalTransform3DComponent.TransformDirtyStates.Clean)
        {
            return;
        }

        if (hasParent)
        {
            ref var hierarchy3D = ref scene.EntityManager.GetComponent<Hierarchy3DComponent>(entity);
            ref var parentWorldTransform3D = ref scene.EntityManager.GetComponent<WorldTransform3DComponent>(hierarchy3D.Parent);

            worldTransform3D.Position = (localTransform3D.Position - parentWorldTransform3D.Origin) * parentWorldTransform3D.Scale;
            worldTransform3D.Position = Vector3.Transform(worldTransform3D.Position, parentWorldTransform3D.Rotation);
            worldTransform3D.Position += parentWorldTransform3D.Position;

            if ((localTransform3D.DirtyState & LocalTransform3DComponent.TransformDirtyStates.Rotation) != 0)
            {
                worldTransform3D.Rotation = parentWorldTransform3D.Rotation * localTransform3D.Rotation;
            }
            if ((localTransform3D.DirtyState & LocalTransform3DComponent.TransformDirtyStates.Scale) != 0)
            {
                worldTransform3D.Scale = parentWorldTransform3D.Scale * localTransform3D.Scale;
            }
            if ((localTransform3D.DirtyState & LocalTransform3DComponent.TransformDirtyStates.Origin) != 0)
            {
                worldTransform3D.Origin = localTransform3D.Origin;
            }
        }
        else
        {
            if ((localTransform3D.DirtyState & LocalTransform3DComponent.TransformDirtyStates.Position) != 0)
            {
                worldTransform3D.Position = localTransform3D.Position;
            }
            if ((localTransform3D.DirtyState & LocalTransform3DComponent.TransformDirtyStates.Rotation) != 0)
            {
                worldTransform3D.Rotation = localTransform3D.Rotation;
            }
            if ((localTransform3D.DirtyState & LocalTransform3DComponent.TransformDirtyStates.Scale) != 0)
            {
                worldTransform3D.Scale = localTransform3D.Scale;
            }
            if ((localTransform3D.DirtyState & LocalTransform3DComponent.TransformDirtyStates.Origin) != 0)
            {
                worldTransform3D.Origin = localTransform3D.Origin;
            }
        }

        worldTransform3D.Transform =
            Matrix.CreateTranslation(-worldTransform3D.Origin) *
            Matrix.CreateScale(worldTransform3D.Scale) *
            Matrix.CreateFromQuaternion(worldTransform3D.Rotation) *
            Matrix.CreateTranslation(worldTransform3D.Position);

        localTransform3D.DirtyState = LocalTransform3DComponent.TransformDirtyStates.Clean;
    }
}
