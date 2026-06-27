using EcsDeluXe.Scenes;

namespace EcsDeluXe.Events;

public readonly struct SceneUnloadEvent(EcsScene scene) : IEcsEvent
{
    public readonly EcsScene Scene = scene;
}
