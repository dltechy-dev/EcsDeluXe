# EcsDeluXe.Graphics2D

Basic 2D rendering components, systems, and utilities for EcsDeluXe.

- [Quick Start](#quick-start)
- [Components](#components)
  - [Drawable2DComponent](#drawable2dcomponent)
  - [LocalTransform2DComponent](#localtransform2dcomponent)
  - [WorldTransform2DComponent](#worldtransform2dcomponent)
  - [Hierarchy2DComponent](#hierarchy2dcomponent)
- [Entity Hierarchy](#entity-hierarchy)
- [Render Layers](#render-layers)
  - [Changing Layers](#changing-layers)
- [Systems](#systems)
  - [ScreenClearSystem](#screenclearsystem)
  - [Render2DSystem](#render2dsystem)
- [Creating a Renderable Entity](#creating-a-renderable-entity)
- [ShapeTexture2DFactory](#shapetexture2dfactory)

---

## Quick Start

Initialize the transform utility and register the provided draw systems in your scene's `Load()` method.

```csharp
protected override void Load()
{
    Transform2DUtility.Initialize(this);

    // Optional: Clears the screen before rendering.
    ScreenClearSystem screenClearSystem = new(Color.CornflowerBlue);

    SystemManager.AddDrawSystem(screenClearSystem);

    // Optional: Automatically renders all 2D entities.
    SystemManager.AddDrawSystem<Render2DSystem>();
}
```

`ScreenClearSystem` and `Render2DSystem` are independent.

You may use either one, both, or replace them entirely with your own custom draw systems.

---

## Components

### Drawable2DComponent

Stores an entity's rendering information.

| Field | Description |
|------|-------------|
| `Texture2D` | Texture to render. |
| `Color` | Tint color. |

```csharp
public struct Drawable2DComponent : IEcsComponent
{
    public Texture2D Texture2D;
    public Color Color;
}
```

---

### LocalTransform2DComponent

Stores an entity's local transform.

| Field | Description |
|------|-------------|
| `ParentAnchor` | Anchor point used when attached to a parent. |
| `Position` | Position relative to the parent. |
| `Origin` | Origin used for rotation and scaling. |
| `Scale` | Scale multiplier. |
| `Rotation` | Rotation in radians. |

```csharp
public struct LocalTransform2DComponent : IEcsComponent
{
    public EcsGlobals.Sides ParentAnchor;
    public Vector2 Position;
    public Vector2 Origin;
    public Vector2 Scale;
    public float Rotation;
}
```

Modify this component to move, rotate, or scale an entity.

---

### WorldTransform2DComponent

Stores an entity's computed world transform.

| Field | Description |
|------|-------------|
| `Position` | World position. |
| `Origin` | World origin. |
| `Scale` | World scale. |
| `Rotation` | World rotation. |

`WorldTransform2DComponent` is maintained automatically by `Transform2DUtility`.

`WorldTransform2DComponent` should not be modified directly.

Use `LocalTransform2DComponent` to change an entity's transform, and `ResolveWorldTransform()` when the computed world transform is needed.

```csharp
ref var worldTransform = ref Transform2DUtility.ResolveWorldTransform(
    this,
    entity
);
```

---

### Hierarchy2DComponent

Stores an entity's parent-child relationships.

This component is managed automatically when using `Transform2DUtility`.

---

## Entity Hierarchy

`Transform2DUtility` supports parent-child relationships between entities.

Assign a parent using:

```csharp
Transform2DUtility.SetParent(
    this,
    childEntity,
    parentEntity
);
```

Remove the parent using:

```csharp
Transform2DUtility.UnsetParent(
    this,
    childEntity
);
```

Child entities automatically inherit their parent's:

- Position
- Rotation
- Scale

Changes to local transforms automatically update world transforms when needed.

---

## Render Layers

`Render2DLayersUtility` manages the rendering order of 2D entities.

During initialization it automatically:

- Tracks entities containing both `Drawable2DComponent` and `WorldTransform2DComponent`.
- Assigns new renderable entities to render layer `0`.

Entities remain in their assigned layer until changed or unloaded.

Initialize the automatic transform handling by calling `Transform2DUtility.Initialize(this)` inside your scene's `Load()` method.

It should be initialized before any entities are created so required components can be automatically added to relevant entities.

```csharp
protected override void Load()
{
    Transform2DUtility.Initialize(this);

    // Create entities here.
}
```

---

### Changing Layers

Assign an entity to a render layer.

```csharp
Render2DLayersUtility.SetLayer(
    this,
    entity,
    10
);
```

Lower numbered layers are rendered first.

Higher numbered layers are rendered later.

Layer IDs may be any integer value.

Entities within the same layer are rendered in the order they were added.

You can also retrieve an entity's current layer.

```csharp
int? layer = Render2DLayersUtility.GetLayerId(
    this,
    entity
);
```

---

## Systems

### ScreenClearSystem

Clears the back buffer before rendering.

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

### Render2DSystem

Automatically renders every entity containing both:

- `Drawable2DComponent`
- `WorldTransform2DComponent`

```csharp
SystemManager.AddDrawSystem<Render2DSystem>();
```

`Render2DSystem` performs the following steps to provide a ready-to-use rendering pipeline for most 2D games:

1. Begins a `SpriteBatch`.
2. Draws every tracked entity in render layer order.
3. Ends the `SpriteBatch`.

If you require a different rendering pipeline, simply omit this system and register your own draw system instead.

---

## Creating a Renderable Entity

Create an entity containing both graphics components.

```csharp
EntityManager.Create(
    (scene, entity) =>
    {
        ref var drawable = ref scene.EntityManager.GetComponent<Drawable2DComponent>(entity);

        drawable.Texture2D = texture;

        ref var transform = ref scene.EntityManager.GetComponent<LocalTransform2DComponent>(entity);

        transform.Position = new Vector2(100, 100);
    },
    typeof(Drawable2DComponent),
    typeof(LocalTransform2DComponent)
);
```

Once deferred entity operations have been processed, the entity is automatically added to render layer `0` and rendered by `Render2DSystem`.

`WorldTransform2DComponent` and `Hierarchy2DComponent` are automatically added to entities containing both `Drawable2DComponent` and `LocalTransform2DComponent`.

---

## ShapeTexture2DFactory

`ShapeTexture2DFactory` provides helper methods for generating simple textures at runtime.

Available methods include:

- `CreateRectangle()`
- `CreateRectangleWithBorder()`
- `CreateRoundedRectangle()`
- `CreateCircle()`
- `CreateCircle()` (outlined)

Example:

```csharp
Texture2D texture = ShapeTexture2DFactory.CreateRectangle(
    this,
    64,
    64,
    Color.Red
);
```

These helpers are useful for prototyping, debugging, UI elements, and simple games without requiring external image assets.
