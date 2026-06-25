using System;
using System.Collections.Generic;

namespace EcsDeluXe.Components;

public static class ComponentRegistry
{
    internal static readonly Dictionary<Type, int> ComponentBitOffsets = [];

    public static void Register(Type[] componentTypes)
    {
        for (int typeIndex = 0; typeIndex < componentTypes.Length; typeIndex++)
        {
            ComponentBitOffsets.Add(componentTypes[typeIndex], ComponentBitOffsets.Count);
        }
    }

    public static void Register(Func<ComponentStorage>[] ceateActions)
    {
        ComponentStorageFactory.Register(ceateActions);
    }
}
