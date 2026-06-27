using EcsDeluXe.Scenes;

namespace EcsDeluXe.Events;

public readonly struct SceneLoadEvent(EcsScene scene) : IEcsEvent
{
    public readonly EcsScene Scene = scene;
}
