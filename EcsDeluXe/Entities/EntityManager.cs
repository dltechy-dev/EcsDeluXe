using EcsDeluXe.Archetypes;
using EcsDeluXe.Components;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace EcsDeluXe.Entities;

public sealed class EntityManager
{
    public delegate void EntityAction(EntityManager entityManager, Entity entity);

    public Entity RootEntity { get; }

    private readonly Dictionary<ComponentSignature, int> _archetypeIndices;
    private readonly List<Archetype> _archetypes;

    public EntityManager()
    {
        _archetypeIndices = [];
        _archetypes = [];

        ComponentSignature rootEntitySignature = new();

        Archetype archetype = GetArchetype(rootEntitySignature);
        RootEntity = archetype.AddNewEntity();
    }

    private Archetype GetArchetype(in ComponentSignature archetypeSignature)
    {
        Archetype archetype;
        ref int archetypeIndex = ref CollectionsMarshal.GetValueRefOrAddDefault(_archetypeIndices, archetypeSignature, out bool archetypeExists);
        if (!archetypeExists)
        {
            archetypeIndex = _archetypes.Count;

            archetype = new(archetypeSignature);
            _archetypes.Add(archetype);
        }
        else
        {
            archetype = _archetypes[archetypeIndex];
        }

        return archetype;
    }

    public List<Archetype> GetArchetypes(params ReadOnlySpan<Type> componentTypes)
    {
        ComponentSignature requestedSignatureMask = new(componentTypes);

        return GetArchetypes(requestedSignatureMask);
    }

    public List<Archetype> GetArchetypes(in ComponentSignature requestedSignatureMask)
    {
        List<Archetype> archetypes = [];
        for (int archetypeIndex = 0; archetypeIndex < _archetypes.Count; archetypeIndex++)
        {
            Archetype archetype = _archetypes[archetypeIndex];
            if (archetype.Signature.Contains(requestedSignatureMask))
            {
                archetypes.Add(archetype);
            }
        }

        return archetypes;
    }

    public bool TryGetFirstArchetype(out Archetype archetype, params ReadOnlySpan<Type> componentTypes)
    {
        List<Archetype> archetypes = GetArchetypes(componentTypes);
        for (int archetypeIndex = 0; archetypeIndex < archetypes.Count; archetypeIndex++)
        {
            archetype = archetypes[archetypeIndex];
            if (archetype.EntityCount > 0)
            {
                return true;
            }
        }

        archetype = null;
        return false;
    }

    public bool TryGetFirstEntity(out Entity entity, params ReadOnlySpan<Type> componentTypes)
    {
        if (TryGetFirstArchetype(out Archetype archetype, componentTypes))
        {
            entity = archetype[0];
            return true;
        }

        entity = null;
        return false;
    }

    private void DeleteArchetype(in ComponentSignature archetypeSignature)
    {
        int archetypeIndex = _archetypeIndices[archetypeSignature];
        int lastArchetypeIndex = _archetypes.Count - 1;

        _archetypeIndices[_archetypes[lastArchetypeIndex].Signature] = archetypeIndex;
        _archetypeIndices.Remove(_archetypes[archetypeIndex].Signature);

        _archetypes[archetypeIndex] = _archetypes[lastArchetypeIndex];
        _archetypes.RemoveAt(lastArchetypeIndex);
    }

    public Entity Create(params ReadOnlySpan<Type> componentTypes)
    {
        return Create(null, componentTypes);
    }

    public Entity Create(EntityAction initializeEntityAction, params ReadOnlySpan<Type> componentTypes)
    {
        ComponentSignature signature = new(componentTypes);

        Archetype archetype = GetArchetype(signature);

        Entity entity = archetype.AddNewEntity();

        initializeEntityAction?.Invoke(this, entity);

        return entity;
    }

    public void AddRootComponents(params ReadOnlySpan<Type> componentTypes)
    {
        AddRootComponents(null, componentTypes);
    }

    public void AddRootComponents(EntityAction initializeEntityAction, params ReadOnlySpan<Type> componentTypes)
    {
        AddComponents(RootEntity, initializeEntityAction, componentTypes);
    }

    public void AddComponents(Entity entity, params ReadOnlySpan<Type> componentTypes)
    {
        AddComponents(entity, null, componentTypes);
    }

    public void AddComponents(Entity entity, EntityAction initializeEntityAction, params ReadOnlySpan<Type> componentTypes)
    {
        ComponentSignature addedComponentsSignature = new ComponentSignature(componentTypes);

        Archetype sourceArchetype = entity.Archetype;

        Archetype destinationArchetype = GetArchetype(sourceArchetype.Signature | addedComponentsSignature);
        sourceArchetype.MoveEntity(destinationArchetype, entity);

        if (sourceArchetype.EntityCount == 0)
        {
            DeleteArchetype(sourceArchetype.Signature);
        }

        initializeEntityAction?.Invoke(this, entity);
    }

    public bool HasRootComponent<T>()
        where T : struct, IEcsComponent
    {
        return HasComponent<T>(RootEntity);
    }

    public bool HasComponent<T>(Entity entity)
        where T : struct, IEcsComponent
    {
        if (entity.Archetype == null)
        {
            return false;
        }

        int componentBitOffset = ComponentBitOffset<T>.BitOffset;

        return entity.Archetype.Signature.Contains(componentBitOffset);
    }

    public ref T GetRootComponent<T>()
        where T : struct, IEcsComponent
    {
        return ref GetComponent<T>(RootEntity);
    }

    public ref T GetComponent<T>(Entity entity)
        where T : struct, IEcsComponent
    {
        return ref entity.Archetype.GetComponent<T>(entity.Index);
    }

    public void RemoveRootComponents(params ReadOnlySpan<Type> componentTypes)
    {
        RemoveRootComponents(null, componentTypes);
    }

    public void RemoveRootComponents(EntityAction cleanupEntityAction, params ReadOnlySpan<Type> componentTypes)
    {
        RemoveComponents(RootEntity, cleanupEntityAction, componentTypes);
    }

    public void RemoveComponents(Entity entity, params ReadOnlySpan<Type> componentTypes)
    {
        RemoveComponents(entity, null, componentTypes);
    }

    public void RemoveComponents(Entity entity, EntityAction cleanupEntityAction, params ReadOnlySpan<Type> componentTypes)
    {
        ComponentSignature removedComponentsSignature = new ComponentSignature(componentTypes);

        Archetype sourceArchetype = entity.Archetype;

        cleanupEntityAction?.Invoke(this, entity);

        if (entity.Archetype == null)
        {
            return;
        }
        else if (entity.Archetype != sourceArchetype)
        {
            sourceArchetype = entity.Archetype;
        }

        Archetype destinationArchetype = GetArchetype(sourceArchetype.Signature & ~removedComponentsSignature);
        sourceArchetype.MoveEntity(destinationArchetype, entity);

        if (sourceArchetype.EntityCount == 0)
        {
            DeleteArchetype(sourceArchetype.Signature);
        }
    }

    public void Unload(Entity entity, EntityAction cleanupEntityAction = null)
    {
        Archetype sourceArchetype = entity.Archetype;

        cleanupEntityAction?.Invoke(this, entity);

        if (entity.Archetype == null)
        {
            return;
        }
        else if (entity.Archetype != sourceArchetype)
        {
            sourceArchetype = entity.Archetype;
        }

        sourceArchetype.RemoveEntity(entity);

        if (sourceArchetype.EntityCount == 0)
        {
            DeleteArchetype(sourceArchetype.Signature);
        }
    }

    public void UnloadAll()
    {
        _archetypeIndices.Clear();
        _archetypes.Clear();
    }
}
