using EcsDeluXe.Extensions.Graphics3D.Models;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Graphics.PackedVector;
using SharpGLTF.Memory;
using System.Collections.Generic;
using Accessor = SharpGLTF.Schema2.Accessor;
using MeshPrimitive = SharpGLTF.Schema2.MeshPrimitive;
using ModelRoot = SharpGLTF.Schema2.ModelRoot;
using Node = SharpGLTF.Schema2.Node;
using Skin = SharpGLTF.Schema2.Skin;

namespace EcsDeluXe.Extensions.Graphics3D.Importers;

public sealed class GltfImporter
{
    public static Model3D Load(GraphicsDevice graphicsDevice, string path)
    {
        ModelRoot gltf = ModelRoot.Load(path);

        Mesh[] meshes = LoadMeshes(graphicsDevice, gltf);
        (Skeleton[] skeletons, int maxBoneCount) = LoadSkeletons(gltf);
        MeshInstance[] meshInstances = LoadMeshInstances(gltf);

        return new Model3D()
        {
            Meshes = meshes,
            Skeletons = skeletons,
            MeshInstances = meshInstances,

            MaxBoneCount = maxBoneCount,
        };
    }

    private static Mesh[] LoadMeshes(GraphicsDevice graphicsDevice, ModelRoot gltf)
    {
        var meshes = new Mesh[gltf.LogicalMeshes.Count];
        for (int meshIndex = 0; meshIndex < gltf.LogicalMeshes.Count; meshIndex++)
        {
            SharpGLTF.Schema2.Mesh mesh = gltf.LogicalMeshes[meshIndex];

            var primitives = new Primitive[mesh.Primitives.Count];
            for (int primitiveIndex = 0; primitiveIndex < mesh.Primitives.Count; primitiveIndex++)
            {
                MeshPrimitive primitive = mesh.Primitives[primitiveIndex];

                Accessor positionAccessor = primitive.VertexAccessors["POSITION"];
                IAccessorArray<System.Numerics.Vector3> positions = positionAccessor.AsVector3Array();

                Accessor normalAccessor = primitive.VertexAccessors["NORMAL"];
                IAccessorArray<System.Numerics.Vector3> normals = normalAccessor.AsVector3Array();

                IAccessorArray<System.Numerics.Vector2> texCoords = null;
                bool hasTexCoords = primitive.VertexAccessors.TryGetValue("TEXCOORD_0", out Accessor texCoordAccessor);
                if (hasTexCoords)
                {
                    texCoords = texCoordAccessor.AsVector2Array();
                }

                IAccessorArray<System.Numerics.Vector4> joints = null;
                bool hasJoints = primitive.VertexAccessors.TryGetValue("JOINTS_0", out Accessor jointAccessor);
                if (hasJoints)
                {
                    joints = jointAccessor.AsVector4Array();
                }

                IAccessorArray<System.Numerics.Vector4> weights = null;
                bool hasWeights = primitive.VertexAccessors.TryGetValue("WEIGHTS_0", out Accessor weightAccessor);
                if (hasWeights)
                {
                    weights = weightAccessor.AsVector4Array();
                }

                IAccessorArray<uint> indexArray = primitive.IndexAccessor.AsIndexArray();

                VertexBuffer vertexBuffer;
                if (hasJoints)
                {
                    var vertices = new SkinnedVertex[positions.Count];
                    for (int positionIndex = 0; positionIndex < positions.Count; positionIndex++)
                    {
                        vertices[positionIndex] = new()
                        {
                            Position = positions[positionIndex],
                            Normal = normals[positionIndex],
                            TexCoord = hasTexCoords ? texCoords[positionIndex] : Vector2.Zero,

                            BoneIndices = new Byte4(joints[positionIndex]),
                            BoneWeights = weights[positionIndex],
                        };
                    }
                    vertexBuffer = new(graphicsDevice, SkinnedVertex.VertexDeclaration, positions.Count, BufferUsage.WriteOnly);
                    vertexBuffer.SetData(vertices);
                }
                else
                {
                    var vertices = new StaticVertex[positions.Count];
                    for (int positionIndex = 0; positionIndex < positions.Count; positionIndex++)
                    {
                        vertices[positionIndex] = new()
                        {
                            Position = positions[positionIndex],
                            Normal = normals[positionIndex],
                            TexCoord = hasTexCoords ? texCoords[positionIndex] : Vector2.Zero,
                        };
                    }
                    vertexBuffer = new(graphicsDevice, StaticVertex.VertexDeclaration, positions.Count, BufferUsage.WriteOnly);
                    vertexBuffer.SetData(vertices);
                }

                var indices = new uint[indexArray.Count];
                for (int indexIndex = 0; indexIndex < indexArray.Count; indexIndex++)
                {
                    indices[indexIndex] = indexArray[indexIndex];
                }
                IndexBuffer indexBuffer = new(graphicsDevice, IndexElementSize.ThirtyTwoBits, indexArray.Count, BufferUsage.WriteOnly);
                indexBuffer.SetData(indices);

                primitives[primitiveIndex] = new()
                {
                    VertexBuffer = vertexBuffer,
                    IndexBuffer = indexBuffer,

                    PrimitiveCount = indices.Length / 3,
                };
            }

            meshes[meshIndex] = new()
            {
                Primitives = primitives,
            };
        }

        return meshes;
    }

    private static (Skeleton[], int) LoadSkeletons(ModelRoot gltf)
    {
        Dictionary<Node, int> jointLookup = [];

        int maxBoneCount = 0;

        var skeletons = new Skeleton[gltf.LogicalSkins.Count];
        for (int skinIndex = 0; skinIndex < gltf.LogicalSkins.Count; skinIndex++)
        {
            Skin skin = gltf.LogicalSkins[skinIndex];

            jointLookup.Clear();
            for (int jointIndex = 0; jointIndex < skin.Joints.Count; jointIndex++)
            {
                jointLookup.Add(skin.Joints[jointIndex], jointIndex);
            }

            IReadOnlyList<System.Numerics.Matrix4x4> inverseBindMatrices = skin.InverseBindMatrices;

            int rootBoneIndex = 0;

            var bones = new Bone[skin.Joints.Count];
            for (int jointIndex = 0; jointIndex < skin.Joints.Count; jointIndex++)
            {
                Node joint = skin.Joints[jointIndex];

                int parentIndex = -1;

                if (joint.VisualParent != null && jointLookup.TryGetValue(joint.VisualParent, out int parent))
                {
                    parentIndex = parent;
                }

                if (parentIndex == -1)
                {
                    rootBoneIndex = jointIndex;
                }

                bones[jointIndex] = new()
                {
                    Name = joint.Name,

                    ParentIndex = parentIndex,
                    FirstChildIndex = -1,
                    NextSiblingIndex = -1,

                    LocalBindTransform = joint.LocalMatrix,
                    InverseBindMatrix = inverseBindMatrices[jointIndex],
                };
            }

            var lastChildIndices = new int[skin.Joints.Count];
            for (int jointIndex = 0; jointIndex < skin.Joints.Count; jointIndex++)
            {
                Bone bone = bones[jointIndex];
                if (bone.ParentIndex == -1)
                {
                    continue;
                }

                Bone parentBone = bones[bone.ParentIndex];
                if (parentBone.FirstChildIndex == -1)
                {
                    parentBone.FirstChildIndex = jointIndex;
                }
                else
                {
                    int siblingIndex = lastChildIndices[bone.ParentIndex];
                    Bone siblingBone = bones[siblingIndex];

                    siblingBone.NextSiblingIndex = jointIndex;
                }

                lastChildIndices[bone.ParentIndex] = jointIndex;
            }

            skeletons[skinIndex] = new()
            {
                Bones = bones,
                RootBoneIndex = rootBoneIndex,
            };

            if (bones.Length > maxBoneCount)
            {
                maxBoneCount = bones.Length;
            }
        }

        return (skeletons, maxBoneCount);
    }

    private static MeshInstance[] LoadMeshInstances(ModelRoot gltf)
    {
        List<MeshInstance> meshInstances = [];
        for (int nodeIndex = 0; nodeIndex < gltf.LogicalNodes.Count; nodeIndex++)
        {
            Node node = gltf.LogicalNodes[nodeIndex];

            if (node.Mesh == null)
            {
                continue;
            }

            int meshIndex;
            for (meshIndex = 0; meshIndex < gltf.LogicalMeshes.Count; meshIndex++)
            {
                if (gltf.LogicalMeshes[meshIndex] == node.Mesh)
                {
                    break;
                }
            }

            int? skeletonIndex = null;
            if (node.Skin != null)
            {
                int skinIndex;
                for (skinIndex = 0; skinIndex < gltf.LogicalSkins.Count; skinIndex++)
                {
                    if (gltf.LogicalSkins[skinIndex] == node.Skin)
                    {
                        break;
                    }
                }
                skeletonIndex = skinIndex;
            }

            meshInstances.Add(new MeshInstance()
            {
                MeshIndex = meshIndex,

                SkeletonIndex = skeletonIndex,

                LocalTransform = node.LocalTransform.Matrix,
            });
        }

        return [.. meshInstances];
    }
}
