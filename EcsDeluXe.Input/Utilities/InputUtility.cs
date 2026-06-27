using EcsDeluXe.Entities;
using EcsDeluXe.Input.Components;
using EcsDeluXe.Input.EntityFactories;
using EcsDeluXe.Input.Systems;
using EcsDeluXe.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace EcsDeluXe.Input.Utilities;

public static class InputUtility
{
    public enum MouseButton
    {
        Left,
        Middle,
        Right,
        X1,
        X2,
    }

    public static void Initialize(EntityManager entityManager, SystemManager systemManager, InputEntityFactory.InputTypes inputTypes, int updateOrder = 0)
    {
        InputEntityFactory.Create(entityManager, inputTypes);

        if (entityManager.HasRootComponent<MouseInputComponent>())
        {
            systemManager.AddUpdateSystem<MouseInputSystem>(updateOrder);
        }
        if (entityManager.HasRootComponent<KeyboardInputComponent>())
        {
            systemManager.AddUpdateSystem<KeyboardInputSystem>(updateOrder);
        }
        if (entityManager.HasRootComponent<GamePadInputComponent>())
        {
            systemManager.AddUpdateSystem<GamePadInputSystem>(updateOrder);
        }
    }

    public static void Unload(EntityManager entityManager, SystemManager systemManager)
    {
        if (entityManager.HasRootComponent<MouseInputComponent>())
        {
            entityManager.RemoveRootComponents(typeof(MouseInputComponent));
            systemManager.RemoveUpdateSystem<MouseInputSystem>();
        }
        if (entityManager.HasRootComponent<KeyboardInputComponent>())
        {
            entityManager.RemoveRootComponents(typeof(KeyboardInputComponent));
            systemManager.RemoveUpdateSystem<KeyboardInputSystem>();
        }
        if (entityManager.HasRootComponent<GamePadInputComponent>())
        {
            entityManager.RemoveRootComponents(typeof(GamePadInputComponent));
            systemManager.RemoveUpdateSystem<GamePadInputSystem>();
        }
    }

    public static bool IsMouseInArea(ref MouseInputComponent input, Rectangle area)
    {
        return area.Contains(input.MouseState.Position);
    }

    public static bool IsPreviousMouseInArea(ref MouseInputComponent input, Rectangle area)
    {
        return area.Contains(input.PreviousMouseState.Position);
    }

    public static bool HasMouseEnteredArea(ref MouseInputComponent input, Rectangle area)
    {
        return !IsPreviousMouseInArea(ref input, area) && IsMouseInArea(ref input, area);
    }

    public static bool HasMouseExitedArea(ref MouseInputComponent input, Rectangle area)
    {
        return IsPreviousMouseInArea(ref input, area) && !IsMouseInArea(ref input, area);
    }

    private static (ButtonState ButtonState, ButtonState PrevButtonState) GetMouseButtonStates(ref MouseInputComponent input, MouseButton button)
    {
        ButtonState buttonState;
        ButtonState prevButtonState;

        switch (button)
        {
            case MouseButton.Middle:
                buttonState = input.MouseState.MiddleButton;
                prevButtonState = input.PreviousMouseState.MiddleButton;
                break;
            case MouseButton.Right:
                buttonState = input.MouseState.RightButton;
                prevButtonState = input.PreviousMouseState.RightButton;
                break;
            case MouseButton.X1:
                buttonState = input.MouseState.XButton1;
                prevButtonState = input.PreviousMouseState.XButton1;
                break;
            case MouseButton.X2:
                buttonState = input.MouseState.XButton2;
                prevButtonState = input.PreviousMouseState.XButton2;
                break;
            default:
                buttonState = input.MouseState.LeftButton;
                prevButtonState = input.PreviousMouseState.LeftButton;
                break;
        }

        return (buttonState, prevButtonState);
    }

    public static bool IsMouseButtonPressed(ref MouseInputComponent input, MouseButton button)
    {
        (ButtonState buttonState, ButtonState prevButtonState) = GetMouseButtonStates(ref input, button);
        return prevButtonState == ButtonState.Released && buttonState == ButtonState.Pressed;
    }

    public static bool IsMouseButtonPressed(ref MouseInputComponent input, MouseButton button, Rectangle area)
    {
        return IsMouseButtonPressed(ref input, button) && IsMouseInArea(ref input, area);
    }

    public static bool IsMouseButtonHeld(ref MouseInputComponent input, MouseButton button)
    {
        (ButtonState buttonState, _) = GetMouseButtonStates(ref input, button);
        return buttonState == ButtonState.Pressed;
    }

    public static bool IsMouseButtonHeld(ref MouseInputComponent input, MouseButton button, Rectangle area)
    {
        (ButtonState buttonState, _) = GetMouseButtonStates(ref input, button);
        return buttonState == ButtonState.Pressed && IsMouseInArea(ref input, area);
    }

    public static bool IsMouseButtonReleased(ref MouseInputComponent input, MouseButton button)
    {
        (ButtonState buttonState, ButtonState prevButtonState) = GetMouseButtonStates(ref input, button);
        return prevButtonState == ButtonState.Pressed && buttonState == ButtonState.Released;
    }

    public static bool IsMouseButtonReleased(ref MouseInputComponent input, MouseButton button, Rectangle area)
    {
        return IsMouseButtonReleased(ref input, button) && IsPreviousMouseInArea(ref input, area);
    }

    public static bool IsKeyPressed(ref KeyboardInputComponent input, Keys key)
    {
        return input.PreviousKeyboardState.IsKeyUp(key) && input.KeyboardState.IsKeyDown(key);
    }

    public static bool IsKeyHeld(ref KeyboardInputComponent input, Keys key)
    {
        return input.KeyboardState.IsKeyDown(key);
    }

    public static bool IsKeyReleased(ref KeyboardInputComponent input, Keys key)
    {
        return input.PreviousKeyboardState.IsKeyDown(key) && input.KeyboardState.IsKeyUp(key);
    }

    public static bool IsGamePadPressed(ref GamePadInputComponent input, int gamePadIndex, Buttons button)
    {
        return input.PreviousGamePadStates[gamePadIndex].IsButtonUp(button) && input.GamePadStates[gamePadIndex].IsButtonDown(button);
    }

    public static bool IsGamePadHeld(ref GamePadInputComponent input, int gamePadIndex, Buttons button)
    {
        return input.GamePadStates[gamePadIndex].IsButtonDown(button);
    }

    public static bool IsGamePadReleased(ref GamePadInputComponent input, int gamePadIndex, Buttons button)
    {
        return input.PreviousGamePadStates[gamePadIndex].IsButtonDown(button) && input.GamePadStates[gamePadIndex].IsButtonUp(button);
    }
}
