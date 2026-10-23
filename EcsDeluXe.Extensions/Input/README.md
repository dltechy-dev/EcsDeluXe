# EcsDeluXe.Input

Player input components, systems, and utilities for EcsDeluXe.

- [Quick Start](#quick-start)
- [Update Order](#update-order)
- [Cleanup](#cleanup)
- [Components](#components)
  - [MouseInputComponent](#mouseinputcomponent)
  - [KeyboardInputComponent](#keyboardinputcomponent)
  - [GamePadInputComponent](#gamepadinputcomponent)
- [Reading Input](#reading-input)
- [Input Helpers](#input-helpers)
  - [Keyboard](#keyboard)
  - [Mouse](#mouse)
  - [GamePad](#gamepad)

---

## Quick Start

Initialize the input systems in your scene's Load() method.

```csharp
protected override void Load()
{
    InputUtility.Initialize(
        InputEntityFactory.InputTypes.Mouse |
        InputEntityFactory.InputTypes.Keyboard);
}
```

Select the input devices your game requires by combining one or more `InputTypes` flags.

Available input devices:

- `Mouse`
- `Keyboard`
- `GamePad`

---

## Update Order

`InputUtility.Initialize()` accepts an optional `updateOrder` parameter.

```csharp
InputUtility.Initialize(
    InputEntityFactory.InputTypes.Mouse |
    InputEntityFactory.InputTypes.Keyboard,
    updateOrder: 0
);
```

It is recommended to initialize the input systems before other update systems, or assign them the lowest update order.

The input systems update the global input components every frame. Systems that execute before them will read the previous frame's input state.

By running the input systems first, every other update system receives the latest input for the current frame.

---

## Cleanup

In most games, the input systems remain active for the entire lifetime of the application.

As a result, calling `InputUtility.Unload()` is usually unnecessary.

If your game needs to temporarily disable input or remove the input systems, call `Unload()` from your scene's `Unload()` method.

```csharp
protected override void Unload()
{
    InputUtility.Unload();
}
```

`Unload()` removes the global input components and unregisters the input systems that were created by `Initialize()`.

---

## Components

The Input extension stores the current input state as global ECS components.

These components provide a single shared input state that can be accessed from any system.

Depending on the selected `InputTypes`, one or more of the following components are created automatically:

---

### MouseInputComponent

Stores the current and previous mouse state.

| Field | Description |
|------|-------------|
| `MouseState` | Current mouse state. |
| `PreviousMouseState` | Previous frame's mouse state. |
| `MouseDelta` | Mouse movement since the previous frame. |
| `PreviousMouseDelta` | Previous frame's mouse movement. |

---

### KeyboardInputComponent

Stores the current and previous keyboard state.

| Field | Description |
|------|-------------|
| `KeyboardState` | Current keyboard state. |
| `PreviousKeyboardState` | Previous frame's keyboard state. |

---

### GamePadInputComponent

Stores the current and previous gamepad states.

| Field | Description |
|------|-------------|
| `GamePadStates` | Current state for each connected gamepad. |
| `PreviousGamePadStates` | Previous frame's state for each connected gamepad. |

These components are created automatically by `InputUtility.Initialize()`.

---

## Reading Input

It is recommended to read input once during `Begin()` and store the results in the system state for use throughout the frame.

```csharp
public override void Begin(...)
{
    ref var keyboard = ref EcsScene.Global.EntityManager.GetRootComponent<KeyboardInputComponent>();

    state.MoveUp = InputUtility.IsKeyHeld(ref keyboard, Keys.W);
}
```

Reading the input once per frame avoids repeatedly querying the same global component while processing every entity.

---

## Input Helpers

All helper methods operate on the corresponding input component.

`InputUtility` provides helper methods for detecting keyboard, mouse, and gamepad input.

---

### Keyboard

- `IsKeyPressed()`
- `IsKeyHeld()`
- `IsKeyReleased()`

Example:

```csharp
if (InputUtility.IsKeyPressed(ref keyboard, Keys.Space))
{
    Jump();
}
```

---

### Mouse

Mouse button helpers:

- `IsMouseButtonPressed()`
- `IsMouseButtonHeld()`
- `IsMouseButtonReleased()`

Mouse area helpers:

- `IsMouseInArea()`
- `IsPreviousMouseInArea()`
- `HasMouseEnteredArea()`
- `HasMouseExitedArea()`

The mouse button helpers also provide overloads that only trigger while the cursor is inside a specified `Rectangle`.

Example:

```csharp
if (InputUtility.IsMouseButtonPressed(ref mouse, InputUtility.MouseButton.Left, buttonBounds))
{
    ClickButton();
}
```

---

### GamePad

- `IsGamePadPressed()`
- `IsGamePadHeld()`
- `IsGamePadReleased()`

Example:

```csharp
if (InputUtility.IsGamePadPressed(ref gamePad, 0, Buttons.A))
{
    Jump();
}
```
