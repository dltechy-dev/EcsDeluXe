using EcsDeluXe.Components;
using EcsDeluXe.Entities;
using System.Collections.Generic;

namespace EcsDeluXe.Graphics2D.Components;

public struct Render2DLayersComponent() : IEcsComponent
{
    public SortedList<int, List<Entity>> EntityLayers = [];

    public Dictionary<Entity, (int, int)> EntityLayerMap = [];
}
