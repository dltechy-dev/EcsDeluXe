using EcsDeluXe.Scenes;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace EcsDeluXe.Systems;

public abstract class EcsCustomDrawSystem : EcsDrawSystem
{
    public abstract void Draw(EcsScene scene, SpriteBatch spriteBatch, GameTime gameTime);

    internal override void Execute(EcsScene scene, SpriteBatch spriteBatch, GameTime gameTime)
    {
        Draw(scene, spriteBatch, gameTime);
    }
}
