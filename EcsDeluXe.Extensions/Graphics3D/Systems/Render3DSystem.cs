using EcsDeluXe.Archetypes;
using EcsDeluXe.Components;
using EcsDeluXe.Entities;
using EcsDeluXe.Extensions.Graphics3D.Components;
using EcsDeluXe.Extensions.Graphics3D.Models;
using EcsDeluXe.Extensions.Graphics3D.Utilities;
using EcsDeluXe.Scenes;
using EcsDeluXe.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;

namespace EcsDeluXe.Extensions.Graphics3D.Systems;

public class Render3DSystem : EcsDrawSystem
{
    private readonly ComponentSignature _basicRequestedSignatureMask = new(typeof(Model3DComponent), typeof(LocalTransform3DComponent));
    private readonly ComponentSignature _basicExcludedSignatureMask = new(typeof(PoseComponent));

    private readonly ComponentSignature _skinnedRequestedSignatureMask = new(typeof(Model3DComponent), typeof(PoseComponent), typeof(LocalTransform3DComponent));

    protected virtual Entity GetCameraEntity(EcsScene scene)
    {
        return scene.EntityManager.GetRootComponent<MainCameraComponent>().Entity;
    }

    protected virtual Color? GetClearColor(EcsScene scene)
    {
        return null;
    }

    public override void Draw(EcsScene scene, SpriteBatch spriteBatch, GameTime gameTime)
    {
        Entity cameraEntity = GetCameraEntity(scene);
        ref var camera = ref scene.EntityManager.GetComponent<CameraComponent>(cameraEntity);
        ref var cameraCache = ref scene.EntityManager.GetComponent<CameraCacheComponent>(cameraEntity);

        RenderTargetBinding[] originalRenderTargets = scene.Game.GraphicsDevice.GetRenderTargets();
        scene.Game.GraphicsDevice.SetRenderTarget(camera.RenderTarget);

        Color? clearColor = GetClearColor(scene);
        if (clearColor.HasValue)
        {
            scene.Game.GraphicsDevice.Clear(clearColor.Value);
        }

        scene.Game.GraphicsDevice.BlendFactor = camera.BlendFactor;
        scene.Game.GraphicsDevice.BlendState = camera.BlendState;
        scene.Game.GraphicsDevice.DepthStencilState = camera.DepthStencilState;
        scene.Game.GraphicsDevice.RasterizerState = camera.RasterizerState;

        if (camera.BasicEffect != null)
        {
            camera.BasicEffect.View = cameraCache.ViewMatrix;
            camera.BasicEffect.Projection = cameraCache.ProjectionMatrix;

            List<Archetype> archetypes = scene.EntityManager.GetArchetypes(_basicRequestedSignatureMask, _basicExcludedSignatureMask);

            IterateBasicArchetypes(scene, camera.BasicEffect, archetypes);
        }
        if (camera.SkinnedEffect != null)
        {
            camera.SkinnedEffect.View = cameraCache.ViewMatrix;
            camera.SkinnedEffect.Projection = cameraCache.ProjectionMatrix;

            List<Archetype> archetypes = scene.EntityManager.GetArchetypes(_skinnedRequestedSignatureMask);

            IterateSkinnedArchetypes(scene, camera.SkinnedEffect, archetypes);
        }

        scene.Game.GraphicsDevice.SetRenderTargets(originalRenderTargets);
    }

    protected virtual void IterateBasicArchetypes(EcsScene scene, BasicEffect effect, List<Archetype> archetypes)
    {
        for (int archetypeIndex = 0; archetypeIndex < archetypes.Count; archetypeIndex++)
        {
            Archetype archetype = archetypes[archetypeIndex];

            Span<Model3DComponent> model3DSpan = archetype.GetComponentSpan<Model3DComponent>();

            for (int entityIndex = 0; entityIndex < archetype.EntityCount; entityIndex++)
            {
                Entity entity = archetype[entityIndex];
                ref var model3D = ref model3DSpan[entityIndex];
                ref var worldTransform3D = ref Transform3DUtility.ResolveWorldTransform(scene, entity);

                effect.World = worldTransform3D.Transform;

                for (int meshInstanceIndex = 0; meshInstanceIndex < model3D.Model.MeshInstances.Length; meshInstanceIndex++)
                {
                    MeshInstance meshInstance = model3D.Model.MeshInstances[meshInstanceIndex];
                    Mesh mesh = model3D.Model.Meshes[meshInstance.MeshIndex];

                    DrawMesh(scene, effect, mesh);
                }
            }
        }
    }

    protected virtual void IterateSkinnedArchetypes(EcsScene scene, SkinnedEffect effect, List<Archetype> archetypes)
    {
        for (int archetypeIndex = 0; archetypeIndex < archetypes.Count; archetypeIndex++)
        {
            Archetype archetype = archetypes[archetypeIndex];

            Span<Model3DComponent> model3DSpan = archetype.GetComponentSpan<Model3DComponent>();

            for (int entityIndex = 0; entityIndex < archetype.EntityCount; entityIndex++)
            {
                Entity entity = archetype[entityIndex];
                ref var model3D = ref model3DSpan[entityIndex];
                ref var worldTransform3D = ref Transform3DUtility.ResolveWorldTransform(scene, entity);
                Matrix[][] boneSkinTransforms = PoseUtility.ResolveBoneSkinTransforms(scene, entity);

                effect.World = worldTransform3D.Transform;

                for (int meshInstanceIndex = 0; meshInstanceIndex < model3D.Model.MeshInstances.Length; meshInstanceIndex++)
                {
                    MeshInstance meshInstance = model3D.Model.MeshInstances[meshInstanceIndex];
                    Mesh mesh = model3D.Model.Meshes[meshInstance.MeshIndex];

                    effect.SetBoneTransforms(boneSkinTransforms[meshInstance.SkeletonIndex.Value]);

                    DrawMesh(scene, effect, mesh);
                }
            }
        }
    }

    private static void DrawMesh(EcsScene scene, Effect effect, Mesh mesh)
    {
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
