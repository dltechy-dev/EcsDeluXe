using EcsDeluXe.Scenes;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace EcsDeluXe.Systems;

public sealed class SystemManager(EcsScene scene)
{
    private enum SystemActionType
    {
        Add,
        Remove,
        Pause,
        PauseAll,
        Resume,
        ResumeAll,
    }

    private readonly struct SystemEntry(int order, Type systemType, IEcsSystem system)
    {
        public readonly int Order = order;
        public readonly Type SystemType = systemType;
        public readonly IEcsSystem System = system;
    }

    private readonly struct DeferredSystemActionEntry(List<SystemEntry> sourceSystems, List<SystemEntry> destinationSystems, Type sourceSystemType, SystemEntry? sourceSystem, SystemActionType systemActionType)
    {
        public readonly List<SystemEntry> SourceSystems = sourceSystems;
        public readonly List<SystemEntry> DestinationSystems = destinationSystems;
        public readonly Type SourceSystemType = sourceSystemType;
        public readonly SystemEntry? SourceSystem = sourceSystem;
        public readonly SystemActionType SystemActionType = systemActionType;
    }

    private readonly Dictionary<Type, List<SystemEntry>> _systemLists = [];

    private readonly List<SystemEntry> _updateSystems = [];
    private readonly List<SystemEntry> _drawSystems = [];

    private readonly List<SystemEntry> _pausedUpdateSystems = [];
    private readonly List<SystemEntry> _pausedDrawSystems = [];

    private readonly List<DeferredSystemActionEntry> _deferredSystemActions = [];

    public void Unload()
    {
        _systemLists.Clear();

        UnloadSystems(_updateSystems);
        UnloadSystems(_drawSystems);

        UnloadSystems(_pausedUpdateSystems);
        UnloadSystems(_pausedDrawSystems);

        _deferredSystemActions.Clear();
    }

    private void UnloadSystems(List<SystemEntry> systems)
    {
        ReadOnlySpan<SystemEntry> systemSpan = CollectionsMarshal.AsSpan(systems);
        for (int systemIndex = 0; systemIndex < systemSpan.Length; systemIndex++)
        {
            systems[systemIndex].System.Unload(scene);
        }

        systems.Clear();
    }

    public void AddUpdateSystem<T>(int updateOrder = 0)
        where T : EcsUpdateSystem, new()
    {
        AddUpdateSystem(new T(), updateOrder);
    }

    public void AddUpdateSystem<T>(T system, int updateOrder = 0)
        where T : EcsUpdateSystem
    {
        AddSystem(_updateSystems, new(updateOrder, typeof(T), system));
    }

    public void AddDrawSystem<T>(int drawOrder = 0)
        where T : EcsDrawSystem, new()
    {
        AddDrawSystem(new T(), drawOrder);
    }

    public void AddDrawSystem<T>(T system, int drawOrder = 0)
        where T : EcsDrawSystem
    {
        AddSystem(_drawSystems, new(drawOrder, typeof(T), system));
    }

    private void AddSystem(List<SystemEntry> systems, in SystemEntry system)
    {
        _deferredSystemActions.Add(new(systems, null, null, system, SystemActionType.Add));
    }

    private void AddSystem(in DeferredSystemActionEntry deferredSystemActionEntry)
    {
        SystemEntry system = deferredSystemActionEntry.SourceSystem.Value;

        ref List<SystemEntry> systems = ref CollectionsMarshal.GetValueRefOrAddDefault(_systemLists, system.SystemType, out bool systemTypeExists);
        if (systemTypeExists)
        {
            throw new ArgumentException($"System \"{system.SystemType.Name}\" already exists.");
        }

        systems = deferredSystemActionEntry.SourceSystems;
        systems.Add(system);

        for (int systemIndex = systems.Count - 2; systemIndex >= 0; systemIndex--)
        {
            if (systems[systemIndex].Order <= system.Order)
            {
                break;
            }

            (systems[systemIndex], systems[systemIndex + 1]) = (systems[systemIndex + 1], systems[systemIndex]);
        }
    }

    public void RemoveUpdateSystem<T>()
        where T : EcsUpdateSystem
    {
        RemoveSystem(typeof(T));
    }

    public void RemoveDrawSystem<T>()
        where T : EcsDrawSystem
    {
        RemoveSystem(typeof(T));
    }

    private void RemoveSystem(Type systemType)
    {
        _deferredSystemActions.Add(new(null, null, systemType, null, SystemActionType.Remove));
    }

    private SystemEntry? RemoveSystem(in DeferredSystemActionEntry deferredSystemActionEntry)
    {
        Type systemType = deferredSystemActionEntry.SourceSystemType;

        ref List<SystemEntry> systems = ref CollectionsMarshal.GetValueRefOrNullRef(_systemLists, systemType);
        if (Unsafe.IsNullRef(ref systems))
        {
            return null;
        }

        for (int systemIndex = 0; systemIndex < systems.Count; systemIndex++)
        {
            if (systems[systemIndex].SystemType == systemType)
            {
                SystemEntry removedSystem = systems[systemIndex];

                systems.RemoveAt(systemIndex);

                _systemLists.Remove(systemType);

                return removedSystem;
            }
        }

        return null;
    }

    public void PauseUpdateSystem<T>()
        where T : EcsUpdateSystem
    {
        _deferredSystemActions.Add(new(_updateSystems, _pausedUpdateSystems, typeof(T), null, SystemActionType.Pause));
    }

    public void PauseDrawSystem<T>()
        where T : EcsDrawSystem
    {
        _deferredSystemActions.Add(new(_drawSystems, _pausedDrawSystems, typeof(T), null, SystemActionType.Pause));
    }

    private void PauseSystem(in DeferredSystemActionEntry deferredSystemActionEntry)
    {
        SystemEntry? removedSystem = RemoveSystem(deferredSystemActionEntry);
        if (removedSystem is SystemEntry system)
        {
            deferredSystemActionEntry.DestinationSystems.Add(system);

            _systemLists[system.SystemType] = deferredSystemActionEntry.DestinationSystems;
        }
    }

    public void PauseAllUpdateSystems()
    {
        _deferredSystemActions.Add(new(_updateSystems, _pausedUpdateSystems, null, null, SystemActionType.PauseAll));
    }

    public void PauseAllDrawSystems()
    {
        _deferredSystemActions.Add(new(_drawSystems, _pausedDrawSystems, null, null, SystemActionType.PauseAll));
    }

    private void PauseAllSystems(in DeferredSystemActionEntry deferredSystemActionEntry)
    {
        List<SystemEntry> sourceSystems = deferredSystemActionEntry.SourceSystems;
        List<SystemEntry> destinationSystems = deferredSystemActionEntry.DestinationSystems;

        for (int systemIndex = 0; systemIndex < sourceSystems.Count; systemIndex++)
        {
            _systemLists[sourceSystems[systemIndex].SystemType] = destinationSystems;
        }

        deferredSystemActionEntry.DestinationSystems.AddRange(deferredSystemActionEntry.SourceSystems);
        deferredSystemActionEntry.SourceSystems.Clear();
    }

    public void ResumeUpdateSystem<T>()
        where T : EcsUpdateSystem
    {
        _deferredSystemActions.Add(new(_pausedUpdateSystems, _updateSystems, typeof(T), null, SystemActionType.Resume));
    }

    public void ResumeDrawSystem<T>()
        where T : EcsDrawSystem
    {
        _deferredSystemActions.Add(new(_pausedDrawSystems, _drawSystems, typeof(T), null, SystemActionType.Resume));
    }

    private void ResumeSystem(in DeferredSystemActionEntry deferredSystemActionEntry)
    {
        SystemEntry? removedSystem = RemoveSystem(deferredSystemActionEntry);
        if (removedSystem is SystemEntry system)
        {
            AddSystem(new(deferredSystemActionEntry.DestinationSystems, null, null, system, SystemActionType.Add));
        }
    }

    public void ResumeAllUpdateSystems()
    {
        _deferredSystemActions.Add(new(_pausedUpdateSystems, _updateSystems, null, null, SystemActionType.ResumeAll));
    }

    public void ResumeAllDrawSystems()
    {
        _deferredSystemActions.Add(new(_pausedDrawSystems, _drawSystems, null, null, SystemActionType.ResumeAll));
    }

    private void ResumeAllSystems(in DeferredSystemActionEntry deferredSystemActionEntry)
    {
        List<SystemEntry> sourceSystems = deferredSystemActionEntry.SourceSystems;
        List<SystemEntry> destinationSystems = deferredSystemActionEntry.DestinationSystems;

        for (int systemIndex = 0; systemIndex < sourceSystems.Count; systemIndex++)
        {
            _systemLists[sourceSystems[systemIndex].SystemType] = destinationSystems;
        }

        deferredSystemActionEntry.DestinationSystems.AddRange(deferredSystemActionEntry.SourceSystems);
        deferredSystemActionEntry.DestinationSystems.Sort(static (a, b) => a.Order.CompareTo(b.Order));

        deferredSystemActionEntry.SourceSystems.Clear();
    }

    internal void ProcessDeferredSystemActions()
    {
        Span<DeferredSystemActionEntry> deferredSystemActions = CollectionsMarshal.AsSpan(_deferredSystemActions);

        for (int deferredActionIndex = 0; deferredActionIndex < deferredSystemActions.Length; deferredActionIndex++)
        {
            ref DeferredSystemActionEntry deferredSceneAction = ref deferredSystemActions[deferredActionIndex];

            switch (deferredSceneAction.SystemActionType)
            {
                case SystemActionType.Add:
                    deferredSceneAction.SourceSystem.Value.System.Load(scene);
                    AddSystem(deferredSceneAction);
                    break;
                case SystemActionType.Remove:
                    SystemEntry? systemEntry = RemoveSystem(deferredSceneAction);
                    systemEntry?.System.Unload(scene);
                    break;
                case SystemActionType.Pause:
                    PauseSystem(deferredSceneAction);
                    break;
                case SystemActionType.PauseAll:
                    PauseAllSystems(deferredSceneAction);
                    break;
                case SystemActionType.Resume:
                    ResumeSystem(deferredSceneAction);
                    break;
                case SystemActionType.ResumeAll:
                    ResumeAllSystems(deferredSceneAction);
                    break;
            }
        }

        _deferredSystemActions.Clear();
    }

    public void Update(EcsScene scene, GameTime gameTime)
    {
        for (int systemIndex = 0; systemIndex < _updateSystems.Count; systemIndex++)
        {
            var system = (EcsUpdateSystem)_updateSystems[systemIndex].System;
            system.Execute(scene, gameTime);
        }
    }

    public void Draw(EcsScene scene, SpriteBatch spriteBatch, GameTime gameTime)
    {
        for (int systemIndex = 0; systemIndex < _drawSystems.Count; systemIndex++)
        {
            var system = (EcsDrawSystem)_drawSystems[systemIndex].System;
            system.Execute(scene, spriteBatch, gameTime);
        }
    }
}
