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

public class Render3DSystem : EcsEntityDrawSystem<Render3DSystem.State>
{
    protected Entity _cameraEntity;

    public ref struct State()
    {
        public RenderTargetBinding[] OriginalRenderTargets;

        public Span<Model3DComponent> Model3DSpan;
    }

    public Render3DSystem() : base(typeof(Model3DComponent), typeof(PoseComponent), typeof(LocalTransform3DComponent))
    {
    }

    private Entity GetCameraEntity(EcsScene scene)
    {
        return _cameraEntity ?? scene.EntityManager.GetRootComponent<MainCameraComponent>().Entity;
    }

    public override void Load(EcsScene scene)
    {
        Entity cameraEntity = GetCameraEntity(scene);
        ref CameraComponent camera = ref scene.EntityManager.GetComponent<CameraComponent>(cameraEntity);

        camera.Effect = new(scene.Game.GraphicsDevice);
        camera.Effect.EnableDefaultLighting();

        camera.Effect.Texture = new Texture2D(scene.Game.GraphicsDevice, 1, 1);
        camera.Effect.Texture.SetData([Color.White]);
    }

    public override void Unload(EcsScene scene)
    {
        Entity cameraEntity = GetCameraEntity(scene);
        ref var camera = ref scene.EntityManager.GetComponent<CameraComponent>(cameraEntity);

        camera.Effect.Texture.Dispose();
        camera.Effect.Dispose();
    }

    public override void Begin(EcsScene scene, SpriteBatch spriteBatch, GameTime gameTime, ref State state)
    {
        Entity cameraEntity = GetCameraEntity(scene);
        ref var camera = ref scene.EntityManager.GetComponent<CameraComponent>(cameraEntity);
        ref var cameraCache = ref scene.EntityManager.GetComponent<CameraCacheComponent>(cameraEntity);

        camera.Effect.View = cameraCache.ViewMatrix;
        camera.Effect.Projection = cameraCache.ProjectionMatrix;

        state.OriginalRenderTargets = scene.Game.GraphicsDevice.GetRenderTargets();
        scene.Game.GraphicsDevice.SetRenderTarget(camera.RenderTarget);
    }

    public override void ProcessArchetypeChange(EcsScene scene, SpriteBatch spriteBatch, GameTime gameTime, Archetype archetype, ref State state)
    {
        state.Model3DSpan = archetype.GetComponentSpan<Model3DComponent>();
    }

    public override void DrawEntity(EcsScene scene, SpriteBatch spriteBatch, GameTime gameTime, Archetype archetype, int archetypeEntityIndex, ref State state)
    {
        Entity cameraEntity = GetCameraEntity(scene);
        ref var camera = ref scene.EntityManager.GetComponent<CameraComponent>(cameraEntity);

        Entity entity = archetype[archetypeEntityIndex];
        ref var model3D = ref state.Model3DSpan[archetypeEntityIndex];
        ref var worldTransform3D = ref Transform3DUtility.ResolveWorldTransform(scene, entity);
        Matrix[][] boneSkinTransforms = PoseUtility.ResolveBoneSkinTransforms(scene, entity);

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
                scene.Game.GraphicsDevice.DepthStencilState = DepthStencilState.Default;
                scene.Game.GraphicsDevice.RasterizerState = RasterizerState.CullClockwise;

                foreach (EffectPass pass in camera.Effect.CurrentTechnique.Passes)
                {
                    pass.Apply();

                    scene.Game.GraphicsDevice.DrawIndexedPrimitives(PrimitiveType.TriangleList, 0, 0, primitive.PrimitiveCount);
                }
            }
        }
    }

    public override void End(EcsScene scene, SpriteBatch spriteBatch, GameTime gameTime, ref State state)
    {
        scene.Game.GraphicsDevice.SetRenderTargets(state.OriginalRenderTargets);
    }
}
