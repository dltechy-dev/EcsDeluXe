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

    private readonly Dictionary<Type, List<Delegate>> _eventHandlers = [];

    private readonly List<(DeferredAction, Type, Delegate)> _deferredEventHandlerBuffer = [];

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

    public void AddEventHandler<T>(EcsEventHandler<T> eventHandler)
        where T : struct, IEcsEvent
    {
        Type eventType = typeof(T);

        if (_dispatchDepth > 0)
        {
            _deferredEventHandlerBuffer.Add((DeferredAction.Add, eventType, eventHandler));
            return;
        }

        AddEventHandler(eventType, eventHandler);
    }

    private void AddEventHandler(Type eventType, Delegate eventHandler)
    {
        ref List<Delegate> eventHandlers = ref CollectionsMarshal.GetValueRefOrAddDefault(_eventHandlers, eventType, out bool eventHandlerExists);
        if (!eventHandlerExists)
        {
            eventHandlers = [];
        }

        eventHandlers.Add(eventHandler);
    }

    public void RemoveEventHandler<T>(EcsEventHandler<T> eventHandler)
        where T : struct, IEcsEvent
    {
        Type eventType = typeof(T);

        if (_dispatchDepth > 0)
        {
            _deferredEventHandlerBuffer.Add((DeferredAction.Remove, eventType, eventHandler));
            return;
        }

        RemoveEventHandler(eventType, eventHandler);
    }

    private void RemoveEventHandler(Type eventType, Delegate eventHandler)
    {
        ref List<Delegate> eventHandlers = ref CollectionsMarshal.GetValueRefOrNullRef(_eventHandlers, eventType);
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
            _eventHandlers.Remove(eventType);
        }

        return;
    }

    public void TriggerEvent<T>(Entity senderEntity, T eventData = default)
        where T : struct, IEcsEvent
    {
        if (!_isActive)
        {
            return;
        }

        ref List<Delegate> eventHandlers = ref CollectionsMarshal.GetValueRefOrNullRef(_eventHandlers, typeof(T));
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
                eventHandler.Invoke(scene, senderEntity, eventData);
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
        Span<(DeferredAction, Type, Delegate)> deferredEventHandlerBufferSpan = CollectionsMarshal.AsSpan(_deferredEventHandlerBuffer);
        for (int eventHandlerIndex = 0; eventHandlerIndex < deferredEventHandlerBufferSpan.Length; eventHandlerIndex++)
        {
            ref (DeferredAction DeferredAction, Type EventType, Delegate EventHandler) pendingEventHandler = ref deferredEventHandlerBufferSpan[eventHandlerIndex];

            switch (pendingEventHandler.DeferredAction)
            {
                case DeferredAction.Add:
                    AddEventHandler(pendingEventHandler.EventType, pendingEventHandler.EventHandler);
                    break;
                case DeferredAction.Remove:
                    RemoveEventHandler(pendingEventHandler.EventType, pendingEventHandler.EventHandler);
                    break;
            }
        }
        _deferredEventHandlerBuffer.Clear();
    }
}
