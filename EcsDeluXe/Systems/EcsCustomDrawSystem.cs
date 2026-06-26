using EcsDeluXe.Entities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace EcsDeluXe.Systems;

public abstract class EcsCustomDrawSystem : EcsDrawSystem
{
    public abstract void Draw(EcsGame game, EntityManager entityManager, SystemManager systemManager, SpriteBatch spriteBatch, GameTime gameTime);

    internal override void Execute(EcsGame game, EntityManager entityManager, SystemManager systemManager, SpriteBatch spriteBatch, GameTime gameTime)
    {
        Draw(game, entityManager, systemManager, spriteBatch, gameTime);
    }
}
