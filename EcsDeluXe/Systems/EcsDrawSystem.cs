using EcsDeluXe.Scenes;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace EcsDeluXe.Systems;

public abstract class EcsDrawSystem : IEcsSystem
{
    public virtual void Load(EcsScene scene)
    {
    }

    public virtual void Unload(EcsScene scene)
    {
    }

    internal abstract void Execute(EcsScene scene, SpriteBatch spriteBatch, GameTime gameTime);
}
