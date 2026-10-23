using EcsDeluXe.Extensions.Input.Components;
using EcsDeluXe.Scenes;
using EcsDeluXe.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace EcsDeluXe.Extensions.Input.Systems;

public sealed class KeyboardInputSystem : EcsUpdateSystem
{
    public override void Update(EcsScene scene, GameTime gameTime)
    {
        ref var keyboardInput = ref EcsScene.Global.EntityManager.GetRootComponent<KeyboardInputComponent>();

        keyboardInput.PreviousKeyboardState = keyboardInput.KeyboardState;

        if (!scene.Game.IsActive)
        {
            return;
        }

        keyboardInput.KeyboardState = Keyboard.GetState();
    }
}
