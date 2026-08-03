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

    internal abstract void Execute(EcsScene scene, GameTime gameTime);
}
