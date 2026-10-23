using EcsDeluXe.Extensions.Input.Components;
using EcsDeluXe.Scenes;
using EcsDeluXe.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace EcsDeluXe.Extensions.Input.Systems;

public sealed class MouseInputSystem : EcsUpdateSystem
{
    public override void Update(EcsScene scene, GameTime gameTime)
    {
        ref var mouseInput = ref EcsScene.Global.EntityManager.GetRootComponent<MouseInputComponent>();

        mouseInput.PreviousMouseState = mouseInput.MouseState;
        mouseInput.PreviousMouseDelta = mouseInput.MouseDelta;

        if (scene.Game.IsActive)
        {
            mouseInput.MouseState = Mouse.GetState();
        }
        else
        {
            MouseState tempMouseState = Mouse.GetState();

            mouseInput.MouseState = new(
                tempMouseState.X,
                tempMouseState.Y,
                mouseInput.MouseState.ScrollWheelValue,
                mouseInput.MouseState.LeftButton,
                mouseInput.MouseState.MiddleButton,
                mouseInput.MouseState.RightButton,
                mouseInput.MouseState.XButton1,
                mouseInput.MouseState.XButton2,
                mouseInput.MouseState.HorizontalScrollWheelValue);
        }

        mouseInput.MouseDelta = (mouseInput.MouseState.Position - mouseInput.PreviousMouseState.Position).ToVector2();
    }
}
