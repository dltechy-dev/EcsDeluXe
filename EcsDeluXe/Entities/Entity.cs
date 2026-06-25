using EcsDeluXe.Archetypes;

namespace EcsDeluXe.Entities;

public sealed class Entity
{
    internal Archetype Archetype { get; set; }
    internal int Index { get; set; }

    public bool IsActive => Archetype != null;

#if DEBUG
    public object[] Components => Archetype?.GetEntityComponents(Index);
#endif
}
