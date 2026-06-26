using EcsDeluXe.Entities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace EcsDeluXe.Systems;

public abstract class EcsDrawSystem : IEcsSystem
{
    internal abstract void Execute(EcsGame game, EntityManager entityManager, SystemManager systemManager, SpriteBatch spriteBatch, GameTime gameTime);
}
