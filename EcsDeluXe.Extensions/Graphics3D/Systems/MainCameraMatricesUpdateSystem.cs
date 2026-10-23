using EcsDeluXe.Extensions.Graphics3D.Components;
using EcsDeluXe.Extensions.Graphics3D.Utilities;
using EcsDeluXe.Scenes;
using EcsDeluXe.Systems;
using Microsoft.Xna.Framework;

namespace EcsDeluXe.Extensions.Graphics3D.Systems;

public sealed class MainCameraMatricesUpdateSystem : EcsUpdateSystem
{
    public override void Update(EcsScene scene, GameTime gameTime)
    {
        ref var mainCamera = ref scene.EntityManager.GetRootComponent<MainCameraComponent>();

        CameraUtility.UpdateMatrices(scene, mainCamera.Entity);
    }
}
