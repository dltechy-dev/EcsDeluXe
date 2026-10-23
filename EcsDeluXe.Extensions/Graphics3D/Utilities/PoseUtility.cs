using EcsDeluXe.Entities;
using EcsDeluXe.Extensions.Graphics3D.Components;
using EcsDeluXe.Extensions.Graphics3D.Models;
using EcsDeluXe.Scenes;
using Microsoft.Xna.Framework;
using System;

namespace EcsDeluXe.Extensions.Graphics3D.Utilities;

public static class PoseUtility
{
    public static void InitializePose(EcsScene scene, Entity entity)
    {
        ref var model3D = ref scene.EntityManager.GetComponent<Model3DComponent>(entity);
        ref var pose = ref scene.EntityManager.GetComponent<PoseComponent>(entity);

        pose.BoneLocalTransforms = new LocalTransform3DComponent[model3D.Model.Skeletons.Length][];
        pose.BoneWorldTransforms = new WorldTransform3DComponent[model3D.Model.Skeletons.Length][];
        pose.BoneSkinTransforms = new Matrix[model3D.Model.Skeletons.Length][];

        for (int skeletonIndex = 0; skeletonIndex < model3D.Model.Skeletons.Length; skeletonIndex++)
        {
            Skeleton skeleton = model3D.Model.Skeletons[skeletonIndex];

            var boneLocalTransforms = new LocalTransform3DComponent[skeleton.Bones.Length];
            pose.BoneLocalTransforms[skeletonIndex] = boneLocalTransforms;

            pose.BoneWorldTransforms[skeletonIndex] = new WorldTransform3DComponent[skeleton.Bones.Length];
            pose.BoneSkinTransforms[skeletonIndex] = new Matrix[skeleton.Bones.Length];

            for (int boneIndex = 0; boneIndex < skeleton.Bones.Length; boneIndex++)
            {
                Bone bone = skeleton.Bones[boneIndex];

                bone.LocalBindTransform.Decompose(out Vector3 scale, out Quaternion rotation, out Vector3 translation);

                boneLocalTransforms[boneIndex] = new()
                {
                    Position = translation,
                    Scale = scale,
                    Rotation = rotation,
                };
            }
        }
    }

    public static WorldTransform3DComponent[][] ResolveBoneWorldTransforms(EcsScene scene, Entity entity)
    {
        ref var pose = ref scene.EntityManager.GetComponent<PoseComponent>(entity);

        UpdateBoneTransforms(scene, entity, ref pose);

        return pose.BoneWorldTransforms;
    }

    public static Matrix[][] ResolveBoneSkinTransforms(EcsScene scene, Entity entity)
    {
        ref var pose = ref scene.EntityManager.GetComponent<PoseComponent>(entity);

        UpdateBoneTransforms(scene, entity, ref pose);

        return pose.BoneSkinTransforms;
    }

    public static (WorldTransform3DComponent[][] BoneWorldTransforms, Matrix[][] BoneSkinTransforms) ResolveBoneTransforms(EcsScene scene, Entity entity)
    {
        ref var pose = ref scene.EntityManager.GetComponent<PoseComponent>(entity);

        UpdateBoneTransforms(scene, entity, ref pose);

        return (pose.BoneWorldTransforms, pose.BoneSkinTransforms);
    }

    private static void UpdateBoneTransforms(EcsScene scene, Entity entity, ref PoseComponent pose)
    {
        ref var model3D = ref scene.EntityManager.GetComponent<Model3DComponent>(entity);

        Span<int> boneIndexStack = stackalloc int[model3D.Model.MaxBoneCount];

        for (int skeletonIndex = 0; skeletonIndex < model3D.Model.Skeletons.Length; skeletonIndex++)
        {
            Skeleton skeleton = model3D.Model.Skeletons[skeletonIndex];

            LocalTransform3DComponent[] boneLocalTransforms = pose.BoneLocalTransforms[skeletonIndex];
            WorldTransform3DComponent[] boneWorldTransforms = pose.BoneWorldTransforms[skeletonIndex];
            Matrix[] boneSkinTransforms = pose.BoneSkinTransforms[skeletonIndex];

            boneIndexStack[0] = skeleton.RootBoneIndex;
            int stackIndexCount = 1;

            while (stackIndexCount > 0)
            {
                int boneIndex = boneIndexStack[--stackIndexCount];
                Bone bone = skeleton.Bones[boneIndex];

                ref LocalTransform3DComponent localTransform = ref boneLocalTransforms[boneIndex];

                for (int childIndex = bone.FirstChildIndex; childIndex != -1; childIndex = skeleton.Bones[childIndex].NextSiblingIndex)
                {
                    boneLocalTransforms[childIndex].DirtyState |= localTransform.DirtyState;

                    boneIndexStack[stackIndexCount++] = childIndex;
                }

                UpdateBoneTransforms(boneLocalTransforms, boneWorldTransforms, boneSkinTransforms, ref localTransform, skeleton, bone, boneIndex);
            }
        }
    }

    private static void UpdateBoneTransforms(LocalTransform3DComponent[] boneLocalTransforms, WorldTransform3DComponent[] boneWorldTransforms, Matrix[] boneSkinTransforms, ref LocalTransform3DComponent localTransform3D, Skeleton skeleton, Bone bone, int boneIndex)
    {
        if (localTransform3D.DirtyState == LocalTransform3DComponent.TransformDirtyStates.Clean)
        {
            return;
        }

        ref WorldTransform3DComponent worldTransform3D = ref boneWorldTransforms[boneIndex];

        for (int childIndex = bone.FirstChildIndex; childIndex != -1; childIndex = skeleton.Bones[childIndex].NextSiblingIndex)
        {
            boneLocalTransforms[childIndex].DirtyState |= localTransform3D.DirtyState;
        }

        bool hasParent = bone.ParentIndex != -1;
        if (hasParent)
        {
            ref var parentWorldTransform3D = ref boneWorldTransforms[bone.ParentIndex];

            worldTransform3D.Position = localTransform3D.Position * parentWorldTransform3D.Scale;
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
        }

        worldTransform3D.Transform =
            Matrix.CreateScale(worldTransform3D.Scale) *
            Matrix.CreateFromQuaternion(worldTransform3D.Rotation) *
            Matrix.CreateTranslation(worldTransform3D.Position);

        ref Matrix skinTransform = ref boneSkinTransforms[boneIndex];
        skinTransform = bone.InverseBindMatrix * worldTransform3D.Transform;

        localTransform3D.DirtyState = LocalTransform3DComponent.TransformDirtyStates.Clean;
    }
}
