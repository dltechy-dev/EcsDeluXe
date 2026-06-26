using EcsDeluXe.Entities;
using Microsoft.Xna.Framework;

namespace EcsDeluXe.Systems;

public abstract class EcsUpdateSystem : IEcsSystem
{
    internal abstract void Execute(EcsGame game, EntityManager entityManager, SystemManager systemManager, GameTime gameTime);
}
