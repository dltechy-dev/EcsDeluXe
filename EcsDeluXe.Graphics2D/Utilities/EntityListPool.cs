using EcsDeluXe.Common;
using EcsDeluXe.Entities;
using System;
using System.Collections.Generic;

namespace EcsDeluXe.Graphics2D.Utilities;

internal sealed class EntityListPool
{
    private static readonly Stack<List<Entity>> _entityListPool = [];
    private static readonly Queue<TimeSpan> _entityReturnTimes = [];

    public static List<Entity> Rent()
    {
        List<Entity> entityList;
        if (_entityListPool.Count > 0)
        {
            entityList = _entityListPool.Pop();
            _entityReturnTimes.Dequeue();
        }
        else
        {
            entityList = [];
        }

        return entityList;
    }

    public static void Return(TimeSpan totalGameTime, List<Entity> entityList)
    {
        if (entityList == null)
        {
            return;
        }

        entityList.Clear();

        _entityListPool.Push(entityList);
        _entityReturnTimes.Enqueue(totalGameTime);
    }

    internal static void MonitorPoolLifecycle(TimeSpan totalGameTime)
    {
        while (_entityReturnTimes.Count > 0)
        {
            TimeSpan entityListLifetime = totalGameTime - _entityReturnTimes.Peek();
            if (entityListLifetime < EcsConstants.MaxEmptyTime)
            {
                break;
            }

            _entityListPool.Pop();
            _entityReturnTimes.Dequeue();
        }
    }
}
