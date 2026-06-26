using EcsDeluXe.Archetypes;
using EcsDeluXe.Common;
using EcsDeluXe.Components;
using EcsDeluXe.Entities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;

namespace EcsDeluXe.Systems;

public abstract class EcsEntityDrawSystem : EcsEntityDrawSystem<EmptyState>
{
    protected EcsEntityDrawSystem(params ReadOnlySpan<Type> componentTypes) : base(componentTypes)
    {
    }

    public override sealed void Begin(EcsGame game, EntityManager entityManager, SystemManager systemManager, SpriteBatch spriteBatch, GameTime gameTime, ref EmptyState state)
    {
        Begin(game, entityManager, systemManager, spriteBatch, gameTime);
    }

    public virtual void Begin(EcsGame game, EntityManager entityManager, SystemManager systemManager, SpriteBatch spriteBatch, GameTime gameTime)
    {
    }

    public override sealed void ProcessArchetypeChange(EcsGame game, EntityManager entityManager, SystemManager systemManager, SpriteBatch spriteBatch, GameTime gameTime, Archetype archetype, ref EmptyState state)
    {
        ProcessArchetypeChange(game, entityManager, systemManager, spriteBatch, gameTime, archetype);
    }

    public virtual void ProcessArchetypeChange(EcsGame game, EntityManager entityManager, SystemManager systemManager, SpriteBatch spriteBatch, GameTime gameTime, Archetype archetype)
    {
    }

    public override sealed void DrawEntity(EcsGame game, EntityManager entityManager, SystemManager systemManager, SpriteBatch spriteBatch, GameTime gameTime, Archetype archetype, int archetypeEntityIndex, ref EmptyState state)
    {
        DrawEntity(game, entityManager, systemManager, spriteBatch, gameTime, archetype, archetypeEntityIndex);
    }

    public abstract void DrawEntity(EcsGame game, EntityManager entityManager, SystemManager systemManager, SpriteBatch spriteBatch, GameTime gameTime, Archetype archetype, int archetypeEntityIndex);

    public override sealed void End(EcsGame game, EntityManager entityManager, SystemManager systemManager, SpriteBatch spriteBatch, GameTime gameTime, ref EmptyState state)
    {
        End(game, entityManager, systemManager, spriteBatch, gameTime);
    }

    public virtual void End(EcsGame game, EntityManager entityManager, SystemManager systemManager, SpriteBatch spriteBatch, GameTime gameTime)
    {
    }
}

public abstract class EcsEntityDrawSystem<TState>(params ReadOnlySpan<Type> componentTypes) : EcsDrawSystem
    where TState : struct, allows ref struct
{
    internal readonly ComponentSignature Signature = new(componentTypes);

    public virtual void Begin(EcsGame game, EntityManager entityManager, SystemManager systemManager, SpriteBatch spriteBatch, GameTime gameTime, ref TState state)
    {
    }

    public virtual void ProcessArchetypeChange(EcsGame game, EntityManager entityManager, SystemManager systemManager, SpriteBatch spriteBatch, GameTime gameTime, Archetype archetype, ref TState state)
    {
    }

    public abstract void DrawEntity(EcsGame game, EntityManager entityManager, SystemManager systemManager, SpriteBatch spriteBatch, GameTime gameTime, Archetype archetype, int archetypeEntityIndex, ref TState state);

    public virtual void End(EcsGame game, EntityManager entityManager, SystemManager systemManager, SpriteBatch spriteBatch, GameTime gameTime, ref TState state)
    {
    }

    internal override void Execute(EcsGame game, EntityManager entityManager, SystemManager systemManager, SpriteBatch spriteBatch, GameTime gameTime)
    {
        TState state = default;

        Begin(game, entityManager, systemManager, spriteBatch, gameTime, ref state);

        List<Archetype> archetypes = entityManager.GetArchetypes(Signature);
        for (int archetypeIndex = 0; archetypeIndex < archetypes.Count; archetypeIndex++)
        {
            Archetype archetype = archetypes[archetypeIndex];

            ProcessArchetypeChange(game, entityManager, systemManager, spriteBatch, gameTime, archetype, ref state);

            for (int entityIndex = 0; entityIndex < archetype.EntityCount; entityIndex++)
            {
                DrawEntity(game, entityManager, systemManager, spriteBatch, gameTime, archetype, entityIndex, ref state);
            }
        }

        End(game, entityManager, systemManager, spriteBatch, gameTime, ref state);
    }
}
