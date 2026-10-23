using EcsDeluXe.Entities;
using EcsDeluXe.Extensions.Graphics3D.Utilities;
using EcsDeluXe.Scenes;
using EcsDeluXe.Systems;
using Microsoft.Xna.Framework;

namespace EcsDeluXe.Extensions.Graphics3D.Systems;

public class CameraMatricesUpdateSystem : EcsUpdateSystem
{
    protected Entity _cameraEntity;

    public override void Update(EcsScene scene, GameTime gameTime)
    {
        CameraUtility.UpdateMatrices(scene, _cameraEntity);
    }
}
