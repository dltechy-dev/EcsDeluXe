using EcsDeluXe.Entities;
using Microsoft.Xna.Framework;

namespace EcsDeluXe.Systems;

public abstract class EcsCustomUpdateSystem : EcsUpdateSystem
{
    public abstract void Update(EcsGame game, EntityManager entityManager, SystemManager systemManager, GameTime gameTime);

    internal override void Execute(EcsGame game, EntityManager entityManager, SystemManager systemManager, GameTime gameTime)
    {
        Update(game, entityManager, systemManager, gameTime);
    }
}
