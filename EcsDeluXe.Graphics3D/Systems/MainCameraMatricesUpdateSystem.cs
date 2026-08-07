using EcsDeluXe.Graphics3D.Components;
using EcsDeluXe.Graphics3D.Utilities;
using EcsDeluXe.Scenes;
using EcsDeluXe.Systems;
using Microsoft.Xna.Framework;

namespace EcsDeluXe.Graphics3D.Systems;

public sealed class MainCameraMatricesUpdateSystem : EcsCustomUpdateSystem
{
    public override void Update(EcsScene scene, GameTime gameTime)
    {
        ref var mainCamera = ref scene.EntityManager.GetRootComponent<MainCameraComponent>();

        CameraUtility.UpdateMatrices(scene, mainCamera.Entity);
    }
}
