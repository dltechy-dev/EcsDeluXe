using EcsDeluXe.Entities;
using EcsDeluXe.Input.Components;
using EcsDeluXe.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace EcsDeluXe.Input.Systems;

public sealed class MouseInputSystem : EcsCustomUpdateSystem
{
    public override void Update(EcsGame game, EntityManager entityManager, SystemManager systemManager, GameTime gameTime)
    {
        ref var mouseInput = ref entityManager.GetRootComponent<MouseInputComponent>();

        mouseInput.PreviousMouseState = mouseInput.MouseState;
        mouseInput.PreviousMouseDelta = mouseInput.MouseDelta;

        mouseInput.MouseState = Mouse.GetState();
        mouseInput.MouseDelta = (mouseInput.MouseState.Position - mouseInput.PreviousMouseState.Position).ToVector2();
    }
}
