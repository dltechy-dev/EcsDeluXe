using EcsDeluXe.Graphics2D.Utilities;
using EcsDeluXe.Scenes;
using EcsDeluXe.Systems;
using Microsoft.Xna.Framework;

namespace EcsDeluXe.Graphics2D.Systems;

public sealed class EntityListPoolMonitoringSystem : EcsCustomUpdateSystem
{
    public override void Update(EcsScene scene, GameTime gameTime)
    {
        EntityListPool.MonitorPoolLifecycle(gameTime.TotalGameTime);
    }
}
