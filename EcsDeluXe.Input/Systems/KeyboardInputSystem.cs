using EcsDeluXe.Entities;
using EcsDeluXe.Input.Components;
using EcsDeluXe.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace EcsDeluXe.Input.Systems;

public sealed class KeyboardInputSystem : EcsCustomUpdateSystem
{
    public override void Update(EcsGame game, EntityManager entityManager, SystemManager systemManager, GameTime gameTime)
    {
        ref var keyboardInput = ref entityManager.GetRootComponent<KeyboardInputComponent>();

        keyboardInput.PreviousKeyboardState = keyboardInput.KeyboardState;

        keyboardInput.KeyboardState = Keyboard.GetState();
    }
}
