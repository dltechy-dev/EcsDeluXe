using EcsDeluXe.Archetypes;
using EcsDeluXe.Components;
using EcsDeluXe.Entities;
using EcsDeluXe.Extensions.Input.Components;
using EcsDeluXe.Extensions.Input.Utilities;
using EcsDeluXe.Extensions.Ui.Components;
using EcsDeluXe.Extensions.Ui.Events;
using EcsDeluXe.Extensions.Ui.Utilities;
using EcsDeluXe.Scenes;
using EcsDeluXe.Systems;
using Microsoft.Xna.Framework;
using System.Collections.Generic;

namespace EcsDeluXe.Extensions.Ui.Systems;

public sealed class ButtonSystem : EcsUpdateSystem
{
    private readonly ComponentSignature _requestedSignatureMask = new(typeof(ButtonComponent));

    private Entity _capturedEntity;

    public override void Update(EcsScene scene, GameTime gameTime)
    {
        ref var mouseInput = ref EcsScene.Global.EntityManager.GetRootComponent<MouseInputComponent>();

        List<Archetype> archetypes = scene.EntityManager.GetArchetypes(_requestedSignatureMask);

        for (int archetypeIndex = 0; archetypeIndex < archetypes.Count; archetypeIndex++)
        {
            Archetype archetype = archetypes[archetypeIndex];

            for (int entityIndex = 0; entityIndex < archetype.EntityCount; entityIndex++)
            {
                Entity entity = archetype[entityIndex];

                ref ButtonComponent button = ref scene.EntityManager.GetComponent<ButtonComponent>(entity);

                ProcessButtonHover(scene, entity, ref mouseInput, ref button);
                ProcessButtonPress(scene, entity, ref mouseInput, ref button);
                ProcessButtonState(scene, entity, ref button);
            }
        }

        ProcessButtonRelease(scene, ref mouseInput);
    }

    private void ProcessButtonHover(EcsScene scene, Entity entity, ref MouseInputComponent mouseInput, ref ButtonComponent button)
    {
        if (!button.IsEnabled)
        {
            return;
        }

        if (_capturedEntity != null && _capturedEntity != entity)
        {
            return;
        }

        bool isHovering = InputUtility.IsMouseInArea(ref mouseInput, ButtonUtility.GetBounds(scene, entity));
        if (isHovering == button.IsMouseHovering)
        {
            return;
        }

        button.IsMouseHovering = isHovering;

        if (isHovering)
        {
            scene.EventManager.TriggerEvent<ButtonEnterEvent>(entity);
        }
        else
        {
            scene.EventManager.TriggerEvent<ButtonExitEvent>(entity);
        }
    }

    private void ProcessButtonPress(EcsScene scene, Entity entity, ref MouseInputComponent mouseInput, ref ButtonComponent button)
    {
        if (!button.IsEnabled)
        {
            return;
        }

        if (_capturedEntity != null && _capturedEntity != entity)
        {
            return;
        }

        if (!InputUtility.IsMouseButtonPressed(ref mouseInput, InputUtility.MouseButton.Left, ButtonUtility.GetBounds(scene, entity)))
        {
            return;
        }

        _capturedEntity = entity;

        scene.EventManager.TriggerEvent(entity, new ButtonPressEvent());
    }

    private void ProcessButtonRelease(EcsScene scene, ref MouseInputComponent mouseInput)
    {
        if (_capturedEntity == null)
        {
            return;
        }

        if (!InputUtility.IsMouseButtonReleased(ref mouseInput, InputUtility.MouseButton.Left))
        {
            return;
        }

        if (InputUtility.IsMouseInArea(ref mouseInput, ButtonUtility.GetBounds(scene, _capturedEntity)))
        {
            scene.EventManager.TriggerEvent(_capturedEntity, new ButtonReleaseEvent());
        }
        else
        {
            scene.EventManager.TriggerEvent(_capturedEntity, new ButtonReleaseOutsideEvent());
        }

        _capturedEntity = null;
    }

    private void ProcessButtonState(EcsScene scene, Entity entity, ref ButtonComponent button)
    {
        ButtonComponent.ButtonState state = ResolveState(entity, ref button);
        if (state == button.State)
        {
            return;
        }

        ButtonComponent.ButtonState previousState = button.State;
        button.State = state;

        ButtonUtility.ApplyStateVisual(scene, entity, state);

        scene.EventManager.TriggerEvent(entity, new ButtonStateChangeEvent(previousState, state));
    }

    private ButtonComponent.ButtonState ResolveState(Entity entity, ref ButtonComponent button)
    {
        if (!button.IsEnabled)
        {
            return ButtonComponent.ButtonState.Disabled;
        }

        if (_capturedEntity == entity)
        {
            return ButtonComponent.ButtonState.Pressed;
        }

        if (button.IsMouseHovering)
        {
            return ButtonComponent.ButtonState.Hovered;
        }

        return ButtonComponent.ButtonState.Normal;
    }
}
