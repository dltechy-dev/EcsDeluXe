using EcsDeluXe.Archetypes;
using EcsDeluXe.Entities;
using EcsDeluXe.Graphics2D.Components;
using EcsDeluXe.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace EcsDeluXe.Graphics2D.Systems;

public sealed class Render2DSystem : EcsEntityDrawSystem<Render2DSystem.State>
{
    public ref struct State
    {
        public Span<Drawable2DComponent> Drawables;
        public Span<Transform2DComponent> Transforms;
    }

    public Render2DSystem() : base(typeof(Drawable2DComponent), typeof(Transform2DComponent))
    {
    }

    public override void Begin(EcsGame game, EntityManager entityManager, SystemManager systemManager, SpriteBatch spriteBatch, GameTime gameTime, ref State state)
    {
        spriteBatch.Begin(SpriteSortMode.FrontToBack);
    }

    public override void ProcessArchetypeChange(EcsGame game, EntityManager entityManager, SystemManager systemManager, SpriteBatch spriteBatch, GameTime gameTime, Archetype archetype, ref State state)
    {
        state.Drawables = archetype.GetComponentSpan<Drawable2DComponent>();
        state.Transforms = archetype.GetComponentSpan<Transform2DComponent>();
    }

    public override void DrawEntity(EcsGame game, EntityManager entityManager, SystemManager systemManager, SpriteBatch spriteBatch, GameTime gameTime, Archetype archetype, int archetypeEntityIndex, ref State state)
    {
        ref var drawable2D = ref state.Drawables[archetypeEntityIndex];
        ref var transform2D = ref state.Transforms[archetypeEntityIndex];

        spriteBatch.Draw(drawable2D.Texture2D, transform2D.Position, null, drawable2D.Color, transform2D.Rotation, transform2D.Origin, transform2D.Scale, SpriteEffects.None, drawable2D.LayerDepth);
    }

    public override void End(EcsGame game, EntityManager entityManager, SystemManager systemManager, SpriteBatch spriteBatch, GameTime gameTime, ref State state)
    {
        spriteBatch.End();
    }
}
