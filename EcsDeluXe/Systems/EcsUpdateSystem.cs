using EcsDeluXe.Scenes;
using Microsoft.Xna.Framework;

namespace EcsDeluXe.Systems;

public abstract class EcsUpdateSystem : IEcsSystem
{
    public virtual void Load(EcsScene scene)
    {
    }

    public virtual void Unload(EcsScene scene)
    {
    }

    public abstract void Update(EcsScene scene, GameTime gameTime);
}
