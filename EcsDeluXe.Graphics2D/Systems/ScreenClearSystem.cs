using EcsDeluXe.Entities;
using EcsDeluXe.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace EcsDeluXe.Graphics2D.Systems;

public sealed class ScreenClearSystem(Color screenColor) : EcsCustomDrawSystem
{
    private readonly Color _screenColor = screenColor;

    public override void Draw(EcsGame game, EntityManager entityManager, SystemManager systemManager, SpriteBatch spriteBatch, GameTime gameTime)
    {
        game.GraphicsDevice.Clear(_screenColor);
    }
}
