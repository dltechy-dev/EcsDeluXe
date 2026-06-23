# EcsDeluXe

An ECS engine for C# and MonoGame, designed for performance without sacrificing Developer eXperience.

- [Installation](#installation)
- [Extending EcsGame](#extending-ecsgame)
- [Creating Components](#creating-components)
- [Component Capacity](#component-capacity)
- [License](#license)

---

## Installation

Reference the EcsDeluXe library in your project.

Then add the EcsDeluXe source generator as an analyzer:

```xml
<ProjectReference Include="..\EcsDeluXe\EcsDeluXe\EcsDeluXe.csproj" />
<ProjectReference Include="..\EcsDeluXe.SourceGen\EcsDeluXe.SourceGen.csproj" OutputItemType="Analyzer" ReferenceOutputAssembly="false" />
```

Both project references are required.

The source generator automatically discovers and registers every component in your project and any referenced EcsDeluXe projects at compile time, so no manual registration or runtime reflection is required.

---

## Extending EcsGame

Games should inherit from `EcsGame` instead of MonoGame's `Game` class.

It **must** also be declared as `partial` so the source generator can generate the necessary component registration code.

```csharp
public sealed partial class Game1 : EcsGame
{
}
```

`EcsGame` comes with the standard MonoGame lifecycle methods already implemented, so you only need to override the ones your game actually uses.

The most commonly overridden methods are:

| Method | Description |
|--------|-------------|
| `Initialize()` | Perform one-time game initialization. |
| `LoadContent()` | Load textures, fonts, sounds, and other assets. |
| `Update(GameTime)` | Update game logic every frame. |
| `Draw(GameTime)` | Render the current frame. |

When overriding these methods, always call the base implementation.

For `LoadContent()`, call the base method **first** so `EcsGame` can initialize the shared `SpriteBatch`, allowing your implementation to use the protected `_spriteBatch` field.

```csharp
protected override void LoadContent()
{
    base.LoadContent();

    // Load textures, sounds, fonts...
}
```

For `Initialize()`, `Update()`, and `Draw()`, call the base method **last** so your custom code runs before the engine finishes its own logic.

```csharp
protected override void Update(GameTime gameTime)
{
    // Custom update logic

    base.Update(gameTime);
}
```

---

## Creating Components

Components are plain C# structs that implement `IEcsComponent`.

```csharp
public struct Transform : IEcsComponent
{
    public Vector2 Position;
}
```

Components should contain only data.

Behavior belongs in systems.

Components are automatically discovered and registered during compilation, including those from referenced EcsDeluXe projects.

No registration code or runtime reflection is required.

---

## Component Capacity

By default, EcsDeluXe supports **1,024 component types**.

If your project requires fewer or more component types, adjust the block count in [ComponentSignature.cs](./EcsDeluXe/Components/ComponentSignature.cs):

```csharp
public readonly struct ComponentSignature
{
    private const int _blockSize = ...;

    // ...
}
```

Each block stores the signature for **64 component types**.

| Block Count | Maximum Component Types |
|------------:|------------------------:|
| 1 | 64 |
| 2 | 128 |
| 3 | 192 |
| 4 | 256 |
| 8 | 512 |
| 16 | 1024 |

Choose a value large enough for your project.

Overestimating the required capacity is perfectly acceptable.

If the configured capacity is exceeded, EcsDeluXe throws an exception explaining how to increase the limit.

---

## License

This project is licensed under the MIT License. See the LICENSE file for details.
