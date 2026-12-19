using EcsDeluXe.Entities;
using EcsDeluXe.Extensions.Graphics2D.Components;
using EcsDeluXe.Extensions.Graphics2D.Utilities;
using EcsDeluXe.Extensions.Ui.Components;
using EcsDeluXe.Extensions.Ui.Data;
using EcsDeluXe.Extensions.Ui.Systems;
using EcsDeluXe.Scenes;
using Microsoft.Xna.Framework;

namespace EcsDeluXe.Extensions.Ui.Utilities;

public static class ButtonUtility
{
    public static void Initialize(EcsScene scene, int updateOrder = 0)
    {
        scene.SystemManager.AddUpdateSystem<ButtonSystem>(updateOrder);
    }

    public static void Unload(EcsScene scene)
    {
        scene.SystemManager.RemoveUpdateSystem<ButtonSystem>();
    }

    public static ButtonComponent.ButtonState GetState(EcsScene scene, Entity entity)
    {
        ref var button = ref scene.EntityManager.GetComponent<ButtonComponent>(entity);

        return button.State;
    }

    public static void SetEnabled(EcsScene scene, Entity entity, bool enabled)
    {
        ref var button = ref scene.EntityManager.GetComponent<ButtonComponent>(entity);

        button.IsEnabled = enabled;
    }

    public static void SetStateVisual(EcsScene scene, Entity entity, ButtonComponent.ButtonState state, ButtonVisualState visual)
    {
        ref var button = ref scene.EntityManager.GetComponent<ButtonComponent>(entity);

        button.StateVisuals[state] = visual;

        if (button.State == state)
        {
            ApplyStateVisual(scene, entity, state);
        }
    }

    public static void SetTextLayout(EcsScene scene, Entity entity, LocalTransform2DComponent.AnchorPoints anchor, Vector2 offset)
    {
        ref var button = ref scene.EntityManager.GetComponent<ButtonComponent>(entity);

        button.TextAnchor = anchor;
        button.TextOffset = offset;

        ApplyTextLayout(scene, entity, button);
    }

    internal static void ApplyStateVisual(EcsScene scene, Entity entity, ButtonComponent.ButtonState state)
    {
        ref var button = ref scene.EntityManager.GetComponent<ButtonComponent>(entity);

        if (!button.StateVisuals.TryGetValue(state, out ButtonVisualState visual))
        {
            return;
        }

        if (button.BackgroundEntity != null && scene.EntityManager.HasComponent<Drawable2DComponent>(button.BackgroundEntity))
        {
            ref var drawable2D = ref scene.EntityManager.GetComponent<Drawable2DComponent>(button.BackgroundEntity);

            if (visual.BackgroundTexture != null)
            {
                drawable2D.Texture2D = visual.BackgroundTexture;
            }
            drawable2D.Color = visual.BackgroundColor;
        }

        if (button.TextEntity != null && scene.EntityManager.HasComponent<DrawableText2DComponent>(button.TextEntity))
        {
            ref var drawableText2D = ref scene.EntityManager.GetComponent<DrawableText2DComponent>(button.TextEntity);

            if (visual.Font != null)
            {
                drawableText2D.Font = visual.Font;
            }
            if (visual.Text != null)
            {
                drawableText2D.Text = visual.Text;
            }
            drawableText2D.TextAlignment = visual.TextAlignment;
            drawableText2D.Color = visual.TextColor;
        }

        ApplyTextLayout(scene, entity, button);
    }

    private static void ApplyTextLayout(EcsScene scene, Entity entity, ButtonComponent button)
    {
        if (button.TextEntity == null || !scene.EntityManager.HasComponent<DrawableText2DComponent>(button.TextEntity))
        {
            return;
        }

        ref var drawableText2D = ref scene.EntityManager.GetComponent<DrawableText2DComponent>(button.TextEntity);
        ref var textTransform = ref scene.EntityManager.GetComponent<LocalTransform2DComponent>(button.TextEntity);

        Vector2 buttonSize = GetSize(scene, entity);
        Vector2 textSize = StringUtility.MeasureString(drawableText2D.Font, drawableText2D.Text);

        textTransform.Position = (buttonSize - textSize) * GetAnchorMultipliers(button.TextAnchor) + button.TextOffset;
    }

    public static Rectangle GetBounds(EcsScene scene, Entity entity)
    {
        if (!scene.EntityManager.HasComponent<WorldTransform2DComponent>(entity))
        {
            return Rectangle.Empty;
        }

        ref var worldTransform = ref Transform2DUtility.ResolveWorldTransform(scene, entity);

        Vector2 size = GetSize(scene, entity) * worldTransform.Scale;

        return new Rectangle(worldTransform.Position.ToPoint(), size.ToPoint());
    }

    private static Vector2 GetSize(EcsScene scene, Entity entity)
    {
        ref var button = ref scene.EntityManager.GetComponent<ButtonComponent>(entity);

        if (button.BackgroundEntity != null && scene.EntityManager.HasComponent<Drawable2DComponent>(button.BackgroundEntity))
        {
            ref var drawable2D = ref scene.EntityManager.GetComponent<Drawable2DComponent>(button.BackgroundEntity);

            if (drawable2D.Texture2D != null)
            {
                return drawable2D.Texture2D.Bounds.Size.ToVector2();
            }
        }

        if (button.TextEntity != null && scene.EntityManager.HasComponent<DrawableText2DComponent>(button.TextEntity))
        {
            ref var drawableText2D = ref scene.EntityManager.GetComponent<DrawableText2DComponent>(button.TextEntity);

            if (drawableText2D.Font != null)
            {
                return StringUtility.MeasureString(drawableText2D.Font, drawableText2D.Text);
            }
        }

        return Vector2.One;
    }

    private static Vector2 GetAnchorMultipliers(LocalTransform2DComponent.AnchorPoints anchor)
    {
        switch (anchor)
        {
            case LocalTransform2DComponent.AnchorPoints.Center:
                return Vector2Extensions.Half;
            case LocalTransform2DComponent.AnchorPoints.Top:
                return Vector2Extensions.HalfX;
            case LocalTransform2DComponent.AnchorPoints.Right:
                return Vector2Extensions.UnitXHalfY;
            case LocalTransform2DComponent.AnchorPoints.Bottom:
                return Vector2Extensions.HalfXUnitY;
            case LocalTransform2DComponent.AnchorPoints.Left:
                return Vector2Extensions.HalfY;

            case LocalTransform2DComponent.AnchorPoints.TopLeft:
                return Vector2.Zero;
            case LocalTransform2DComponent.AnchorPoints.TopRight:
                return Vector2.UnitX;
            case LocalTransform2DComponent.AnchorPoints.BottomRight:
                return Vector2.One;
            case LocalTransform2DComponent.AnchorPoints.BottomLeft:
                return Vector2.UnitY;

            default:
                return Vector2.Zero;
        }
    }
}
