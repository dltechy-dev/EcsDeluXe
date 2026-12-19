using EcsDeluXe.Components;
using EcsDeluXe.Entities;
using EcsDeluXe.Extensions.Graphics2D.Components;
using EcsDeluXe.Extensions.Ui.Data;
using Microsoft.Xna.Framework;
using System.Collections.Generic;

namespace EcsDeluXe.Extensions.Ui.Components;

public struct ButtonComponent() : IEcsComponent
{
    public enum ButtonState
    {
        Normal,
        Hovered,
        Pressed,
        Disabled,
    }

    public ButtonState State = ButtonState.Normal;

    public bool IsEnabled = true;

    public bool IsMouseHovering = false;

    public LocalTransform2DComponent.AnchorPoints TextAnchor = LocalTransform2DComponent.AnchorPoints.Center;
    public Vector2 TextOffset;

    public Dictionary<ButtonState, ButtonVisualState> StateVisuals = [];

    public Entity BackgroundEntity;
    public Entity TextEntity;
}
