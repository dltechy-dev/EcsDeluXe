using EcsDeluXe.Entities;
using EcsDeluXe.Input.Components;
using EcsDeluXe.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace EcsDeluXe.Input.Systems;

public sealed class GamePadInputSystem : EcsCustomUpdateSystem
{
    public override void Update(EcsGame game, EntityManager entityManager, SystemManager systemManager, GameTime gameTime)
    {
        ref var gamePadInput = ref entityManager.GetRootComponent<GamePadInputComponent>();

        gamePadInput.PreviousGamePadStates[0] = gamePadInput.GamePadStates[0];
        gamePadInput.PreviousGamePadStates[1] = gamePadInput.GamePadStates[1];
        gamePadInput.PreviousGamePadStates[2] = gamePadInput.GamePadStates[2];
        gamePadInput.PreviousGamePadStates[3] = gamePadInput.GamePadStates[3];

        gamePadInput.GamePadStates[0] = GamePad.GetState(PlayerIndex.One);
        gamePadInput.GamePadStates[1] = GamePad.GetState(PlayerIndex.Two);
        gamePadInput.GamePadStates[2] = GamePad.GetState(PlayerIndex.Three);
        gamePadInput.GamePadStates[3] = GamePad.GetState(PlayerIndex.Four);
    }
}
