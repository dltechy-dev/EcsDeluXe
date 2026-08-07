using EcsDeluXe.Entities;
using EcsDeluXe.Graphics3D.Utilities;
using EcsDeluXe.Scenes;
using EcsDeluXe.Systems;
using Microsoft.Xna.Framework;

namespace EcsDeluXe.Graphics3D.Systems;

public class CameraMatricesUpdateSystem : EcsCustomUpdateSystem
{
    protected Entity _cameraEntity;

    public override void Update(EcsScene scene, GameTime gameTime)
    {
        CameraUtility.UpdateMatrices(scene, _cameraEntity);
    }
}
