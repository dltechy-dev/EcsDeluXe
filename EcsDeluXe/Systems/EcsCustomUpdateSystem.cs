using EcsDeluXe.Scenes;
using Microsoft.Xna.Framework;

namespace EcsDeluXe.Systems;

public abstract class EcsCustomUpdateSystem : EcsUpdateSystem
{
    public abstract void Update(EcsScene scene, GameTime gameTime);

    internal override void Execute(EcsScene scene, GameTime gameTime)
    {
        Update(scene, gameTime);
    }
}
