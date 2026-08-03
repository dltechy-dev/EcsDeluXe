using EcsDeluXe.Scenes;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace EcsDeluXe.Systems;

public sealed class ScreenClearSystem(Color screenColor) : EcsCustomDrawSystem
{
    private readonly Color _screenColor = screenColor;

    public override void Draw(EcsScene scene, SpriteBatch spriteBatch, GameTime gameTime)
    {
        scene.Game.GraphicsDevice.Clear(_screenColor);
    }
}
