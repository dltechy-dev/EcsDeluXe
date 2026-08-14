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

public class RenderSkinned3DSystem : EcsEntityDrawSystem<RenderSkinned3DSystem.State>
{
    protected Entity _cameraEntity;

    public ref struct State()
    {
        public RenderTargetBinding[] OriginalRenderTargets;

        public ref CameraComponent Camera;

        public Span<Model3DComponent> Model3DSpan;
    }

    public RenderSkinned3DSystem() : base(typeof(Model3DComponent), typeof(PoseComponent), typeof(LocalTransform3DComponent))
    {
    }

    private Entity GetCameraEntity(EcsScene scene)
    {
        return _cameraEntity ?? scene.EntityManager.GetRootComponent<MainCameraComponent>().Entity;
    }

    public override void Begin(EcsScene scene, SpriteBatch spriteBatch, GameTime gameTime, ref State state)
    {
        Entity cameraEntity = GetCameraEntity(scene);
        ref var camera = ref scene.EntityManager.GetComponent<CameraComponent>(cameraEntity);
        ref var cameraCache = ref scene.EntityManager.GetComponent<CameraCacheComponent>(cameraEntity);

        var effect = (SkinnedEffect)camera.Effect;

        effect.View = cameraCache.ViewMatrix;
        effect.Projection = cameraCache.ProjectionMatrix;

        state.OriginalRenderTargets = scene.Game.GraphicsDevice.GetRenderTargets();
        scene.Game.GraphicsDevice.SetRenderTarget(camera.RenderTarget);

        scene.Game.GraphicsDevice.BlendFactor = camera.BlendFactor;
        scene.Game.GraphicsDevice.BlendState = camera.BlendState;
        scene.Game.GraphicsDevice.DepthStencilState = camera.DepthStencilState;
        scene.Game.GraphicsDevice.RasterizerState = camera.RasterizerState;

        state.Camera = ref camera;
    }

    public override void ProcessArchetypeChange(EcsScene scene, SpriteBatch spriteBatch, GameTime gameTime, Archetype archetype, ref State state)
    {
        state.Model3DSpan = archetype.GetComponentSpan<Model3DComponent>();
    }

    public override void DrawEntity(EcsScene scene, SpriteBatch spriteBatch, GameTime gameTime, Archetype archetype, int archetypeEntityIndex, ref State state)
    {
        Entity entity = archetype[archetypeEntityIndex];
        ref var model3D = ref state.Model3DSpan[archetypeEntityIndex];
        ref var worldTransform3D = ref Transform3DUtility.ResolveWorldTransform(scene, entity);
        Matrix[][] boneSkinTransforms = PoseUtility.ResolveBoneSkinTransforms(scene, entity);

        var effect = (SkinnedEffect)state.Camera.Effect;
        effect.World = worldTransform3D.Transform;

        for (int meshInstanceIndex = 0; meshInstanceIndex < model3D.Model.MeshInstances.Length; meshInstanceIndex++)
        {
            MeshInstance meshInstance = model3D.Model.MeshInstances[meshInstanceIndex];
            Mesh mesh = model3D.Model.Meshes[meshInstance.MeshIndex];

            effect.SetBoneTransforms(meshInstance.SkeletonIndex.HasValue ? boneSkinTransforms[meshInstance.SkeletonIndex.Value] : null);

            for (int primitiveIndex = 0; primitiveIndex < mesh.Primitives.Length; primitiveIndex++)
            {
                Primitive primitive = mesh.Primitives[primitiveIndex];

                scene.Game.GraphicsDevice.SetVertexBuffer(primitive.VertexBuffer);
                scene.Game.GraphicsDevice.Indices = primitive.IndexBuffer;

                foreach (EffectPass pass in effect.CurrentTechnique.Passes)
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
