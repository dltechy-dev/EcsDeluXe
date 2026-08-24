using EcsDeluXe.Entities;
using EcsDeluXe.EventHandlers;
using EcsDeluXe.Scenes;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace EcsDeluXe.Events;

public sealed class EventManager(EcsScene scene)
{
    private enum DeferredAction
    {
        Add,
        Remove,
    }

    private readonly Dictionary<Entity, Dictionary<Type, List<Delegate>>> _eventHandlers = [];

    private readonly List<(DeferredAction, Entity, Type, Delegate)> _deferredEventHandlerBuffer = [];
    private readonly List<Entity> _deferredEntityUnloadBuffer = [];

    private int _dispatchDepth = 0;
    private bool _isActive = true;

    public void Unload()
    {
        _eventHandlers.Clear();
    }

    public void PauseEventHandlers()
    {
        _isActive = false;
    }

    public void ResumeEventHandlers()
    {
        _isActive = true;
    }

    public void AddEventHandler<T>(Entity targetEntity, EcsEventHandler<T> eventHandler)
        where T : struct, IEcsEvent
    {
        targetEntity ??= scene.EntityManager.RootEntity;

        Type eventType = typeof(T);

        if (_dispatchDepth > 0)
        {
            _deferredEventHandlerBuffer.Add((DeferredAction.Add, targetEntity, eventType, eventHandler));
            return;
        }

        AddEventHandler(targetEntity, eventType, eventHandler);
    }

    private void AddEventHandler(Entity targetEntity, Type eventType, Delegate eventHandler)
    {
        ref Dictionary<Type, List<Delegate>> entityEventHandlers = ref CollectionsMarshal.GetValueRefOrAddDefault(_eventHandlers, targetEntity, out bool entityEventHandlerExists);
        if (!entityEventHandlerExists)
        {
            entityEventHandlers = [];
        }

        ref List<Delegate> eventHandlers = ref CollectionsMarshal.GetValueRefOrAddDefault(entityEventHandlers, eventType, out bool eventHandlerExists);
        if (!eventHandlerExists)
        {
            eventHandlers = [];
        }

        eventHandlers.Add(eventHandler);
    }

    public void RemoveEventHandler<T>(Entity targetEntity, EcsEventHandler<T> eventHandler)
        where T : struct, IEcsEvent
    {
        targetEntity ??= scene.EntityManager.RootEntity;

        Type eventType = typeof(T);

        if (_dispatchDepth > 0)
        {
            _deferredEventHandlerBuffer.Add((DeferredAction.Remove, targetEntity, eventType, eventHandler));
            return;
        }

        RemoveEventHandler(targetEntity, eventType, eventHandler);
    }

    private void RemoveEventHandler(Entity targetEntity, Type eventType, Delegate eventHandler)
    {
        ref Dictionary<Type, List<Delegate>> entityEventHandlers = ref CollectionsMarshal.GetValueRefOrNullRef(_eventHandlers, targetEntity);
        if (Unsafe.IsNullRef(ref entityEventHandlers))
        {
            return;
        }

        ref List<Delegate> eventHandlers = ref CollectionsMarshal.GetValueRefOrNullRef(entityEventHandlers, eventType);
        if (Unsafe.IsNullRef(ref eventHandlers))
        {
            return;
        }

        int eventHandlerIndex = -1;
        for (int tempEventHandlerIndex = 0; tempEventHandlerIndex < eventHandlers.Count; tempEventHandlerIndex++)
        {
            if (eventHandlers[tempEventHandlerIndex] == eventHandler)
            {
                eventHandlerIndex = tempEventHandlerIndex;
                break;
            }
        }

        if (eventHandlerIndex == -1)
        {
            return;
        }

        eventHandlers[eventHandlerIndex] = eventHandlers[^1];
        eventHandlers.RemoveAt(eventHandlers.Count - 1);

        if (eventHandlers.Count == 0)
        {
            if (entityEventHandlers.Count > 1)
            {
                entityEventHandlers.Remove(eventType);
            }
            else
            {
                _eventHandlers.Remove(targetEntity);
            }
        }

        return;
    }

    internal void RemoveEventHandlers(Entity targetEntity)
    {
        targetEntity ??= scene.EntityManager.RootEntity;

        if (_dispatchDepth > 0)
        {
            _deferredEntityUnloadBuffer.Add(targetEntity);
            return;
        }

        _eventHandlers.Remove(targetEntity);
    }

    public void TriggerEvent<T>(Entity targetEntity, T eventData = default)
        where T : struct, IEcsEvent
    {
        targetEntity ??= scene.EntityManager.RootEntity;

        if (!_isActive)
        {
            return;
        }

        ref Dictionary<Type, List<Delegate>> entityEventHandlers = ref CollectionsMarshal.GetValueRefOrNullRef(_eventHandlers, targetEntity);
        if (Unsafe.IsNullRef(ref entityEventHandlers))
        {
            return;
        }

        ref List<Delegate> eventHandlers = ref CollectionsMarshal.GetValueRefOrNullRef(entityEventHandlers, typeof(T));
        if (Unsafe.IsNullRef(ref eventHandlers))
        {
            return;
        }

        _dispatchDepth++;

        try
        {
            for (int eventHandlerIndex = 0; eventHandlerIndex < eventHandlers.Count; eventHandlerIndex++)
            {
                var eventHandler = (EcsEventHandler<T>)eventHandlers[eventHandlerIndex];
                eventHandler.Invoke(scene, targetEntity, eventData);
            }
        }
        finally
        {
            _dispatchDepth--;

            if (_dispatchDepth == 0)
            {
                ProcessDeferredBuffers();
            }
        }
    }

    private void ProcessDeferredBuffers()
    {
        Span<(DeferredAction, Entity, Type, Delegate)> deferredEventHandlerBufferSpan = CollectionsMarshal.AsSpan(_deferredEventHandlerBuffer);
        for (int eventHandlerIndex = 0; eventHandlerIndex < deferredEventHandlerBufferSpan.Length; eventHandlerIndex++)
        {
            ref (DeferredAction DeferredAction, Entity TargetEntity, Type EventType, Delegate EventHandler) pendingEventHandler = ref deferredEventHandlerBufferSpan[eventHandlerIndex];

            switch (pendingEventHandler.DeferredAction)
            {
                case DeferredAction.Add:
                    AddEventHandler(pendingEventHandler.TargetEntity, pendingEventHandler.EventType, pendingEventHandler.EventHandler);
                    break;
                case DeferredAction.Remove:
                    RemoveEventHandler(pendingEventHandler.TargetEntity, pendingEventHandler.EventType, pendingEventHandler.EventHandler);
                    break;
            }
        }
        _deferredEventHandlerBuffer.Clear();

        Span<Entity> deferredEntityUnloadBufferSpan = CollectionsMarshal.AsSpan(_deferredEntityUnloadBuffer);
        for (int entityIndex = 0; entityIndex < deferredEntityUnloadBufferSpan.Length; entityIndex++)
        {
            _eventHandlers.Remove(deferredEntityUnloadBufferSpan[entityIndex]);
        }
        _deferredEntityUnloadBuffer.Clear();
    }
}
