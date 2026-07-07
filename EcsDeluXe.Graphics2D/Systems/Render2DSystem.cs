using EcsDeluXe.Entities;
using EcsDeluXe.Graphics2D.Components;
using EcsDeluXe.Graphics2D.Utilities;
using EcsDeluXe.Scenes;
using EcsDeluXe.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace EcsDeluXe.Graphics2D.Systems;

public sealed class Render2DSystem : EcsCustomDrawSystem
{
    public override void Draw(EcsScene scene, SpriteBatch spriteBatch, GameTime gameTime)
    {
        spriteBatch.Begin();

        ref var render2DLayers = ref scene.EntityManager.GetComponent<Render2DLayersComponent>(scene.EntityManager.RootEntity);
        for (int layerIndex = 0; layerIndex < render2DLayers.EntityLayers.Values.Count; layerIndex++)
        {
            List<Entity> entities = render2DLayers.EntityLayers.Values[layerIndex];
            for (int entityIndex = 0; entityIndex < entities.Count; entityIndex++)
            {
                Entity entity = entities[entityIndex];

                ref var worldTransform2D = ref Transform2DUtility.ResolveWorldTransform(scene, entity);

                if (scene.EntityManager.HasComponent<Drawable2DComponent>(entity))
                {
                    ref var drawable2D = ref scene.EntityManager.GetComponent<Drawable2DComponent>(entity);

                    spriteBatch.Draw(drawable2D.Texture2D, worldTransform2D.Position, null, drawable2D.Color, worldTransform2D.Rotation, worldTransform2D.Origin, worldTransform2D.Scale, SpriteEffects.None, 0f);
                }
                else if (scene.EntityManager.HasComponent<DrawableText2DComponent>(entity))
                {
                    ref var drawableText2D = ref StringUtility.ResolveDrawableText(scene, entity);

                    Span<(string, Vector2)> Lines = CollectionsMarshal.AsSpan(drawableText2D.Lines);
                    for (int lineIndex = 0; lineIndex < Lines.Length; lineIndex++)
                    {
                        ref (string Line, Vector2 PositionOffset) lineInfo = ref Lines[lineIndex];

                        Vector2 position = worldTransform2D.Position + lineInfo.PositionOffset;

                        drawableText2D.Font.DrawText(spriteBatch, lineInfo.Line, position, drawableText2D.Color, worldTransform2D.Rotation, worldTransform2D.Origin, worldTransform2D.Scale);
                    }
                }
            }
        }

        spriteBatch.End();
    }
}
