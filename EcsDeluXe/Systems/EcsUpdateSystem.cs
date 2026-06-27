using EcsDeluXe.Scenes;
using Microsoft.Xna.Framework;

namespace EcsDeluXe.Systems;

public abstract class EcsUpdateSystem : IEcsSystem
{
    internal abstract void Execute(EcsScene scene, GameTime gameTime);
}
