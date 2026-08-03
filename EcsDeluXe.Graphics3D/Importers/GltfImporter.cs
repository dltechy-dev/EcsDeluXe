using EcsDeluXe.Graphics3D.Models;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SharpGLTF.Memory;
using SharpGLTF.Schema2;

namespace EcsDeluXe.Graphics3D.Importers;

public sealed class GltfImporter
{
    public static Model3D Load(GraphicsDevice graphicsDevice, string path)
    {
        ModelRoot gltf = ModelRoot.Load(path);

        var meshes = new Models.Mesh[gltf.LogicalMeshes.Count];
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

                IAccessorArray<uint> indexArray = primitive.IndexAccessor.AsIndexArray();

                var vertices = new Vertex[positions.Count];
                for (int positionIndex = 0; positionIndex < positions.Count; positionIndex++)
                {
                    vertices[positionIndex] = new()
                    {
                        Position = positions[positionIndex],
                        Normal = normals[positionIndex],
                        TexCoord = hasTexCoords ? texCoords[positionIndex] : Vector2.Zero,
                    };
                }
                VertexBuffer vertexBuffer = new(graphicsDevice, Vertex.VertexDeclaration, vertices.Length, BufferUsage.WriteOnly);
                vertexBuffer.SetData(vertices);

                var indices = new uint[indexArray.Count];
                for (int indexIndex = 0; indexIndex < indexArray.Count; indexIndex++)
                {
                    indices[indexIndex] = indexArray[indexIndex];
                }
                IndexBuffer indexBuffer = new(graphicsDevice, IndexElementSize.ThirtyTwoBits, indices.Length, BufferUsage.WriteOnly);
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

        Model3D model = new()
        {
            Meshes = meshes,
        };

        return model;
    }
}
