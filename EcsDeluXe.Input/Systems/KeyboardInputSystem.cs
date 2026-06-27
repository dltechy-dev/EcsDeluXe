using EcsDeluXe.Input.Components;
using EcsDeluXe.Scenes;
using EcsDeluXe.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace EcsDeluXe.Input.Systems;

public sealed class KeyboardInputSystem : EcsCustomUpdateSystem
{
    public override void Update(EcsScene scene, GameTime gameTime)
    {
        ref var keyboardInput = ref EcsScene.Global.EntityManager.GetRootComponent<KeyboardInputComponent>();

        keyboardInput.PreviousKeyboardState = keyboardInput.KeyboardState;

        keyboardInput.KeyboardState = Keyboard.GetState();
    }
}
