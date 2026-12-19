using EcsDeluXe.Entities;
using EcsDeluXe.Extensions.Graphics2D.Components;
using EcsDeluXe.Extensions.Graphics2D.Utilities;
using EcsDeluXe.Extensions.Ui.Components;
using EcsDeluXe.Extensions.Ui.Data;
using EcsDeluXe.Extensions.Ui.Utilities;
using EcsDeluXe.Scenes;
using FontStashSharp;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;

namespace EcsDeluXe.Extensions.Ui.EntityFactories;

public static class ButtonEntityFactory
{
    public sealed class Properties
    {
        public Texture2D BackgroundTexture;

        public SpriteFontBase Font;
        public string Text;

        public Vector2 Position;

        public LocalTransform2DComponent.AnchorPoints TextAnchor = LocalTransform2DComponent.AnchorPoints.Center;
        public Vector2 TextOffset;

        public Dictionary<ButtonComponent.ButtonState, ButtonVisualState> VisualStates;
    }

    public static Entity Create(EcsScene scene, Properties properties)
    {
        Entity buttonEntity = scene.EntityManager.Create(typeof(ButtonComponent), typeof(LocalTransform2DComponent));

        scene.EntityManager.QueueDeferredAction(buttonEntity, (targetScene, entity) =>
        {
            Setup(targetScene, entity, properties);
        });

        return buttonEntity;
    }

    public static Entity CreateImmediate(EcsScene scene, Properties properties)
    {
        Entity buttonEntity = scene.EntityManager.CreateImmediate(typeof(ButtonComponent), typeof(LocalTransform2DComponent));

        Setup(scene, buttonEntity, properties);

        return buttonEntity;
    }

    private static void Setup(EcsScene scene, Entity buttonEntity, Properties properties)
    {
        Entity backgroundEntity = properties.BackgroundTexture != null ? scene.EntityManager.CreateImmediate(typeof(Drawable2DComponent), typeof(LocalTransform2DComponent)) : null;
        Entity textEntity = properties.Font != null && !string.IsNullOrEmpty(properties.Text) ? scene.EntityManager.CreateImmediate(typeof(DrawableText2DComponent), typeof(LocalTransform2DComponent)) : null;

        ref var button = ref scene.EntityManager.GetComponent<ButtonComponent>(buttonEntity);
        ref var localTransform2D = ref scene.EntityManager.GetComponent<LocalTransform2DComponent>(buttonEntity);

        localTransform2D.Position = properties.Position;

        SetDefaultStateVisuals(ref button);

        if (properties.VisualStates != null)
        {
            foreach ((ButtonComponent.ButtonState buttonState, ButtonVisualState buttonVisualState) in properties.VisualStates)
            {
                button.StateVisuals[buttonState] = buttonVisualState;
            }
        }

        button.BackgroundEntity = backgroundEntity;
        button.TextEntity = textEntity;
        button.TextAnchor = properties.TextAnchor;
        button.TextOffset = properties.TextOffset;

        if (backgroundEntity != null)
        {
            ref var drawable2D = ref scene.EntityManager.GetComponent<Drawable2DComponent>(backgroundEntity);

            drawable2D.Texture2D = properties.BackgroundTexture;

            Transform2DUtility.SetParentImmediate(scene, backgroundEntity, buttonEntity);
        }

        if (textEntity != null)
        {
            ref var drawableText2D = ref scene.EntityManager.GetComponent<DrawableText2DComponent>(textEntity);

            drawableText2D.Font = properties.Font;
            drawableText2D.Text = properties.Text;

            Transform2DUtility.SetParentImmediate(scene, textEntity, buttonEntity);
        }

        ButtonUtility.ApplyStateVisual(scene, buttonEntity, ButtonComponent.ButtonState.Normal);
    }

    private static void SetDefaultStateVisuals(ref ButtonComponent button)
    {
        button.StateVisuals[ButtonComponent.ButtonState.Normal] = new()
        {
            BackgroundColor = Color.White,
            TextColor = Color.Black,
        };

        button.StateVisuals[ButtonComponent.ButtonState.Hovered] = new()
        {
            BackgroundColor = Color.LightGray,
            TextColor = Color.Black,
        };

        button.StateVisuals[ButtonComponent.ButtonState.Pressed] = new()
        {
            BackgroundColor = Color.Gray,
            TextColor = Color.Black,
        };

        button.StateVisuals[ButtonComponent.ButtonState.Disabled] = new()
        {
            BackgroundColor = Color.DimGray,
            TextColor = Color.DarkGray,
        };
    }
}
