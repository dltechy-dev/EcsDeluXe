using System;
using System.Collections.Generic;

namespace EcsDeluXe.Components;

internal static class ComponentStorageFactory
{
    private static readonly List<Func<ComponentStorage>> _createActions =
    [
    ];

    public static void Register(Func<ComponentStorage>[] createActions)
    {
        _createActions.AddRange(createActions);
    }

    public static ComponentStorage Create(int componentBitOffset)
    {
        return _createActions[componentBitOffset]();
    }
}
