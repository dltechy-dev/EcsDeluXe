# EcsDeluXe

An ECS engine for C# and MonoGame, designed for performance without sacrificing Developer eXperience.

- [Installation](#installation)
- [Extending EcsGame](#extending-ecsgame)
- [Creating Components](#creating-components)
- [Deferred Entity Operations](#deferred-entity-operations)
  - [Custom Deferred Actions](#custom-deferred-actions)
- [Working with Entities](#working-with-entities)
  - [Creating an Entity](#creating-an-entity)
  - [Accessing Components](#accessing-components)
  - [Checking for Components](#checking-for-components)
  - [Adding Components](#adding-components)
  - [Removing Components](#removing-components)
  - [Destroying an Entity](#destroying-an-entity)
- [Root Components](#root-components)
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

`EcsGame` also provides a protected `_entityManager` field for creating and managing entities.

It is initialized automatically during `Initialize()`, so it is safe to use in `LoadContent()`, `Update()`, `Draw()`, and any methods called after initialization.

You should use this instance instead of creating your own `EntityManager`.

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

## Deferred Entity Operations

EcsDeluXe defers structural entity changes by default.

Creating entities, destroying entities, adding components, and removing components are automatically queued and processed at the beginning of the next frame.

This allows you to safely modify entities without worrying about invalidating ongoing processing.

The deferred methods are the recommended API for most gameplay code.

| Deferred | Immediate |
|----------|-----------|
| `Create()` | `CreateImmediate()` |
| `AddComponents()` | `AddComponentsImmediate()` |
| `RemoveComponents()` | `RemoveComponentsImmediate()` |
| `Unload()` | `UnloadImmediate()` |

The `*Immediate()` methods are intended for initialization or advanced scenarios where you explicitly require the structural change to happen immediately.

> **Note**
>
> Deferred entity operations are processed automatically by the engine at the beginning of each frame.
>
> You do not need to process them manually.

---

### Custom Deferred Actions

If you implement your own structural operations, you can synchronize them with the engine by queueing a custom deferred action.

```csharp
_entityManager.QueueDeferredAction(
    entity,
    (entityManager, entity) =>
    {
        // Custom structural change.
    }
);
```

This is useful when building higher-level APIs that should follow the same deferred behavior as the engine's built-in operations.

---

## Working with Entities

Entities are lightweight identifiers that store behavior through components.

---

### Creating an Entity

Create an entity by specifying the component types it should contain.

```csharp
Entity entity = _entityManager.Create(
    typeof(Transform),
    typeof(Player)
);
```

An optional initialization callback can be provided.

```csharp
Entity entity = _entityManager.Create(
    (entityManager, entity) =>
    {
        ref var transform = ref entityManager.GetComponent<Transform>(entity);

        transform.Position = new Vector2(100, 100);
    },
    typeof(Transform)
);
```

The callback executes immediately after the entity is created, making it the recommended place to initialize newly created components.

> **Tip**
>
> If the callback doesn't capture local variables, consider declaring the lambda as `static` to avoid creating a closure.

> **Note**
>
> Deferred entities are not available until deferred operations have been processed.
>
> Use `CreateImmediate()` only when the entity must exist immediately.

---

### Accessing Components

Retrieve components by reference to modify them directly.

```csharp
ref var transform = ref _entityManager.GetComponent<Transform>(entity);

transform.Position += new Vector2(10, 0);
```

---

### Checking for Components

```csharp
if (_entityManager.HasComponent<Transform>(entity))
{
    // ...
}
```

---

### Adding Components

Add one or more components to an existing entity.

```csharp
_entityManager.AddComponents(
    entity,
    typeof(Health)
);
```

Like entity creation, an optional initialization callback may be supplied to initialize the newly added components.

```csharp
_entityManager.AddComponents(
    entity,
    (entityManager, entity) =>
    {
        ref var health = ref scene.EntityManager.GetComponent<Health>(entity);

        health.Value = 100;
    },
    typeof(Health)
);
```

---

### Removing Components

Remove one or more components from an entity.

```csharp
_entityManager.RemoveComponents(
    entity,
    typeof(Health)
);
```

An optional cleanup callback can be executed before the components are removed.

```csharp
_entityManager.RemoveComponents(
    entity,
    (entityManager, entity) =>
    {
        // Cleanup before removal.
    },
    typeof(Health)
);
```

---

### Destroying an Entity

Unload an entity when it is no longer needed.

```csharp
_entityManager.Unload(entity);
```

An optional cleanup callback can be executed before the entity is destroyed.

```csharp
_entityManager.Unload(
    entity,
    (entityManager, entity) =>
    {
        // Cleanup before destruction.
    }
);
```

---

## Root Components

Every `EntityManager` contains a built-in **root entity** that exists for the lifetime of the manager.

Root components are useful for storing global or singleton-style data that doesn't naturally belong to a regular entity.

Common examples include:

- Game settings
- Save data
- Input state
- Camera state
- Debug state

The root helper methods behave exactly like their entity-based counterparts, except the `Entity` parameter is omitted because they always operate on the manager's root entity.

| Entity Method | Root Helper |
|---------------|-------------|
| `AddComponents(entity, ...)` | `AddRootComponents(...)` |
| `HasComponent<T>(entity)` | `HasRootComponent<T>()` |
| `GetComponent<T>(entity)` | `GetRootComponent<T>()` |
| `RemoveComponents(entity, ...)` | `RemoveRootComponents(...)` |
| `*ComponentsImmediate(entity, ...)` | `*RootComponentsImmediate(...)` |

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
