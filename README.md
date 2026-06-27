# EcsDeluXe

An ECS engine for C# and MonoGame, designed for performance without sacrificing Developer eXperience.

- [Installation](#installation)
- [Extension Libraries](#extension-libraries)
- [Extending EcsGame](#extending-ecsgame)
- [Creating Components](#creating-components)
- [Systems](#systems)
  - [Creating Entity Systems](#creating-entity-systems)
  - [Registering Systems](#registering-systems)
  - [Managing Systems](#managing-systems)
  - [Entity System Execution](#entity-system-execution)
  - [Organizing System Data](#organizing-system-data)
  - [Caching Spans](#caching-spans)
  - [Custom Systems](#custom-systems)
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

## Extension Libraries

EcsDeluXe is split into multiple optional packages that build on top of the core ECS engine.

| Library | Description |
|---------|-------------|
| [EcsDeluXe.Graphics2D](./EcsDeluXe.Graphics2D/README.md) | Basic 2D rendering components, systems, and utilities. |
| [EcsDeluXe.Input](./EcsDeluXe.Input/README.md) | Player input components, systems, and utilities. |

All extension libraries are completely optional.

To use an extension library, simply reference its project.

```xml
<ProjectReference Include="..\EcsDeluXe.Graphics2D\EcsDeluXe.Graphics2D.csproj" />
```

Each library has its own README describing its available components, systems, and utilities.

---

## Extending EcsGame

Games should inherit from `EcsGame` instead of MonoGame's `Game` class.

It **must** also be declared as `partial` so the source generator can generate the necessary component registration code.

```csharp
public sealed partial class Game1 : EcsGame
{
}
```

`EcsGame` exposes the following lifecycle methods for customization:

| Method | Description |
|--------|-------------|
| `Init()` | Perform one-time game initialization. |
| `Load()` | Load assets and register systems. |
| `Unload()` | Release resources before the game closes. |

Example:

```csharp
protected override void Load()
{
    // Load textures, sounds, fonts...
}
```

The MonoGame game loop is managed internally by `EcsGame`, so the standard MonoGame lifecycle methods are sealed.

Gameplay should instead be implemented using systems.

`EcsGame` also provides the following shared objects:

- `_entityManager` – Creates and manages entities.
- `_systemManager` – Registers and executes systems.
- `_spriteBatch` – Shared `SpriteBatch` for rendering.

Use these protected instances instead of creating your own.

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

## Systems

Systems contain your game's behavior.

They operate on entities, perform game logic, and produce rendering.

EcsDeluXe provides two categories of systems:

- **Entity Systems** — Automatically iterate over every entity matching a component signature.
- **Custom Systems** — Execute once per frame without automatic entity iteration.

Entity systems should be preferred whenever possible, as they encourage efficient data-oriented code.

---

### Creating Entity Systems

Entity update systems inherit from `EcsEntityUpdateSystem` and entity draw systems inherit from `EcsEntityDrawSystem`.

Specify the component types the system should process by passing them to the base constructor.

```csharp
public sealed class MovementSystem : EcsEntityUpdateSystem<MovementSystem.State>
{
    public ref struct State
    {
    }

    public MovementSystem() : base(typeof(Transform), typeof(Velocity))
    {
    }

    public override void Begin(..., ref State state)
    {
        // Runs once before entity iteration.
        // Initialize state data here.
    }

    public override void ProcessArchetypeChange(..., ref State state)
    {
        // Runs whenever the current archetype changes.
        // Useful for caching entity spans or component spans inside state.
    }

    public override void UpdateEntity(..., ref State state)
    {
        // Runs for every matching entity.
    }

    public override void End(..., ref State state)
    {
        // Runs once after entity iteration.
        // Release state resources here.
    }
}
```

If your system doesn't require per-frame state, inherit from the non-generic base class instead.

```csharp
public sealed class MovementSystem : EcsEntityUpdateSystem
{
    public MovementSystem() : base(typeof(Transform), typeof(Velocity))
    {
    }

    public override void UpdateEntity(...)
    {
        // Process matching entities.
    }
}
```

The non-generic version also provides `Begin()`, `ProcessArchetypeChange()`, and `End()` without the `State` parameter.

---

### Registering Systems

Systems are typically registered during `Load()`.

```csharp
protected override void Load()
{
    _systemManager.AddUpdateSystem<MovementSystem>();

    _systemManager.AddDrawSystem<RenderSystem>();
}
```

If a system requires constructor parameters or additional initialization, create it manually before registering it.

```csharp
protected override void Load()
{
    // If you implemented a custom constructor for your system.
    MovementSystem movementSystem = new(movementState);

    _systemManager.AddUpdateSystem(movementSystem);

    // If you implemented a custom Initialize(...) method for your system.
    // Note: The default Initialize() method will still be called by the engine automatically.
    RenderSystem renderSystem = new();
    renderSystem.Initialize(renderState);

    _systemManager.AddDrawSystem(renderSystem);
}
```

You can also specify a custom execution order.

The default execution order is **0**.

Systems execute in ascending order.

Systems sharing the same execution order execute in registration order.

```csharp
_systemManager.AddUpdateSystem<HitCheckSystem>(100);

// Runs before HitCheckSystem.
_systemManager.AddUpdateSystem<InputSystem>(-100);

// Runs before HitCheckSystem, but after InputSystem.
MovementSystem movementSystem = new(movementState);

_systemManager.AddUpdateSystem(movementSystem, 0);

// Runs directly after InputSystem since it has the same execution order.
_systemManager.AddUpdateSystem<ExitInputSystem>(-100);
```

This is useful whenever one system depends on the results of another.

For example:

1. Read player input.
2. Update movement.
3. Resolve collisions.
4. Update animations.

---

### Managing Systems

Systems can be added, removed, paused, and resumed at runtime.

```csharp
_systemManager.RemoveUpdateSystem<MovementSystem>();

_systemManager.PauseUpdateSystem<MovementSystem>();

_systemManager.ResumeUpdateSystem<MovementSystem>();
```

Entire groups of systems can also be paused or resumed.

```csharp
_systemManager.PauseAllUpdateSystems();

_systemManager.ResumeAllUpdateSystems();
```

Equivalent methods are available for draw systems.

- `RemoveDrawSystem()`
- `PauseDrawSystem()`
- `ResumeDrawSystem()`
- `PauseAllDrawSystems()`
- `ResumeAllDrawSystems()`

Paused systems remain registered but are skipped until resumed.

This is useful for temporarily disabling gameplay while leaving menus, UI, or debugging systems active.

> **Note**
>
> Adding, removing, pausing, and resuming systems are automatically synchronized by the engine.
>
> These operations can safely be requested while systems are executing and are applied at the beginning of the next frame.

---

### Entity System Execution

Entity systems execute in four stages:

```text
Begin()
    ↓
ProcessArchetypeChange()
    ↓
UpdateEntity() / DrawEntity()
    ↓
End()
```

| Stage | Typical Use |
|-------|-------------|
| **Begin** | Read global state and initialize per-frame data. |
| **ProcessArchetypeChange** | Cache entity spans and component spans for the current archetype. |
| **UpdateEntity / DrawEntity** | Process every matching entity. |
| **End** | Perform work that should happen once after entity iteration. |

---

### Organizing System Data

Entity systems naturally separate data into three lifetimes.

| Lifetime | Store It In |
|----------|-------------|
| Persistent between frames | System instance fields |
| Temporary for one execution | `TState` |
| Temporary for one entity | Local variables |

`TState` may be declared as a `ref struct`, allowing it to safely store `Span<T>` values without heap allocations.

It is commonly used to cache:

- Entity spans
- Component spans
- Input state
- Viewport information
- Frequently reused values

```csharp
public sealed class System : EcsEntityUpdateSystem<System.State>
{
    // Persistent state
    // Persistent data usually belongs in components.
    // System fields are best reserved for data that doesn't naturally
    // belong to an entity, such as counters, random generators,
    // or cached entity references.
    private int _frameNumber = 0;

    public ref struct State
    {
        // Per-frame state
        // Think of its variables as the ones outside the entity iteration loop.
        // Its instance exists only while the system is executing.
        public bool IsLeftClickPressed;

        public Span<Entity> Entities;

        public Span<Transform> Transforms;
        public Span<Velocity> Velocities;
    }

    public override void UpdateEntity(..., Archetype archetype, int archetypeEntityIndex, ref State state)
    {
        // Per-entity state
        // These reset for every entity unlike the ones above.
        ref var entity = ref state.Entities[archetypeEntityIndex];

        ref var transform = ref state.Transforms[archetypeEntityIndex];
        ref var velocity = ref state.Velocities[archetypeEntityIndex];
    }
}
```

As a general guideline:

- Components store game state.
- System fields store persistent system state.
- `TState` stores temporary per-frame state.
- Local variables store temporary per-entity state.

---

### Caching Spans

When processing a new archetype, cache entity spans and component spans once before iterating its entities.

```csharp
public override void ProcessArchetypeChange(...)
{
    state.Entities = archetype.GetEntitySpan();

    state.Transforms = archetype.GetComponentSpan<Transform>();
    state.Velocities = archetype.GetComponentSpan<Velocity>();
}
```

This avoids repeatedly looking up component storage while processing every entity.

---

### Custom Systems

Custom update systems inherit from `EcsCustomUpdateSystem` and custom draw systems inherit from `EcsCustomDrawSystem`.

Unlike entity systems, they execute once per frame without automatically iterating entities.

```csharp
public sealed class CameraSystem : EcsCustomUpdateSystem
{
    public override void Update(...)
    {
        // Custom update logic.
    }
}
```

Use custom systems for logic that:

- Doesn't naturally operate on groups of entities.
- Operates on specific entities.
- Requires a specialized execution flow.

> **Recommendation**
>
> Prefer entity systems for most gameplay logic.
>
> They automatically iterate matching entities and encourage efficient data-oriented code.
>
> Reserve custom systems for cases where automatic entity iteration is unnecessary or a specialized execution flow is required.

---

## Deferred Entity Operations

EcsDeluXe defers structural entity changes by default.

Creating entities, destroying entities, adding components, and removing components are automatically queued and processed at the beginning of the next frame.

This allows systems to safely modify entities while other systems, or even themselves, are iterating over entities.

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
