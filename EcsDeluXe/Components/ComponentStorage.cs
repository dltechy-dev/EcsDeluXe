using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace EcsDeluXe.Components;

public abstract class ComponentStorage
{
    internal abstract void AddNew();

#if DEBUG
    internal abstract object GetObject(int index);
#endif

    internal abstract void Copy(int sourceIndex, ComponentStorage destination);

    internal abstract void Remove(int sourceIndex);
}

public sealed class ComponentStorage<T> : ComponentStorage
        where T : struct, IEcsComponent
{
    public Span<T> Span => CollectionsMarshal.AsSpan(_components);

    private readonly List<T> _components;

    public ComponentStorage()
    {
        _components = [];
    }

    internal override void AddNew()
    {
        Add(new T());
    }

    internal void Add(T component)
    {
        _components.Add(component);
    }

    public ref T GetComponent(int index)
    {
        return ref Span[index];
    }

#if DEBUG
    internal override object GetObject(int index)
    {
        return _components[index];
    }
#endif

    internal override void Copy(int sourceIndex, ComponentStorage destination)
    {
        var typedDestination = (ComponentStorage<T>)destination;

        typedDestination._components.Add(_components[sourceIndex]);
    }

    internal override void Remove(int sourceIndex)
    {
        int sourceLastIndex = _components.Count - 1;
        _components[sourceIndex] = _components[sourceLastIndex];
        _components.RemoveAt(sourceLastIndex);
    }
}
