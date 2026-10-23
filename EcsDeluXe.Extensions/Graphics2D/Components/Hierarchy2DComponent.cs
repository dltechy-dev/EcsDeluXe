using EcsDeluXe.Components;
using EcsDeluXe.Entities;
using EcsDeluXe.Utilities;
using System.Collections.Generic;

namespace EcsDeluXe.Extensions.Graphics2D.Components;

public struct Hierarchy2DComponent() : IEcsComponent
{
    public Entity Parent;
    public List<Entity> ChildEntities = EntityListPool.Rent();
}
