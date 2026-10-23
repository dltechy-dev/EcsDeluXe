using EcsDeluXe.Entities;
using EcsDeluXe.Extensions;
using EcsDeluXe.Extensions.Graphics2D.Components;
using EcsDeluXe.Extensions.Graphics2D.EventHandlers;
using EcsDeluXe.Scenes;
using Microsoft.Xna.Framework;
using System;
using System.Runtime.InteropServices;

namespace EcsDeluXe.Extensions.Graphics2D.Utilities;

public static class Transform2DUtility
{
    public static void Initialize(EcsScene scene)
    {
        Hierarchy2DEventHandler.Initialize(scene);

        Render2DLayersUtility.Initialize(scene);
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
        if (!scene.EntityManager.HasComponent<Hierarchy2DComponent>(entity))
        {
            scene.EntityManager.AddComponentsImmediate(entity, typeof(Hierarchy2DComponent));
        }

        ref var hierarchy2D = ref scene.EntityManager.GetComponent<Hierarchy2DComponent>(entity);
        ref var localTransform2D = ref scene.EntityManager.GetComponent<LocalTransform2DComponent>(entity);

        UnsetChildImmediate(scene, entity, hierarchy2D.Parent);

        hierarchy2D.Parent = parentEntity;
        localTransform2D.DirtyState = LocalTransform2DComponent.TransformDirtyStates.All;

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
        if (!scene.EntityManager.HasComponent<Hierarchy2DComponent>(entity))
        {
            return;
        }

        ref var hierarchy2D = ref scene.EntityManager.GetComponent<Hierarchy2DComponent>(entity);
        ref var localTransform2D = ref scene.EntityManager.GetComponent<LocalTransform2DComponent>(entity);

        UnsetChildImmediate(scene, entity, hierarchy2D.Parent);

        hierarchy2D.Parent = null;
        localTransform2D.DirtyState = LocalTransform2DComponent.TransformDirtyStates.All;

        if (hierarchy2D.ChildEntities.Count == 0)
        {
            scene.EntityManager.RemoveComponentsImmediate(entity, typeof(Hierarchy2DComponent));
        }
    }

    internal static void SetChildImmediate(EcsScene scene, Entity entity, Entity parentEntity)
    {
        if (!scene.EntityManager.HasComponent<Hierarchy2DComponent>(parentEntity))
        {
            scene.EntityManager.AddComponentsImmediate(parentEntity, typeof(Hierarchy2DComponent));

            ref var parentHierarchy2D = ref scene.EntityManager.GetComponent<Hierarchy2DComponent>(parentEntity);

            parentHierarchy2D.ChildEntities.Add(entity);
        }
        else
        {
            ref var parentHierarchy2D = ref scene.EntityManager.GetComponent<Hierarchy2DComponent>(parentEntity);

            if (!parentHierarchy2D.ChildEntities.Contains(entity))
            {
                parentHierarchy2D.ChildEntities.Add(entity);
            }
        }
    }

    internal static void UnsetChildImmediate(EcsScene scene, Entity entity, Entity parentEntity)
    {
        if (parentEntity == null)
        {
            return;
        }
        if (!scene.EntityManager.HasComponent<Hierarchy2DComponent>(parentEntity))
        {
            return;
        }

        ref var parentHierarchy2D = ref scene.EntityManager.GetComponent<Hierarchy2DComponent>(parentEntity);

        int entityIndex = parentHierarchy2D.ChildEntities.IndexOf(entity);
        if (entityIndex == -1)
        {
            return;
        }

        parentHierarchy2D.ChildEntities[entityIndex] = parentHierarchy2D.ChildEntities[^1];
        parentHierarchy2D.ChildEntities.RemoveAt(parentHierarchy2D.ChildEntities.Count - 1);

        if (parentHierarchy2D.Parent == null && parentHierarchy2D.ChildEntities.Count == 0)
        {
            scene.EntityManager.RemoveComponentsImmediate(parentEntity, typeof(Hierarchy2DComponent));
        }
    }

    public static ref WorldTransform2DComponent ResolveWorldTransform(EcsScene scene, Entity entity)
    {
        UpdateWorldTransform(scene, entity);

        ref var worldTransform2D = ref scene.EntityManager.GetComponent<WorldTransform2DComponent>(entity);
        return ref worldTransform2D;
    }

    private static void UpdateWorldTransform(EcsScene scene, Entity entity)
    {
        ref var localTransform2D = ref scene.EntityManager.GetComponent<LocalTransform2DComponent>(entity);
        ref var worldTransform2D = ref scene.EntityManager.GetComponent<WorldTransform2DComponent>(entity);

        bool hasParent = false;
        if (scene.EntityManager.HasComponent<Hierarchy2DComponent>(entity))
        {
            ref var hierarchy2D = ref scene.EntityManager.GetComponent<Hierarchy2DComponent>(entity);

            if (hierarchy2D.Parent != null)
            {
                UpdateWorldTransform(scene, hierarchy2D.Parent);

                hasParent = true;
            }

            if (localTransform2D.DirtyState != LocalTransform2DComponent.TransformDirtyStates.Clean)
            {
                Span<Entity> childEntities = CollectionsMarshal.AsSpan(hierarchy2D.ChildEntities);
                for (int childIndex = 0; childIndex < childEntities.Length; childIndex++)
                {
                    ref Entity childEntity = ref childEntities[childIndex];

                    ref var childLocalTransform2D = ref scene.EntityManager.GetComponent<LocalTransform2DComponent>(childEntity);

                    childLocalTransform2D.DirtyState |= localTransform2D.DirtyState;
                }
            }
        }

        if (hasParent)
        {
            if (localTransform2D.DirtyState == LocalTransform2DComponent.TransformDirtyStates.Clean)
            {
                return;
            }

            ref var hierarchy2D = ref scene.EntityManager.GetComponent<Hierarchy2DComponent>(entity);
            ref var parentWorldTransform2D = ref scene.EntityManager.GetComponent<WorldTransform2DComponent>(hierarchy2D.Parent);

            Vector2 parentSize = GetEntitySize(scene, hierarchy2D.Parent);

            worldTransform2D.Position = (localTransform2D.Position + (parentSize * GetParentAnchorMultipliers(localTransform2D.ParentAnchor) - parentWorldTransform2D.Origin)) * parentWorldTransform2D.Scale;
            worldTransform2D.Position.Rotate(parentWorldTransform2D.Rotation);
            worldTransform2D.Position += parentWorldTransform2D.Position;

            if ((localTransform2D.DirtyState & LocalTransform2DComponent.TransformDirtyStates.Rotation) != 0)
            {
                worldTransform2D.Rotation = MathHelper.WrapAngle(parentWorldTransform2D.Rotation + localTransform2D.Rotation);
            }
            if ((localTransform2D.DirtyState & LocalTransform2DComponent.TransformDirtyStates.Scale) != 0)
            {
                worldTransform2D.Scale = parentWorldTransform2D.Scale * localTransform2D.Scale;
            }
            if ((localTransform2D.DirtyState & LocalTransform2DComponent.TransformDirtyStates.Origin) != 0)
            {
                worldTransform2D.Origin = localTransform2D.Origin;
            }
        }
        else
        {
            if (localTransform2D.DirtyState == LocalTransform2DComponent.TransformDirtyStates.Clean)
            {
                return;
            }

            if ((localTransform2D.DirtyState & LocalTransform2DComponent.TransformDirtyStates.Position) != 0)
            {
                worldTransform2D.Position = localTransform2D.Position;
            }
            if ((localTransform2D.DirtyState & LocalTransform2DComponent.TransformDirtyStates.Rotation) != 0)
            {
                worldTransform2D.Rotation = localTransform2D.Rotation;
            }
            if ((localTransform2D.DirtyState & LocalTransform2DComponent.TransformDirtyStates.Scale) != 0)
            {
                worldTransform2D.Scale = localTransform2D.Scale;
            }
            if ((localTransform2D.DirtyState & LocalTransform2DComponent.TransformDirtyStates.Origin) != 0)
            {
                worldTransform2D.Origin = localTransform2D.Origin;
            }
        }

        localTransform2D.DirtyState = LocalTransform2DComponent.TransformDirtyStates.Clean;
    }

    private static Vector2 GetEntitySize(EcsScene scene, Entity entity)
    {
        Vector2 size;
        if (scene.EntityManager.HasComponent<Drawable2DComponent>(entity))
        {
            ref var drawable2D = ref scene.EntityManager.GetComponent<Drawable2DComponent>(entity);
            size = drawable2D.Texture2D.Bounds.Size.ToVector2();
        }
        else if (scene.EntityManager.HasComponent<DrawableText2DComponent>(entity))
        {
            ref var drawableText2D = ref scene.EntityManager.GetComponent<DrawableText2DComponent>(entity);
            size = StringUtility.MeasureString(drawableText2D.Font, drawableText2D.Text);
        }
        else
        {
            size = Vector2.One;
        }

        return size;
    }

    private static Vector2 GetParentAnchorMultipliers(LocalTransform2DComponent.AnchorPoints parentAnchor)
    {
        switch (parentAnchor)
        {
            case LocalTransform2DComponent.AnchorPoints.Center:
                return Vector2Extensions.Half;
            case LocalTransform2DComponent.AnchorPoints.Top:
                return Vector2Extensions.HalfX;
            case LocalTransform2DComponent.AnchorPoints.Right:
                return Vector2Extensions.UnitXHalfY;
            case LocalTransform2DComponent.AnchorPoints.Bottom:
                return Vector2Extensions.HalfXUnitY;
            case LocalTransform2DComponent.AnchorPoints.Left:
                return Vector2Extensions.HalfY;

            case LocalTransform2DComponent.AnchorPoints.TopLeft:
                return Vector2.Zero;
            case LocalTransform2DComponent.AnchorPoints.TopRight:
                return Vector2.UnitX;
            case LocalTransform2DComponent.AnchorPoints.BottomRight:
                return Vector2.One;
            case LocalTransform2DComponent.AnchorPoints.BottomLeft:
                return Vector2.UnitY;

            default:
                return Vector2.Zero;
        }
    }
}
