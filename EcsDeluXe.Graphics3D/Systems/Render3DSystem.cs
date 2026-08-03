using EcsDeluXe.Archetypes;
using EcsDeluXe.Entities;
using EcsDeluXe.Graphics3D.Components;
using EcsDeluXe.Graphics3D.Models;
using EcsDeluXe.Graphics3D.Utilities;
using EcsDeluXe.Scenes;
using EcsDeluXe.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace EcsDeluXe.Graphics3D.Systems;

public sealed class Render3DSystem : EcsEntityDrawSystem<Render3DSystem.State>
{
    public ref struct State()
    {
        public Span<Model3DComponent> Model3DSpan;
    }

    public Render3DSystem() : base(typeof(Model3DComponent), typeof(PoseComponent), typeof(LocalTransform3DComponent))
    {
    }

    public override void Load(EcsScene scene)
    {
        Entity mainCameraEntity = scene.EntityManager.GetRootComponent<MainCameraComponent>().Entity;
        ref var camera = ref scene.EntityManager.GetComponent<CameraComponent>(mainCameraEntity);

        camera.Effect = new(scene.Game.GraphicsDevice);
        camera.Effect.EnableDefaultLighting();

        camera.Effect.Texture = new Texture2D(scene.Game.GraphicsDevice, 1, 1);
        camera.Effect.Texture.SetData([Color.White]);
    }

    public override void Unload(EcsScene scene)
    {
        Entity mainCameraEntity = scene.EntityManager.GetRootComponent<MainCameraComponent>().Entity;
        ref var camera = ref scene.EntityManager.GetComponent<CameraComponent>(mainCameraEntity);

        camera.Effect.Texture.Dispose();
        camera.Effect.Dispose();
    }

    public override void Begin(EcsScene scene, SpriteBatch spriteBatch, GameTime gameTime, ref State state)
    {
        Entity mainCameraEntity = scene.EntityManager.GetRootComponent<MainCameraComponent>().Entity;
        ref var camera = ref scene.EntityManager.GetComponent<CameraComponent>(mainCameraEntity);
        ref var cameraWorldTransform = ref Transform3DUtility.ResolveWorldTransform(scene, mainCameraEntity);

        Vector3 cameraPosition = cameraWorldTransform.Transform.Translation;
        Vector3 cameraTarget = cameraPosition + Vector3.Normalize(cameraWorldTransform.Transform.Forward);
        Vector3 cameraUpVector = Vector3.Normalize(cameraWorldTransform.Transform.Up);

        camera.Effect.View = Matrix.CreateLookAt(cameraPosition, cameraTarget, cameraUpVector);
        camera.Effect.Projection = Matrix.CreatePerspectiveFieldOfView(
            camera.FieldOfView,
            scene.Game.GraphicsDevice.Viewport.AspectRatio,
            camera.NearPlaneDistance,
            camera.FarPlaneDistance);
    }

    public override void ProcessArchetypeChange(EcsScene scene, SpriteBatch spriteBatch, GameTime gameTime, Archetype archetype, ref State state)
    {
        state.Model3DSpan = archetype.GetComponentSpan<Model3DComponent>();
    }

    public override void DrawEntity(EcsScene scene, SpriteBatch spriteBatch, GameTime gameTime, Archetype archetype, int archetypeEntityIndex, ref State state)
    {
        Entity mainCameraEntity = scene.EntityManager.GetRootComponent<MainCameraComponent>().Entity;
        ref var camera = ref scene.EntityManager.GetComponent<CameraComponent>(mainCameraEntity);

        Entity entity = archetype[archetypeEntityIndex];
        ref var model3D = ref state.Model3DSpan[archetypeEntityIndex];
        ref var worldTransform3D = ref Transform3DUtility.ResolveWorldTransform(scene, entity);
        ref Matrix[][] boneSkinTransforms = ref PoseUtility.ResolveBoneSkinTransforms(scene, entity);

        camera.Effect.World = worldTransform3D.Transform;

        for (int meshInstanceIndex = 0; meshInstanceIndex < model3D.Model.MeshInstances.Length; meshInstanceIndex++)
        {
            MeshInstance meshInstance = model3D.Model.MeshInstances[meshInstanceIndex];
            Mesh mesh = model3D.Model.Meshes[meshInstance.MeshIndex];

            camera.Effect.SetBoneTransforms(meshInstance.SkeletonIndex.HasValue ? boneSkinTransforms[meshInstance.SkeletonIndex.Value] : null);

            for (int primitiveIndex = 0; primitiveIndex < mesh.Primitives.Length; primitiveIndex++)
            {
                Primitive primitive = mesh.Primitives[primitiveIndex];

                scene.Game.GraphicsDevice.SetVertexBuffer(primitive.VertexBuffer);
                scene.Game.GraphicsDevice.Indices = primitive.IndexBuffer;
                scene.Game.GraphicsDevice.RasterizerState = RasterizerState.CullClockwise;

                foreach (EffectPass pass in camera.Effect.CurrentTechnique.Passes)
                {
                    pass.Apply();

                    scene.Game.GraphicsDevice.DrawIndexedPrimitives(PrimitiveType.TriangleList, 0, 0, primitive.PrimitiveCount);
                }
            }
        }
    }
}
