using EcsDeluXe.Entities;
using EcsDeluXe.Graphics3D.Components;
using EcsDeluXe.Graphics3D.Models;
using EcsDeluXe.Scenes;
using Microsoft.Xna.Framework;
using System;

namespace EcsDeluXe.Graphics3D.Utilities;

public static class PoseUtility
{
    public static void InitializePose(EcsScene scene, Entity entity)
    {
        ref var model3D = ref scene.EntityManager.GetComponent<Model3DComponent>(entity);
        ref var pose = ref scene.EntityManager.GetComponent<PoseComponent>(entity);

        pose.BoneLocalTransforms = new LocalTransform3DComponent[model3D.Model.Skeletons.Length][];
        pose.BoneWorldTransforms = new Matrix[model3D.Model.Skeletons.Length][];
        pose.BoneSkinTransforms = new Matrix[model3D.Model.Skeletons.Length][];

        for (int skeletonIndex = 0; skeletonIndex < model3D.Model.Skeletons.Length; skeletonIndex++)
        {
            Skeleton skeleton = model3D.Model.Skeletons[skeletonIndex];

            var boneLocalTransforms = new LocalTransform3DComponent[skeleton.Bones.Length];
            pose.BoneLocalTransforms[skeletonIndex] = boneLocalTransforms;

            pose.BoneWorldTransforms[skeletonIndex] = new Matrix[skeleton.Bones.Length];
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

    public static ref Matrix[][] ResolveBoneSkinTransforms(EcsScene scene, Entity entity)
    {
        ref var model3D = ref scene.EntityManager.GetComponent<Model3DComponent>(entity);
        ref var pose = ref scene.EntityManager.GetComponent<PoseComponent>(entity);

        Span<int> boneIndexStack = stackalloc int[model3D.Model.MaxBoneCount];

        for (int skeletonIndex = 0; skeletonIndex < model3D.Model.Skeletons.Length; skeletonIndex++)
        {
            Skeleton skeleton = model3D.Model.Skeletons[skeletonIndex];

            LocalTransform3DComponent[] boneLocalTransforms = pose.BoneLocalTransforms[skeletonIndex];
            Matrix[] boneWorldTransforms = pose.BoneWorldTransforms[skeletonIndex];
            Matrix[] boneSkinTransforms = pose.BoneSkinTransforms[skeletonIndex];

            boneIndexStack[0] = skeleton.RootBoneIndex;
            int stackIndexCount = 1;

            while (stackIndexCount > 0)
            {
                int boneIndex = boneIndexStack[--stackIndexCount];
                Bone bone = skeleton.Bones[boneIndex];

                UpdateBoneTransforms(boneLocalTransforms, boneWorldTransforms, boneSkinTransforms, skeleton, bone, boneIndex);

                for (int childIndex = bone.FirstChildIndex; childIndex != -1; childIndex = skeleton.Bones[childIndex].NextSiblingIndex)
                {
                    boneIndexStack[stackIndexCount++] = childIndex;
                }
            }
        }

        return ref pose.BoneSkinTransforms;
    }

    private static void UpdateBoneTransforms(LocalTransform3DComponent[] boneLocalTransforms, Matrix[] boneWorldTransforms, Matrix[] boneSkinTransforms, Skeleton skeleton, Bone bone, int boneIndex)
    {
        ref LocalTransform3DComponent localTransform = ref boneLocalTransforms[boneIndex];

        if (!localTransform.IsDirty)
        {
            return;
        }

        for (int childIndex = bone.FirstChildIndex; childIndex != -1; childIndex = skeleton.Bones[childIndex].NextSiblingIndex)
        {
            boneLocalTransforms[childIndex].IsDirty = true;
        }

        ref Matrix worldTransform = ref boneWorldTransforms[boneIndex];
        worldTransform =
            Matrix.CreateScale(localTransform.Scale) *
            Matrix.CreateFromQuaternion(localTransform.Rotation) *
            Matrix.CreateTranslation(localTransform.Position);

        if (bone.ParentIndex != -1)
        {
            ref var parentWorldTransform = ref boneWorldTransforms[bone.ParentIndex];
            worldTransform *= parentWorldTransform;
        }

        ref Matrix skinTransform = ref boneSkinTransforms[boneIndex];
        skinTransform = bone.InverseBindMatrix * worldTransform;

        localTransform.IsDirty = false;
    }
}
