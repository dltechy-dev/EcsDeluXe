using EcsDeluXe.Entities;
using EcsDeluXe.Graphics2D.Components;
using EcsDeluXe.Graphics2D.Utilities;
using EcsDeluXe.Scenes;
using EcsDeluXe.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;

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

                ref var drawable2D = ref scene.EntityManager.GetComponent<Drawable2DComponent>(entity);
                ref var worldTransform2D = ref Transform2DUtility.ResolveWorldTransform(scene, entity);

                spriteBatch.Draw(drawable2D.Texture2D, worldTransform2D.Position, null, drawable2D.Color, worldTransform2D.Rotation, worldTransform2D.Origin, worldTransform2D.Scale, SpriteEffects.None, 0f);
            }
        }

        spriteBatch.End();
    }
}
