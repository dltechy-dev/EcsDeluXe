using EcsDeluXe.Entities;
using EcsDeluXe.Extensions.Graphics3D.Components;
using EcsDeluXe.Extensions.Graphics3D.EventHandlers;
using EcsDeluXe.Scenes;
using Microsoft.Xna.Framework;

namespace EcsDeluXe.Extensions.Graphics3D.Utilities;

public static class CameraUtility
{
    public static void Initialize(EcsScene scene)
    {
        scene.EntityManager.AddRootComponentsImmediate(typeof(MainCameraComponent));

        CameraEventHandler.Initialize(scene);
    }

    public static void UpdateMatrices(EcsScene scene, Entity cameraEntity)
    {
        ref var camera = ref scene.EntityManager.GetComponent<CameraComponent>(cameraEntity);
        ref var cameraCache = ref scene.EntityManager.GetComponent<CameraCacheComponent>(cameraEntity);
        ref var cameraWorldTransform = ref Transform3DUtility.ResolveWorldTransform(scene, cameraEntity);

        Vector3 cameraPosition = cameraWorldTransform.Transform.Translation;
        Vector3 cameraTarget = cameraPosition + Vector3.Normalize(cameraWorldTransform.Transform.Forward);
        Vector3 cameraUpVector = Vector3.Normalize(cameraWorldTransform.Transform.Up);

        float aspectRatio;
        if (camera.RenderTarget == null)
        {
            aspectRatio = scene.Game.GraphicsDevice.Viewport.AspectRatio;
        }
        else
        {
            aspectRatio = (float)camera.RenderTarget.Width / camera.RenderTarget.Height;
        }

        cameraCache.ViewMatrix = Matrix.CreateLookAt(cameraPosition, cameraTarget, cameraUpVector);
        cameraCache.ProjectionMatrix = Matrix.CreatePerspectiveFieldOfView(
            camera.FieldOfView,
            aspectRatio,
            camera.NearPlaneDistance,
            camera.FarPlaneDistance);
    }

    public static Ray ResolveScreenPositionRay(EcsScene scene, Entity cameraEntity, Vector2 screenPosition)
    {
        return ResolveScreenPositionRay(scene, cameraEntity, screenPosition, Matrix.Identity);
    }

    public static Ray ResolveScreenPositionRay(EcsScene scene, Entity cameraEntity, Vector2 screenPosition, Matrix worldMatrix)
    {
        ref var cameraCache = ref scene.EntityManager.GetComponent<CameraCacheComponent>(cameraEntity);
        ref Matrix viewMatrix = ref cameraCache.ViewMatrix;
        ref Matrix projectionMatrix = ref cameraCache.ProjectionMatrix;

        Vector3 near = scene.Game.GraphicsDevice.Viewport.Unproject(
            new(screenPosition, 0f),
            projectionMatrix,
            viewMatrix,
            worldMatrix);

        Vector3 far = scene.Game.GraphicsDevice.Viewport.Unproject(
            new(screenPosition, 1f),
            projectionMatrix,
            viewMatrix,
            worldMatrix);

        return new(near, Vector3.Normalize(far - near));
    }

    public static Vector3 Project(EcsScene scene, Entity cameraEntity, Matrix worldMatrix, Vector3 coordinates3D)
    {
        ref var cameraCache = ref scene.EntityManager.GetComponent<CameraCacheComponent>(cameraEntity);
        ref Matrix viewMatrix = ref cameraCache.ViewMatrix;
        ref Matrix projectionMatrix = ref cameraCache.ProjectionMatrix;

        return scene.Game.GraphicsDevice.Viewport.Project(
            coordinates3D,
            projectionMatrix,
            viewMatrix,
            worldMatrix);
    }
}
