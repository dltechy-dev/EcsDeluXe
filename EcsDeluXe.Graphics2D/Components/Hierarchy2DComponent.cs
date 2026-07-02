using EcsDeluXe.Components;
using EcsDeluXe.Entities;
using EcsDeluXe.Graphics2D.Utilities;
using System.Collections.Generic;

namespace EcsDeluXe.Graphics2D.Components;

public struct Hierarchy2DComponent() : IEcsComponent
{
    public Entity Parent;
    public List<Entity> ChildEntities = EntityListPool.Rent();
}
