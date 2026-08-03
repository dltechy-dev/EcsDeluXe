using EcsDeluXe.Scenes;

namespace EcsDeluXe.Systems;

internal interface IEcsSystem
{
    void Load(EcsScene scene);
    void Unload(EcsScene scene);
}
