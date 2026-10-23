using EcsDeluXe.Entities;
using EcsDeluXe.Extensions.Input.Components;
using EcsDeluXe.Scenes;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using System;

namespace EcsDeluXe.Extensions.Input.EntityFactories;

public static class InputEntityFactory
{
    [Flags]
    public enum InputTypes
    {
        Mouse = 0x01,
        Keyboard = 0x02,
        GamePad = 0x04,
    }

    public static Entity Create(InputTypes inputTypes)
    {
        if ((inputTypes & InputTypes.Mouse) != 0)
        {
            EcsScene.Global.EntityManager.AddRootComponentsImmediate(
                static (scene, entity) =>
                {
                    ref var mouseInput = ref scene.EntityManager.GetComponent<MouseInputComponent>(entity);

                    mouseInput.MouseState = Mouse.GetState();

                    mouseInput.PreviousMouseState = mouseInput.MouseState;
                },
                typeof(MouseInputComponent));
        }
        if ((inputTypes & InputTypes.Keyboard) != 0)
        {
            EcsScene.Global.EntityManager.AddRootComponentsImmediate(
                static (scene, entity) =>
                {
                    ref var keyboardInput = ref scene.EntityManager.GetComponent<KeyboardInputComponent>(entity);

                    keyboardInput.KeyboardState = Keyboard.GetState();

                    keyboardInput.PreviousKeyboardState = keyboardInput.KeyboardState;
                },
                typeof(KeyboardInputComponent));
        }
        if ((inputTypes & InputTypes.GamePad) != 0)
        {
            EcsScene.Global.EntityManager.AddRootComponentsImmediate(
                static (scene, entity) =>
                {
                    ref var gamePadInput = ref scene.EntityManager.GetComponent<GamePadInputComponent>(entity);

                    gamePadInput.GamePadStates =
                    [
                        GamePad.GetState(PlayerIndex.One),
                        GamePad.GetState(PlayerIndex.Two),
                        GamePad.GetState(PlayerIndex.Three),
                        GamePad.GetState(PlayerIndex.Four),
                    ];

                    gamePadInput.PreviousGamePadStates = [.. gamePadInput.GamePadStates];
                },
                typeof(GamePadInputComponent));
        }

        return EcsScene.Global.EntityManager.RootEntity;
    }
}
