# EcsDeluXe

An ECS engine for C# and MonoGame, designed for performance without sacrificing Developer eXperience.

- [Installation](#installation)
- [Extension Libraries](#extension-libraries)
- [Extending EcsGame](#extending-ecsgame)
- [Scenes](#scenes)
  - [Creating a Scene](#creating-a-scene)
  - [Unloading a Scene](#unloading-a-scene)
  - [Scene Properties](#scene-properties)
  - [Loading Scenes](#loading-scenes)
  - [Additive Scenes](#additive-scenes)
  - [Persistent Scenes](#persistent-scenes)
  - [Scene Order](#scene-order)
  - [Managing Scenes](#managing-scenes)
  - [Global Scene](#global-scene)
- [Creating Components](#creating-components)
- [Systems](#systems)
  - [Creating Entity Systems](#creating-entity-systems)
  - [Registering Systems](#registering-systems)
  - [Managing Systems](#managing-systems)
  - [Entity System Execution](#entity-system-execution)
  - [Organizing System Data](#organizing-system-data)
  - [Caching Spans](#caching-spans)
  - [Custom Systems](#custom-systems)
  - [Screen Clearing](#screen-clearing)
- [Events](#events)
  - [Creating Events](#creating-events)
  - [Listening for Events](#listening-for-events)
  - [Triggering Events](#triggering-events)
  - [Global Events](#global-events)
  - [Built-in Lifecycle Events](#built-in-lifecycle-events)
  - [Recommendation](#recommendation)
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
- [Global Root Components](#global-root-components)
- [Optional DLL Patcher](#optional-dll-patcher)
- [Acknowledgements](#acknowledgements)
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
| `Load()` | Load assets shared across scenes. |
| `LoadInitialScenes()` | Load the game's starting scenes. |
| `Unload()` | Release resources before the game closes. |

Example:

```csharp
protected override void Load()
{
    // Load textures, sounds, fonts...
}

protected override void LoadInitialScenes()
{
    LoadScene<GameplayScene>();
}
```

The MonoGame game loop is managed internally by `EcsGame`, so the standard MonoGame lifecycle methods are sealed.

Gameplay should instead be implemented using scenes and systems.

---

## Scenes

Scenes organize your game's entities, systems, and event handlers.

Each scene owns its own `EntityManager`, `SystemManager`, and `EventManager`, allowing different parts of your game to remain isolated from one another.

Typical uses include:

- Gameplay
- Main menu
- Pause menu
- Loading screen
- HUD
- Debug overlays

---

### Creating a Scene

Scenes inherit from `EcsScene`.

Override `Load()` to initialize the scene.

```csharp
public sealed class GameplayScene : EcsScene
{
    protected override void Load()
    {
        SystemManager.AddUpdateSystem<MovementSystem>();
        SystemManager.AddDrawSystem<RenderSystem>();

        EventManager.AddEventHandler<DamageEvent>(OnDamage);

        EntityManager.Create(
            typeof(Player),
            typeof(Transform));
    }
}
```

`EcsScene` automatically creates the scene's `EntityManager`, `SystemManager`, and `EventManager`.

Use these properties instead of creating your own managers.

---

### Unloading a Scene

Override `Unload()` to release any resources or state owned by the scene.

```csharp
public sealed class GameplayScene : EcsScene
{
    protected override void Unload()
    {
        // Cleanup scene-owned resources.
    }
}
```

`Unload()` is called automatically by the engine before the scene is destroyed.

> **Important**
>
> `Unload()` should undo any changes the scene made outside of itself.
>
> This includes removing global root components, unregistering global event handlers, stopping background tasks, or releasing other resources that outlive the scene.
>
> Resources owned entirely by the scene's `EntityManager`, `SystemManager`, and `EventManager` are cleaned up automatically by the engine.

---

### Scene Properties

Every scene exposes several commonly used properties.

| Property | Description |
|----------|-------------|
| `Game` | The owning `EcsGame` instance. |
| `TotalGameTime` | The current total game time. |
| `EntityManager` | Manages the scene's entities. |
| `SystemManager` | Manages the scene's systems. |
| `EventManager` | Manages the scene's events. |

`Game`, `EntityManager`, `SystemManager`, and `EventManager` are automatically initialized by the engine before `Load()` is called.

`TotalGameTime` is automatically updated when the scene is loaded and also before each update and draw pass.

---

### Loading Scenes

Scenes are loaded from the `LoadInitialScenes()` method of `EcsGame` or at any time to change scenes.

```csharp
protected override void LoadInitialScenes()
{
    LoadScene<GameplayScene>();
}
```

You can also create scenes manually at runtime.

```csharp
LoadScene(new GameplayScene());
```

Or provide a custom name.

```csharp
LoadScene(
    "Level1",
    new GameplayScene()
);
```

The default scene name is just its compiled type name: `nameof(T)`

> **Note**
>
> The engine only allows one scene of a given name to be loaded at the same time.
>
> If you need multiple versions of a specific scene type to be loaded at once, give them custom names.

---

### Additive Scenes

By default, loading a scene unloads every existing non-persistent scene.

To keep existing scenes active, load the new scene additively.

```csharp
LoadScene<PauseMenuScene>(
    isAdditive: true
);
```

This is useful for:

- Pause menus
- HUDs
- Loading overlays
- Debug tools

---

### Persistent Scenes

Persistent scenes survive non-additive scene changes.

```csharp
LoadScene<HudScene>(
    isAdditive: true,
    isPersistent: true
);
```

Persistent scenes are useful for functionality that should remain active throughout the game, such as:

- HUD
- Background music
- Analytics
- Debug overlays

---

### Scene Order

Scenes update and draw in their current order.

A scene can be inserted before another scene when loading.

By default, scenes are added at the end of existing scenes.

```csharp
LoadScene<PauseMenuScene>(
    isAdditive: true,
    insertBeforeSceneName: nameof(GameplayScene)
);
```

Existing scenes can also be reordered later.

```csharp
MoveScene<PauseMenuScene, GameplayScene>();
// or
MoveScene(nameof(PauseMenuScene), nameof(GameplayScene);

MoveSceneToEnd<PauseMenuScene>();
// or
MoveScene(nameof(PauseMenuScene), null);
```

This allows overlays, UI, and gameplay scenes to execute in the desired order.

---

### Managing Scenes

Useful helper methods are available for querying and retrieving scenes.

```csharp
if (HasScene<GameplayScene>())
{
    var gameplay = GetScene<GameplayScene>();

    var menu2 = (PauseMenuScene)GetScene("Menu2")
}
```

Scenes can also be unloaded.

```csharp
UnloadScene<GameplayScene>();
```

> **Note**
>
> Scene loading, unloading, and reordering are automatically synchronized by the engine.
>
> These operations can safely be requested while scenes are executing and are applied at the beginning of the next frame.

---

### Global Scene

EcsDeluXe also provides a global scene through `EcsScene.Global`.

The global scene exposes its own `EntityManager`, `SystemManager`, and `EventManager` for data and systems that are shared across every scene.

For example:

```csharp
EcsScene.Global.EntityManager.AddRootComponents(
    typeof(GameSettings)
);

ref var gameSettings = ref EcsScene.Global.EntityManager.GetRootComponent<GameSettings>();
```

Most games only interact with the current scene.

The global scene is primarily intended for engine-wide state that should exist independently of any particular scene.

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

Systems are typically registered during a scene's `Load()` method.

```csharp
protected override void Load()
{
    SystemManager.AddUpdateSystem<MovementSystem>();

    SystemManager.AddDrawSystem<RenderSystem>();
}
```

If a system requires constructor parameters or additional initialization, create it manually before registering it.

```csharp
protected override void Load()
{
    // If you implemented a custom constructor for your system.
    MovementSystem movementSystem = new(movementState);

    SystemManager.AddUpdateSystem(movementSystem);

    // If you implemented a custom Initialize(...) method for your system.
    // Note: The default Initialize() method will still be called by the engine automatically.
    RenderSystem renderSystem = new();
    renderSystem.Initialize(renderState);

    SystemManager.AddDrawSystem(renderSystem);
}
```

You can also specify a custom execution order.

The default execution order is **0**.

Systems execute in ascending order.

Systems sharing the same execution order execute in registration order.

```csharp
SystemManager.AddUpdateSystem<HitCheckSystem>(100);

// Runs before HitCheckSystem.
SystemManager.AddUpdateSystem<InputSystem>(-100);

// Runs before HitCheckSystem, but after InputSystem.
MovementSystem movementSystem = new(movementState);

SystemManager.AddUpdateSystem(movementSystem, 0);

// Runs directly after InputSystem since it has the same execution order.
SystemManager.AddUpdateSystem<ExitInputSystem>(-100);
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
SystemManager.RemoveUpdateSystem<MovementSystem>();

SystemManager.PauseUpdateSystem<MovementSystem>();

SystemManager.ResumeUpdateSystem<MovementSystem>();
```

Entire groups of systems can also be paused or resumed.

```csharp
SystemManager.PauseAllUpdateSystems();

SystemManager.ResumeAllUpdateSystems();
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
    // Persistent gameplay state generally belongs in components.
    // System fields are best reserved for state that doesn't naturally belong
    // to an entity, such as counters, random generators, or cached references.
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
public override void ProcessArchetypeChange(EcsScene scene, Archetype archetype, ref State state)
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

### Screen Clearing

Unlike MonoGame's default template, EcsDeluXe does **not** automatically clear the screen every frame. This gives you complete control over your rendering pipeline.

If your game should clear the screen before drawing, register `ScreenClearSystem` as the **first** draw system.

```csharp
ScreenClearSystem screenClearSystem = new(Color.CornflowerBlue);
SystemManager.AddDrawSystem(screenClearSystem);

// Or in a single line
SystemManager.AddDrawSystem(new ScreenClearSystem(Color.CornflowerBlue));
```

Games that fully overwrite the back buffer every frame may choose not to register this system.

---

## Events

Events allow different parts of your game to communicate without directly depending on one another.

Each scene owns its own `EventManager`.

A global event manager is also available through `EcsScene.Global.EventManager` for communication that spans multiple scenes.

Events are scoped to the `EventManager` that triggers them, including the one in the global scene.

---

### Creating Events

Events are plain C# structs that implement `IEcsEvent`.

```csharp
public readonly struct DamageEvent : IEcsEvent
{
    public readonly int Amount;

    public DamageEvent(int amount)
    {
        Amount = amount;
    }
}
```

Like components, events should only contain data.

Behavior belongs in event handlers.

---

### Listening for Events

Register an event handler with the scene's `EventManager`.

```csharp
protected override void Load()
{
    EventManager.AddEventHandler<DamageEvent>(OnDamage);
}

private void OnDamage(EcsScene scene, Entity senderEntity, DamageEvent eventData)
{
    // Respond to the event.
}
```

Handlers may be added or removed at any time.

The engine automatically synchronizes these changes while events are being dispatched.

---

### Triggering Events

Trigger an event through the same `EventManager` that owns the handlers you want to notify.

```csharp
EventManager.TriggerEvent(
    entity,
    new DamageEvent(25)
);
```

The `senderEntity` parameter identifies the entity that raised the event.

Pass `null` if the event is not associated with a particular entity.

```csharp
EventManager.TriggerEvent(null, new DamageEvent(25));
```

If the event doesn't contain any data, you can omit the event instance entirely.

```csharp
EventManager.TriggerEvent<JumpEvent>(entity);
```

---

### Global Events

Events triggered through a scene's `EventManager` are only received by handlers registered with that same scene.

For communication between scenes, use the global event manager.

Like regular event managers, the global event manager's handlers only receive events triggered through it.

```csharp
protected override void Load()
{
    EcsScene.Global.EventManager.AddEventHandler<GameSettingsChangedEvent>(OnGameSettingsChanged);
}

protected override void Unload()
{
    EcsScene.Global.EventManager.RemoveEventHandler<GameSettingsChangedEvent>(OnGameSettingsChanged);
}
```

```csharp
EcsScene.Global.EventManager.TriggerEvent(null, new GameSettingsChangedEvent(...));
```

> **Important**
>
> Handlers registered with the global event manager are not automatically removed when a scene unloads.
>
> If a scene registers global event handlers, it is responsible for unregistering them during `Unload()`.

---

### Built-in Lifecycle Events

The engine automatically raises several events describing scene and entity lifecycle changes.

| Event | Triggered When | Scope |
|-------|----------------|-------|
| `SceneLoadEvent` | A scene is loaded. | `Global` |
| `SceneUnloadEvent` | A scene is unloaded. | `Global` |
| `EntityCreateEvent` | An entity is created. | Scene |
| `EntityUnloadEvent` | An entity is unloaded. | Scene |
| `ComponentsAddEvent` | Components are added to an entity. | Scene |
| `ComponentsRemoveEvent` | Components are removed from an entity. | Scene |

These events make it easy for extension libraries and gameplay systems to react to structural changes without modifying the engine.

---

### Recommendation

Use systems for behavior that runs every frame.

Use events to notify other parts of your game when something has happened, such as:

- An entity being created.
- Components being added or removed.
- A gameplay action occurring.
- A scene loading or unloading.

Events are best suited for decoupling systems that would otherwise need direct knowledge of one another.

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
EntityManager.QueueDeferredAction(
    entity,
    (scene, entity) =>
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
Entity entity = EntityManager.Create(
    typeof(Transform),
    typeof(Player)
);
```

An optional initialization callback can be provided.

```csharp
Entity entity = EntityManager.Create(
    (scene, entity) =>
    {
        ref var transform = ref scene.EntityManager.GetComponent<Transform>(entity);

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
ref var transform = ref EntityManager.GetComponent<Transform>(entity);

transform.Position += new Vector2(10, 0);
```

---

### Checking for Components

```csharp
if (EntityManager.HasComponent<Transform>(entity))
{
    // ...
}
```

---

### Adding Components

Add one or more components to an existing entity.

```csharp
EntityManager.AddComponents(
    entity,
    typeof(Health)
);
```

Like entity creation, an optional initialization callback may be supplied to initialize the newly added components.

```csharp
EntityManager.AddComponents(
    entity,
    (scene, entity) =>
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
EntityManager.RemoveComponents(
    entity,
    typeof(Health)
);
```

An optional cleanup callback can be executed before the components are removed.

```csharp
EntityManager.RemoveComponents(
    entity,
    (scene, entity) =>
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
EntityManager.Unload(entity);
```

An optional cleanup callback can be executed before the entity is destroyed.

```csharp
EntityManager.Unload(
    entity,
    (scene, entity) =>
    {
        // Cleanup before destruction.
    }
);
```

---

## Root Components

Every `EntityManager` contains a built-in **root entity** that exists for the lifetime of the manager.

Root components are useful for storing singleton-style data that doesn't naturally belong to a regular entity.

Common examples include:

- Camera state
- Scene settings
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

## Global Root Components

The global scene also has its own root entity.

Components added to the global scene's root entity remain available regardless of which scenes are currently loaded.

```csharp
EcsScene.Global.EntityManager.AddRootComponents(
    typeof(GameSettings)
);

ref GameSettings settings = ref EcsScene.Global.EntityManager.GetRootComponent<GameSettings>();
```

Global root components are useful for data that should be shared across the entire game.

Common examples include:

- Game settings
- Save data
- Audio settings
- Analytics
- Global debug settings

---

## Optional DLL Patcher

By default, EcsDeluXe supports up to **1,024 component types**.

For most projects, no additional configuration is required.

If your project requires significantly fewer or more component types, you can optionally reference `EcsDeluXe.DllPatcher`.

```xml
<ItemGroup>
  <ProjectReference Include="..\EcsDeluXe\EcsDeluXe.DllPatcher\EcsDeluXe.DllPatcher.csproj" ReferenceOutputAssembly="false" />
</ItemGroup>
<PropertyGroup>
  <PatcherExe>..\EcsDeluXe\EcsDeluXe.DllPatcher\bin\$(Configuration)\net10.0\EcsDeluXe.DllPatcher.exe</PatcherExe>
</PropertyGroup>
<Target Name="PatchComponentSignature" AfterTargets="Build">
  <Exec Command="&quot;$(PatcherExe)&quot; &quot;$(TargetDir)\&quot; &quot;$(MSBuildProjectName).dll&quot;" />
</Target>
```

The patcher automatically adjusts the internal component signature block size based on the number of registered components in your project.

Using a smaller block size can reduce memory usage, while a larger block size allows additional component types beyond the default capacity.

---

## Acknowledgements

EcsDeluXe is built on top of several excellent open source projects:

| Name | Description |
|------|-------------|
| [MonoGame](https://github.com/MonoGame/MonoGame) | Cross-platform game framework. |
| [FontStashSharp](https://github.com/rds1983/FontStashSharp) | High-performance text rendering library for multiple C# game frameworks. |

---

## License

This project is licensed under the MIT License. See the LICENSE file for details.
