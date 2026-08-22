using EcsDeluXe.Archetypes;
using EcsDeluXe.Common;
using EcsDeluXe.Components;
using EcsDeluXe.Scenes;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;

namespace EcsDeluXe.Systems;

public abstract class EcsEntityUpdateSystem : EcsEntityUpdateSystem<EmptyState>
{
    protected EcsEntityUpdateSystem(params ReadOnlySpan<Type> componentTypes) : base(componentTypes)
    {
    }

    protected EcsEntityUpdateSystem(in ComponentSignature requestedSignatureMask) : base(requestedSignatureMask)
    {
    }

    public override sealed void Begin(EcsScene scene, GameTime gameTime, ref EmptyState state)
    {
        Begin(scene, gameTime);
    }

    public virtual void Begin(EcsScene scene, GameTime gameTime)
    {
    }

    public override sealed void ProcessArchetypeChange(EcsScene scene, GameTime gameTime, Archetype archetype, ref EmptyState state)
    {
        ProcessArchetypeChange(scene, gameTime, archetype);
    }

    public virtual void ProcessArchetypeChange(EcsScene scene, GameTime gameTime, Archetype archetype)
    {
    }

    public override sealed void UpdateEntity(EcsScene scene, GameTime gameTime, Archetype archetype, int archetypeEntityIndex, ref EmptyState state)
    {
        UpdateEntity(scene, gameTime, archetype, archetypeEntityIndex);
    }

    public abstract void UpdateEntity(EcsScene scene, GameTime gameTime, Archetype archetype, int archetypeEntityIndex);

    public override sealed void End(EcsScene scene, GameTime gameTime, ref EmptyState state)
    {
        End(scene, gameTime);
    }

    public virtual void End(EcsScene scene, GameTime gameTime)
    {
    }
}

public abstract class EcsEntityUpdateSystem<TState> : EcsUpdateSystem
    where TState : struct, allows ref struct
{
    internal readonly ComponentSignature Signature;

    public EcsEntityUpdateSystem(params ReadOnlySpan<Type> componentTypes)
    {
        Signature = new(componentTypes);
    }

    public EcsEntityUpdateSystem(in ComponentSignature requestedSignatureMask)
    {
        Signature = requestedSignatureMask;
    }

    public virtual void Begin(EcsScene scene, GameTime gameTime, ref TState state)
    {
    }

    public virtual void ProcessArchetypeChange(EcsScene scene, GameTime gameTime, Archetype archetype, ref TState state)
    {
    }

    public abstract void UpdateEntity(EcsScene scene, GameTime gameTime, Archetype archetype, int archetypeEntityIndex, ref TState state);

    public virtual void End(EcsScene scene, GameTime gameTime, ref TState state)
    {
    }

    internal override void Execute(EcsScene scene, GameTime gameTime)
    {
        TState state = default;

        Begin(scene, gameTime, ref state);

        List<Archetype> archetypes = scene.EntityManager.GetArchetypes(Signature);
        for (int archetypeIndex = 0; archetypeIndex < archetypes.Count; archetypeIndex++)
        {
            Archetype archetype = archetypes[archetypeIndex];

            ProcessArchetypeChange(scene, gameTime, archetype, ref state);

            for (int entityIndex = 0; entityIndex < archetype.EntityCount; entityIndex++)
            {
                UpdateEntity(scene, gameTime, archetype, entityIndex, ref state);
            }
        }

        End(scene, gameTime, ref state);
    }
}
