using EcsDeluXe.Archetypes;
using EcsDeluXe.Common;
using EcsDeluXe.Components;
using EcsDeluXe.Events;
using EcsDeluXe.Scenes;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace EcsDeluXe.Entities;

public sealed class EntityManager
{
    private enum EntityActionType
    {
        Load,
        AddComponents,
        RemoveComponents,
        Unload,
        Custom,
    }

    public delegate void EntityAction(EcsScene scene, Entity entity);

    private readonly struct DeferredEntityActionEntry(Entity entity, in ComponentSignature signature, EntityActionType entityActionType, EntityAction entityAction)
    {
        public readonly Entity Entity = entity;
        public readonly ComponentSignature Signature = signature;
        public readonly EntityActionType EntityActionType = entityActionType;
        public readonly EntityAction EntityAction = entityAction;
    }

    public Entity RootEntity { get; }

    private readonly EcsScene _scene;

    private readonly Dictionary<ComponentSignature, int> _archetypeIndices;
    private readonly List<Archetype> _archetypes;

    private readonly Dictionary<ComponentSignature, List<Archetype>> _archetypeCache;
    private readonly Dictionary<(ComponentSignature, ComponentSignature), List<Archetype>> _archetypeWithExcludeCache;
    private readonly Dictionary<ComponentSignature, TimeSpan> _emptyArchetypeTimestamps;

    private readonly List<DeferredEntityActionEntry> _deferredEntityActions;

    private readonly List<ComponentSignature> _deletedArchetypeSignatures;

    public EntityManager(EcsScene scene)
    {
        _scene = scene;

        _archetypeIndices = [];
        _archetypes = [];

        _archetypeCache = [];
        _archetypeWithExcludeCache = [];
        _emptyArchetypeTimestamps = [];

        _deferredEntityActions = [];

        _deletedArchetypeSignatures = [];

        ComponentSignature rootEntitySignature = new();

        Archetype archetype = GetArchetype(rootEntitySignature);
        RootEntity = archetype.AddNewEntity(new Entity());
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

            _archetypeCache.Clear();
            _archetypeWithExcludeCache.Clear();
        }
        else
        {
            archetype = _archetypes[archetypeIndex];

            _emptyArchetypeTimestamps.Remove(archetypeSignature);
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
        ref List<Archetype> cachedArchetypes = ref CollectionsMarshal.GetValueRefOrAddDefault(_archetypeCache, requestedSignatureMask, out bool cachedExists);
        if (cachedExists)
        {
            return cachedArchetypes;
        }

        List<Archetype> archetypes = [];
        for (int archetypeIndex = 0; archetypeIndex < _archetypes.Count; archetypeIndex++)
        {
            Archetype archetype = _archetypes[archetypeIndex];
            if (archetype.Signature.Contains(requestedSignatureMask))
            {
                archetypes.Add(archetype);
            }
        }

        cachedArchetypes = archetypes;

        return archetypes;
    }

    public List<Archetype> GetArchetypes(in ComponentSignature requestedSignatureMask, in ComponentSignature excludedSignatureMask)
    {
        ref List<Archetype> cachedArchetypes = ref CollectionsMarshal.GetValueRefOrAddDefault(_archetypeWithExcludeCache, (requestedSignatureMask, excludedSignatureMask), out bool cachedExists);
        if (cachedExists)
        {
            return cachedArchetypes;
        }

        List<Archetype> archetypes = [];
        for (int archetypeIndex = 0; archetypeIndex < _archetypes.Count; archetypeIndex++)
        {
            Archetype archetype = _archetypes[archetypeIndex];
            if (archetype.Signature.Contains(requestedSignatureMask) && archetype.Signature.Excludes(excludedSignatureMask))
            {
                archetypes.Add(archetype);
            }
        }

        cachedArchetypes = archetypes;

        return archetypes;
    }

    public bool TryGetFirstArchetype(out Archetype archetype, params ReadOnlySpan<Type> componentTypes)
    {
        List<Archetype> archetypes = GetArchetypes(componentTypes);
        return TryGetFirstArchetype(out archetype, archetypes);
    }

    public bool TryGetFirstArchetype(out Archetype archetype, in ComponentSignature requestedSignatureMask)
    {
        List<Archetype> archetypes = GetArchetypes(requestedSignatureMask);
        return TryGetFirstArchetype(out archetype, archetypes);
    }

    public bool TryGetFirstArchetype(out Archetype archetype, in ComponentSignature requestedSignatureMask, in ComponentSignature excludedSignatureMask)
    {
        List<Archetype> archetypes = GetArchetypes(requestedSignatureMask, excludedSignatureMask);
        return TryGetFirstArchetype(out archetype, archetypes);
    }

    private bool TryGetFirstArchetype(out Archetype archetype, List<Archetype> archetypes)
    {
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
        TryGetFirstArchetype(out Archetype archetype, componentTypes);
        return TryGetFirstEntity(out entity, archetype);
    }

    public bool TryGetFirstEntity(out Entity entity, in ComponentSignature requestedSignatureMask)
    {
        TryGetFirstArchetype(out Archetype archetype, requestedSignatureMask);
        return TryGetFirstEntity(out entity, archetype);
    }

    public bool TryGetFirstEntity(out Entity entity, in ComponentSignature requestedSignatureMask, in ComponentSignature excludedSignatureMask)
    {
        TryGetFirstArchetype(out Archetype archetype, requestedSignatureMask, excludedSignatureMask);
        return TryGetFirstEntity(out entity, archetype);
    }

    private bool TryGetFirstEntity(out Entity entity, Archetype archetype)
    {
        if (archetype != null)
        {
            entity = archetype[0];
            return true;
        }

        entity = null;
        return false;
    }

    private void DeleteArchetype(in ComponentSignature archetypeSignature)
    {
        _emptyArchetypeTimestamps[archetypeSignature] = _scene.TotalGameTime;
    }

    public Entity Create(params ReadOnlySpan<Type> componentTypes)
    {
        return Create(null, componentTypes);
    }

    public Entity Create(EntityAction initializeEntityAction, params ReadOnlySpan<Type> componentTypes)
    {
        Entity entity = new();

        ComponentSignature signature = new(componentTypes);

        _deferredEntityActions.Add(new(entity, signature, EntityActionType.Load, initializeEntityAction));

        return entity;
    }

    public Entity CreateImmediate(params ReadOnlySpan<Type> componentTypes)
    {
        return CreateImmediate(null, componentTypes);
    }

    public Entity CreateImmediate(EntityAction initializeEntityAction, params ReadOnlySpan<Type> componentTypes)
    {
        ComponentSignature signature = new(componentTypes);

        return CreateImmediate(new Entity(), initializeEntityAction, signature);
    }

    private Entity CreateImmediate(Entity entity, EntityAction initializeEntityAction, in ComponentSignature signature)
    {
        Archetype archetype = GetArchetype(signature);

        archetype.AddNewEntity(entity);

        initializeEntityAction?.Invoke(_scene, entity);

        _scene.EventManager.TriggerEvent(null, new EntityCreateEvent(entity, signature));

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

    public void AddRootComponentsImmediate(params ReadOnlySpan<Type> componentTypes)
    {
        AddRootComponentsImmediate(null, componentTypes);
    }

    public void AddRootComponentsImmediate(EntityAction initializeEntityAction, params ReadOnlySpan<Type> componentTypes)
    {
        AddComponentsImmediate(RootEntity, initializeEntityAction, componentTypes);
    }

    public void AddComponents(Entity entity, params ReadOnlySpan<Type> componentTypes)
    {
        AddComponents(entity, null, componentTypes);
    }

    public void AddComponents(Entity entity, EntityAction initializeEntityAction, params ReadOnlySpan<Type> componentTypes)
    {
        ComponentSignature addedComponentsSignature = new ComponentSignature(componentTypes);

        _deferredEntityActions.Add(new(entity, addedComponentsSignature, EntityActionType.AddComponents, initializeEntityAction));
    }

    public void AddComponentsImmediate(Entity entity, params ReadOnlySpan<Type> componentTypes)
    {
        AddComponentsImmediate(entity, null, componentTypes);
    }

    public void AddComponentsImmediate(Entity entity, EntityAction initializeEntityAction, params ReadOnlySpan<Type> componentTypes)
    {
        ComponentSignature addedComponentsSignature = new ComponentSignature(componentTypes);

        AddComponentsImmediate(entity, initializeEntityAction, addedComponentsSignature);
    }

    private void AddComponentsImmediate(Entity entity, EntityAction initializeEntityAction, in ComponentSignature addedComponentsSignature)
    {
        Archetype sourceArchetype = entity.Archetype;

        Archetype destinationArchetype = GetArchetype(sourceArchetype.Signature | addedComponentsSignature);
        sourceArchetype.MoveEntity(destinationArchetype, entity);

        if (sourceArchetype.EntityCount == 0)
        {
            DeleteArchetype(sourceArchetype.Signature);
        }

        initializeEntityAction?.Invoke(_scene, entity);

        _scene.EventManager.TriggerEvent(entity, new ComponentsAddEvent(addedComponentsSignature));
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

    public void RemoveRootComponentsImmediate(params ReadOnlySpan<Type> componentTypes)
    {
        RemoveRootComponentsImmediate(null, componentTypes);
    }

    public void RemoveRootComponentsImmediate(EntityAction cleanupEntityAction, params ReadOnlySpan<Type> componentTypes)
    {
        RemoveComponentsImmediate(RootEntity, cleanupEntityAction, componentTypes);
    }

    public void RemoveComponents(Entity entity, params ReadOnlySpan<Type> componentTypes)
    {
        RemoveComponents(entity, null, componentTypes);
    }

    public void RemoveComponents(Entity entity, EntityAction cleanupEntityAction, params ReadOnlySpan<Type> componentTypes)
    {
        ComponentSignature removedComponentsSignature = new ComponentSignature(componentTypes);

        _deferredEntityActions.Add(new(entity, removedComponentsSignature, EntityActionType.RemoveComponents, cleanupEntityAction));
    }

    public void RemoveComponentsImmediate(Entity entity, params ReadOnlySpan<Type> componentTypes)
    {
        RemoveComponentsImmediate(entity, null, componentTypes);
    }

    public void RemoveComponentsImmediate(Entity entity, EntityAction cleanupEntityAction, params ReadOnlySpan<Type> componentTypes)
    {
        ComponentSignature removedComponentsSignature = new ComponentSignature(componentTypes);

        RemoveComponentsImmediate(entity, cleanupEntityAction, removedComponentsSignature);
    }

    private void RemoveComponentsImmediate(Entity entity, EntityAction cleanupEntityAction, in ComponentSignature removedComponentsSignature)
    {
        Archetype sourceArchetype = entity.Archetype;

        cleanupEntityAction?.Invoke(_scene, entity);

        _scene.EventManager.TriggerEvent(entity, new ComponentsRemoveEvent(removedComponentsSignature));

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
        _deferredEntityActions.Add(new(entity, ComponentSignature.Empty, EntityActionType.Unload, cleanupEntityAction));
    }

    public void UnloadImmediate(Entity entity, EntityAction cleanupEntityAction = null)
    {
        Archetype sourceArchetype = entity.Archetype;

        cleanupEntityAction?.Invoke(_scene, entity);

        _scene.EventManager.TriggerEvent(entity, new EntityUnloadEvent(sourceArchetype.Signature));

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

        _scene.EventManager.RemoveEventHandlers(entity);
    }

    public void UnloadAll()
    {
        _archetypeIndices.Clear();
        _archetypes.Clear();

        _archetypeCache.Clear();
        _archetypeWithExcludeCache.Clear();
        _emptyArchetypeTimestamps.Clear();

        _deferredEntityActions.Clear();

        _deletedArchetypeSignatures.Clear();
    }

    public void QueueDeferredAction(Entity entity, EntityAction deferredEntityAction)
    {
        _deferredEntityActions.Add(new(entity, ComponentSignature.Empty, EntityActionType.Custom, deferredEntityAction));
    }

    internal void ProcessDeferredEntityActions()
    {
        Span<DeferredEntityActionEntry> deferredEntityActions = CollectionsMarshal.AsSpan(_deferredEntityActions);

        for (int deferredActionIndex = 0; deferredActionIndex < deferredEntityActions.Length; deferredActionIndex++)
        {
            ref DeferredEntityActionEntry deferredEntityAction = ref deferredEntityActions[deferredActionIndex];

            switch (deferredEntityAction.EntityActionType)
            {
                case EntityActionType.Load:
                    CreateImmediate(deferredEntityAction.Entity, deferredEntityAction.EntityAction, deferredEntityAction.Signature);
                    break;
                case EntityActionType.AddComponents:
                    AddComponentsImmediate(deferredEntityAction.Entity, deferredEntityAction.EntityAction, deferredEntityAction.Signature);
                    break;
                case EntityActionType.RemoveComponents:
                    RemoveComponentsImmediate(deferredEntityAction.Entity, deferredEntityAction.EntityAction, deferredEntityAction.Signature);
                    break;
                case EntityActionType.Unload:
                    UnloadImmediate(deferredEntityAction.Entity, deferredEntityAction.EntityAction);
                    break;
                case EntityActionType.Custom:
                    deferredEntityAction.EntityAction?.Invoke(_scene, deferredEntityAction.Entity);
                    break;
            }
        }

        _deferredEntityActions.Clear();
    }

    internal void MonitorEmptyArchetypes()
    {
        _deletedArchetypeSignatures.Clear();

        foreach (KeyValuePair<ComponentSignature, TimeSpan> emptyArchetypeTimestamp in _emptyArchetypeTimestamps)
        {
            TimeSpan archetypeEmptyDuration = _scene.TotalGameTime - emptyArchetypeTimestamp.Value;
            if (archetypeEmptyDuration >= EcsConstants.MaxEmptyTime)
            {
                int archetypeIndex = _archetypeIndices[emptyArchetypeTimestamp.Key];

                _archetypeIndices[_archetypes[^1].Signature] = archetypeIndex;
                _archetypeIndices.Remove(_archetypes[archetypeIndex].Signature);

                _archetypes[archetypeIndex] = _archetypes[^1];
                _archetypes.RemoveAt(_archetypes.Count - 1);

                _deletedArchetypeSignatures.Add(emptyArchetypeTimestamp.Key);
            }
        }

        if (_deletedArchetypeSignatures.Count > 0)
        {
            _archetypeCache.Clear();
            _archetypeWithExcludeCache.Clear();
        }

        for (int signatureIndex = 0; signatureIndex < _deletedArchetypeSignatures.Count; signatureIndex++)
        {
            _emptyArchetypeTimestamps.Remove(_deletedArchetypeSignatures[signatureIndex]);
        }
    }
}
