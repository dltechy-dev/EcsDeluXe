using EcsDeluXe.Scenes;
using EcsDeluXe.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace EcsDeluXe.Graphics2D.Systems;

public sealed class SpriteBatchBeginSystem : EcsCustomDrawSystem
{
    public override void Draw(EcsScene scene, SpriteBatch spriteBatch, GameTime gameTime)
    {
        spriteBatch.Begin();
    }
}
