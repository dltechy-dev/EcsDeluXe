using EcsDeluXe.Archetypes;
using EcsDeluXe.Common;
using EcsDeluXe.Components;
using EcsDeluXe.Scenes;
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

    protected EcsEntityDrawSystem(in ComponentSignature requestedSignatureMask) : base(requestedSignatureMask)
    {
    }

    public override sealed void Begin(EcsScene scene, SpriteBatch spriteBatch, GameTime gameTime, ref EmptyState state)
    {
        Begin(scene, spriteBatch, gameTime);
    }

    public virtual void Begin(EcsScene scene, SpriteBatch spriteBatch, GameTime gameTime)
    {
    }

    public override sealed void ProcessArchetypeChange(EcsScene scene, SpriteBatch spriteBatch, GameTime gameTime, Archetype archetype, ref EmptyState state)
    {
        ProcessArchetypeChange(scene, spriteBatch, gameTime, archetype);
    }

    public virtual void ProcessArchetypeChange(EcsScene scene, SpriteBatch spriteBatch, GameTime gameTime, Archetype archetype)
    {
    }

    public override sealed void DrawEntity(EcsScene scene, SpriteBatch spriteBatch, GameTime gameTime, Archetype archetype, int archetypeEntityIndex, ref EmptyState state)
    {
        DrawEntity(scene, spriteBatch, gameTime, archetype, archetypeEntityIndex);
    }

    public abstract void DrawEntity(EcsScene scene, SpriteBatch spriteBatch, GameTime gameTime, Archetype archetype, int archetypeEntityIndex);

    public override sealed void End(EcsScene scene, SpriteBatch spriteBatch, GameTime gameTime, ref EmptyState state)
    {
        End(scene, spriteBatch, gameTime);
    }

    public virtual void End(EcsScene scene, SpriteBatch spriteBatch, GameTime gameTime)
    {
    }
}

public abstract class EcsEntityDrawSystem<TState> : EcsDrawSystem
    where TState : struct, allows ref struct
{
    internal readonly ComponentSignature Signature;

    public EcsEntityDrawSystem(params ReadOnlySpan<Type> componentTypes)
    {
        Signature = new(componentTypes);
    }

    public EcsEntityDrawSystem(in ComponentSignature requestedSignatureMask)
    {
        Signature = requestedSignatureMask;
    }

    public virtual void Begin(EcsScene scene, SpriteBatch spriteBatch, GameTime gameTime, ref TState state)
    {
    }

    public virtual void ProcessArchetypeChange(EcsScene scene, SpriteBatch spriteBatch, GameTime gameTime, Archetype archetype, ref TState state)
    {
    }

    public abstract void DrawEntity(EcsScene scene, SpriteBatch spriteBatch, GameTime gameTime, Archetype archetype, int archetypeEntityIndex, ref TState state);

    public virtual void End(EcsScene scene, SpriteBatch spriteBatch, GameTime gameTime, ref TState state)
    {
    }

    internal override void Execute(EcsScene scene, SpriteBatch spriteBatch, GameTime gameTime)
    {
        TState state = default;

        Begin(scene, spriteBatch, gameTime, ref state);

        List<Archetype> archetypes = scene.EntityManager.GetArchetypes(Signature);
        for (int archetypeIndex = 0; archetypeIndex < archetypes.Count; archetypeIndex++)
        {
            Archetype archetype = archetypes[archetypeIndex];

            ProcessArchetypeChange(scene, spriteBatch, gameTime, archetype, ref state);

            for (int entityIndex = 0; entityIndex < archetype.EntityCount; entityIndex++)
            {
                DrawEntity(scene, spriteBatch, gameTime, archetype, entityIndex, ref state);
            }
        }

        End(scene, spriteBatch, gameTime, ref state);
    }
}
