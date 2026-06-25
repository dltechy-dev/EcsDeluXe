using EcsDeluXe.Components;
using EcsDeluXe.Entities;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace EcsDeluXe.Archetypes;

public sealed class Archetype
{
    private readonly struct ComponentStorageEntry(int componentBitOffset, ComponentStorage componentStorage)
    {
        public readonly int ComponentBitOffset = componentBitOffset;
        public readonly ComponentStorage ComponentStorage = componentStorage;
    }

    public ComponentSignature Signature { get; }

    public int EntityCount => _entities.Count;
    public Entity this[int index] => _entities[index];

    public Span<Entity> EntitySpan => CollectionsMarshal.AsSpan(_entities);

    private readonly List<Entity> _entities;
    private readonly ComponentStorageEntry[] _componentStorages;

    private readonly bool _useLinearScan;

    internal Archetype(in ComponentSignature signature)
    {
        Signature = signature;

        _entities = [];
        List<ComponentStorageEntry> componentStorages = [];

        for (int componentBitOffset = 0; componentBitOffset < ComponentRegistry.ComponentBitOffsets.Count; componentBitOffset++)
        {
            if (!signature.Contains(componentBitOffset))
            {
                continue;
            }

            componentStorages.Add(new(componentBitOffset, ComponentStorageFactory.Create(componentBitOffset)));
        }

        _componentStorages = [.. componentStorages];

        _useLinearScan = _componentStorages.Length <= 8;
    }

    public Span<T> GetComponentSpan<T>()
        where T : struct, IEcsComponent
    {
        return GetComponentStorage<T>().Span;
    }

    public ComponentStorage<T> GetComponentStorage<T>()
        where T : struct, IEcsComponent
    {
        int targetComponentBitOffset = ComponentBitOffset<T>.BitOffset;

        return (ComponentStorage<T>)GetComponentStorage(targetComponentBitOffset);
    }

    public ComponentStorage GetComponentStorage(int targetComponentBitOffset)
    {
        if (_useLinearScan)
        {
            return GetComponentStorageLinear(targetComponentBitOffset);
        }
        else
        {
            return GetComponentStorageBinary(targetComponentBitOffset);
        }
    }

    private ComponentStorage GetComponentStorageLinear(int targetComponentBitOffset)
    {
        for (int componentIndex = 0; componentIndex < _componentStorages.Length; componentIndex++)
        {
            ref ComponentStorageEntry componentStorageEntry = ref _componentStorages[componentIndex];
            if (componentStorageEntry.ComponentBitOffset == targetComponentBitOffset)
            {
                return componentStorageEntry.ComponentStorage;
            }
        }

        return null;
    }

    private ComponentStorage GetComponentStorageBinary(int targetComponentBitOffset)
    {
        int leftIndex = 0;
        int rightIndex = _componentStorages.Length - 1;

        while (leftIndex <= rightIndex)
        {
            int midIndex = leftIndex + (rightIndex - leftIndex) / 2;

            ref ComponentStorageEntry componentStorageEntry = ref _componentStorages[midIndex];

            if (componentStorageEntry.ComponentBitOffset == targetComponentBitOffset)
            {
                return componentStorageEntry.ComponentStorage;
            }

            if (componentStorageEntry.ComponentBitOffset < targetComponentBitOffset)
            {
                leftIndex = midIndex + 1;
            }
            else
            {
                rightIndex = midIndex - 1;
            }
        }

        return null;
    }

    public bool HasComponent<T>()
        where T : struct, IEcsComponent
    {
        int bitOffset = ComponentBitOffset<T>.BitOffset;
        return Signature.Contains(bitOffset);
    }

    public ref T GetComponent<T>(int index)
        where T : struct, IEcsComponent
    {
        ComponentStorage<T> componentStorage = GetComponentStorage<T>();
        return ref componentStorage.GetComponent(index);
    }

#if DEBUG
    internal object[] GetEntityComponents(int entityIndex)
    {
        var entityComponents = new object[_componentStorages.Length];

        for (int componentStorageIndex = 0; componentStorageIndex < _componentStorages.Length; componentStorageIndex++)
        {
            ref ComponentStorageEntry componentStorageEntry = ref _componentStorages[componentStorageIndex];
            entityComponents[componentStorageIndex] = componentStorageEntry.ComponentStorage.GetObject(entityIndex);
        }

        return entityComponents;
    }
#endif

    internal Entity AddNewEntity()
    {
        Entity entity = new()
        {
            Archetype = this,
            Index = _entities.Count
        };

        _entities.Add(entity);

        for (int componentStorageIndex = 0; componentStorageIndex < _componentStorages.Length; componentStorageIndex++)
        {
            ref ComponentStorageEntry componentStorageEntry = ref _componentStorages[componentStorageIndex];
            componentStorageEntry.ComponentStorage.AddNew();
        }

        return entity;
    }

    internal void MoveEntity(Archetype destinationArchetype, Entity entity)
    {
        if (this == destinationArchetype)
        {
            return;
        }

        int entityIndex = entity.Index;
        int lastEntityIndex = _entities.Count - 1;

        _entities[lastEntityIndex].Index = entityIndex;
        _entities[entityIndex] = _entities[lastEntityIndex];
        _entities.RemoveAt(lastEntityIndex);

        entity.Archetype = destinationArchetype;
        entity.Index = destinationArchetype._entities.Count;

        destinationArchetype._entities.Add(entity);

        for (int componentStorageIndex = 0; componentStorageIndex < destinationArchetype._componentStorages.Length; componentStorageIndex++)
        {
            ref ComponentStorageEntry destinationComponentStorageEntry = ref destinationArchetype._componentStorages[componentStorageIndex];
            ComponentStorage componentStorage = GetComponentStorage(destinationComponentStorageEntry.ComponentBitOffset);

            if (componentStorage != null)
            {
                componentStorage.Copy(entityIndex, destinationComponentStorageEntry.ComponentStorage);
            }
            else
            {
                destinationComponentStorageEntry.ComponentStorage.AddNew();
            }
        }

        for (int componentStorageIndex = 0; componentStorageIndex < _componentStorages.Length; componentStorageIndex++)
        {
            ref ComponentStorageEntry componentStorageEntry = ref _componentStorages[componentStorageIndex];
            componentStorageEntry.ComponentStorage.Remove(entityIndex);
        }
    }

    internal void RemoveEntity(Entity entity)
    {
        int entityIndex = entity.Index;
        int lastEntityIndex = _entities.Count - 1;

        _entities[lastEntityIndex].Index = entityIndex;
        _entities[entityIndex] = _entities[lastEntityIndex];
        _entities.RemoveAt(lastEntityIndex);

        entity.Archetype = null;
        entity.Index = -1;

        for (int componentStorageIndex = 0; componentStorageIndex < _componentStorages.Length; componentStorageIndex++)
        {
            ref ComponentStorageEntry componentStorageEntry = ref _componentStorages[componentStorageIndex];
            componentStorageEntry.ComponentStorage.Remove(entityIndex);
        }
    }
}
