using EcsDeluXe.Archetypes;
using EcsDeluXe.Common;
using EcsDeluXe.Components;
using EcsDeluXe.Entities;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;

namespace EcsDeluXe.Systems;

public abstract class EcsEntityUpdateSystem : EcsEntityUpdateSystem<EmptyState>
{
    protected EcsEntityUpdateSystem(params ReadOnlySpan<Type> componentTypes) : base(componentTypes)
    {
    }

    public override sealed void Begin(EcsGame game, EntityManager entityManager, SystemManager systemManager, GameTime gameTime, ref EmptyState state)
    {
        Begin(game, entityManager, systemManager, gameTime);
    }

    public virtual void Begin(EcsGame game, EntityManager entityManager, SystemManager systemManager, GameTime gameTime)
    {
    }

    public override sealed void ProcessArchetypeChange(EcsGame game, EntityManager entityManager, SystemManager systemManager, GameTime gameTime, Archetype archetype, ref EmptyState state)
    {
        ProcessArchetypeChange(game, entityManager, systemManager, gameTime, archetype);
    }

    public virtual void ProcessArchetypeChange(EcsGame game, EntityManager entityManager, SystemManager systemManager, GameTime gameTime, Archetype archetype)
    {
    }

    public override sealed void UpdateEntity(EcsGame game, EntityManager entityManager, SystemManager systemManager, GameTime gameTime, Archetype archetype, int archetypeEntityIndex, ref EmptyState state)
    {
        UpdateEntity(game, entityManager, systemManager, gameTime, archetype, archetypeEntityIndex);
    }

    public abstract void UpdateEntity(EcsGame game, EntityManager entityManager, SystemManager systemManager, GameTime gameTime, Archetype archetype, int archetypeEntityIndex);

    public override sealed void End(EcsGame game, EntityManager entityManager, SystemManager systemManager, GameTime gameTime, ref EmptyState state)
    {
        End(game, entityManager, systemManager, gameTime);
    }

    public virtual void End(EcsGame game, EntityManager entityManager, SystemManager systemManager, GameTime gameTime)
    {
    }
}

public abstract class EcsEntityUpdateSystem<TState>(params ReadOnlySpan<Type> componentTypes) : EcsUpdateSystem
    where TState : struct, allows ref struct
{
    internal readonly ComponentSignature Signature = new(componentTypes);

    public virtual void Begin(EcsGame game, EntityManager entityManager, SystemManager systemManager, GameTime gameTime, ref TState state)
    {
    }

    public virtual void ProcessArchetypeChange(EcsGame game, EntityManager entityManager, SystemManager systemManager, GameTime gameTime, Archetype archetype, ref TState state)
    {
    }

    public abstract void UpdateEntity(EcsGame game, EntityManager entityManager, SystemManager systemManager, GameTime gameTime, Archetype archetype, int archetypeEntityIndex, ref TState state);

    public virtual void End(EcsGame game, EntityManager entityManager, SystemManager systemManager, GameTime gameTime, ref TState state)
    {
    }

    internal override void Execute(EcsGame game, EntityManager entityManager, SystemManager systemManager, GameTime gameTime)
    {
        TState state = default;

        Begin(game, entityManager, systemManager, gameTime, ref state);

        List<Archetype> archetypes = entityManager.GetArchetypes(Signature);
        for (int archetypeIndex = 0; archetypeIndex < archetypes.Count; archetypeIndex++)
        {
            Archetype archetype = archetypes[archetypeIndex];

            ProcessArchetypeChange(game, entityManager, systemManager, gameTime, archetype, ref state);

            for (int entityIndex = 0; entityIndex < archetype.EntityCount; entityIndex++)
            {
                UpdateEntity(game, entityManager, systemManager, gameTime, archetype, entityIndex, ref state);
            }
        }

        End(game, entityManager, systemManager, gameTime, ref state);
    }
}
